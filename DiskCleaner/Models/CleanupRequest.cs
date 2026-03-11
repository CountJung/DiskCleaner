namespace DiskCleaner.Models;

public sealed class CleanupRequest
{
    public required IReadOnlyList<ScanItem> Items { get; init; }

    public EmptyDirectoryCleanupMode EmptyDirectoryCleanupMode { get; init; } = EmptyDirectoryCleanupMode.None;
}