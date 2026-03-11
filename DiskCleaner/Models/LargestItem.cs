using DiskCleaner.Utilities;

namespace DiskCleaner.Models;

public sealed class LargestItem
{
    public required string Name { get; init; }

    public required string FullPath { get; init; }

    public required long SizeBytes { get; init; }

    public required ScanCategory Category { get; init; }

    public string DisplaySize => ByteSizeFormatter.Format(SizeBytes);

    public string CategoryDisplayName => Category.GetDisplayName();
}