// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

internal static class RunnerCleanup
{
    // Check both directions: deleting a child or an ancestor can remove part of a player-owned copy.
    internal static bool OverlapsPlayerCopy(string path, IEnumerable<string> playerFolders)
    {
        if (!Path.IsPathFullyQualified(path)) return false;
        try
        {
            var full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
            bool Overlaps(string copy) => AtOrUnder(full, copy) || AtOrUnder(copy, full);
            foreach (var folder in playerFolders)
            {
                if (string.IsNullOrWhiteSpace(folder)) continue;
                if (!Path.IsPathFullyQualified(folder)) return true;
                var copy = Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder));
                if (Overlaps(copy) || Overlaps(ResolveFolderAliases(copy))) return true;
            }
            return false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            // If a link cannot be checked, do not risk deleting a player's install.
            return true;
        }
    }

    private static bool AtOrUnder(string path, string parent) =>
        path.Equals(parent, StringComparison.OrdinalIgnoreCase)
        || path.StartsWith(Path.EndsInDirectorySeparator(parent) ? parent : parent + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase);

    internal static string ResolveFolderAliases(string path, int remainingLinks = 32)
    {
        if (remainingLinks == 0) throw new IOException("Too many linked runner folders.");
        var root = Path.GetPathRoot(path)!;
        var current = root;
        foreach (var segment in path[root.Length..].Split(
                     [Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries))
        {
            current = Path.Combine(current, segment);
            FileAttributes attributes;
            try { attributes = File.GetAttributes(current); }
            catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { continue; }
            if ((attributes & FileAttributes.ReparsePoint) != 0)
            {
                var target = Directory.ResolveLinkTarget(current, returnFinalTarget: true)
                    ?? throw new IOException("Cannot resolve the linked runner folder: " + current);
                current = ResolveFolderAliases(Path.TrimEndingDirectorySeparator(target.FullName), remainingLinks - 1);
            }
        }
        return current;
    }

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

    /// <summary>
    /// True when a folder has no Git checkout and holds only player files that an uninstall kept (saves, data, mods,
    /// settings, backups). Such a folder is a leftover, not someone's work, so a new checkout can be put beside them.
    /// </summary>
    internal static bool IsKeptLeftover(string path)
    {
        if (!Directory.Exists(path)) return false;
        if (Directory.Exists(Path.Combine(path, ".git")) || File.Exists(Path.Combine(path, ".git"))) return false;
        return OnlyKept(new DirectoryInfo(path), false);
    }

    private static bool OnlyKept(DirectoryInfo folder, bool underKept)
    {
        foreach (var entry in folder.GetFileSystemInfos())
        {
            // Links are never followed or moved, so they are not checkout content either.
            if ((entry.Attributes & FileAttributes.ReparsePoint) != 0) continue;
            var kept = underKept || Keep(entry);
            if (entry is DirectoryInfo child)
            {
                if (!OnlyKept(child, kept)) return false;
            }
            else if (!kept)
            {
                return false;
            }
        }
        return true;
    }

    private static bool Keep(FileSystemInfo entry)
    {
        var name = entry.Name.ToLowerInvariant();
        if (entry is DirectoryInfo)
            return name is "data" or "mods" or "saves" or "backup" or "backups" or "settings"
                || name.StartsWith("saves.", StringComparison.Ordinal);
        return name is "options.ini" or "last-choice.txt"
            || name.EndsWith(".sav", StringComparison.Ordinal) || name.EndsWith(".bak", StringComparison.Ordinal)
            || (name.StartsWith("saves.", StringComparison.Ordinal) && name.EndsWith(".zip", StringComparison.Ordinal));
    }
}
