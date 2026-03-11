using CommunityToolkit.Mvvm.ComponentModel;
using DiskCleaner.Models;
using System.Collections.ObjectModel;

namespace DiskCleaner.ViewModels;

public sealed class DashboardViewModel : ObservableObject
{
    private readonly MainWindowViewModel _shell;

    public DashboardViewModel(MainWindowViewModel shell)
    {
        _shell = shell;
        _shell.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(MainWindowViewModel.StatusMessage)
                or nameof(MainWindowViewModel.CurrentPath)
                or nameof(MainWindowViewModel.IsScanning)
                or nameof(MainWindowViewModel.ProcessedFileCountDisplay)
                or nameof(MainWindowViewModel.TotalScannedSizeDisplay)
                or nameof(MainWindowViewModel.CategoryCount)
                or nameof(MainWindowViewModel.CurrentThemeDescription)
                or nameof(MainWindowViewModel.SelectedItemCountDisplay)
                or nameof(MainWindowViewModel.SelectedSizeDisplay)
                or nameof(MainWindowViewModel.LargestItemName)
                or nameof(MainWindowViewModel.LargestItemSizeDisplay)
                or nameof(MainWindowViewModel.LargestItemPath)
                or nameof(MainWindowViewModel.MaxCategorySizeBytes)
                or nameof(MainWindowViewModel.HasVisualizationData))
            {
                OnPropertyChanged(string.Empty);
            }
        };
    }

    public string StatusMessage => _shell.StatusMessage;

    public string CurrentPath => _shell.CurrentPath;

    public bool IsScanning => _shell.IsScanning;

    public string ProcessedFileCountDisplay => _shell.ProcessedFileCountDisplay;

    public string TotalScannedSizeDisplay => _shell.TotalScannedSizeDisplay;

    public int CategoryCount => _shell.CategoryCount;

    public string CurrentThemeDescription => _shell.CurrentThemeDescription;

    public string SelectedItemCountDisplay => _shell.SelectedItemCountDisplay;

    public string SelectedSizeDisplay => _shell.SelectedSizeDisplay;

    public string LargestItemName => _shell.LargestItemName;

    public string LargestItemSizeDisplay => _shell.LargestItemSizeDisplay;

    public string LargestItemPath => _shell.LargestItemPath;

    public ObservableCollection<CategorySummary> CategorySummaries => _shell.CategorySummaries;

    public ObservableCollection<LargestItem> LargestItems => _shell.LargestItems;

    public long MaxCategorySizeBytes => _shell.MaxCategorySizeBytes;

    public bool HasVisualizationData => _shell.HasVisualizationData;
}