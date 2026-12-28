// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// The save backups: at most <see cref="SlotCount"/> zips in one folder, with an index.json beside them. Each zip has a
/// "saves/" top folder, the layout the Auto Save zips use, so a backup can be restored the same way as an Auto Save.
/// When a new backup would make more than <see cref="SlotCount"/>, the oldest backup that is not locked is deleted.
/// A locked backup is never deleted by the rotation; when every slot is locked, no new backup is made.
/// </summary>
public sealed class SaveBackupStore
{
    public const int SlotCount = 10;
    private const string IndexName = "index.json";
    private const string FilePrefix = "backup-";
    private const string DeletingSuffix = ".deleting";

    // The same record is used in sharing.json and in each backup's slot metadata.
    public sealed record SaveOrigin(string Id, string Name);
    public sealed record SharedSlot(SaveScanner.SaveSlot Save, SaveOrigin? WrittenBy);

    public sealed class Entry
    {
        public string File { get; set; } = "";
        public DateTime CreatedUtc { get; set; }
        /// <summary>The runner or folder the save came from ("Darner", "Vodka", a custom folder's name).</summary>
        public string Source { get; set; } = "";
        public string SourcePath { get; set; } = "";
        public string Title { get; set; } = "";
        public DateTime? SavedAtUtc { get; set; }
        public double Progress { get; set; }
        public int SlotsInSave { get; set; }
        public string Hash { get; set; } = "";
        public long Bytes { get; set; }
        public bool Locked { get; set; }
        /// <summary>Made with Back up (true) or by the automatic backup (false).</summary>
        public bool Manual { get; set; }
        /// <summary>A free note, e.g. "Before restore".</summary>
        public string Note { get; set; } = "";
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
        public IReadOnlyList<SharedSlot>? SharedSlots { get; set; }
        /// <summary>Game title ID for the shared group. Title above is the mission name.</summary>
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
        public string? SharedTitle { get; set; }
    }

    public enum Outcome { Created, Unchanged, AllLocked }

