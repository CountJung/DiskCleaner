namespace DiskCleaner.Models;

public sealed class DeletionResult
{
    public required string FullPath { get; init; }

    public required string Name { get; init; }

    public required ScanCategory Category { get; init; }

    public required long SizeBytes { get; init; }

    public required DeletionStatus Status { get; init; }

    public string? ErrorMessage { get; init; }
}