using DiskCleaner.Utilities;

namespace DiskCleaner.Models;

public sealed class CleanupSummary
{
    public required IReadOnlyList<DeletionResult> Results { get; init; }

    public required int AttemptedCount { get; init; }

    public required int DeletedCount { get; init; }

    public required int SkippedCount { get; init; }

    public required int FailedCount { get; init; }

    public required long ReclaimedBytes { get; init; }

    public required DateTime CompletedAt { get; init; }

    public string ReclaimedSizeDisplay => ByteSizeFormatter.Format(ReclaimedBytes);
}