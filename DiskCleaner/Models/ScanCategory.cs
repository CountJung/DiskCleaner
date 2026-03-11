namespace DiskCleaner.Models;

public enum ScanCategory
{
    WindowsTempFolder,
    UserTempFolder,
    BrowserCache,
    WindowsUpdateCache,
    RecycleBin,
    CustomFolder,
    LogFiles,
    LargeFiles,
    Unknown
}