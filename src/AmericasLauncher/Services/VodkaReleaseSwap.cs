// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>A release swap that can put carried player files back after process termination.</summary>
internal static class VodkaReleaseSwap
{
    private const string Stamp = ".al-install-id";
    private const string ReleaseState = ".al-release.txt";
    private sealed record Pending(Guid Id, bool HadLive, string[] Carry);

    private static string Journal(string root) => root + ".install.json";
    private static string Stage(string root, Guid id) => root + ".install-stage." + id.ToString("N");
    private static string Aside(string root, Guid id) => root + ".install-old." + id.ToString("N");

    internal static bool IsPending(string root) => Exists(Journal(root));

    internal static void Recover(string root, SharedSaves.PrivateMutation lease)
    {
        ValidateRoot(root, lease);
        var journal = Journal(root);
        if (!Exists(journal))
        {
            // Older builds can have stranded player data under their unjournaled swap names.
            var parent = Path.GetDirectoryName(root)!;
            foreach (var entry in Directory.Exists(parent) ? Directory.EnumerateFileSystemEntries(parent) : [])
            {
                if (entry.StartsWith(root + ".new.", StringComparison.OrdinalIgnoreCase)
                    || entry.StartsWith(root + ".old.", StringComparison.OrdinalIgnoreCase))
                    throw Uncertain(entry);
            }
            return;
        }
        FolderTransfer.CheckPath(journal);
        var plan = JsonSerializer.Deserialize<Pending>(File.ReadAllText(journal))
            ?? throw Uncertain(journal);
        if (plan.Id == Guid.Empty || plan.Carry == null
            || plan.Carry.Distinct(StringComparer.OrdinalIgnoreCase).Count() != plan.Carry.Length)
            throw Uncertain(journal);
        var stage = Stage(root, plan.Id);
        var aside = Aside(root, plan.Id);
        string id = plan.Id.ToString("N");
        FolderTransfer.CheckPath(stage);
        FolderTransfer.CheckPath(aside);
        bool live = Directory.Exists(root), staged = Directory.Exists(stage), old = Directory.Exists(aside);
        if (live != Exists(root) || staged != Exists(stage) || old != Exists(aside)) throw Uncertain(journal);
        var entries = plan.Carry.Select(p => (Live: Child(root, p), Stage: Child(stage, p), Old: Child(aside, p))).ToArray();

        bool HasStamp(string folder)
        {
            var file = Path.Combine(folder, Stamp);
            FolderTransfer.CheckPath(file);
            return File.Exists(file) && File.ReadAllText(file) == id;
        }

        // The second rename published the complete tree, including its release metadata.
        if (!staged && live && HasStamp(root))
        {
            var metadata = Path.Combine(root, ReleaseState);
            FolderTransfer.CheckPath(metadata);
            if (!File.Exists(metadata) || (!plan.HadLive && old)
                || entries.Any(e => !Exists(e.Live) || Exists(e.Old))) throw Uncertain(journal);
            if (old)
            {
                FolderTransfer.Measure(aside);
                var unaccounted = new List<string>();
                PlanCarry(aside, root, "", unaccounted);
                if (unaccounted.Count != 0) throw Uncertain(journal);
                RunnerService.DeleteDirectorySafe(aside);
            }
            File.Delete(journal);
            return;
        }

        if (!staged || !HasStamp(stage) || (plan.HadLive ? live == old : live || old)
            || entries.Any(e => Exists(e.Stage) == Exists(old ? e.Old : e.Live)))
            throw Uncertain(journal);

        foreach (var entry in entries)
        {
            FolderTransfer.CheckPath(entry.Stage);
            FolderTransfer.CheckPath(old ? entry.Old : entry.Live);
        }
        if (old) Directory.Move(aside, root);
        foreach (var entry in entries)
            if (Exists(entry.Stage)) Directory.Move(entry.Stage, entry.Live);
        // Preserve interrupted staging for inspection. A later attempt uses a fresh name.
        File.Delete(journal);
    }

