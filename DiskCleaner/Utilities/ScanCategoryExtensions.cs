using DiskCleaner.Models;

namespace DiskCleaner.Utilities;

public static class ScanCategoryExtensions
{
    public static string GetDisplayName(this ScanCategory category)
    {
        return category switch
        {
            ScanCategory.WindowsTempFolder => "Windows Temp",
            ScanCategory.UserTempFolder => "User Temp",
            ScanCategory.BrowserCache => "Browser Cache",
            ScanCategory.WindowsUpdateCache => "Windows Update Cache",
            ScanCategory.RecycleBin => "Recycle Bin",
            ScanCategory.CustomFolder => "Custom Folder",
            ScanCategory.LogFiles => "Log Files",
            ScanCategory.LargeFiles => "Large Files",
            _ => "Unknown"
        };
    }
}