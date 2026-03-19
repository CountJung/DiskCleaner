using DiskCleaner.Models;
using System.Collections.ObjectModel;

namespace DiskCleaner.Services;

public interface IScanSettingsService
{
    AppThemeMode PreferredThemeMode { get; set; }

    int LargeFileThresholdMb { get; set; }

    int LogRetentionDays { get; set; }

    int LogFileSizeLimitMb { get; set; }

    int MaxScanFileCount { get; set; }

    int MaxMemoryMb { get; set; }

    ObservableCollection<ScanTargetOption> ScanTargetOptions { get; }

    bool TryAddCustomTarget(string rootPath, out ScanTargetOption? addedOption, out string message);

    bool RemoveCustomTarget(ScanTargetOption option);

    AppSettingsSnapshot CreateSnapshot();

    void Save();
}