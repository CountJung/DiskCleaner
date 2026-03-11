using DiskCleaner.Utilities;
using DiskCleaner.ViewModels;
using ScottPlot;
using ScottPlot.TickGenerators;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace DiskCleaner.Views;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        DataContextChanged += OnDataContextChanged;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        AttachViewModel(DataContext as DashboardViewModel, null);
        RefreshCharts();
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        AttachViewModel(e.NewValue as DashboardViewModel, e.OldValue as DashboardViewModel);
        RefreshCharts();
    }

    private void AttachViewModel(DashboardViewModel? nextViewModel, DashboardViewModel? previousViewModel)
    {
        if (previousViewModel is not null)
        {
            previousViewModel.PropertyChanged -= OnDashboardPropertyChanged;
        }

        if (nextViewModel is not null)
        {
            nextViewModel.PropertyChanged -= OnDashboardPropertyChanged;
            nextViewModel.PropertyChanged += OnDashboardPropertyChanged;
        }
    }

    private void OnDashboardPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == string.Empty
            || e.PropertyName is nameof(DashboardViewModel.HasVisualizationData)
            or nameof(DashboardViewModel.HasCleanupComparisonData)
            or nameof(DashboardViewModel.BaselineScanBytes)
            or nameof(DashboardViewModel.RemainingScanSizeBytes)
            or nameof(DashboardViewModel.ReclaimedSinceScanBytes))
        {
            RefreshCharts();
        }
    }

    private void RefreshCharts()
    {
        if (DataContext is not DashboardViewModel viewModel)
        {
            return;
        }

        RefreshCategoryChart(viewModel);
        RefreshCleanupChart(viewModel);
    }

    private void RefreshCategoryChart(DashboardViewModel viewModel)
    {
        var plot = CategoryChart.Plot;
        plot.Clear();

        if (!viewModel.HasVisualizationData)
        {
            CategoryChart.Refresh();
            return;
        }

        var ordered = viewModel.CategorySummaries
            .OrderByDescending(item => item.TotalSizeBytes)
            .ToArray();
        var palette = new ScottPlot.Palettes.Category10();

        var bars = ordered
            .Select((item, index) => new Bar
            {
                Position = index,
                Value = item.TotalSizeBytes,
                FillColor = palette.GetColor(index),
                LineColor = Colors.Black
            })
            .ToArray();

        var barPlot = plot.Add.Bars(bars);
        barPlot.Horizontal = true;
        barPlot.ValueLabelStyle.ForeColor = Colors.White;
        barPlot.ValueLabelStyle.Bold = true;
        barPlot.ValueLabelStyle.FontSize = 12;

        foreach (var bar in barPlot.Bars)
        {
            bar.Label = FormatSize(bar.Value);
        }

        plot.Axes.Left.SetTicks(
            Enumerable.Range(0, ordered.Length).Select(index => (double)index).ToArray(),
            ordered.Select(item => item.CategoryDisplayName).ToArray());
        plot.Axes.Bottom.TickGenerator = new NumericAutomatic
        {
            LabelFormatter = value => FormatSize(value)
        };
        plot.Axes.Bottom.Label.Text = "Bytes";
        plot.Axes.Margins(left: 0.08, right: 0.05, bottom: 0.08, top: 0.08);
        plot.HideGrid();

        CategoryChart.Refresh();
    }

    private void RefreshCleanupChart(DashboardViewModel viewModel)
    {
        var plot = CleanupChart.Plot;
        plot.Clear();

        if (!viewModel.HasCleanupComparisonData)
        {
            CleanupChart.Refresh();
            return;
        }

        var palette = new ScottPlot.Palettes.Category10();

        Bar[] bars =
        [
            new()
            {
                Position = 0,
                Value = viewModel.BaselineScanBytes,
                FillColor = palette.GetColor(0),
                LineColor = Colors.Black,
                Label = FormatSize(viewModel.BaselineScanBytes)
            },
            new()
            {
                Position = 1,
                Value = viewModel.RemainingScanSizeBytes,
                FillColor = palette.GetColor(1),
                LineColor = Colors.Black,
                Label = FormatSize(viewModel.RemainingScanSizeBytes)
            },
            new()
            {
                Position = 2,
                Value = viewModel.ReclaimedSinceScanBytes,
                FillColor = palette.GetColor(2),
                LineColor = Colors.Black,
                Label = FormatSize(viewModel.ReclaimedSinceScanBytes)
            }
        ];

        var barPlot = plot.Add.Bars(bars);
        barPlot.ValueLabelStyle.ForeColor = Colors.White;
        barPlot.ValueLabelStyle.Bold = true;
        barPlot.ValueLabelStyle.FontSize = 12;
        barPlot.LabelsOnTop = true;

        plot.Axes.Bottom.SetTicks(
            [0d, 1d, 2d],
            ["Baseline", "Remaining", "Reclaimed"]);
        plot.Axes.Left.TickGenerator = new NumericAutomatic
        {
            LabelFormatter = value => FormatSize(value)
        };
        plot.Axes.Left.Label.Text = "Bytes";
        plot.Axes.Margins(bottom: 0.15, left: 0.1, right: 0.05, top: 0.15);
        plot.HideGrid();

        CleanupChart.Refresh();
    }

    private static string FormatSize(double value)
    {
        return ByteSizeFormatter.Format((long)Math.Max(0, value));
    }
}