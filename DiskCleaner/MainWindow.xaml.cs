using System.Windows;
using DiskCleaner.Services;
using DiskCleaner.ViewModels;
using Wpf.Ui.Controls;

namespace DiskCleaner;

public partial class MainWindow : FluentWindow
{
    public MainWindow()
    {
        InitializeComponent();

        var scanTargetProvider = new ScanTargetProvider();
        var appSettingsStore = new JsonAppSettingsStore();
        var scanSettingsService = new ScanSettingsService(scanTargetProvider, appSettingsStore);
        var themeService = new ThemeService();
        themeService.AttachWindow(this);

        DataContext = new MainWindowViewModel(
            new FileScanService(scanTargetProvider, scanSettingsService),
            new CleanupService(),
            new MessageBoxConfirmationService(),
            new FolderPickerService(),
            themeService,
            scanSettingsService);
    }
}