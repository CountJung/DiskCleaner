using CommunityToolkit.Mvvm.ComponentModel;
using DiskCleaner.Models;
using System.Collections.ObjectModel;
using DiskCleaner.Utilities;
using System.IO;

namespace DiskCleaner.Services;

public sealed partial class ScanSettingsService : ObservableObject, IScanSettingsService
{
    private readonly IAppSettingsStore _settingsStore;
    private readonly ScanTargetProvider _scanTargetProvider;

    public ScanSettingsService(ScanTargetProvider scanTargetProvider, IAppSettingsStore settingsStore)
    {
        _scanTargetProvider = scanTargetProvider;
        _settingsStore = settingsStore;
        var snapshot = _settingsStore.Load();
        var enabledTargets = new HashSet<string>(snapshot.EnabledTargetPaths.Select(NormalizePath), StringComparer.OrdinalIgnoreCase);
        var useDefaultSelection = !snapshot.HasSavedScanTargetSelection;

        ScanTargetOptions = new ObservableCollection<ScanTargetOption>(
            scanTargetProvider.GetDefaultTargets()
                .Select(target => scanTargetProvider.CreateOption(
                    target,
                    useDefaultSelection || enabledTargets.Contains(NormalizePath(target.RootPath)))));

        foreach (var customPath in snapshot.CustomTargetPaths.Select(NormalizePath).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var customTarget = scanTargetProvider.CreateCustomTarget(customPath);
            ScanTargetOptions.Add(scanTargetProvider.CreateOption(
                customTarget,
                useDefaultSelection || enabledTargets.Contains(customTarget.RootPath),
                isCustom: true));
        }

        PreferredThemeMode = snapshot.ThemeMode;
        LargeFileThresholdMb = Math.Clamp(snapshot.LargeFileThresholdMb, 32, 2048);
        LogRetentionDays = Math.Clamp(snapshot.LogRetentionDays, 1, 60);
        LogFileSizeLimitMb = Math.Clamp(snapshot.LogFileSizeLimitMb, 1, 100);
        MaxScanFileCount = Math.Max(0, snapshot.MaxScanFileCount);
        MaxMemoryMb = snapshot.MaxMemoryMb >= 512 ? Math.Clamp(snapshot.MaxMemoryMb, 512, 8192) : 2048;

        foreach (var item in ScanTargetOptions)
        {
            AttachOption(item);
        }
    }

    [ObservableProperty]
    private AppThemeMode preferredThemeMode = AppThemeMode.System;

    [ObservableProperty]
    private int largeFileThresholdMb = 100;

    [ObservableProperty]
    private int logRetentionDays = 10;

    [ObservableProperty]
    private int logFileSizeLimitMb = 10;

    [ObservableProperty]
    private int maxScanFileCount;

    [ObservableProperty]
    private int maxMemoryMb = 2048;

    public ObservableCollection<ScanTargetOption> ScanTargetOptions { get; }

    public bool TryAddCustomTarget(string rootPath, out ScanTargetOption? addedOption, out string message)
    {
        addedOption = null;

        if (string.IsNullOrWhiteSpace(rootPath))
        {
            message = "선택된 폴더가 없습니다.";
            return false;
        }

        var normalizedPath = NormalizePath(rootPath);
        if (!Directory.Exists(normalizedPath))
        {
            message = "선택한 폴더를 찾을 수 없습니다.";
            return false;
        }

        if (ProtectedPathHelper.IsProtected(normalizedPath))
        {
            message = "보호된 시스템 경로는 사용자 지정 스캔 대상으로 추가할 수 없습니다.";
            return false;
        }

        var existingOption = ScanTargetOptions.FirstOrDefault(option =>
            string.Equals(NormalizePath(option.RootPath), normalizedPath, StringComparison.OrdinalIgnoreCase));

        if (existingOption is not null)
        {
            existingOption.IsEnabled = true;
            message = "이미 등록된 폴더입니다. 스캔 대상 사용 상태만 다시 켰습니다.";
            return false;
        }

        var option = _scanTargetProvider.CreateOption(
            _scanTargetProvider.CreateCustomTarget(normalizedPath),
            isEnabled: true,
            isCustom: true);

        AttachOption(option);
        ScanTargetOptions.Add(option);
        Save();

        addedOption = option;
        message = "사용자 지정 폴더가 추가되었습니다.";
        return true;
    }

    public bool RemoveCustomTarget(ScanTargetOption option)
    {
        if (!option.IsCustom)
        {
            return false;
        }

        var removed = ScanTargetOptions.Remove(option);
        if (removed)
        {
            Save();
        }

        return removed;
    }

    partial void OnPreferredThemeModeChanged(AppThemeMode value)
    {
        Save();
    }

    partial void OnLargeFileThresholdMbChanged(int value)
    {
        Save();
    }

    partial void OnLogRetentionDaysChanged(int value)
    {
        Save();
    }

    partial void OnLogFileSizeLimitMbChanged(int value)
    {
        Save();
    }

    partial void OnMaxScanFileCountChanged(int value)
    {
        Save();
    }

    partial void OnMaxMemoryMbChanged(int value)
    {
        Save();
    }

    public AppSettingsSnapshot CreateSnapshot()
    {
        return new AppSettingsSnapshot
        {
            ThemeMode = PreferredThemeMode,
            LargeFileThresholdMb = LargeFileThresholdMb,
            LogRetentionDays = LogRetentionDays,
            LogFileSizeLimitMb = LogFileSizeLimitMb,
            MaxScanFileCount = MaxScanFileCount,
            MaxMemoryMb = MaxMemoryMb,
            HasSavedScanTargetSelection = true,
            EnabledTargetPaths = ScanTargetOptions
                .Where(item => item.IsEnabled)
                .Select(item => NormalizePath(item.RootPath))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList(),
            CustomTargetPaths = ScanTargetOptions
                .Where(item => item.IsCustom)
                .Select(item => NormalizePath(item.RootPath))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList()
        };
    }

    public void Save()
    {
        _settingsStore.Save(CreateSnapshot());
    }

    private void AttachOption(ScanTargetOption item)
    {
        item.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ScanTargetOption.IsEnabled))
            {
                Save();
            }
        };
    }

    private static string NormalizePath(string rootPath)
    {
        var fullPath = Path.GetFullPath(rootPath);
        var pathRoot = Path.GetPathRoot(fullPath);

        if (!string.IsNullOrWhiteSpace(pathRoot)
            && string.Equals(fullPath, pathRoot, StringComparison.OrdinalIgnoreCase))
        {
            return fullPath;
        }

        return fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }
}