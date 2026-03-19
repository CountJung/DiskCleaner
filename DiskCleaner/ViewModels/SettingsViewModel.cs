using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiskCleaner.Models;
using System.Collections.ObjectModel;

namespace DiskCleaner.ViewModels;

public sealed class SettingsViewModel : ObservableObject
{
    private readonly MainWindowViewModel _shell;

    public SettingsViewModel(MainWindowViewModel shell)
    {
        _shell = shell;
        _shell.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(MainWindowViewModel.SelectedThemeMode)
                or nameof(MainWindowViewModel.CurrentThemeDescription)
                or nameof(MainWindowViewModel.LogDirectoryPath)
                or nameof(MainWindowViewModel.LargeFileThresholdMb)
                or nameof(MainWindowViewModel.EnabledScanTargetCount)
                or nameof(MainWindowViewModel.CustomScanTargetCount)
                or nameof(MainWindowViewModel.ScanTargetStatusMessage)
                or nameof(MainWindowViewModel.LogRetentionDays)
                or nameof(MainWindowViewModel.LogFileSizeLimitMb)
                or nameof(MainWindowViewModel.MaxScanFileCount)
                or nameof(MainWindowViewModel.MaxScanFileCountDisplay)
                or nameof(MainWindowViewModel.MaxMemoryMb))
            {
                OnPropertyChanged(string.Empty);
            }
        };
    }

    public ObservableCollection<ThemeModeOption> ThemeModes => _shell.ThemeModes;

    public ThemeModeOption? SelectedThemeMode
    {
        get => _shell.SelectedThemeMode;
        set
        {
            _shell.SelectedThemeMode = value;
            OnPropertyChanged(nameof(SelectedThemeMode));
            OnPropertyChanged(nameof(CurrentThemeDescription));
        }
    }

    public string CurrentThemeDescription => _shell.CurrentThemeDescription;

    public string LogDirectoryPath => _shell.LogDirectoryPath;

    public int LargeFileThresholdMb
    {
        get => _shell.LargeFileThresholdMb;
        set
        {
            _shell.LargeFileThresholdMb = value;
            OnPropertyChanged(nameof(LargeFileThresholdMb));
        }
    }

    public int EnabledScanTargetCount => _shell.EnabledScanTargetCount;

    public int CustomScanTargetCount => _shell.CustomScanTargetCount;

    public string ScanTargetStatusMessage => _shell.ScanTargetStatusMessage;

    public int LogRetentionDays
    {
        get => _shell.LogRetentionDays;
        set
        {
            _shell.LogRetentionDays = value;
            OnPropertyChanged(nameof(LogRetentionDays));
        }
    }

    public int LogFileSizeLimitMb
    {
        get => _shell.LogFileSizeLimitMb;
        set
        {
            _shell.LogFileSizeLimitMb = value;
            OnPropertyChanged(nameof(LogFileSizeLimitMb));
        }
    }

    public ObservableCollection<ScanTargetOption> ScanTargetOptions => _shell.ScanTargetOptions;

    public int MaxScanFileCount
    {
        get => _shell.MaxScanFileCount;
        set
        {
            _shell.MaxScanFileCount = value;
            OnPropertyChanged(nameof(MaxScanFileCount));
            OnPropertyChanged(nameof(MaxScanFileCountDisplay));
        }
    }

    public string MaxScanFileCountDisplay => _shell.MaxScanFileCountDisplay;

    public int MaxMemoryMb
    {
        get => _shell.MaxMemoryMb;
        set
        {
            _shell.MaxMemoryMb = value;
            OnPropertyChanged(nameof(MaxMemoryMb));
        }
    }

    public IRelayCommand OpenLogFolderCommand => _shell.OpenLogFolderCommand;

    public IRelayCommand AddCustomScanTargetCommand => _shell.AddCustomScanTargetCommand;

    public IRelayCommand<ScanTargetOption?> RemoveCustomScanTargetCommand => _shell.RemoveCustomScanTargetCommand;
}