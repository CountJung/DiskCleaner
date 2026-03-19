using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiskCleaner.Models;
using DiskCleaner.Services;
using DiskCleaner.Utilities;
using Serilog;
using System.Diagnostics;
using System.IO;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;

namespace DiskCleaner.ViewModels;

public sealed class MainWindowViewModel : ObservableObject
{
    private readonly IScanService _scanService;
    private readonly ICleanupService _cleanupService;
    private readonly IConfirmationService _confirmationService;
    private readonly IFolderPickerService _folderPickerService;
    private readonly IThemeService _themeService;
    private readonly IScanSettingsService _scanSettingsService;
    private CancellationTokenSource? _scanCancellationTokenSource;
    private CancellationTokenSource? _cleanupCancellationTokenSource;
    private bool _isScanning;
    private bool _isCleaning;
    private string _statusMessage = "Ready to scan removable files.";
    private string _currentPath = "No active scan.";
    private int _processedFileCount;
    private long _totalScannedBytes;
    private ThemeModeOption? _selectedThemeMode;
    private CleanupSummary? _lastCleanupSummary;
    private bool _isPopulatingScanResults;
    private bool _isUpdatingSelectionState;
    private long _baselineScanBytes;
    private string _scanTargetStatusMessage = "기본 정리 대상과 사용자 지정 폴더를 다음 스캔에 포함할 수 있습니다.";
    private static readonly EmptyDirectoryCleanupMode DefaultEmptyDirectoryCleanupMode = EmptyDirectoryCleanupMode.None;

