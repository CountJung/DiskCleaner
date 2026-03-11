namespace DiskCleaner.Models;

public sealed class ThemeModeOption
{
    public required AppThemeMode Mode { get; init; }

    public required string DisplayName { get; init; }
}