// SPDX-License-Identifier: GPL-2.0-only
using System.Buffers.Binary;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace AmericasLauncher.Services;

/// <summary>
/// Reads a saves folder (data\TITLE_ID\saves) and says how far its game is and when it was last saved.
///
/// The layout is saves\&lt;user&gt;\&lt;profile&gt;\&lt;container&gt;\v&lt;N&gt;\{0..M, manifest}. The SARC0000 ... SARC0015
/// containers are the save slots (SARC0015 is the autosave). The "Save Game Header" blob listed by "manifest"
/// (blob "1" in older saves, or a higher index when extra blobs such as photos are present) is the 296-byte header:
///   offset 16: the time of the save, Unix seconds (64 bit)
///   offset 24: story progress, a 32-bit fraction of the whole story (0xFFFC8600 at "The End of the Road")
///   offset 36: the slot title, UTF-16, the last mission ("(Autosave) Dubious Provenance")
/// Nothing is written: the scanner only reads.
/// </summary>
public static class SaveScanner
{
    private const int HeaderSize = 296;
    private const int TimeOffset = 16;
    private const int ProgressOffset = 24;
    private const int TitleOffset = 36;
    private const int MaxManifestBytes = 1024 * 1024;
    private const string ManifestFileName = "manifest";
    private const string HeaderBlobDisplayName = "Save Game Header";
    private static readonly DateTime MinSaneTime = new(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <summary>One save slot: the header of the newest version of a SARC container.</summary>
    public sealed record SaveSlot(string Container, int Version, string Title, DateTime SavedAtUtc, double Progress, bool IsAutosave)
    {
        // The same slot name can occur in several profiles. A new header is a new save in that slot.
        [System.Text.Json.Serialization.JsonInclude]
        internal string Identity { get; init; } = "";
    }

    /// <summary>What a saves folder holds. Progress is 0..1; null fields mean the folder has no save slot yet.</summary>
    public sealed record SaveSummary(
        IReadOnlyList<SaveSlot> Slots,
        DateTime? SavedAtUtc,
        double Progress,
        string Title,
        int FileCount,
        long Bytes,
        DateTime LastWriteUtc)
    {
        public bool HasSaves => Slots.Count > 0;
    }

    /// <summary>A quick sign of change: file count, total size and the newest write time. Cheap, no file is read.</summary>
    public readonly record struct Fingerprint(int Files, long Bytes, long NewestTicks);

    /// <summary>Reads every save slot of a saves folder. A folder without slots gives a summary with HasSaves false.</summary>
    public static SaveSummary Scan(string saves, bool identifySlots = false)
    {
        int files = 0;
        long bytes = 0;
        var newest = DateTime.MinValue;
        foreach (var file in Directory.EnumerateFiles(saves, "*", SearchOption.AllDirectories))
        {
            try
            {
                var info = new FileInfo(file);
                files++;
                bytes += info.Length;
                if (info.LastWriteTimeUtc > newest) newest = info.LastWriteTimeUtc;
            }
            catch (IOException) { /* written while scanned: counted at the next scan */ }
        }

        return Summarize(ReadSlots(saves, identifySlots), files, bytes, newest);
    }

    // Launch and exit need the slot headers, not an inventory of every file.
    internal static List<SaveSlot> ReadSlots(string saves, bool identifySlots = true)
    {
        var slots = new List<SaveSlot>();
        foreach (var container in Directory.EnumerateDirectories(saves, "SARC*", SearchOption.AllDirectories))
        {
            var (version, folder) = NewestVersion(container);
            if (folder == null) continue;
            var header = FindHeaderFile(folder);
            if (header == null) continue;
            byte[] data;
            try
            {
                if (!File.Exists(header)) continue;
                data = File.ReadAllBytes(header);
            }
            catch (IOException) { continue; }
            catch (UnauthorizedAccessException) { continue; }
            var slot = ReadHeader(data, ContainerName(container), version, File.GetLastWriteTimeUtc(header));
            if (slot != null && identifySlots)
                slot = slot with { Identity = Path.GetRelativePath(saves, header) + "|" + Convert.ToHexString(SHA256.HashData(data)) };
            if (slot != null) slots.Add(slot);
        }
        return slots;
    }

    /// <summary>Reads the save slots inside a backup zip ("saves/..." entries), the same way as a folder.</summary>
    public static SaveSummary ScanZip(string zipPath)
    {
        var slots = new List<SaveSlot>();
        int files = 0;
        long bytes = 0;
        var newest = DateTime.MinValue;
        // Newest version of each container: key = the container path in the zip.
        var best = new Dictionary<string, (int Version, ZipArchiveEntry? Manifest, Dictionary<string, ZipArchiveEntry> Blobs)>(StringComparer.OrdinalIgnoreCase);
        using var zip = ZipFile.OpenRead(zipPath);
        foreach (var entry in zip.Entries)
        {
            var name = entry.FullName.Replace('\\', '/');
            if (name.EndsWith('/')) continue;
            files++;
            bytes += entry.Length;
            if (entry.LastWriteTime.UtcDateTime > newest) newest = entry.LastWriteTime.UtcDateTime;
            var parts = name.Split('/');
            // .../SARCxxxx~hash/vN/<blob|manifest>
            if (parts.Length < 3) continue;
            var container = parts[^3];
            if (!container.StartsWith("SARC", StringComparison.OrdinalIgnoreCase)) continue;
            if (!TryVersion(parts[^2], out var version)) continue;
            var leaf = parts[^1];
            var key = string.Join('/', parts[..^2]);
            if (!best.TryGetValue(key, out var have) || version > have.Version)
            {
                have = (version, null, new Dictionary<string, ZipArchiveEntry>(StringComparer.Ordinal));
                best[key] = have;
            }
            else if (version < have.Version)
            {
                continue;
            }
            if (string.Equals(leaf, ManifestFileName, StringComparison.OrdinalIgnoreCase))
                best[key] = (have.Version, entry, have.Blobs);
            else if (TryBlobNumber(leaf, out _))
                have.Blobs[leaf] = entry;
        }
        foreach (var (key, (version, manifest, blobs)) in best)
        {
            var entry = FindHeaderZipEntry(manifest, blobs);
            if (entry == null || entry.Length != HeaderSize) continue;
            var data = new byte[HeaderSize];
            using (var s = entry.Open()) s.ReadExactly(data);
            var slot = ReadHeader(data, ContainerName(key.Split('/')[^1]), version, entry.LastWriteTime.UtcDateTime);
            if (slot != null) slots.Add(slot);
        }
        return Summarize(slots, files, bytes, newest);
    }

    /// <summary>Parses one 296-byte save header. Null when the bytes are not a save header.</summary>
    public static SaveSlot? ReadHeader(byte[] data, string container, int version, DateTime fileTimeUtc)
    {
        if (data.Length != HeaderSize) return null;
        var seconds = BinaryPrimitives.ReadInt64LittleEndian(data.AsSpan(TimeOffset));
        DateTime savedAt;
        try { savedAt = DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime; }
        catch (ArgumentOutOfRangeException) { savedAt = fileTimeUtc; }
        // A time that cannot be right (before 2020 or more than a day ahead) falls back to the file's own time.
        if (savedAt < MinSaneTime || savedAt > DateTime.UtcNow.AddDays(1)) savedAt = fileTimeUtc;

        var progress = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(ProgressOffset)) / 4294967296.0;
        var title = Encoding.Unicode.GetString(data, TitleOffset, HeaderSize - TitleOffset);
        var nul = title.IndexOf('\0');
        if (nul >= 0) title = title[..nul];
        title = title.Trim();
        var auto = false;
        foreach (var prefix in new[] { "(Autosave)", "(Auto)" })
        {
            if (!title.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
            title = title[prefix.Length..].Trim();
            auto = true;
            break;
        }
        if (container.EndsWith("15", StringComparison.Ordinal)) auto = true;   // SARC0015 is the autosave slot
        return new SaveSlot(container, version, title, savedAt, progress, auto);
    }

    /// <summary>A quick sign that a folder changed, without reading any file.</summary>
    public static Fingerprint Quick(string folder)
    {
        int files = 0;
        long bytes = 0, newest = 0;
        foreach (var file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
        {
            try
            {
                var info = new FileInfo(file);
                files++;
                bytes += info.Length;
                newest = Math.Max(newest, info.LastWriteTimeUtc.Ticks);
            }
            catch (IOException) { }
        }
        return new Fingerprint(files, bytes, newest);
    }

    /// <summary>SHA-256 of the folder's content (relative paths and bytes), so an unchanged save is not backed up twice.</summary>
    public static string ContentHash(string folder)
    {
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var files = Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
            .Select(f => (Full: f, Rel: Path.GetRelativePath(folder, f).Replace('\\', '/')))
            .OrderBy(f => f.Rel, StringComparer.Ordinal);
        var buffer = new byte[81920];
        foreach (var (full, rel) in files)
        {
            sha.AppendData(Encoding.UTF8.GetBytes(rel.ToLowerInvariant() + "\n"));
            using var stream = new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            int read;
            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0) sha.AppendData(buffer, 0, read);
            sha.AppendData(new byte[] { 0 });
        }
        return Convert.ToHexString(sha.GetHashAndReset());
    }

    /// <summary>The same hash as <see cref="ContentHash"/>, of the "saves/" files in a backup zip.</summary>
    public static string ZipContentHash(string zipPath)
    {
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var zip = ZipFile.OpenRead(zipPath);
        var entries = zip.Entries
            .Select(e => (Entry: e, Name: e.FullName.Replace('\\', '/')))
            .Where(e => !e.Name.EndsWith('/') && e.Name.StartsWith("saves/", StringComparison.OrdinalIgnoreCase))
            .Select(e => (e.Entry, Rel: e.Name["saves/".Length..]))
            .OrderBy(e => e.Rel, StringComparer.Ordinal);
        var buffer = new byte[81920];
        foreach (var (entry, rel) in entries)
        {
            sha.AppendData(Encoding.UTF8.GetBytes(rel.ToLowerInvariant() + "\n"));
            using var stream = entry.Open();
            int read;
            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0) sha.AppendData(buffer, 0, read);
            sha.AppendData(new byte[] { 0 });
        }
        return Convert.ToHexString(sha.GetHashAndReset());
    }

