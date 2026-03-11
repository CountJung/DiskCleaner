using DiskCleaner.Models;

namespace DiskCleaner.Services;

public interface IScanService
{
    Task<ScanResult> ScanAsync(CancellationToken cancellationToken, IProgress<ScanProgress>? progress = null);
}