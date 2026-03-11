using DiskCleaner.Models;

namespace DiskCleaner.Services;

public interface ICleanupService
{
    Task<CleanupSummary> CleanupAsync(
    CleanupRequest request,
        CancellationToken cancellationToken,
        IProgress<CleanupProgress>? progress = null);
}