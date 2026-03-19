namespace DiskCleaner.Models;

public sealed class ScanResult
{
    public required IReadOnlyList<ScanItem> Items { get; init; }

    public required IReadOnlyList<CategorySummary> CategorySummaries { get; init; }

    public required IReadOnlyList<LargestItem> LargestItems { get; init; }

    public required int TotalFileCount { get; init; }

    public required long TotalSizeBytes { get; init; }

    public required DateTime CompletedAt { get; init; }

    public bool WasLimitReached { get; init; }

    public string? LimitReachedMessage { get; init; }
}