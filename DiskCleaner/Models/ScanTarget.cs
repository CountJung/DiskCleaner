namespace DiskCleaner.Models;

public sealed record ScanTarget(string DisplayName, string RootPath, ScanCategory Category, bool Recursive = true);