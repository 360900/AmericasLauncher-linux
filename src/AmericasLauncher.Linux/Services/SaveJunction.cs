// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>Linux stand-in for the Windows junction: a symlink works without admin rights on Linux.</summary>
internal static class SaveJunction
{
    internal static bool PointsTo(string folder, string target)
    {
        try
        {
            if (new DirectoryInfo(folder).LinkTarget is not { } link) return false;
            var resolved = Path.IsPathFullyQualified(link) ? link : Path.GetFullPath(link, Path.GetDirectoryName(folder) ?? "/");
            return string.Equals(Path.TrimEndingDirectorySeparator(resolved), Path.TrimEndingDirectorySeparator(target), StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return false;
        }
    }

    internal static void Remove(string folder, string target)
    {
        if (!PointsTo(folder, target)) throw new IOException("The shared link changed. Check " + folder);
        Directory.Delete(folder);
    }

    internal static void Create(string folder, string target)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(folder) ?? "/");
        Directory.CreateSymbolicLink(folder, target);
    }
}
