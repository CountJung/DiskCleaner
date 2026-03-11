using DiskCleaner.Utilities;

namespace DiskCleaner.Models;

public sealed class CategorySummary
{
    public required ScanCategory Category { get; init; }

    public required int FileCount { get; init; }

    public required long TotalSizeBytes { get; init; }

    public string DisplaySize => ByteSizeFormatter.Format(TotalSizeBytes);

    public string CategoryDisplayName => Category.GetDisplayName();
}