using DiskCleaner.Models;
using System.Collections.ObjectModel;

namespace DiskCleaner.Services;

public interface IScanSettingsService
{
    AppThemeMode PreferredThemeMode { get; set; }

    int LargeFileThresholdMb { get; set; }

    int LogRetentionDays { get; set; }

    int LogFileSizeLimitMb { get; set; }

    ObservableCollection<ScanTargetOption> ScanTargetOptions { get; }

    AppSettingsSnapshot CreateSnapshot();

    void Save();
}