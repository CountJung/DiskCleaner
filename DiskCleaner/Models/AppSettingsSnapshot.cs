namespace DiskCleaner.Models;

public sealed class AppSettingsSnapshot
{
    public AppThemeMode ThemeMode { get; set; } = AppThemeMode.System;

    public int LargeFileThresholdMb { get; set; } = 100;

    public int LogRetentionDays { get; set; } = 10;

    public int LogFileSizeLimitMb { get; set; } = 10;

    public List<string> EnabledTargetPaths { get; set; } = [];
}