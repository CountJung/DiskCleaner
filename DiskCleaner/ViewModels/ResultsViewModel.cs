using CommunityToolkit.Mvvm.ComponentModel;
using DiskCleaner.Models;
using DiskCleaner.Utilities;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Data;

namespace DiskCleaner.ViewModels;

public sealed partial class ResultsViewModel : ObservableObject
{
    private readonly MainWindowViewModel _shell;
    private readonly ICollectionView _scanItemsView;

    public ResultsViewModel(MainWindowViewModel shell)
    {
        _shell = shell;
        _scanItemsView = CollectionViewSource.GetDefaultView(_shell.ScanItems);
        _scanItemsView.Filter = FilterScanItem;

        _shell.ScanItems.CollectionChanged += OnScanItemsCollectionChanged;
        _shell.CategorySummaries.CollectionChanged += OnCategorySummariesCollectionChanged;
    }

    [ObservableProperty]
    private string filterText = string.Empty;

    [ObservableProperty]
    private string selectedCategory = "All Categories";

    public ICollectionView ScanItemsView => _scanItemsView;

    public ObservableCollection<string> CategoryOptions =>
        new(["All Categories", .. _shell.CategorySummaries.Select(item => item.CategoryDisplayName)]);

    public string ResultCountDisplay => VisibleItemCount.ToString("N0");

    public string TotalSizeDisplay => ByteSizeFormatter.Format(VisibleSizeBytes);

    public int VisibleItemCount => _scanItemsView.Cast<ScanItem>().Count();

    public long VisibleSizeBytes => _scanItemsView.Cast<ScanItem>().Sum(item => item.SizeBytes);

    partial void OnFilterTextChanged(string value)
    {
        RefreshView();
    }

    partial void OnSelectedCategoryChanged(string value)
    {
        RefreshView();
    }

    private bool FilterScanItem(object item)
    {
        if (item is not ScanItem scanItem)
        {
            return false;
        }

        var matchesText = string.IsNullOrWhiteSpace(FilterText)
            || scanItem.Name.Contains(FilterText, StringComparison.OrdinalIgnoreCase)
            || scanItem.FullPath.Contains(FilterText, StringComparison.OrdinalIgnoreCase);

        var matchesCategory = SelectedCategory == "All Categories"
            || scanItem.CategoryDisplayName.Equals(SelectedCategory, StringComparison.OrdinalIgnoreCase);

        return matchesText && matchesCategory;
    }

    private void RefreshView()
    {
        _scanItemsView.Refresh();
        OnPropertyChanged(nameof(ResultCountDisplay));
        OnPropertyChanged(nameof(TotalSizeDisplay));
    }

    private void OnScanItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RefreshView();
    }

    private void OnCategorySummariesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(CategoryOptions));

        if (!CategoryOptions.Contains(SelectedCategory))
        {
            SelectedCategory = "All Categories";
        }

        RefreshView();
    }
}