using DiskCleaner.Models;
using Serilog;
using System.IO;

namespace DiskCleaner.Services;

public static class ApplicationLogging
{
    public static string GetLogDirectoryPath()
    {
        return Path.Combine(AppContext.BaseDirectory, "log");
    }

    public static void ConfigureLogger(AppSettingsSnapshot settings)
    {
        var logDirectory = GetLogDirectoryPath();
        Directory.CreateDirectory(logDirectory);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                Path.Combine(logDirectory, "disk-cleaner-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: Math.Max(1, settings.LogRetentionDays),
                fileSizeLimitBytes: Math.Max(1, settings.LogFileSizeLimitMb) * 1024L * 1024L,
                rollOnFileSizeLimit: true)
            .CreateLogger();
    }
}