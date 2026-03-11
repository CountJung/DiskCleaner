using System.IO;

namespace DiskCleaner.Utilities;

public static class ProtectedPathHelper
{
    private static readonly string[] ProtectedRoots =
    {
        NormalizePath(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32")),
        NormalizePath(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)),
        NormalizePath(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86))
    };

    public static bool IsProtected(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        var normalizedPath = NormalizePath(path);
        return ProtectedRoots.Any(root => !string.IsNullOrWhiteSpace(root) && normalizedPath.StartsWith(root, StringComparison.OrdinalIgnoreCase));
    }

    private static string NormalizePath(string path)
    {
        var fullPath = Path.GetFullPath(path);
        var pathRoot = Path.GetPathRoot(fullPath);

        if (!string.IsNullOrWhiteSpace(pathRoot)
            && string.Equals(fullPath, pathRoot, StringComparison.OrdinalIgnoreCase))
        {
            return fullPath;
        }

        return fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }
}