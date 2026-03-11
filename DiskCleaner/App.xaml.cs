using System.IO;
using System.Windows;
using Serilog;
using DiskCleaner.Services;

namespace DiskCleaner;

public partial class App : Application
{
	protected override void OnStartup(StartupEventArgs e)
	{
		var settingsStore = new JsonAppSettingsStore();
		var settings = settingsStore.Load();
		ApplicationLogging.ConfigureLogger(settings);

		Log.Information("Application startup");

		base.OnStartup(e);
	}

	protected override void OnExit(ExitEventArgs e)
	{
		Log.Information("Application shutdown");
		Log.CloseAndFlush();

		base.OnExit(e);
	}
}