    /// <summary>"37.9%": the progress as a percentage, one decimal; 100% when the story is done.</summary>
    public static string FormatProgress(double progress) =>
        progress >= 0.9995 ? "100%" : (progress * 100).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "%";

    private static SaveSummary Summarize(List<SaveSlot> slots, int files, long bytes, DateTime newest)
    {
        if (slots.Count == 0)
            return new SaveSummary(slots, null, 0, "", files, bytes, newest);
        var latest = slots.OrderByDescending(s => s.SavedAtUtc).First();
        return new SaveSummary(
            slots.OrderBy(s => s.Container, StringComparer.OrdinalIgnoreCase).ToList(),
            latest.SavedAtUtc,
            slots.Max(s => s.Progress),
            latest.Title,
            files, bytes, newest);
    }

    private static (int Version, string? Folder) NewestVersion(string container)
    {
        int bestVersion = -1;
        string? best = null;
        try
        {
            foreach (var dir in Directory.EnumerateDirectories(container, "v*"))
            {
                if (TryVersion(Path.GetFileName(dir), out var v) && v > bestVersion)
                {
                    bestVersion = v;
                    best = dir;
                }
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return (bestVersion, best);
    }

    private static bool TryVersion(string name, out int version)
    {
        version = 0;
        return name.Length > 1 && (name[0] == 'v' || name[0] == 'V') && int.TryParse(name.AsSpan(1), out version);
    }

    private static string? FindHeaderFile(string folder)
    {
        var manifestPath = Path.Combine(folder, ManifestFileName);
        try
        {
            var manifestInfo = new FileInfo(manifestPath);
            if (manifestInfo.Exists && manifestInfo.Length <= MaxManifestBytes)
            {
                if (FindHeaderBlobInManifest(File.ReadAllBytes(manifestPath)) is { } blobName)
                {
                    var fromManifest = Path.Combine(folder, blobName);
                    if (File.Exists(fromManifest)) return fromManifest;
                }
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }

        var legacy = Path.Combine(folder, "1");
        try
        {
            var info = new FileInfo(legacy);
            if (info.Exists && info.Length == HeaderSize) return legacy;
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }

        string? best = null;
        int bestNumber = int.MaxValue;
        try
        {
            foreach (var file in Directory.EnumerateFiles(folder))
            {
                var name = Path.GetFileName(file);
                if (!TryBlobNumber(name, out var number) || number >= bestNumber) continue;
                var info = new FileInfo(file);
                if (info.Length != HeaderSize) continue;
                bestNumber = number;
                best = file;
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return best;
    }

    private static ZipArchiveEntry? FindHeaderZipEntry(ZipArchiveEntry? manifest, Dictionary<string, ZipArchiveEntry> blobs)
    {
        if (manifest != null && manifest.Length is > 0 and <= MaxManifestBytes)
        {
            var data = new byte[manifest.Length];
            using (var s = manifest.Open()) s.ReadExactly(data);
            if (FindHeaderBlobInManifest(data) is { } blobName && blobs.TryGetValue(blobName, out var fromManifest))
                return fromManifest;
        }

        if (blobs.TryGetValue("1", out var legacy) && legacy.Length == HeaderSize)
            return legacy;

        ZipArchiveEntry? best = null;
        int bestNumber = int.MaxValue;
        foreach (var (name, entry) in blobs)
        {
            if (entry.Length != HeaderSize || !TryBlobNumber(name, out var number) || number >= bestNumber) continue;
            bestNumber = number;
            best = entry;
        }
        return best;
    }

    /// <summary>
    /// Parses a SARC vN manifest ([int32 length, UTF-8 string] * N: container id, container name, then blob 0..M names)
    /// and returns the filename of the "Save Game Header" blob, or null when missing or malformed.
    /// </summary>
    internal static string? FindHeaderBlobInManifest(ReadOnlySpan<byte> manifest)
    {
        int offset = 0, index = 0;
        while (offset + 4 <= manifest.Length)
        {
            int len = BinaryPrimitives.ReadInt32LittleEndian(manifest.Slice(offset, 4));
            offset += 4;
            if (len < 0 || len > manifest.Length - offset) return null;
            if (index >= 2)
            {
                var name = Encoding.UTF8.GetString(manifest.Slice(offset, len));
                if (string.Equals(name, HeaderBlobDisplayName, StringComparison.OrdinalIgnoreCase))
                    return (index - 2).ToString(CultureInfo.InvariantCulture);
            }
            offset += len;
            index++;
        }
        return null;
    }

    private static bool TryBlobNumber(string name, out int number)
    {
        number = 0;
        if (name.Length == 0) return false;
        foreach (var c in name)
        {
            if (!char.IsAsciiDigit(c)) return false;
        }
        return int.TryParse(name, NumberStyles.None, CultureInfo.InvariantCulture, out number);
    }

    /// <summary>"SARC0015~f3ad35e1a05a7da0" -> "SARC0015".</summary>
    private static string ContainerName(string path)
    {
        var name = Path.GetFileName(path.TrimEnd('/', '\\'));
        var tilde = name.IndexOf('~');
        return tilde > 0 ? name[..tilde] : name;
    }
}
