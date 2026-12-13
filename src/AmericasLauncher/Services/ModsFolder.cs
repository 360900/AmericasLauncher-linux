// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

internal static class ModsFolder
{
    // All supported runners place mods immediately below their home folder.
    internal static bool IsDedicated(string path, IEnumerable<string> homes, IEnumerable<string?> protectedPaths)
    {
        if (!Path.IsPathFullyQualified(path)) return false;
        var folder = new DirectoryInfo(path);
        if (folder.Parent == null || !folder.Name.Equals("mods", StringComparison.OrdinalIgnoreCase)) return false;
        for (var part = folder; part != null; part = OperatingSystem.IsWindows() ? part.Parent : null)
            if (part.LinkTarget != null || (part.Exists && (part.Attributes & FileAttributes.ReparsePoint) != 0))
                return false;

        static string Root(string p) => Path.GetFullPath(p).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
        var target = Root(path);
        var owner = Root(folder.Parent.FullName);
        var owners = 0;
        foreach (var home in homes)
        {
            var root = Root(home);
            if (root.Equals(owner, StringComparison.OrdinalIgnoreCase)) owners++;
            else if (Overlaps(root)) return false;
        }
        return owners == 1 && !protectedPaths.Any(p => !string.IsNullOrWhiteSpace(p) && Overlaps(Root(p)));

        bool Overlaps(string root) => target.StartsWith(root, StringComparison.OrdinalIgnoreCase)
            || root.StartsWith(target, StringComparison.OrdinalIgnoreCase);
    }
}
