using DiskCleaner.Models;
using System.IO;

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

    public ScanTarget CreateCustomTarget(string rootPath)
    {
        var normalizedPath = NormalizePath(rootPath);
        var folderName = Path.GetFileName(normalizedPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        var displayName = string.IsNullOrWhiteSpace(folderName)
            ? normalizedPath
            : $"Custom Folder - {folderName}";

        return new ScanTarget(displayName, normalizedPath, ScanCategory.CustomFolder);
    }

    public ScanTargetOption CreateOption(ScanTarget target, bool isEnabled, bool isCustom = false)
    {
        return new ScanTargetOption
        {
            DisplayName = target.DisplayName,
            RootPath = NormalizePath(target.RootPath),
            Category = target.Category,
            Recursive = target.Recursive,
            IsCustom = isCustom,
            IsEnabled = isEnabled
        };
    }

    public IReadOnlyList<ScanTarget> GetConfiguredTargets(IEnumerable<ScanTargetOption> options)
    {
        var enabledTargets = options
            .Where(option => option.IsEnabled && Directory.Exists(option.RootPath))
            .GroupBy(option => NormalizePath(option.RootPath), StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First().ToScanTarget())
            .ToList();

        return enabledTargets;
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

    private static string NormalizePath(string rootPath)
    {
        var fullPath = Path.GetFullPath(rootPath);
        var pathRoot = Path.GetPathRoot(fullPath);

        if (!string.IsNullOrWhiteSpace(pathRoot)
            && string.Equals(fullPath, pathRoot, StringComparison.OrdinalIgnoreCase))
        {
            return fullPath;
        }

        return fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }
}