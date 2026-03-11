using DiskCleaner.Models;
using System.Windows;

namespace DiskCleaner.Services;

public interface IThemeService
{
    AppThemeMode CurrentMode { get; }

    void AttachWindow(Window window);

    void ApplyTheme(AppThemeMode mode);
}