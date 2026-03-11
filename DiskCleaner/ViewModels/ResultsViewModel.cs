using CommunityToolkit.Mvvm.ComponentModel;
using DiskCleaner.Models;
using DiskCleaner.Utilities;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Threading;

namespace DiskCleaner.ViewModels;

public sealed partial class ResultsViewModel : ObservableObject
{
    private readonly MainWindowViewModel _shell;
    private readonly ICollectionView _scanItemsView;
    private readonly DispatcherTimer _refreshTimer;
    private bool _isSynchronizingSelectAll;
    private bool _isBulkSelectingVisibleItems;
    private bool? _areAllVisibleItemsSelected = false;

    public ResultsViewModel(MainWindowViewModel shell)
    {
        _shell = shell;
        _scanItemsView = CollectionViewSource.GetDefaultView(_shell.ScanItems);
        _scanItemsView.Filter = FilterScanItem;

        _refreshTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(120)
        };
        _refreshTimer.Tick += (_, _) =>
        {
            _refreshTimer.Stop();
            RefreshViewCore();
        };

        _shell.ScanItems.CollectionChanged += OnScanItemsCollectionChanged;
        _shell.CategorySummaries.CollectionChanged += OnCategorySummariesCollectionChanged;

        foreach (var item in _shell.ScanItems)
        {
            item.PropertyChanged += OnScanItemPropertyChanged;
        }

        UpdateSelectAllState();
    }

    [ObservableProperty]
    private string filterText = string.Empty;

    [ObservableProperty]
    private string selectedCategory = "All Categories";

    public bool? AreAllVisibleItemsSelected
    {
        get => _areAllVisibleItemsSelected;
        set
        {
            if (SetProperty(ref _areAllVisibleItemsSelected, value) && !_isSynchronizingSelectAll && value is not null)
            {
                var visibleItems = _scanItemsView.Cast<ScanItem>().ToList();
                _isBulkSelectingVisibleItems = true;

                try
                {
                    _shell.SetSelectionForItems(visibleItems, value.Value);
                }
                finally
                {
                    _isBulkSelectingVisibleItems = false;
                }

                UpdateSelectAllState();
            }
        }
    }

    public ICollectionView ScanItemsView => _scanItemsView;

    public ObservableCollection<string> CategoryOptions =>
        new(["All Categories", .. _shell.CategorySummaries.Select(item => item.CategoryDisplayName)]);

    public string ResultCountDisplay => VisibleItemCount.ToString("N0");

    public string TotalSizeDisplay => ByteSizeFormatter.Format(VisibleSizeBytes);

    public int VisibleItemCount => _scanItemsView.Cast<ScanItem>().Count();

    public long VisibleSizeBytes => _scanItemsView.Cast<ScanItem>().Sum(item => item.SizeBytes);

    partial void OnFilterTextChanged(string value)
    {
        ScheduleRefresh();
    }

    partial void OnSelectedCategoryChanged(string value)
    {
        ScheduleRefresh();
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

    private void ScheduleRefresh()
    {
        _refreshTimer.Stop();
        _refreshTimer.Start();
    }

    private void RefreshViewCore()
    {
        _scanItemsView.Refresh();

        OnPropertyChanged(nameof(ResultCountDisplay));
        OnPropertyChanged(nameof(TotalSizeDisplay));
        UpdateSelectAllState();
    }

    private void OnScanItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (ScanItem item in e.OldItems)
            {
                item.PropertyChanged -= OnScanItemPropertyChanged;
            }
        }

        if (e.NewItems is not null)
        {
            foreach (ScanItem item in e.NewItems)
            {
                item.PropertyChanged += OnScanItemPropertyChanged;
            }
        }

        ScheduleRefresh();
    }

    private void OnCategorySummariesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(CategoryOptions));

        if (!CategoryOptions.Contains(SelectedCategory))
        {
            SelectedCategory = "All Categories";
        }

        ScheduleRefresh();
    }

    private void OnScanItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ScanItem.IsSelected) && !_isBulkSelectingVisibleItems)
        {
            UpdateSelectAllState();
        }
    }

    private void UpdateSelectAllState()
    {
        var visibleItems = _scanItemsView.Cast<ScanItem>().ToList();
        bool? nextValue = visibleItems.Count == 0
            ? false
            : visibleItems.All(item => item.IsSelected)
                ? true
                : visibleItems.Any(item => item.IsSelected)
                    ? null
                    : false;

        _isSynchronizingSelectAll = true;
        SetProperty(ref _areAllVisibleItemsSelected, nextValue, nameof(AreAllVisibleItemsSelected));
        _isSynchronizingSelectAll = false;
    }
}