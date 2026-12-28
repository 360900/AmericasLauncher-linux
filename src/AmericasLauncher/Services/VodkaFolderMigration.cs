using System;
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>Moves the contents of the old Vodka folder (%LOCALAPPDATA%\larp) into the new one (%LOCALAPPDATA%\vodka).</summary>
internal static class VodkaFolderMigration
{
    // A failed or interrupted migration must not make intact legacy progression disappear from Play.
    internal static string EffectiveDataRoot(string legacy, string release) =>
        !VodkaReleaseSwap.Exists(release) && Directory.Exists(legacy) ? legacy : release;

    internal static int MovePlayerData(string from, string to, SharedSaves.PrivateMutation lease, bool savesOnly = false)
    {
        lease.VerifyVodkaMigration();
        FolderTransfer.CheckPath(from);
        FolderTransfer.CheckPath(to);
        lease.VerifyTarget(from);
        lease.VerifyTarget(to);
        if (!VodkaReleaseSwap.Exists(from)) return 0;
        if ((File.GetAttributes(from) & FileAttributes.Directory) == 0)
            throw new IOException("Expected a Vodka folder: " + from);
        var moves = new List<(string Source, string Target)>();
        foreach (var name in savesOnly ? new[] { "data" } : new[] { "cache", "data" })
        {
            var source = Path.Combine(from, name);
            var target = Path.Combine(to, name);
            FolderTransfer.CheckPath(source);
            FolderTransfer.CheckPath(target);
            if (!VodkaReleaseSwap.Exists(source)) continue;
            if ((File.GetAttributes(source) & FileAttributes.Directory) == 0)
                throw new IOException("Expected a Vodka folder: " + source);
            // Playing an older build already fills the cache in the new folder. Vodka can rebuild a cache,
            // so leave the old one in place instead of holding back the saves.
            if (name == "cache" && Directory.Exists(target)) continue;
            if (VodkaReleaseSwap.Exists(target))
                throw new IOException("Both Vodka locations contain " + name + ". Keep both copies and choose the intended folder.");
            if (savesOnly && !Directory.EnumerateFileSystemEntries(source).Any()) continue;
            FolderTransfer.Measure(source);
            moves.Add((source, target));
        }
        if (moves.Count != 0) Directory.CreateDirectory(to);
        foreach (var (source, target) in moves) Directory.Move(source, target);
        return moves.Count;
    }

}
