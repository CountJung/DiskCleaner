using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace DiskCleaner.ViewModels;

public sealed class ScanViewModel : ObservableObject
{
    private readonly MainWindowViewModel _shell;

    public ScanViewModel(MainWindowViewModel shell)
    {
        _shell = shell;
        _shell.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(MainWindowViewModel.StatusMessage)
                or nameof(MainWindowViewModel.CurrentPath)
                or nameof(MainWindowViewModel.IsScanning)
                or nameof(MainWindowViewModel.IsBusy))
            {
                OnPropertyChanged(string.Empty);
            }
        };
    }

    public string StatusMessage => _shell.StatusMessage;

    public string CurrentPath => _shell.CurrentPath;

    public bool IsScanning => _shell.IsScanning;

    public IAsyncRelayCommand StartScanCommand => _shell.StartScanCommand;

    public IRelayCommand CancelScanCommand => _shell.CancelScanCommand;
}