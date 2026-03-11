namespace DiskCleaner.Models;

public enum ScanCategory
{
    WindowsTempFolder,
    UserTempFolder,
    BrowserCache,
    WindowsUpdateCache,
    RecycleBin,
    LogFiles,
    LargeFiles,
    Unknown
}