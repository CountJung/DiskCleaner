using DiskCleaner.Models;
using DiskCleaner.Utilities;
using Serilog;
using System.IO;

namespace DiskCleaner.Services;

public sealed class CleanupService : ICleanupService
{
    public Task<CleanupSummary> CleanupAsync(
        CleanupRequest request,
        CancellationToken cancellationToken,
        IProgress<CleanupProgress>? progress = null)
    {
        return Task.Run(() => CleanupInternal(request, cancellationToken, progress), cancellationToken);
    }

    private static CleanupSummary CleanupInternal(
        CleanupRequest request,
        CancellationToken cancellationToken,
        IProgress<CleanupProgress>? progress)
    {
        var items = request.Items;
        var results = new List<DeletionResult>(items.Count);
        long reclaimedBytes = 0;

        Log.Information(
            "Cleanup start. Selected item count: {Count}, Empty directory mode: {EmptyDirectoryCleanupMode}",
            items.Count,
            request.EmptyDirectoryCleanupMode);

        for (var index = 0; index < items.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var item = items[index];
            var result = DeleteItem(item, request.EmptyDirectoryCleanupMode);
            results.Add(result);

            if (result.Status == DeletionStatus.Deleted)
            {
                reclaimedBytes += result.SizeBytes;
            }

            progress?.Report(new CleanupProgress
            {
                ProcessedItemCount = index + 1,
                TotalItemCount = items.Count,
                CurrentPath = item.FullPath
            });
        }

        var summary = new CleanupSummary
        {
            Results = results,
            AttemptedCount = results.Count,
            DeletedCount = results.Count(result => result.Status == DeletionStatus.Deleted),
            SkippedCount = results.Count(result => result.Status is DeletionStatus.NotFound or DeletionStatus.SkippedLocked or DeletionStatus.SkippedProtected),
            FailedCount = results.Count(result => result.Status == DeletionStatus.Failed),
            ReclaimedBytes = reclaimedBytes,
            CompletedAt = DateTime.UtcNow
        };

        Log.Information(
            "Cleanup completed. Attempted: {Attempted}, Deleted: {Deleted}, Skipped: {Skipped}, Failed: {Failed}, Reclaimed: {ReclaimedBytes}",
            summary.AttemptedCount,
            summary.DeletedCount,
            summary.SkippedCount,
            summary.FailedCount,
            summary.ReclaimedBytes);

        return summary;
    }

    private static DeletionResult DeleteItem(ScanItem item, EmptyDirectoryCleanupMode emptyDirectoryCleanupMode)
    {
        if (ProtectedPathHelper.IsProtected(item.FullPath))
        {
            return CreateResult(item, DeletionStatus.SkippedProtected, "Protected path");
        }

        try
        {
            if (!File.Exists(item.FullPath))
            {
                return CreateResult(item, DeletionStatus.NotFound, "File not found");
            }

            File.Delete(item.FullPath);
            TryDeleteEmptyParentDirectory(item.FullPath, emptyDirectoryCleanupMode);
            Log.Information("Deleted file: {FilePath}", item.FullPath);
            return CreateResult(item, DeletionStatus.Deleted);
        }
        catch (IOException ex)
        {
            Log.Warning(ex, "Skipped locked file: {FilePath}", item.FullPath);
            return CreateResult(item, DeletionStatus.SkippedLocked, ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Log.Warning(ex, "Cleanup access failure: {FilePath}", item.FullPath);
            return CreateResult(item, DeletionStatus.Failed, ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Cleanup failure: {FilePath}", item.FullPath);
            return CreateResult(item, DeletionStatus.Failed, ex.Message);
        }
    }

    private static DeletionResult CreateResult(ScanItem item, DeletionStatus status, string? errorMessage = null)
    {
        return new DeletionResult
        {
            FullPath = item.FullPath,
            Name = item.Name,
            Category = item.Category,
            SizeBytes = item.SizeBytes,
            Status = status,
            ErrorMessage = errorMessage
        };
    }

    private static void TryDeleteEmptyParentDirectory(string filePath, EmptyDirectoryCleanupMode emptyDirectoryCleanupMode)
    {
        if (emptyDirectoryCleanupMode != EmptyDirectoryCleanupMode.ImmediateParentIfEmpty)
        {
            return;
        }

        var parentDirectory = Path.GetDirectoryName(filePath);
        if (string.IsNullOrWhiteSpace(parentDirectory) || ProtectedPathHelper.IsProtected(parentDirectory))
        {
            return;
        }

        try
        {
            if (!Directory.Exists(parentDirectory))
            {
                return;
            }

            var isEmpty = !Directory.EnumerateFileSystemEntries(parentDirectory).Any();
            if (!isEmpty)
            {
                return;
            }

            Directory.Delete(parentDirectory, false);
            Log.Information("Deleted empty parent directory: {DirectoryPath}", parentDirectory);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log.Warning(ex, "Unable to delete empty parent directory: {DirectoryPath}", parentDirectory);
        }
    }
}