    public MainWindowViewModel(
        IScanService scanService,
        ICleanupService cleanupService,
        IConfirmationService confirmationService,
        IFolderPickerService folderPickerService,
        IThemeService themeService,
        IScanSettingsService scanSettingsService)
    {
        _scanService = scanService;
        _cleanupService = cleanupService;
        _confirmationService = confirmationService;
        _folderPickerService = folderPickerService;
        _themeService = themeService;
        _scanSettingsService = scanSettingsService;

        StartScanCommand = new AsyncRelayCommand(StartScanAsync, CanStartScan);
        CancelScanCommand = new RelayCommand(CancelScan, CanCancelScan);
        CleanupSelectedCommand = new AsyncRelayCommand(CleanupSelectedAsync, CanCleanupSelected);
        OpenLogFolderCommand = new RelayCommand(OpenLogFolder);
        AddCustomScanTargetCommand = new RelayCommand(AddCustomScanTarget);
        RemoveCustomScanTargetCommand = new RelayCommand<ScanTargetOption?>(RemoveCustomScanTarget);
        ScanItems = new ObservableCollection<ScanItem>();
        CategorySummaries = new ObservableCollection<CategorySummary>();
        LargestItems = new ObservableCollection<LargestItem>();
        ScanItems.CollectionChanged += OnScanItemsCollectionChanged;
        ThemeModes = new ObservableCollection<ThemeModeOption>
        {
            new() { Mode = AppThemeMode.System, DisplayName = "System" },
            new() { Mode = AppThemeMode.Light, DisplayName = "Light" },
            new() { Mode = AppThemeMode.Dark, DisplayName = "Dark" }
        };
        SelectedThemeMode = ThemeModes.FirstOrDefault(item => item.Mode == _scanSettingsService.PreferredThemeMode) ?? ThemeModes[0];

        if (_scanSettingsService is CommunityToolkit.Mvvm.ComponentModel.ObservableObject observableSettings)
        {
            observableSettings.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(ScanSettingsService.LargeFileThresholdMb)
                    or nameof(ScanSettingsService.LogRetentionDays)
                    or nameof(ScanSettingsService.LogFileSizeLimitMb)
                    or nameof(ScanSettingsService.MaxScanFileCount)
                    or nameof(ScanSettingsService.MaxMemoryMb))
                {
                    OnPropertyChanged(nameof(LargeFileThresholdMb));
                    OnPropertyChanged(nameof(LogRetentionDays));
                    OnPropertyChanged(nameof(LogFileSizeLimitMb));
                    OnPropertyChanged(nameof(MaxScanFileCount));
                    OnPropertyChanged(nameof(MaxScanFileCountDisplay));
                    OnPropertyChanged(nameof(MaxMemoryMb));
                }
            };
        }

        foreach (var targetOption in _scanSettingsService.ScanTargetOptions)
        {
            targetOption.PropertyChanged += OnScanTargetOptionPropertyChanged;
        }

        _scanSettingsService.ScanTargetOptions.CollectionChanged += (_, e) =>
        {
            if (e.NewItems is not null)
            {
                foreach (ScanTargetOption item in e.NewItems)
                {
                    item.PropertyChanged += OnScanTargetOptionPropertyChanged;
                }
            }

            if (e.OldItems is not null)
            {
                foreach (ScanTargetOption item in e.OldItems)
                {
                    item.PropertyChanged -= OnScanTargetOptionPropertyChanged;
                }
            }

            OnPropertyChanged(nameof(ScanTargetOptions));
            OnPropertyChanged(nameof(EnabledScanTargetCount));
            OnPropertyChanged(nameof(CustomScanTargetCount));
        };

        DashboardViewModel = new DashboardViewModel(this);
        ScanViewModel = new ScanViewModel(this);
        ResultsViewModel = new ResultsViewModel(this);
        CleanupViewModel = new CleanupViewModel(this);
        SettingsViewModel = new SettingsViewModel(this);
    }

    public IAsyncRelayCommand StartScanCommand { get; }

    public IRelayCommand CancelScanCommand { get; }

    public IAsyncRelayCommand CleanupSelectedCommand { get; }

    public IRelayCommand OpenLogFolderCommand { get; }

    public IRelayCommand AddCustomScanTargetCommand { get; }

    public IRelayCommand<ScanTargetOption?> RemoveCustomScanTargetCommand { get; }

    public ObservableCollection<ScanItem> ScanItems { get; }

    public ObservableCollection<CategorySummary> CategorySummaries { get; }

    public ObservableCollection<LargestItem> LargestItems { get; }

    public ObservableCollection<ThemeModeOption> ThemeModes { get; }

    public ObservableCollection<ScanTargetOption> ScanTargetOptions => _scanSettingsService.ScanTargetOptions;

    public DashboardViewModel DashboardViewModel { get; }

    public ScanViewModel ScanViewModel { get; }

    public ResultsViewModel ResultsViewModel { get; }

    public CleanupViewModel CleanupViewModel { get; }

    public SettingsViewModel SettingsViewModel { get; }

    public bool IsScanning
    {
        get => _isScanning;
        private set
        {
            if (SetProperty(ref _isScanning, value))
            {
                OnPropertyChanged(nameof(IsBusy));
                OnPropertyChanged(nameof(HasResults));
                OnPropertyChanged(nameof(IsIdle));
                StartScanCommand.NotifyCanExecuteChanged();
                CancelScanCommand.NotifyCanExecuteChanged();
                CleanupSelectedCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public bool IsCleaning
    {
        get => _isCleaning;
        private set
        {
            if (SetProperty(ref _isCleaning, value))
            {
                OnPropertyChanged(nameof(IsBusy));
                OnPropertyChanged(nameof(IsIdle));
                StartScanCommand.NotifyCanExecuteChanged();
                CancelScanCommand.NotifyCanExecuteChanged();
                CleanupSelectedCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public bool IsBusy => IsScanning || IsCleaning;

    public bool IsIdle => !IsBusy;

    public bool HasResults => ScanItems.Count > 0;

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string CurrentPath
    {
        get => _currentPath;
        private set => SetProperty(ref _currentPath, value);
    }

    public int ProcessedFileCount
    {
        get => _processedFileCount;
        private set
        {
            if (SetProperty(ref _processedFileCount, value))
            {
                OnPropertyChanged(nameof(ProcessedFileCountDisplay));
            }
        }
    }

    public long TotalScannedBytes
    {
        get => _totalScannedBytes;
        private set
        {
            if (SetProperty(ref _totalScannedBytes, value))
            {
                OnPropertyChanged(nameof(TotalScannedSizeDisplay));
                OnPropertyChanged(nameof(RemainingScanSizeBytes));
                OnPropertyChanged(nameof(RemainingScanSizeDisplay));
                OnPropertyChanged(nameof(ReclaimedSinceScanBytes));
                OnPropertyChanged(nameof(ReclaimedSinceScanSizeDisplay));
                OnPropertyChanged(nameof(CleanupEfficiencyRatio));
                OnPropertyChanged(nameof(CleanupEfficiencyPercentDisplay));
            }
        }
    }

    public long BaselineScanBytes
    {
        get => _baselineScanBytes;
        private set
        {
            if (SetProperty(ref _baselineScanBytes, value))
            {
                OnPropertyChanged(nameof(BaselineScanSizeDisplay));
                OnPropertyChanged(nameof(CleanupComparisonMaximumBytes));
                OnPropertyChanged(nameof(ReclaimedSinceScanBytes));
                OnPropertyChanged(nameof(ReclaimedSinceScanSizeDisplay));
                OnPropertyChanged(nameof(CleanupEfficiencyRatio));
                OnPropertyChanged(nameof(CleanupEfficiencyPercentDisplay));
                OnPropertyChanged(nameof(HasCleanupComparisonData));
            }
        }
    }

    public string ProcessedFileCountDisplay => ProcessedFileCount.ToString("N0");

    public string TotalScannedSizeDisplay => ByteSizeFormatter.Format(TotalScannedBytes);

    public long RemainingScanSizeBytes => TotalScannedBytes;

    public string RemainingScanSizeDisplay => ByteSizeFormatter.Format(RemainingScanSizeBytes);

    public string BaselineScanSizeDisplay => ByteSizeFormatter.Format(BaselineScanBytes);

    public long ReclaimedSinceScanBytes => Math.Max(0, BaselineScanBytes - RemainingScanSizeBytes);

    public string ReclaimedSinceScanSizeDisplay => ByteSizeFormatter.Format(ReclaimedSinceScanBytes);

    public double CleanupEfficiencyRatio => BaselineScanBytes == 0
        ? 0
        : (double)ReclaimedSinceScanBytes / BaselineScanBytes;

    public string CleanupEfficiencyPercentDisplay => $"{CleanupEfficiencyRatio:P0}";

    public long CleanupComparisonMaximumBytes => Math.Max(1, BaselineScanBytes);

    public bool HasCleanupComparisonData => BaselineScanBytes > 0;

    public int CategoryCount => CategorySummaries.Count;

    public int SelectedItemCount => ScanItems.Count(item => item.IsSelected);

    public long SelectedSizeBytes => ScanItems.Where(item => item.IsSelected).Sum(item => item.SizeBytes);

    public string SelectedItemCountDisplay => SelectedItemCount.ToString("N0");

    public string SelectedSizeDisplay => ByteSizeFormatter.Format(SelectedSizeBytes);

    public string LargestItemName => LargestItems.FirstOrDefault()?.Name ?? "No scan results yet.";

    public string LargestItemSizeDisplay => LargestItems.FirstOrDefault()?.DisplaySize ?? "0 B";

    public string LargestItemPath => LargestItems.FirstOrDefault()?.FullPath ?? "Run a scan to detect the largest removable file candidate.";

    public string EmptyDirectoryCleanupPolicyDescription => DefaultEmptyDirectoryCleanupMode switch
    {
        EmptyDirectoryCleanupMode.ImmediateParentIfEmpty => "Delete the immediate parent folder if it becomes empty.",
        _ => "Do not remove empty directories automatically."
    };

    public CleanupSummary? LastCleanupSummary
    {
        get => _lastCleanupSummary;
        private set
        {
            if (SetProperty(ref _lastCleanupSummary, value))
            {
                OnPropertyChanged(nameof(HasCleanupSummary));
                OnPropertyChanged(nameof(CleanupSummaryText));
            }
        }
    }

    public bool HasCleanupSummary => LastCleanupSummary is not null;

    public string CleanupSummaryText => LastCleanupSummary is null
        ? "No cleanup has been run yet."
        : $"Deleted {LastCleanupSummary.DeletedCount:N0}, skipped {LastCleanupSummary.SkippedCount:N0}, failed {LastCleanupSummary.FailedCount:N0}, reclaimed {LastCleanupSummary.ReclaimedSizeDisplay}.";

    public ThemeModeOption? SelectedThemeMode
    {
        get => _selectedThemeMode;
        set
        {
            if (SetProperty(ref _selectedThemeMode, value) && value is not null)
            {
                _scanSettingsService.PreferredThemeMode = value.Mode;
                _themeService.ApplyTheme(value.Mode);
                OnPropertyChanged(nameof(CurrentThemeDescription));
            }
        }
    }

    public string CurrentThemeDescription => SelectedThemeMode?.DisplayName ?? "System";

    public string LogDirectoryPath => Path.Combine(
        AppContext.BaseDirectory,
        "log");

    public int LargeFileThresholdMb
    {
        get => _scanSettingsService.LargeFileThresholdMb;
        set
        {
            if (_scanSettingsService.LargeFileThresholdMb == value)
            {
                return;
            }

            _scanSettingsService.LargeFileThresholdMb = Math.Clamp(value, 32, 2048);
            OnPropertyChanged();
        }
    }

    public int LogRetentionDays
    {
        get => _scanSettingsService.LogRetentionDays;
        set
        {
            var clampedValue = Math.Clamp(value, 1, 60);
            if (_scanSettingsService.LogRetentionDays == clampedValue)
            {
                return;
            }

            _scanSettingsService.LogRetentionDays = clampedValue;
            ApplicationLogging.ConfigureLogger(_scanSettingsService.CreateSnapshot());
            Log.Information("Log retention changed to {RetentionDays} days", clampedValue);
            OnPropertyChanged();
        }
    }

    public int LogFileSizeLimitMb
    {
        get => _scanSettingsService.LogFileSizeLimitMb;
        set
        {
            var clampedValue = Math.Clamp(value, 1, 100);
            if (_scanSettingsService.LogFileSizeLimitMb == clampedValue)
            {
                return;
            }

            _scanSettingsService.LogFileSizeLimitMb = clampedValue;
            ApplicationLogging.ConfigureLogger(_scanSettingsService.CreateSnapshot());
            Log.Information("Log file size limit changed to {SizeLimitMb} MB", clampedValue);
            OnPropertyChanged();
        }
    }

    public int EnabledScanTargetCount => ScanTargetOptions.Count(item => item.IsEnabled);

    public int CustomScanTargetCount => ScanTargetOptions.Count(item => item.IsCustom);

    public int MaxScanFileCount
    {
        get => _scanSettingsService.MaxScanFileCount;
        set
        {
            if (_scanSettingsService.MaxScanFileCount == value)
            {
                return;
            }

            _scanSettingsService.MaxScanFileCount = Math.Max(0, value);
            OnPropertyChanged();
            OnPropertyChanged(nameof(MaxScanFileCountDisplay));
        }
    }

    public string MaxScanFileCountDisplay => MaxScanFileCount == 0
        ? "Unlimited"
        : MaxScanFileCount.ToString("N0");

    public int MaxMemoryMb
    {
        get => _scanSettingsService.MaxMemoryMb;
        set
        {
            if (_scanSettingsService.MaxMemoryMb == value)
            {
                return;
            }

            _scanSettingsService.MaxMemoryMb = Math.Clamp(value, 512, 8192);
            OnPropertyChanged();
        }
    }

    public string ScanTargetStatusMessage
    {
        get => _scanTargetStatusMessage;
        private set => SetProperty(ref _scanTargetStatusMessage, value);
    }

    public long MaxCategorySizeBytes => CategorySummaries.Count == 0 ? 1 : CategorySummaries.Max(item => item.TotalSizeBytes);

    public bool HasVisualizationData => CategorySummaries.Count > 0;

    private bool CanStartScan() => !IsBusy;

    private bool CanCancelScan() => IsBusy;

    private bool CanCleanupSelected() => !IsBusy && SelectedItemCount > 0;

    private async Task StartScanAsync()
    {
        _scanCancellationTokenSource?.Dispose();
        _scanCancellationTokenSource = new CancellationTokenSource();

        IsScanning = true;
        IsCleaning = false;
        StatusMessage = "Scanning started.";
        CurrentPath = "Preparing scan targets...";
        ProcessedFileCount = 0;
        TotalScannedBytes = 0;
        BaselineScanBytes = 0;
        LastCleanupSummary = null;

        ScanItems.Clear();
        CategorySummaries.Clear();
        LargestItems.Clear();
        OnPropertyChanged(nameof(HasResults));
        OnPropertyChanged(nameof(CategoryCount));
        OnPropertyChanged(nameof(MaxCategorySizeBytes));
        OnPropertyChanged(nameof(HasVisualizationData));
        OnPropertyChanged(nameof(LargestItemName));
        OnPropertyChanged(nameof(LargestItemSizeDisplay));
        OnPropertyChanged(nameof(LargestItemPath));

        var progress = new Progress<ScanProgress>(UpdateProgress);

        try
        {
            var result = await _scanService.ScanAsync(_scanCancellationTokenSource.Token, progress);
            var populationStopwatch = Stopwatch.StartNew();

            _isPopulatingScanResults = true;

            try
            {
                var orderedItems = result.Items.OrderByDescending(item => item.SizeBytes).ToList();
                const int yieldInterval = 2000;

                for (var index = 0; index < orderedItems.Count; index++)
                {
                    ScanItems.Add(orderedItems[index]);

                    if ((index + 1) % yieldInterval == 0)
                    {
                        StatusMessage = $"Rendering results {index + 1:N0}/{orderedItems.Count:N0}...";
                        await Task.Yield();
                    }
                }
            }
            finally
            {
                _isPopulatingScanResults = false;
                RefreshSelectionState();
            }

            BaselineScanBytes = result.TotalSizeBytes;
            foreach (var summary in result.CategorySummaries)
            {
                CategorySummaries.Add(summary);
            }

            LargestItems.Clear();
            foreach (var largestItem in result.LargestItems)
            {
                LargestItems.Add(largestItem);
            }

            ProcessedFileCount = result.TotalFileCount;
            TotalScannedBytes = result.TotalSizeBytes;

            if (result.WasLimitReached)
            {
                StatusMessage = $"Scan stopped (limit reached). {ProcessedFileCountDisplay} files found.";
                CurrentPath = result.LimitReachedMessage ?? "A resource limit was reached during scanning.";
            }
            else
            {
                StatusMessage = $"Scan complete. {ProcessedFileCountDisplay} files found.";
                CurrentPath = $"Completed at {result.CompletedAt.ToLocalTime():yyyy-MM-dd HH:mm:ss}";
            }

            OnPropertyChanged(nameof(HasResults));
            OnPropertyChanged(nameof(CategoryCount));
            OnPropertyChanged(nameof(MaxCategorySizeBytes));
            OnPropertyChanged(nameof(HasVisualizationData));
            OnPropertyChanged(nameof(LargestItemName));
            OnPropertyChanged(nameof(LargestItemSizeDisplay));
            OnPropertyChanged(nameof(LargestItemPath));

            Log.Information("UI scan result population completed in {ElapsedMilliseconds} ms", populationStopwatch.ElapsedMilliseconds);
            Log.Information("UI scan completed. Files: {FileCount}, Categories: {CategoryCount}", result.TotalFileCount, result.CategorySummaries.Count);
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Scan canceled.";
            CurrentPath = "The current scan was canceled by the user.";
            Log.Information("UI scan canceled by user");
        }
        catch (Exception ex)
        {
            var friendlyMessage = OperationMessageFormatter.FormatScanFailure(ex);
            StatusMessage = "Scan failed.";
            CurrentPath = friendlyMessage;
            Log.Error(ex, "UI scan failed");
            MessageBox.Show(friendlyMessage, "Scan failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsScanning = false;
            _scanCancellationTokenSource?.Dispose();
            _scanCancellationTokenSource = null;
        }
    }

    private async Task CleanupSelectedAsync()
    {
        var selectedItems = ScanItems.Where(item => item.IsSelected).ToList();
        if (selectedItems.Count == 0)
        {
            return;
        }

        if (!_confirmationService.ConfirmCleanup(selectedItems.Count, ByteSizeFormatter.Format(selectedItems.Sum(item => item.SizeBytes))))
        {
            return;
        }

        _cleanupCancellationTokenSource?.Dispose();
        _cleanupCancellationTokenSource = new CancellationTokenSource();

        IsCleaning = true;
        StatusMessage = "Cleanup started.";
        CurrentPath = "Deleting selected files...";

        var progress = new Progress<CleanupProgress>(update =>
        {
            StatusMessage = $"Cleaning {update.ProcessedItemCount:N0}/{update.TotalItemCount:N0} files...";
            CurrentPath = update.CurrentPath;
        });

        try
        {
            var summary = await _cleanupService.CleanupAsync(
                new CleanupRequest
                {
                    Items = selectedItems,
                    EmptyDirectoryCleanupMode = DefaultEmptyDirectoryCleanupMode
                },
                _cleanupCancellationTokenSource.Token,
                progress);
            LastCleanupSummary = summary;

            RemoveDeletedItems(summary);
            RebuildCategorySummaries();

            StatusMessage = "Cleanup complete.";
            CurrentPath = $"Completed at {summary.CompletedAt.ToLocalTime():yyyy-MM-dd HH:mm:ss}";

            Log.Information(
                "UI cleanup completed. Attempted: {Attempted}, Deleted: {Deleted}, Failed: {Failed}",
                summary.AttemptedCount,
                summary.DeletedCount,
                summary.FailedCount);
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Cleanup canceled.";
            CurrentPath = "The cleanup operation was canceled by the user.";
            Log.Information("UI cleanup canceled by user");
        }
        catch (Exception ex)
        {
            var friendlyMessage = OperationMessageFormatter.FormatCleanupFailure(ex);
            StatusMessage = "Cleanup failed.";
            CurrentPath = friendlyMessage;
            Log.Error(ex, "UI cleanup failed");
            MessageBox.Show(friendlyMessage, "Cleanup failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsCleaning = false;
            _cleanupCancellationTokenSource?.Dispose();
            _cleanupCancellationTokenSource = null;
            RefreshSelectionState();
        }
    }

    private void CancelScan()
    {
        _scanCancellationTokenSource?.Cancel();
        _cleanupCancellationTokenSource?.Cancel();
    }

    private void OpenLogFolder()
    {
        Directory.CreateDirectory(LogDirectoryPath);

        Process.Start(new ProcessStartInfo
        {
            FileName = LogDirectoryPath,
            UseShellExecute = true
        });
    }

    private void AddCustomScanTarget()
    {
        var selectedFolder = _folderPickerService.PickFolder();
        if (string.IsNullOrWhiteSpace(selectedFolder))
        {
            ScanTargetStatusMessage = "사용자 지정 폴더 추가가 취소되었습니다.";
            return;
        }

        _scanSettingsService.TryAddCustomTarget(selectedFolder, out _, out var message);
        ScanTargetStatusMessage = message;

        OnPropertyChanged(nameof(ScanTargetOptions));
        OnPropertyChanged(nameof(EnabledScanTargetCount));
        OnPropertyChanged(nameof(CustomScanTargetCount));
    }

    private void RemoveCustomScanTarget(ScanTargetOption? option)
    {
        if (option is null)
        {
            return;
        }

        if (_scanSettingsService.RemoveCustomTarget(option))
        {
            ScanTargetStatusMessage = "사용자 지정 폴더가 제거되었습니다.";
            OnPropertyChanged(nameof(ScanTargetOptions));
            OnPropertyChanged(nameof(EnabledScanTargetCount));
            OnPropertyChanged(nameof(CustomScanTargetCount));
            return;
        }

        ScanTargetStatusMessage = "기본 제공 스캔 대상은 제거할 수 없습니다.";
    }

    private void OnScanTargetOptionPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ScanTargetOption.IsEnabled))
        {
            OnPropertyChanged(nameof(EnabledScanTargetCount));
        }
    }

    private void UpdateProgress(ScanProgress progress)
    {
        ProcessedFileCount = progress.ProcessedFileCount;
        TotalScannedBytes = progress.TotalSizeBytes;
        CurrentPath = progress.CurrentPath;
        StatusMessage = $"Scanning {progress.CurrentCategory.GetDisplayName()}...";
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

        if (!_isPopulatingScanResults)
        {
            RefreshSelectionState();
        }
    }

    private void OnScanItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ScanItem.IsSelected) && !_isUpdatingSelectionState)
        {
            RefreshSelectionState();
        }
    }

    public void SetSelectionForItems(IReadOnlyList<ScanItem> items, bool isSelected)
    {
        if (items.Count == 0)
        {
            return;
        }

        _isUpdatingSelectionState = true;

        try
        {
            foreach (var item in items)
            {
                if (item.IsSelected != isSelected)
                {
                    item.IsSelected = isSelected;
                }
            }
        }
        finally
        {
            _isUpdatingSelectionState = false;
        }

        RefreshSelectionState();
    }

    private void RefreshSelectionState()
    {
        OnPropertyChanged(nameof(SelectedItemCount));
        OnPropertyChanged(nameof(SelectedSizeBytes));
        OnPropertyChanged(nameof(SelectedItemCountDisplay));
        OnPropertyChanged(nameof(SelectedSizeDisplay));
        CleanupSelectedCommand.NotifyCanExecuteChanged();
    }

    private void RemoveDeletedItems(CleanupSummary summary)
    {
        var deletedPaths = summary.Results
            .Where(result => result.Status == DeletionStatus.Deleted)
            .Select(result => result.FullPath)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        for (var index = ScanItems.Count - 1; index >= 0; index--)
        {
            if (deletedPaths.Contains(ScanItems[index].FullPath))
            {
                ScanItems.RemoveAt(index);
            }
        }

        ProcessedFileCount = ScanItems.Count;
        TotalScannedBytes = ScanItems.Sum(item => item.SizeBytes);
        LargestItems.Clear();

        foreach (var largestItem in ScanItems
                     .OrderByDescending(item => item.SizeBytes)
                     .Take(5)
                     .Select(item => new LargestItem
                     {
                         Name = item.Name,
                         FullPath = item.FullPath,
                         SizeBytes = item.SizeBytes,
                         Category = item.Category
                     }))
        {
            LargestItems.Add(largestItem);
        }

        OnPropertyChanged(nameof(LargestItemName));
        OnPropertyChanged(nameof(LargestItemSizeDisplay));
        OnPropertyChanged(nameof(LargestItemPath));
    }

    private void RebuildCategorySummaries()
    {
        CategorySummaries.Clear();

        foreach (var summary in ScanItems
                     .GroupBy(item => item.Category)
                     .Select(group => new CategorySummary
                     {
                         Category = group.Key,
                         FileCount = group.Count(),
                         TotalSizeBytes = group.Sum(item => item.SizeBytes)
                     })
                     .OrderByDescending(summary => summary.TotalSizeBytes))
        {
            CategorySummaries.Add(summary);
        }

        OnPropertyChanged(nameof(CategoryCount));
        OnPropertyChanged(nameof(HasResults));
        OnPropertyChanged(nameof(MaxCategorySizeBytes));
        OnPropertyChanged(nameof(HasVisualizationData));
    }
}