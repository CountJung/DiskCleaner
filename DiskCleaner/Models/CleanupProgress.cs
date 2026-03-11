namespace DiskCleaner.Models;

public sealed class CleanupProgress
{
    public required int ProcessedItemCount { get; init; }

    public required int TotalItemCount { get; init; }

    public required string CurrentPath { get; init; }
}