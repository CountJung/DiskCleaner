namespace DiskCleaner.Services;

public interface IConfirmationService
{
    bool ConfirmCleanup(int selectedCount, string selectedSizeDisplay);
}