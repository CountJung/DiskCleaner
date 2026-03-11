namespace DiskCleaner.Models;

public sealed class ScanProgress
{
    public required int ProcessedFileCount { get; init; }

    public required long TotalSizeBytes { get; init; }

    public required string CurrentPath { get; init; }

    public required ScanCategory CurrentCategory { get; init; }
}