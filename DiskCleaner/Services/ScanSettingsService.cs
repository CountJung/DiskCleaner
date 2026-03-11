using CommunityToolkit.Mvvm.ComponentModel;
using DiskCleaner.Models;
using System.Collections.ObjectModel;

namespace DiskCleaner.Services;

public sealed partial class ScanSettingsService : ObservableObject, IScanSettingsService
{
    private readonly IAppSettingsStore _settingsStore;

    public ScanSettingsService(ScanTargetProvider scanTargetProvider, IAppSettingsStore settingsStore)
    {
        _settingsStore = settingsStore;
        var snapshot = _settingsStore.Load();

        ScanTargetOptions = new ObservableCollection<ScanTargetOption>(
            scanTargetProvider.GetDefaultTargets().Select(target => new ScanTargetOption
            {
                DisplayName = target.DisplayName,
                RootPath = target.RootPath,
                Category = target.Category,
                Recursive = target.Recursive,
                IsEnabled = snapshot.EnabledTargetPaths.Count == 0 || snapshot.EnabledTargetPaths.Contains(target.RootPath, StringComparer.OrdinalIgnoreCase)
            }));

        PreferredThemeMode = snapshot.ThemeMode;
        LargeFileThresholdMb = Math.Clamp(snapshot.LargeFileThresholdMb, 32, 2048);
    LogRetentionDays = Math.Clamp(snapshot.LogRetentionDays, 1, 60);
    LogFileSizeLimitMb = Math.Clamp(snapshot.LogFileSizeLimitMb, 1, 100);

        foreach (var item in ScanTargetOptions)
        {
            item.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(ScanTargetOption.IsEnabled))
                {
                    Save();
                }
            };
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

    public ObservableCollection<ScanTargetOption> ScanTargetOptions { get; }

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

    public AppSettingsSnapshot CreateSnapshot()
    {
        return new AppSettingsSnapshot
        {
            ThemeMode = PreferredThemeMode,
            LargeFileThresholdMb = LargeFileThresholdMb,
            LogRetentionDays = LogRetentionDays,
            LogFileSizeLimitMb = LogFileSizeLimitMb,
            EnabledTargetPaths = ScanTargetOptions
                .Where(item => item.IsEnabled)
                .Select(item => item.RootPath)
                .ToList()
        };
    }

    public void Save()
    {
        _settingsStore.Save(CreateSnapshot());
    }
}