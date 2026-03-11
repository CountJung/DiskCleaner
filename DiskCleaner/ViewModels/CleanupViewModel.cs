using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiskCleaner.Models;
using System.Collections.ObjectModel;

namespace DiskCleaner.ViewModels;

public sealed class CleanupViewModel : ObservableObject
{
    private readonly MainWindowViewModel _shell;

    public CleanupViewModel(MainWindowViewModel shell)
    {
        _shell = shell;
        _shell.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(MainWindowViewModel.SelectedItemCountDisplay)
                or nameof(MainWindowViewModel.SelectedSizeDisplay)
                or nameof(MainWindowViewModel.CleanupSummaryText))
            {
                OnPropertyChanged(string.Empty);
            }
        };
    }

    public string SelectedItemCountDisplay => _shell.SelectedItemCountDisplay;

    public string SelectedSizeDisplay => _shell.SelectedSizeDisplay;

    public string CleanupSummaryText => _shell.CleanupSummaryText;

    public ObservableCollection<CategorySummary> CategorySummaries => _shell.CategorySummaries;

    public IAsyncRelayCommand CleanupSelectedCommand => _shell.CleanupSelectedCommand;
}