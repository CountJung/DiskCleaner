using System.Windows;

namespace DiskCleaner.Services;

public sealed class MessageBoxConfirmationService : IConfirmationService
{
    public bool ConfirmCleanup(int selectedCount, string selectedSizeDisplay)
    {
        var message = $"Delete {selectedCount:N0} selected files and reclaim about {selectedSizeDisplay}?\n\nThis action cannot be undone.";

        return MessageBox.Show(
                message,
                "Confirm Cleanup",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No)
            == MessageBoxResult.Yes;
    }
}