    internal static void Install(string package, bool zip, string assetName, string root,
        SharedSaves.PrivateMutation lease, Func<string, string> writeReleaseState, Action<string>? step = null)
    {
        Recover(root, lease);
        bool hadLive = Directory.Exists(root);
        if (!zip && hadLive && Directory.EnumerateFileSystemEntries(root).Any())
            throw new IOException("A Vodka EXE cannot replace a populated installation. Choose a Windows ZIP.");
        var id = Guid.NewGuid();
        var stage = Stage(root, id);
        var aside = Aside(root, id);
        var journal = Journal(root);
        var temp = journal + "." + id.ToString("N");
        Directory.CreateDirectory(stage);
        bool published = false;
        try
        {
            if (zip)
            {
                ZipFile.ExtractToDirectory(package, stage);
                if (Directory.GetFileSystemEntries(stage) is [var only] && Directory.Exists(only))
                {
                    CheckPackageEntry(Path.GetFileName(only));
                    foreach (var entry in Directory.EnumerateFileSystemEntries(only))
                        Directory.Move(entry, Path.Combine(stage, Path.GetFileName(entry)));
                    Directory.Delete(only);
                }
            }
            else File.Copy(package, Child(stage, assetName));

            foreach (var entry in Directory.EnumerateFileSystemEntries(stage))
                CheckPackageEntry(Path.GetFileName(entry));

            ValidateRoot(root, lease);
            var carry = new List<string>();
            if (hadLive)
            {
                FolderTransfer.Measure(root);
                PlanCarry(root, stage, "", carry);
            }
            // Release metadata travels with the new executable and is published by the same rename.
            var metadata = writeReleaseState(stage);
            using (var state = File.Open(Child(stage, metadata), FileMode.Open, FileAccess.Write, FileShare.None))
                state.Flush(flushToDisk: true);
            using (var stamp = new FileStream(Path.Combine(stage, Stamp), FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                stamp.Write(System.Text.Encoding.ASCII.GetBytes(id.ToString("N")));
                stamp.Flush(flushToDisk: true);
            }
            FolderTransfer.CheckPath(temp);
            using (var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
            {
                JsonSerializer.Serialize(file, new Pending(id, hadLive, carry.ToArray()));
                file.Flush(flushToDisk: true);
            }
            File.Move(temp, journal);
            published = true;

            foreach (var relative in carry)
            {
                Directory.Move(Child(root, relative), Child(stage, relative));
                step?.Invoke("carried");
            }
            if (hadLive)
            {
                Directory.Move(root, aside);
                step?.Invoke("aside");
            }
            Directory.Move(stage, root);
            step?.Invoke("published");
            Recover(root, lease);
        }
        catch
        {
            if (published && IsPending(root)) Recover(root, lease);
            else if (!published)
            {
                if (Exists(temp)) File.Delete(temp);
                if (Directory.Exists(stage)) RunnerService.DeleteDirectorySafe(stage);
            }
            throw;
        }
    }

    private static void PlanCarry(string live, string stage, string parent, List<string> carry)
    {
        foreach (var entry in Directory.EnumerateFileSystemEntries(Path.Combine(live, parent)))
        {
            FolderTransfer.CheckPath(entry);
            var relative = Path.Combine(parent, Path.GetFileName(entry));
            var target = Child(stage, relative);
            if (parent.Length == 0 && (relative.Equals(Stamp, StringComparison.OrdinalIgnoreCase)
                || relative.Equals(ReleaseState, StringComparison.OrdinalIgnoreCase))) continue;
            if (!Exists(target)) { carry.Add(relative); continue; }
            if (Directory.Exists(entry) && Directory.Exists(target))
                PlanCarry(live, stage, relative, carry);
            else if (Directory.Exists(entry) || Directory.Exists(target) || !PackageAsset(relative))
                throw new IOException("The Vodka package would overwrite a player file: " + relative);
        }
    }

    private static void CheckPackageEntry(string name)
    {
        if (new[] { Stamp, ReleaseState, "data", "cache", "mods", "settings", "settings.ini", "storage", "saves", "bindings.ini" }
            .Contains(name, StringComparer.OrdinalIgnoreCase))
            throw new IOException("The Vodka package contains a player-owned or reserved entry: " + name);
    }

    private static bool PackageAsset(string relative)
    {
        var name = relative.Replace('\\', '/').ToLowerInvariant();
        return name is "vodka.exe" or "vodka-launcher.exe" or "license" or "readme.md" or "changelog.md"
            or "linux/run.sh" or "linux/setup.sh" or "linux/common.sh" or "linux/readme.md" or "scripts/get-runtimes.ps1"
            or "licenses/archivo-ofl.txt" or "licenses/d3d12ma-license.txt" or "licenses/d3d12ma-notices.txt"
            or "licenses/nis-license.txt" or "licenses/vi-ultrawide-credits.txt"
            || Regex.IsMatch(name, @"\Ashader-replace/(?:nvidia-od/)?[0-9a-f]+\.[a-z0-9]+\.(?:dxil|interface|views|cbvs|srvs|uavs|tsrvs|tuavs)\z");
    }

    private static void ValidateRoot(string root, SharedSaves.PrivateMutation lease)
    {
        FolderTransfer.CheckPath(root);
        if (Exists(root) && !Directory.Exists(root)) throw Uncertain(root);
        lease.VerifyTarget(root);
    }

    private static string Child(string root, string relative)
    {
        if (string.IsNullOrWhiteSpace(relative) || Path.IsPathRooted(relative)
            || relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                .Any(p => p is "" or "." or ".." || p.EndsWith(' ') || p.EndsWith('.') || p.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0))
            throw Uncertain(root);
        return Path.Combine(root, relative);
    }

    internal static bool Exists(string path)
    {
        try { File.GetAttributes(path); return true; }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { return false; }
    }

    private static IOException Uncertain(string path) =>
        new("Cannot verify the interrupted Vodka update. Keep all recovery files at " + path);
}
