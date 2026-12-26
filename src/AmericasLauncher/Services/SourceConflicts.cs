// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>
/// Files in a runner's source that stop an update: changed on this PC (by a build, a mod or by hand) and changed
/// by the new version too. They can be set aside, after a copy of each is saved beside the runner sources.
/// </summary>
internal static class SourceConflicts
{
    internal sealed record Conflict(string Path, bool Tracked);

    internal static async Task<List<Conflict>> FindAsync(string dir, string target, CancellationToken ct)
    {
        async Task<string[]> Names(string arguments) =>
            (await ProcessRunner.RunAndCaptureAsync("git", "-c core.quotepath=false " + arguments, dir, ct))
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        var incoming = (await Names($"diff --name-only --no-renames HEAD {target} --")).ToHashSet(StringComparer.Ordinal);
        var changed = await Names("diff --name-only --no-renames HEAD --");
        var untracked = await Names("ls-files --others --exclude-standard");
        return changed.Where(incoming.Contains).Select(path => new Conflict(path, Tracked: true))
            .Concat(untracked.Where(incoming.Contains).Select(path => new Conflict(path, Tracked: false)))
            .ToList();
    }

    /// <summary>Saves a copy of every file first, then puts each back as the current version has it.</summary>
    internal static async Task<bool> SetAsideAsync(
        string runnerId, string dir, IReadOnlyList<Conflict> conflicts, Action<string> log, CancellationToken ct)
    {
        // Never write or delete through a link that leads out of the source folder.
        foreach (var conflict in conflicts)
        {
            for (var path = conflict.Path; !string.IsNullOrEmpty(path); path = Path.GetDirectoryName(path))
            {
                var full = Path.Combine(dir, path);
                if (!Path.Exists(full) || (File.GetAttributes(full) & FileAttributes.ReparsePoint) == 0) continue;
                log("[!!] Cannot replace a linked file or folder: " + full);
                return false;
            }
        }

        var backup = Path.GetFullPath(Path.Combine(dir, "..", "..", "source-backups",
            $"{runnerId}-{DateTime.Now:yyyyMMdd-HHmmss-fff}"));
        foreach (var conflict in conflicts)
        {
            var file = Path.Combine(dir, conflict.Path);
            if (!File.Exists(file)) continue;   // deleted on this PC: nothing to keep
            var copy = Path.Combine(backup, conflict.Path);
            Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
            File.Copy(file, copy);
        }
        log("[..] Saved a copy of your changed files in " + backup);

        foreach (var conflict in conflicts)
        {
            ct.ThrowIfCancellationRequested();
            if (!conflict.Tracked) File.Delete(Path.Combine(dir, conflict.Path));
            else if (await ProcessRunner.RunAsync("git", $"checkout HEAD -- \":(literal){conflict.Path}\"", dir, log, ct) != 0)
                return false;
        }
        return true;
    }
}
