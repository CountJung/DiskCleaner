using DiskCleaner.Models;
using DiskCleaner.Utilities;
using Serilog;
using System.IO;
using System.Diagnostics;

namespace DiskCleaner.Services;

public sealed class FileScanService : IScanService
{
    private static readonly HashSet<string> LogFileExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".log",
        ".etl"
    };

    private readonly ScanTargetProvider _scanTargetProvider;
    private readonly IScanSettingsService _scanSettingsService;

    public FileScanService(ScanTargetProvider scanTargetProvider, IScanSettingsService scanSettingsService)
    {
        _scanTargetProvider = scanTargetProvider;
        _scanSettingsService = scanSettingsService;
    }

    public Task<ScanResult> ScanAsync(CancellationToken cancellationToken, IProgress<ScanProgress>? progress = null)
    {
        return Task.Run(() => ScanInternal(cancellationToken, progress), cancellationToken);
    }

    private ScanResult ScanInternal(CancellationToken cancellationToken, IProgress<ScanProgress>? progress)
    {
        var items = new List<ScanItem>();
        long totalSizeBytes = 0;
        var progressState = new ScanProgressState();
        var maxFileCount = _scanSettingsService.MaxScanFileCount;
        var maxMemoryBytes = (long)_scanSettingsService.MaxMemoryMb * 1024L * 1024L;
        var limitReached = false;
        string? limitMessage = null;

        var targets = _scanTargetProvider.GetConfiguredTargets(_scanSettingsService.ScanTargetOptions);
        Log.Information("Scan start. Target count: {TargetCount}", targets.Count);

        foreach (var target in targets)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (ProtectedPathHelper.IsProtected(target.RootPath))
            {
                continue;
            }

            Log.Information("Scanning target {DisplayName}: {RootPath}", target.DisplayName, target.RootPath);
            ScanTarget(target, items, ref totalSizeBytes, cancellationToken, progress, progressState, maxFileCount, maxMemoryBytes);

            if (IsLimitReached(items.Count, maxFileCount, maxMemoryBytes, out limitMessage))
            {
                limitReached = true;
                Log.Warning("Scan limit reached: {Message}", limitMessage);
                break;
            }
        }

        var summaries = items
            .GroupBy(item => item.Category)
            .Select(group => new CategorySummary
            {
                Category = group.Key,
                FileCount = group.Count(),
                TotalSizeBytes = group.Sum(item => item.SizeBytes)
            })
            .OrderByDescending(summary => summary.TotalSizeBytes)
            .ToList();

        var largestItems = items
            .OrderByDescending(item => item.SizeBytes)
            .Take(5)
            .Select(item => new LargestItem
            {
                Name = item.Name,
                FullPath = item.FullPath,
                SizeBytes = item.SizeBytes,
                Category = item.Category
            })
            .ToList();

        Log.Information("Scan completed. Files: {FileCount}, Size: {TotalSizeBytes}, LimitReached: {LimitReached}", items.Count, totalSizeBytes, limitReached);

        progress?.Report(new ScanProgress
        {
            ProcessedFileCount = items.Count,
            TotalSizeBytes = totalSizeBytes,
            CurrentPath = items.LastOrDefault()?.FullPath ?? "Scan completed.",
            CurrentCategory = items.LastOrDefault()?.Category ?? ScanCategory.Unknown
        });

        return new ScanResult
        {
            Items = items,
            CategorySummaries = summaries,
            LargestItems = largestItems,
            TotalFileCount = items.Count,
            TotalSizeBytes = totalSizeBytes,
            CompletedAt = DateTime.UtcNow,
            WasLimitReached = limitReached,
            LimitReachedMessage = limitMessage
        };
    }

    private void ScanTarget(
        ScanTarget target,
        ICollection<ScanItem> items,
        ref long totalSizeBytes,
        CancellationToken cancellationToken,
        IProgress<ScanProgress>? progress,
        ScanProgressState progressState,
        int maxFileCount,
        long maxMemoryBytes)
    {
        if (File.Exists(target.RootPath))
        {
            ProcessFile(target, target.RootPath, items, ref totalSizeBytes, progress, progressState);
            return;
        }

        if (!Directory.Exists(target.RootPath))
        {
            return;
        }

        var directories = new Stack<string>();
        directories.Push(target.RootPath);

        while (directories.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (IsLimitReachedFast(items.Count, maxFileCount, maxMemoryBytes))
            {
                return;
            }

            var currentDirectory = directories.Pop();
            if (ProtectedPathHelper.IsProtected(currentDirectory))
            {
                continue;
            }

            IEnumerable<string> files;
            try
            {
                files = Directory.EnumerateFiles(currentDirectory);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Log.Warning(ex, "Skipping inaccessible directory files: {Directory}", currentDirectory);
                continue;
            }

            foreach (var filePath in files)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (IsLimitReachedFast(items.Count, maxFileCount, maxMemoryBytes))
                {
                    return;
                }

                ProcessFile(target, filePath, items, ref totalSizeBytes, progress, progressState);
            }

            if (!target.Recursive)
            {
                continue;
            }

            IEnumerable<string> childDirectories;
            try
            {
                childDirectories = Directory.EnumerateDirectories(currentDirectory);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Log.Warning(ex, "Skipping inaccessible child directories: {Directory}", currentDirectory);
                continue;
            }

            foreach (var childDirectory in childDirectories)
            {
                if (!ProtectedPathHelper.IsProtected(childDirectory))
                {
                    directories.Push(childDirectory);
                }
            }
        }
    }

    private void ProcessFile(
        ScanTarget target,
        string filePath,
        ICollection<ScanItem> items,
        ref long totalSizeBytes,
        IProgress<ScanProgress>? progress,
        ScanProgressState progressState)
    {
        if (ProtectedPathHelper.IsProtected(filePath))
        {
            return;
        }

        try
        {
            var fileInfo = new FileInfo(filePath);
            if (!fileInfo.Exists)
            {
                return;
            }

            var category = ClassifyFile(target.Category, fileInfo, _scanSettingsService.LargeFileThresholdMb);
            var item = new ScanItem
            {
                Name = fileInfo.Name,
                FullPath = fileInfo.FullName,
                SizeBytes = fileInfo.Length,
                LastModified = fileInfo.LastWriteTime,
                Category = category,
                IsSelected = false
            };

            items.Add(item);
            totalSizeBytes += fileInfo.Length;

            if (items.Count - progressState.LastReportedFileCount >= 200
                || progressState.Stopwatch.ElapsedMilliseconds >= 250)
            {
                progress?.Report(new ScanProgress
                {
                    ProcessedFileCount = items.Count,
                    TotalSizeBytes = totalSizeBytes,
                    CurrentPath = fileInfo.FullName,
                    CurrentCategory = category
                });

                progressState.LastReportedFileCount = items.Count;
                progressState.Stopwatch.Restart();
            }

            if (items.Count % 5000 == 0)
            {
                Log.Information(
                    "Scan heartbeat. Files: {FileCount}, Size: {TotalSizeBytes}, CurrentPath: {CurrentPath}",
                    items.Count,
                    totalSizeBytes,
                    fileInfo.FullName);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log.Warning(ex, "Skipping file during scan: {FilePath}", filePath);
        }
    }

    private sealed class ScanProgressState
    {
        public Stopwatch Stopwatch { get; } = Stopwatch.StartNew();

        public int LastReportedFileCount { get; set; }
    }

    private static bool IsLimitReachedFast(int currentFileCount, int maxFileCount, long maxMemoryBytes)
    {
        if (maxFileCount > 0 && currentFileCount >= maxFileCount)
        {
            return true;
        }

        if (maxMemoryBytes > 0 && currentFileCount > 0 && currentFileCount % 1000 == 0
            && GC.GetTotalMemory(false) >= maxMemoryBytes)
        {
            return true;
        }

        return false;
    }

    private bool IsLimitReached(int currentFileCount, int maxFileCount, long maxMemoryBytes, out string? message)
    {
        message = null;

        if (maxFileCount > 0 && currentFileCount >= maxFileCount)
        {
            message = $"Maximum file count ({maxFileCount:N0}) reached.";
            return true;
        }

        if (maxMemoryBytes > 0 && GC.GetTotalMemory(false) >= maxMemoryBytes)
        {
            message = $"Memory usage exceeded {_scanSettingsService.MaxMemoryMb} MB limit.";
            return true;
        }

        return false;
    }

    private static ScanCategory ClassifyFile(ScanCategory defaultCategory, FileInfo fileInfo, int largeFileThresholdMb)
    {
        var largeFileThresholdBytes = Math.Max(1, largeFileThresholdMb) * 1024L * 1024L;

        if (LogFileExtensions.Contains(fileInfo.Extension))
        {
            return ScanCategory.LogFiles;
        }

        if (fileInfo.Length > largeFileThresholdBytes)
        {
            return ScanCategory.LargeFiles;
        }

        return defaultCategory;
    }
}