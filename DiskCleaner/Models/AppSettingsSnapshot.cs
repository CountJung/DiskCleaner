namespace DiskCleaner.Models;

public sealed class AppSettingsSnapshot
{
    public AppThemeMode ThemeMode { get; set; } = AppThemeMode.System;

    public int LargeFileThresholdMb { get; set; } = 100;

    public int LogRetentionDays { get; set; } = 10;

    public int LogFileSizeLimitMb { get; set; } = 10;

    public int MaxScanFileCount { get; set; }

    public int MaxMemoryMb { get; set; } = 2048;

    public bool HasSavedScanTargetSelection { get; set; }

    public List<string> EnabledTargetPaths { get; set; } = [];

    public List<string> CustomTargetPaths { get; set; } = [];
}