    public sealed record Result(Outcome Outcome, Entry? Entry, IReadOnlyList<Entry> Removed);

    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };
    private readonly object _gate = new();

    public SaveBackupStore(string root) => Root = root;

    public string Root { get; }

    public string PathOf(Entry e) => Path.Combine(Root, e.File);

    /// <summary>Copies a folder; files the game holds open are still read (FileShare.ReadWrite).</summary>
    internal static void CopySnapshot(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var dir in Directory.EnumerateDirectories(from, "*", SearchOption.AllDirectories))
            Directory.CreateDirectory(Path.Combine(to, Path.GetRelativePath(from, dir)));
        foreach (var file in Directory.EnumerateFiles(from, "*", SearchOption.AllDirectories))
        {
            var target = Path.Combine(to, Path.GetRelativePath(from, file));
            using (var input = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var output = File.Create(target))
                input.CopyTo(output);
            File.SetLastWriteTimeUtc(target, File.GetLastWriteTimeUtc(file));
        }
    }

    /// <summary>The backups, newest first. Entries whose zip is gone are dropped.</summary>
    public List<Entry> List()
    {
        lock (_gate)
        {
            SweepDeleting();
            var list = Load();
            var kept = list.Where(e => System.IO.File.Exists(PathOf(e))).ToList();
            var adopted = AdoptOrphans(kept);
            if (kept.Count != list.Count || adopted) Write(kept);
            return kept.OrderByDescending(e => e.CreatedUtc).ToList();
        }
    }

    /// <summary>
    /// Zips a saves folder into a new backup. Skipped (Unchanged) when a backup with the same content exists already.
    /// <paramref name="hash"/> is <see cref="SaveScanner.ContentHash"/> of the folder, worked out by the caller.
    /// <paramref name="sourcePath"/> is the folder the save came from, when <paramref name="saves"/> is a snapshot of it.
    /// </summary>
    public Result Create(string saves, string source, string hash, SaveScanner.SaveSummary summary, bool manual,
        string note = "", string? sourcePath = null, IReadOnlyList<SharedSlot>? sharedSlots = null, string? sharedTitle = null)
    {
        lock (_gate)
        {
            SweepDeleting();
            var raw = Load();
            var list = raw.Where(e => System.IO.File.Exists(PathOf(e))).ToList();
            var adopted = AdoptOrphans(list);
            // A matching index row is not proof the player can restore it. Reuse a shared
            // backup only if the actual archive and slot owners still match.
            var same = list.FirstOrDefault(e => e.Hash == hash && (sharedTitle == null ||
                (e.SharedTitle == sharedTitle && e.SharedSlots != null && sharedSlots != null
                    && e.SharedSlots.Select(s => (s.Save.Identity, s.WrittenBy)).OrderBy(s => s.Identity)
                        .SequenceEqual(sharedSlots.Select(s => (s.Save.Identity, s.WrittenBy)).OrderBy(s => s.Identity))
                    && VerifiedCopy(PathOf(e), hash))));
            if (same != null)
            {
                if (list.Count != raw.Count || adopted) Write(list);
                return new Result(Outcome.Unchanged, same, Array.Empty<Entry>());
            }

            // Room for one more: the oldest backups that are not locked make way.
            var removable = list.Where(e => !e.Locked).OrderBy(e => e.CreatedUtc).ToList();
            var toRemove = Math.Max(0, list.Count + 1 - SlotCount);
            if (toRemove > removable.Count)
            {
                if (list.Count != raw.Count || adopted) Write(list);
                return new Result(Outcome.AllLocked, null, Array.Empty<Entry>());
            }

            Directory.CreateDirectory(Root);
            var now = DateTime.UtcNow;
            var file = FilePrefix + now.ToString("yyyyMMdd-HHmmss") + ".zip";
            for (var n = 2; System.IO.File.Exists(Path.Combine(Root, file)); n++)
                file = FilePrefix + now.ToString("yyyyMMdd-HHmmss") + "-" + n + ".zip";
            var path = Path.Combine(Root, file);
            WriteZip(saves, path);
            if (sharedTitle != null && !VerifiedCopy(path, hash))
            {
                TryDelete(path);
                throw new IOException("Could not verify the shared save backup. No earlier backup was removed.");
            }

            var entry = new Entry
            {
                File = file,
                CreatedUtc = now,
                Source = source,
                SourcePath = sourcePath ?? saves,
                Title = summary.Title,
                SavedAtUtc = summary.SavedAtUtc,
                Progress = summary.Progress,
                SlotsInSave = summary.Slots.Count,
                Hash = hash,
                Bytes = new FileInfo(path).Length,
                Manual = manual,
                Note = note,
                SharedSlots = sharedSlots,
                SharedTitle = sharedTitle,
            };
            list.Add(entry);

            // Stage rotated-out zips under a non-backup-*.zip suffix before persisting index.json.
            // If a zip is locked, keep it unlocked in index.json so a future rotation retries it cleanly
            // instead of letting AdoptOrphans resurrect it as Locked = true.
            var stagedDeletes = new List<(Entry Old, string OriginalPath, string PendingPath)>();
            foreach (var old in removable.Take(toRemove))
            {
                var orig = PathOf(old);
                if (!System.IO.File.Exists(orig))
                {
                    list.Remove(old);
                    continue;
                }
                var pending = orig + "." + Guid.NewGuid().ToString("N")[..8] + DeletingSuffix;
                try
                {
                    System.IO.File.Move(orig, pending, overwrite: false);
                    stagedDeletes.Add((old, orig, pending));
                    list.Remove(old);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    // Locked by Defender/Explorer: keep unlocked in list so the next rotation retires it.
                }
            }
            try
            {
                Write(list);
            }
            catch
            {
                foreach (var (_, orig, pending) in stagedDeletes)
                    TryMove(pending, orig);
                // Remove the newly written zip too so a failed index write cannot leave an orphan
                // that AdoptOrphans would later resurrect with Locked = true.
                TryDelete(path);
                throw;
            }
            foreach (var (_, _, pending) in stagedDeletes)
                TryDelete(pending);
            var removed = stagedDeletes.Select(x => x.Old).ToList();
            return new Result(Outcome.Created, entry, removed);
        }
    }

    private static bool VerifiedCopy(string path, string hash)
    {
        try
        {
            var matches = false;
            VerifiedZip.WithSaves(path, path, folder => matches = SaveScanner.ContentHash(folder) == hash);
            return matches;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public void SetLocked(Entry entry, bool locked)
    {
        lock (_gate)
        {
            var list = Load();
            var e = list.FirstOrDefault(x => x.File == entry.File);
            if (e == null) return;
            e.Locked = locked;
            entry.Locked = locked;
            Write(list);
        }
    }

    public void Delete(Entry entry)
    {
        lock (_gate)
        {
            var list = Load();
            // Only a backup zip directly in the backups folder is ever deleted.
            // Delete the file before removing its index entry so a locked zip is reported instead of
            // being resurrected later by AdoptOrphans as a locked "Recovered" entry.
            var path = PathOf(entry);
            var rootNorm = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Root));
            if (string.Equals(Path.GetDirectoryName(Path.GetFullPath(path)), rootNorm, StringComparison.OrdinalIgnoreCase)
                && Path.GetFileName(path).StartsWith(FilePrefix, StringComparison.OrdinalIgnoreCase)
                && System.IO.File.Exists(path))
                System.IO.File.Delete(path);
            list.RemoveAll(x => x.File == entry.File);
            Write(list);
        }
    }

    /// <summary>Writes the files of a saves folder into a zip with a "saves/" top folder. Written under a temporary name first.</summary>
    public static void WriteZip(string saves, string zipPath)
    {
        var files = Directory.EnumerateFiles(saves, "*", SearchOption.AllDirectories).ToList();
        if (files.Count == 0) throw new InvalidDataException("The saves folder is empty.");
        var temp = zipPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var zip = ZipFile.Open(temp, ZipArchiveMode.Create))
            {
                foreach (var file in files)
                {
                    var relative = Path.GetRelativePath(saves, file).Replace(Path.DirectorySeparatorChar, '/');
                    var entry = zip.CreateEntry("saves/" + relative, CompressionLevel.Optimal);
                    entry.LastWriteTime = System.IO.File.GetLastWriteTime(file);
                    // FileShare.ReadWrite: the game may have the file open while it runs.
                    using var input = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    using var output = entry.Open();
                    input.CopyTo(output);
                }
            }
            System.IO.File.Move(temp, zipPath, true);
        }
        catch
        {
            TryDelete(temp);
            throw;
        }
    }

    /// <summary>
    /// A backup zip in the folder that the index does not list (the index was lost or broken) is listed again, read
    /// from the zip itself. Adopted backups are locked, so the rotation never deletes a save it knows nothing about.
    /// </summary>
    private bool AdoptOrphans(List<Entry> list)
    {
        if (!Directory.Exists(Root)) return false;
        var known = new HashSet<string>(list.Select(e => e.File), StringComparer.OrdinalIgnoreCase);
        var adopted = false;
        foreach (var path in Directory.EnumerateFiles(Root, FilePrefix + "*.zip"))
        {
            var file = Path.GetFileName(path);
            if (known.Contains(file) || !file.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
            try
            {
                var summary = SaveScanner.ScanZip(path);
                list.Add(new Entry
                {
                    File = file,
                    CreatedUtc = System.IO.File.GetLastWriteTimeUtc(path),
                    Source = "Recovered",
                    Title = summary.Title,
                    SavedAtUtc = summary.SavedAtUtc,
                    Progress = summary.Progress,
                    SlotsInSave = summary.Slots.Count,
                    Hash = SaveScanner.ZipContentHash(path),
                    Bytes = new FileInfo(path).Length,
                    Locked = true,
                    Note = "Found in the backups folder",
                });
                adopted = true;
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                // Not a readable zip: left alone.
            }
        }
        return adopted;
    }

    private List<Entry> Load()
    {
        var path = Path.Combine(Root, IndexName);
        try
        {
            if (!System.IO.File.Exists(path)) return new List<Entry>();
            var entries = JsonSerializer.Deserialize<List<Entry>>(System.IO.File.ReadAllText(path)) ?? [];
            // Rotation and restore may only touch backup archives directly under this root.
            return entries.Where(e => e?.File != null && e.File.StartsWith(FilePrefix, StringComparison.OrdinalIgnoreCase)
                && e.File.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)
                && !e.File.Contains(':') && Path.GetFileName(e.File) == e.File).ToList();
        }
        catch (JsonException)
        {
            // A broken index is kept aside, so the zips are not forgotten for good.
            TryMove(path, path + ".broken");
            return new List<Entry>();
        }
    }

    private void Write(List<Entry> list)
    {
        Directory.CreateDirectory(Root);
        var path = Path.Combine(Root, IndexName);
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            System.IO.File.WriteAllText(temp, JsonSerializer.Serialize(list, Json));
            System.IO.File.Move(temp, path, true);
        }
        finally
        {
            TryDelete(temp);
        }
    }

    private void SweepDeleting()
    {
        if (!Directory.Exists(Root)) return;
        try
        {
            foreach (var pending in Directory.EnumerateFiles(Root, FilePrefix + "*" + DeletingSuffix))
                TryDelete(pending);
        }
        catch { }
    }

    private static void TryDelete(string path)
    {
        try { if (System.IO.File.Exists(path)) System.IO.File.Delete(path); } catch { /* removed at the next rotation */ }
    }

    private static void TryMove(string from, string to)
    {
        try { System.IO.File.Move(from, to, true); } catch { }
    }
}
