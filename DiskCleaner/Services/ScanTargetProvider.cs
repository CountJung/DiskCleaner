using DiskCleaner.Models;
using System.IO;
using System.Collections.ObjectModel;

namespace DiskCleaner.Services;

public sealed class ScanTargetProvider
{
    public IReadOnlyList<ScanTarget> GetDefaultTargets()
    {
        var targets = new List<ScanTarget>();

        AddDirectoryTarget(targets, "Windows Temp", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp"), ScanCategory.WindowsTempFolder);
        AddDirectoryTarget(targets, "User Temp", Path.GetTempPath(), ScanCategory.UserTempFolder);
        AddDirectoryTarget(targets, "Windows Update Cache", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SoftwareDistribution", "Download"), ScanCategory.WindowsUpdateCache);
        AddDirectoryTarget(targets, "Recycle Bin", @"C:\$Recycle.Bin", ScanCategory.RecycleBin);

        foreach (var browserTarget in GetBrowserCacheTargets())
        {
            targets.Add(browserTarget);
        }

        return targets;
    }

    public IReadOnlyList<ScanTarget> GetConfiguredTargets(IEnumerable<ScanTargetOption> options)
    {
        var enabledTargets = options
            .Where(option => option.IsEnabled && Directory.Exists(option.RootPath))
            .Select(option => option.ToScanTarget())
            .ToList();

        return enabledTargets.Count > 0 ? enabledTargets : GetDefaultTargets();
    }

    private static void AddDirectoryTarget(ICollection<ScanTarget> targets, string displayName, string rootPath, ScanCategory category)
    {
        if (Directory.Exists(rootPath))
        {
            targets.Add(new ScanTarget(displayName, rootPath, category));
        }
    }

    private static IEnumerable<ScanTarget> GetBrowserCacheTargets()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var targets = new List<ScanTarget>();

        var staticTargets = new[]
        {
            Path.Combine(localAppData, "Google", "Chrome", "User Data", "Default", "Cache"),
            Path.Combine(localAppData, "Microsoft", "Edge", "User Data", "Default", "Cache")
        };

        foreach (var target in staticTargets)
        {
            if (Directory.Exists(target))
            {
                targets.Add(new ScanTarget("Browser Cache", target, ScanCategory.BrowserCache));
            }
        }

        var firefoxProfilesDirectory = Path.Combine(localAppData, "Mozilla", "Firefox", "Profiles");
        if (!Directory.Exists(firefoxProfilesDirectory))
        {
            return targets;
        }

        foreach (var profileDirectory in Directory.EnumerateDirectories(firefoxProfilesDirectory))
        {
            var cachePath = Path.Combine(profileDirectory, "cache2");
            if (Directory.Exists(cachePath))
            {
                targets.Add(new ScanTarget("Browser Cache", cachePath, ScanCategory.BrowserCache));
            }
        }

        return targets;
    }
}