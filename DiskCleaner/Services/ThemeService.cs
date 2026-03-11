using DiskCleaner.Models;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Media;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace DiskCleaner.Services;

public sealed class ThemeService : IThemeService
{
    private Window? _window;
    private bool _isWatchingSystemTheme;
    private bool _isSubscribedToSystemThemeChanges;

    public AppThemeMode CurrentMode { get; private set; } = AppThemeMode.System;

    public void AttachWindow(Window window)
    {
        _window = window;
        ApplyTheme(CurrentMode);
    }

    public void ApplyTheme(AppThemeMode mode)
    {
        CurrentMode = mode;

        if (_window is null)
        {
            return;
        }

        if (_isWatchingSystemTheme && mode != AppThemeMode.System && _window.IsLoaded)
        {
            SystemThemeWatcher.UnWatch(_window);
            _isWatchingSystemTheme = false;
            UnsubscribeFromSystemThemeChanges();
        }

        switch (mode)
        {
            case AppThemeMode.Light:
                ApplicationThemeManager.Apply(ApplicationTheme.Light, WindowBackdropType.Mica);
                ApplyCustomThemeResources(isDark: false);
                break;

            case AppThemeMode.Dark:
                ApplicationThemeManager.Apply(ApplicationTheme.Dark, WindowBackdropType.Mica);
                ApplyCustomThemeResources(isDark: true);
                break;

            default:
                ApplicationThemeManager.ApplySystemTheme();
                SystemThemeWatcher.Watch(_window, WindowBackdropType.Mica);
                _isWatchingSystemTheme = true;
                SubscribeToSystemThemeChanges();
                ApplyCustomThemeResources(IsSystemDarkModeEnabled());
                break;
        }
    }

    private void SubscribeToSystemThemeChanges()
    {
        if (_isSubscribedToSystemThemeChanges)
        {
            return;
        }

        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
        _isSubscribedToSystemThemeChanges = true;
    }

    private void UnsubscribeFromSystemThemeChanges()
    {
        if (!_isSubscribedToSystemThemeChanges)
        {
            return;
        }

        SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
        _isSubscribedToSystemThemeChanges = false;
    }

    private void OnUserPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e)
    {
        if (CurrentMode != AppThemeMode.System || _window is null)
        {
            return;
        }

        _window.Dispatcher.Invoke(() => ApplyCustomThemeResources(IsSystemDarkModeEnabled()));
    }

    private static bool IsSystemDarkModeEnabled()
    {
        var personalizeKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        var appsUseLightTheme = personalizeKey?.GetValue("AppsUseLightTheme");
        return appsUseLightTheme is int intValue && intValue == 0;
    }

    private static void ApplyCustomThemeResources(bool isDark)
    {
        if (Application.Current is null)
        {
            return;
        }

        var resources = Application.Current.Resources;
        resources["AppPrimaryTextBrush"] = CreateBrush(isDark ? "#FFF5F5F7" : "#FF1D1D21");
        resources["AppSecondaryTextBrush"] = CreateBrush(isDark ? "#FFB0B0B8" : "#FF62626B");
        resources["AppPageBackgroundBrush"] = CreateBrush(isDark ? "#FF141416" : "#FFF5F5F7");
        resources["AppSurfaceBrush"] = CreateBrush(isDark ? "#FF252528" : "#FFFFFFFF");
        resources["AppSurfaceAltBrush"] = CreateBrush(isDark ? "#FF2D2D30" : "#FFF4F4F7");
        resources["AppSurfaceSubtleBrush"] = CreateBrush(isDark ? "#1FFFFFFF" : "#12000000");
        resources["AppBorderBrush"] = CreateBrush(isDark ? "#FF3A3A42" : "#FFD8D8E0");
        resources["AppTabSelectedBrush"] = CreateBrush(isDark ? "#FF2F2F34" : "#FFEDEDF2");
        resources["AppTabHoverBrush"] = CreateBrush(isDark ? "#22FFFFFF" : "#11000000");
        resources["AppDataGridHeaderBrush"] = CreateBrush(isDark ? "#FF2A2A2E" : "#FFF3F3F6");
        resources["AppRowHoverBrush"] = CreateBrush(isDark ? "#1FFFFFFF" : "#14000000");
        resources["AppSelectionBrush"] = CreateBrush(isDark ? "#3348D1C5" : "#220F766E");
    }

    private static SolidColorBrush CreateBrush(string color)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        brush.Freeze();
        return brush;
    }
}