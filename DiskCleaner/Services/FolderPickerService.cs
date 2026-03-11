using Microsoft.Win32;

namespace DiskCleaner.Services;

public sealed class FolderPickerService : IFolderPickerService
{
    public string? PickFolder()
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Select a folder to scan and clean",
            Multiselect = false
        };

        return dialog.ShowDialog() == true
            ? dialog.FolderName
            : null;
    }
}