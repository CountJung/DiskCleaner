using DiskCleaner.Utilities;
using CommunityToolkit.Mvvm.ComponentModel;

namespace DiskCleaner.Models;

public sealed partial class ScanItem : ObservableObject
{
    public required string Name { get; init; }

    public required string FullPath { get; init; }

    public required long SizeBytes { get; init; }

    public required DateTime LastModified { get; init; }

    public required ScanCategory Category { get; init; }

    [ObservableProperty]
    private bool isSelected;

    public string DisplaySize => ByteSizeFormatter.Format(SizeBytes);

    public string CategoryDisplayName => Category.GetDisplayName();
}