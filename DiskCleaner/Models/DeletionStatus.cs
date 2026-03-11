namespace DiskCleaner.Models;

public enum DeletionStatus
{
    Deleted,
    NotFound,
    SkippedProtected,
    SkippedLocked,
    Failed
}