using CommunityToolkit.Mvvm.ComponentModel;

namespace DiskCleaner.Models;

public sealed partial class ScanTargetOption : ObservableObject
{
    public required string DisplayName { get; init; }

    public required string RootPath { get; init; }

    public required ScanCategory Category { get; init; }

    public bool Recursive { get; init; } = true;

    [ObservableProperty]
    private bool isEnabled = true;

    public ScanTarget ToScanTarget()
    {
        return new ScanTarget(DisplayName, RootPath, Category, Recursive);
    }
}