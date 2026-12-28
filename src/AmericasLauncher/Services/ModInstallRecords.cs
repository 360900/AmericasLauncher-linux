// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

// Installed and portable launchers share the same mod records in LocalAppData.
// The keys on disk can differ from the runner IDs used by the Mods page.
internal static class ModInstallRecords
{
    internal static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher");
    internal const string ViceXTags = "vicex-installs.txt";
    internal const string ViceXFiles = "vicex-files.txt";
    internal const string X3GpsTags = "x3gps-installs.txt";

    // ViceX and x3GPS store the Community runner under "larpcity". ViceX uses
    // the same key in two files to pair each version with its uninstall list.
    private const string CommunityKey = "larpcity";

    private static string StorageKey(string runnerId) =>
        runnerId == RunnerIds.CnfCommunity ? CommunityKey : runnerId;

    private static string RunnerIdFor(string key) =>
        SameKey(key, CommunityKey) ? RunnerIds.CnfCommunity : RunnerIdMigration.FromStorage(key);

    private static bool SameKey(string left, string right) =>
        string.Equals(left, right, StringComparison.OrdinalIgnoreCase);

    private static IEnumerable<(string Key, string Value)> Entries(string path)
    {
        if (!File.Exists(path)) yield break;
        foreach (var line in File.ReadLines(path))
            if (line.Split('\t') is [var key, var value] && key.Length > 0) yield return (key, value);
    }

    // A file can contain both "nvidia" and "darner". The Darner entry takes
    // precedence in either order. Its original key selects the matching file list.
    private static Dictionary<string, (string Key, string Tag)> Installations(string path)
    {
        var installs = new Dictionary<string, (string Key, string Tag)>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, tag) in Entries(path))
        {
            var id = RunnerIdFor(key);
            if (SameKey(key, StorageKey(id)) || !installs.ContainsKey(id)) installs[id] = (key, tag);
        }
        return installs;
    }

    internal static Dictionary<string, string> ReadTags(string path)
    {
        try
        {
            return Installations(path).ToDictionary(pair => pair.Key, pair => pair.Value.Tag, StringComparer.OrdinalIgnoreCase);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // The Mods page can still open. Install and Remove check access separately.
            return [];
        }
    }

    internal static List<string> ViceXFilesFor(string tagsPath, string filesPath, string runnerId)
    {
        // Only the list belonging to the selected tag authorizes deletion.
        // Combining aliases could remove a file replaced by the player.
        if (!Installations(tagsPath).TryGetValue(runnerId, out var install)) return [];
        return Entries(filesPath).Where(entry => SameKey(entry.Key, install.Key) && entry.Value.Length > 0)
            .Select(entry => entry.Value).ToList();
    }

    // A lock discovered after copying or deleting mod files would leave the
    // installation record out of sync. This probe detects existing locks only.
    internal static void CheckWritable(string path)
    {
        FolderTransfer.CheckPath(path);
        if (!File.Exists(path)) return;
        using var probe = File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
    }

    // Removing only the preferred key would make an older alias visible again
    // on the next read. Unrelated rows are preserved, including unknown keys.
    internal static void ReplaceEntries(string path, string runnerId, IEnumerable<string> values)
    {
        var key = StorageKey(runnerId);
        var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : [];
        lines.RemoveAll(line => line.Split('\t') is [var stored, _] && SameKey(RunnerIdFor(stored), runnerId));
        lines.AddRange(values.Select(value => $"{key}\t{value}"));
        var content = lines.Count == 0 ? "" : string.Join(Environment.NewLine, lines) + Environment.NewLine;
        if (!ConfigService.TryWrite(path, content, File.Exists(path)))
            throw new IOException($"Could not save the installation record at {path}.");
    }
}
