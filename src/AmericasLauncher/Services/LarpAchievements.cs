// SPDX-License-Identifier: GPL-3.0-only
using System.Globalization;
using System.IO;
using System.Text;

namespace AmericasLauncher.Services;

/// <summary>Read only the local progress written by LarpCity, one achievements.txt per title.</summary>
internal static class LarpAchievements
{
    internal sealed record Entry(uint Id, int Percent);
    internal sealed record Title(string Id, IReadOnlyList<Entry> Entries, bool Incomplete);
    internal sealed record Library(IReadOnlyList<Title> Titles, bool Incomplete);

    // A full 1,024-entry file written by the runner takes less than 16 KiB.
    private const int MaxBytes = 64 * 1024, MaxIds = 1024, MaxTitles = 64, MaxDirectories = 256;

    internal static Library Read(string data, CancellationToken token = default)
    {
        var titles = new List<Title>();
        var incomplete = false;
        token.ThrowIfCancellationRequested();
        try
        {
            if (!Path.IsPathFullyQualified(data)) return new([], true);
            var root = new DirectoryInfo(data);
            if (!SafeDirectory(root)) return new([], true);
            var scanned = 0;
            foreach (var folder in root.EnumerateDirectories())
            {
                token.ThrowIfCancellationRequested();
                if (++scanned > MaxDirectories) { incomplete = true; break; }
                if (folder.Name.Length != 8 || !folder.Name.All(char.IsAsciiHexDigit)) continue;
                try
                {
                    if (!SafeDirectory(folder)) { incomplete = true; continue; }
                    var file = Path.Combine(folder.FullName, "achievements.txt");
                    if ((File.GetAttributes(file) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
                    {
                        incomplete = true;
                        continue;
                    }
                    if (titles.Count == MaxTitles) { incomplete = true; break; }
                    titles.Add(ReadTitle(folder.Name, file, token));
                }
                catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
                {
                    // A title may have settings but no recorded progress.
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or DecoderFallbackException)
                {
                    incomplete = true;
                }
            }
        }
        catch (Exception ex) when (ex is DirectoryNotFoundException or FileNotFoundException) { }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            incomplete = true;
        }
        return new(titles.OrderBy(t => t.Id, StringComparer.OrdinalIgnoreCase).ToArray(), incomplete);
    }

    private static bool SafeDirectory(DirectoryInfo folder)
    {
        // Check from the top down so an ancestor link cannot redirect the scan.
        var path = new Stack<string>();
        for (var part = folder; part != null; part = part.Parent) path.Push(part.FullName);
        return path.All(p => (File.GetAttributes(p) & (FileAttributes.ReparsePoint | FileAttributes.Directory))
            == FileAttributes.Directory);
    }

    private static Title ReadTitle(string title, string file, CancellationToken token)
    {
        using var input = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        if (input.Length > MaxBytes) return new(title, [], true);
        var bytes = new byte[MaxBytes + 1];
        var length = input.ReadAtLeast(bytes, bytes.Length, throwOnEndOfStream: false);
        if (length > MaxBytes) return new(title, [], true);

        // Follow LarpCity's parse_file and raise in crates/larp-hle/src/achievements.rs.
        using var lines = new StringReader(new UTF8Encoding(false, true).GetString(bytes, 0, length).TrimStart('\uFEFF'));
        var progress = new SortedDictionary<uint, int>();
        var incomplete = false;
        while (lines.ReadLine() is { } line)
        {
            token.ThrowIfCancellationRequested();
            line = line.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var parts = line.Split((char[]?)null, 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2 || !Number(parts[0], out var id) || !Number(parts[1], out var value)
                || (progress.Count >= MaxIds && !progress.ContainsKey(id)))
            {
                incomplete = true;
                continue;
            }
            progress[id] = Math.Max(progress.GetValueOrDefault(id), (int)Math.Min(value, 100u));
        }
        return new(title, progress.Select(p => new Entry(p.Key, p.Value)).ToArray(), incomplete);

        static bool Number(string s, out uint value) =>
            uint.TryParse(s.AsSpan(s.StartsWith('+') ? 1 : 0), NumberStyles.None, CultureInfo.InvariantCulture, out value)
            && !s.Contains('\0');
    }
}
