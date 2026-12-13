// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

internal static class RunnerCleanup
{
    // Some runners store player files beside the compiled executable. A folder without
    // a top-level data directory can still contain saves, mods or a failed restore.
    internal static void RemoveBuild(string path)
    {
        if (!Path.IsPathFullyQualified(path)) throw new IOException("Expected a full runner path.");
        var root = new DirectoryInfo(path);
        if (root.Parent == null) throw new IOException("Cannot remove a drive.");
        for (var part = root; part != null; part = part.Parent)
            if ((part.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Cannot remove a build through a linked folder: " + part.FullName);
        RemoveFiles(root);
    }

    private static bool RemoveFiles(DirectoryInfo folder)
    {
        var retained = false;
        foreach (var entry in folder.GetFileSystemInfos())
        {
            if ((entry.Attributes & FileAttributes.ReparsePoint) != 0 || Keep(entry))
            {
                retained = true;
                continue;
            }
            if (entry is DirectoryInfo child)
            {
                if ((File.GetAttributes(child.FullName) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("A folder changed during cleanup: " + child.FullName);
                retained |= RemoveFiles(child);
            }
            else
            {
                if ((entry.Attributes & FileAttributes.ReadOnly) != 0)
                    entry.Attributes &= ~FileAttributes.ReadOnly;
                entry.Delete();
            }
        }
        // A new file created during cleanup must never be swept up by a recursive delete.
        if (!retained) folder.Delete();
        return retained;
    }

    private static bool Keep(FileSystemInfo entry)
    {
        var name = entry.Name.ToLowerInvariant();
        if (entry is DirectoryInfo)
            return name is "data" or "mods" or "saves" or "backup" or "backups"
                || name.StartsWith("saves.", StringComparison.Ordinal);
        return name.EndsWith(".sav", StringComparison.Ordinal) || name.EndsWith(".bak", StringComparison.Ordinal)
            || (name.StartsWith("saves.", StringComparison.Ordinal) && name.EndsWith(".zip", StringComparison.Ordinal));
    }
}
