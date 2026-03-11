using CommunityToolkit.Mvvm.ComponentModel;
using DiskCleaner.Models;
using DiskCleaner.Utilities;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System.Collections.ObjectModel;

namespace DiskCleaner.ViewModels;

public sealed class DashboardViewModel : ObservableObject
{
    private readonly MainWindowViewModel _shell;
    private readonly PlotModel _categoryBreakdownPlotModel;
    private readonly PlotModel _cleanupComparisonPlotModel;

    public DashboardViewModel(MainWindowViewModel shell)
    {
        _shell = shell;
        _categoryBreakdownPlotModel = CreateCategoryBreakdownPlotModel();
        _cleanupComparisonPlotModel = CreateCleanupComparisonPlotModel();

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
                or nameof(MainWindowViewModel.BaselineScanSizeDisplay)
                or nameof(MainWindowViewModel.RemainingScanSizeDisplay)
                or nameof(MainWindowViewModel.ReclaimedSinceScanSizeDisplay)
                or nameof(MainWindowViewModel.ReclaimedSinceScanBytes)
                or nameof(MainWindowViewModel.CleanupEfficiencyRatio)
                or nameof(MainWindowViewModel.CleanupEfficiencyPercentDisplay)
                or nameof(MainWindowViewModel.CleanupComparisonMaximumBytes)
                or nameof(MainWindowViewModel.HasCleanupComparisonData)
                or nameof(MainWindowViewModel.MaxCategorySizeBytes)
                or nameof(MainWindowViewModel.HasVisualizationData))
            {
                RefreshPlots();
                OnPropertyChanged(string.Empty);
            }
        };

        _shell.CategorySummaries.CollectionChanged += (_, _) => RefreshPlots();

        RefreshPlots();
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

    public string BaselineScanSizeDisplay => _shell.BaselineScanSizeDisplay;

    public long BaselineScanBytes => _shell.BaselineScanBytes;

    public string RemainingScanSizeDisplay => _shell.RemainingScanSizeDisplay;

    public long RemainingScanSizeBytes => _shell.RemainingScanSizeBytes;

    public string ReclaimedSinceScanSizeDisplay => _shell.ReclaimedSinceScanSizeDisplay;

    public long ReclaimedSinceScanBytes => _shell.ReclaimedSinceScanBytes;

    public double CleanupEfficiencyRatio => _shell.CleanupEfficiencyRatio;

    public string CleanupEfficiencyPercentDisplay => _shell.CleanupEfficiencyPercentDisplay;

    public long CleanupComparisonMaximumBytes => _shell.CleanupComparisonMaximumBytes;

    public bool HasCleanupComparisonData => _shell.HasCleanupComparisonData;

    public ObservableCollection<CategorySummary> CategorySummaries => _shell.CategorySummaries;

    public ObservableCollection<LargestItem> LargestItems => _shell.LargestItems;

    public long MaxCategorySizeBytes => _shell.MaxCategorySizeBytes;

    public bool HasVisualizationData => _shell.HasVisualizationData;

    public PlotModel CategoryBreakdownPlotModel => _categoryBreakdownPlotModel;

    public PlotModel CleanupComparisonPlotModel => _cleanupComparisonPlotModel;

    private void RefreshPlots()
    {
        UpdateCategoryBreakdownPlot();
        UpdateCleanupComparisonPlot();
    }

    private PlotModel CreateCategoryBreakdownPlotModel()
    {
        var model = new PlotModel
        {
            Background = OxyColors.Transparent,
            PlotAreaBorderColor = OxyColor.FromRgb(208, 208, 208),
            TextColor = OxyColor.FromRgb(64, 64, 64)
        };

        model.Axes.Add(new CategoryAxis
        {
            Position = AxisPosition.Left,
            GapWidth = 0.4,
            TicklineColor = OxyColors.Transparent,
            TextColor = model.TextColor
        });

        model.Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Bottom,
            MinimumPadding = 0,
            AbsoluteMinimum = 0,
            MajorGridlineStyle = LineStyle.None,
            MinorGridlineStyle = LineStyle.None,
            Title = "Bytes",
            TextColor = model.TextColor,
            TitleColor = model.TextColor,
            LabelFormatter = value => ByteSizeFormatter.Format((long)Math.Max(0, value))
        });

        return model;
    }

    private PlotModel CreateCleanupComparisonPlotModel()
    {
        var model = new PlotModel
        {
            Background = OxyColors.Transparent,
            PlotAreaBorderColor = OxyColor.FromRgb(208, 208, 208),
            TextColor = OxyColor.FromRgb(64, 64, 64)
        };

        model.Axes.Add(new CategoryAxis
        {
            Position = AxisPosition.Left,
            TicklineColor = OxyColors.Transparent,
            TextColor = model.TextColor
        });

        model.Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Bottom,
            MinimumPadding = 0,
            AbsoluteMinimum = 0,
            MajorGridlineStyle = LineStyle.None,
            MinorGridlineStyle = LineStyle.None,
            Title = "Bytes",
            TextColor = model.TextColor,
            TitleColor = model.TextColor,
            LabelFormatter = value => ByteSizeFormatter.Format((long)Math.Max(0, value))
        });

        return model;
    }

    private void UpdateCategoryBreakdownPlot()
    {
        _categoryBreakdownPlotModel.Series.Clear();

        if (_categoryBreakdownPlotModel.Axes[0] is CategoryAxis categoryAxis)
        {
            categoryAxis.Labels.Clear();
        }

        if (!HasVisualizationData)
        {
            _categoryBreakdownPlotModel.InvalidatePlot(true);
            return;
        }

        var ordered = CategorySummaries
            .OrderByDescending(item => item.TotalSizeBytes)
            .ToArray();

        var series = new BarSeries
        {
            StrokeColor = OxyColor.FromRgb(48, 48, 48),
            StrokeThickness = 1,
            LabelPlacement = LabelPlacement.Outside,
            LabelFormatString = "{0}"
        };

        OxyColor[] palette =
        [
            OxyColor.FromRgb(15, 157, 136),
            OxyColor.FromRgb(244, 162, 97),
            OxyColor.FromRgb(69, 123, 157),
            OxyColor.FromRgb(233, 196, 106),
            OxyColor.FromRgb(231, 111, 81)
        ];

        for (var index = 0; index < ordered.Length; index++)
        {
            var item = ordered[index];
            series.Items.Add(new BarItem
            {
                Value = item.TotalSizeBytes,
                Color = palette[index % palette.Length]
            });

            if (_categoryBreakdownPlotModel.Axes[0] is CategoryAxis axis)
            {
                axis.Labels.Add(item.CategoryDisplayName);
            }
        }

        _categoryBreakdownPlotModel.Series.Add(series);
        _categoryBreakdownPlotModel.InvalidatePlot(true);
    }

    private void UpdateCleanupComparisonPlot()
    {
        _cleanupComparisonPlotModel.Series.Clear();

        if (_cleanupComparisonPlotModel.Axes[0] is CategoryAxis categoryAxis)
        {
            categoryAxis.Labels.Clear();
        }

        if (!HasCleanupComparisonData)
        {
            _cleanupComparisonPlotModel.InvalidatePlot(true);
            return;
        }

        var series = new BarSeries
        {
            StrokeColor = OxyColor.FromRgb(48, 48, 48),
            StrokeThickness = 1,
            LabelPlacement = LabelPlacement.Outside,
            LabelFormatString = "{0}"
        };

        series.Items.Add(new BarItem { Value = BaselineScanBytes, Color = OxyColor.FromRgb(15, 157, 136) });
        series.Items.Add(new BarItem { Value = RemainingScanSizeBytes, Color = OxyColor.FromRgb(244, 162, 97) });
        series.Items.Add(new BarItem { Value = ReclaimedSinceScanBytes, Color = OxyColor.FromRgb(69, 123, 157) });

        if (_cleanupComparisonPlotModel.Axes[0] is CategoryAxis axis)
        {
            axis.Labels.Add("Baseline");
            axis.Labels.Add("Remaining");
            axis.Labels.Add("Reclaimed");
        }

        _cleanupComparisonPlotModel.Series.Add(series);
        _cleanupComparisonPlotModel.InvalidatePlot(true);
    }
}