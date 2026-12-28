// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;

namespace AmericasLauncher.Services;

/// <summary>Unpack a runner beside its destination. Existing installations can also contain player files.</summary>
internal static class RunnerPackage
{
    internal sealed class RecoveryException(string folder, Exception error)
        : IOException("The previous installation could not be fully restored. Keep the recovery files at " + folder, error);

    internal static void RequireRealFolder(string path)
    {
        // On Linux a link among the parents is normal (/home -> var/home): only the folder itself must be real.
        for (var dir = new DirectoryInfo(path); dir != null; dir = OperatingSystem.IsWindows() ? dir.Parent : null)
        {
            if (File.Exists(dir.FullName)) throw new IOException("Expected a folder at " + dir.FullName);
            if (dir.LinkTarget != null || (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0))
                throw new IOException("Cannot install through a linked folder: " + dir.FullName);
        }
    }

    /// <summary>
    /// The folder a link points to, following links in every part of the path. For the runner folder the player chose:
    /// linking it to another drive is their setup, so the files go where it leads. Links found inside it are still refused.
    /// </summary>
    internal static string ResolveLinks(string path, int depth = 0)
    {
        if (depth > 16) throw new IOException("Too many linked folders at " + path);
        var full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        var current = Path.GetPathRoot(full)!;
        foreach (var part in full[current.Length..].Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
        {
            current = Path.Combine(current, part);
            var dir = new DirectoryInfo(current);
            // A link to a volume with no drive letter has no usable path; the install check refuses it as before.
            if (dir.LinkTarget is not { } link || link.StartsWith(@"\\?\Volume", StringComparison.OrdinalIgnoreCase)) continue;
            var target = dir.ResolveLinkTarget(returnFinalTarget: true)
                ?? throw new IOException("Cannot follow the linked folder: " + current);
            current = ResolveLinks(target.FullName, depth + 1);
        }
        return current;
    }

    /// <summary>
    /// The launcher's own folder. A player can move it to another drive and leave a junction or symlink in its place
    /// (mklink /J). That is their setup, so the launcher works in the folder the link leads to, and the checks that
    /// refuse links (updating a source, installing, removing a build) see the real folder. Links inside it stay refused.
    /// </summary>
    internal static string RealFolder(string path)
    {
        try { return ResolveLinks(path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            // A link that cannot be followed is refused later by the same checks as before.
            return path;
        }
    }

    // Use the same spelling for wrapper detection, player-file protection and extraction.
    private static string EntryName(ZipArchiveEntry entry)
    {
        var name = entry.FullName.Replace('\\', '/');
        if (name.StartsWith('/')) throw new InvalidDataException("Absolute path in package: " + name);
        var parts = name.Split('/', StringSplitOptions.RemoveEmptyEntries).Where(p => p != ".").ToArray();
        foreach (var part in parts)
            if (part.EndsWith('.') || part.EndsWith(' ') || part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new InvalidDataException("Invalid path in package: " + name);
        if (parts.Length == 0 && !name.EndsWith('/')) throw new InvalidDataException("Empty file name in package.");
        return string.Join('/', parts) + (parts.Length != 0 && name.EndsWith('/') ? "/" : "");
    }

    // A release may have a wrapper and unrelated files alongside it. Prefer the shallowest
    // root containing the runner. Two roots at that depth would make the choice ambiguous.
    private static string FindRoot(IEnumerable<string> names, string marker)
    {
        var roots = names.Where(n => n.Equals(marker, StringComparison.OrdinalIgnoreCase)
                || n.EndsWith("/" + marker, StringComparison.OrdinalIgnoreCase))
            .Select(n => n[..^marker.Length]).OrderBy(p => p.Count(c => c == '/')).Take(2).ToArray();
        if (roots.Length == 0 || (roots.Length == 2 && roots[0].Count(c => c == '/') == roots[1].Count(c => c == '/')))
            throw new InvalidDataException("Expected one " + marker + " in the downloaded package.");
        return roots[0];
    }

    // ZipArchive on .NET 8 does not check the checksum when reading a stored entry.
    private static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(value =>
    {
        uint crc = (uint)value;
        for (int bit = 0; bit < 8; bit++)
            crc = (crc >> 1) ^ ((crc & 1) == 0 ? 0u : 0xedb88320u);
        return crc;
    }).ToArray();

    private static void Extract(ZipArchiveEntry entry, string path, byte[] buffer)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var input = entry.Open();
        using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        uint crc = uint.MaxValue;
        int read;
        while ((read = input.Read(buffer)) != 0)
        {
            if (read > entry.Length - output.Position) throw new InvalidDataException("Unexpected length: " + entry.FullName);
            for (var i = 0; i < read; i++) crc = (crc >> 8) ^ CrcTable[(byte)(crc ^ buffer[i])];
            output.Write(buffer, 0, read);
        }
        if (output.Position != entry.Length || ~crc != entry.Crc32)
            throw new InvalidDataException("Damaged file in package: " + entry.FullName);
        // A zip made on Linux carries the file's permissions; without them its scripts cannot be run.
        var mode = (UnixFileMode)((entry.ExternalAttributes >> 16) & 511);
        if (!OperatingSystem.IsWindows() && mode != UnixFileMode.None)
        {
            output.Dispose();
            File.SetUnixFileMode(path, mode | UnixFileMode.UserRead | UnixFileMode.UserWrite);
        }
    }

    internal static void Install(string archive, string target, string marker, Func<string, bool> keepExisting,
        Action<string>? prepare = null)
    {
        if (!Path.IsPathFullyQualified(target)) throw new IOException("Choose a dedicated runner folder.");
        target = ResolveLinks(Path.TrimEndingDirectorySeparator(Path.GetFullPath(target)));
        var parent = Directory.GetParent(target) ?? throw new IOException("Choose a dedicated runner folder.");
        RequireRealFolder(target);
        var work = Path.Combine(parent.FullName, ".launcher-" + Guid.NewGuid().ToString("N"));
        var incoming = Path.Combine(work, "package");
        var previous = Path.Combine(work, "previous");
        Directory.CreateDirectory(incoming);
        var keepBackup = false;
        try
        {
            using (var zip = ZipFile.OpenRead(archive))
            {
                var entries = zip.Entries.Select(entry => (Entry: entry, Name: EntryName(entry))).ToArray();
                var prefix = FindRoot(entries.Select(item => item.Name), marker);
                var buffer = new byte[81920];
                foreach (var (entry, name) in entries)
                {
                    if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
                    var relative = name[prefix.Length..];
                    if (relative.Length == 0) continue;
                    var path = Path.Combine(incoming, relative);
                    if (relative.EndsWith('/')) Directory.CreateDirectory(path);
                    else Extract(entry, path, buffer);
                }
            }
            if (new FileInfo(Path.Combine(incoming, marker)).Length == 0)
                throw new InvalidDataException("Empty runner file: " + marker);
            prepare?.Invoke(incoming);
            RequireRealFolder(target);
            if (!Directory.Exists(target))
            {
                Directory.Move(incoming, target);
                return;
            }
            Apply(incoming, previous, target, keepExisting);
        }
        catch (RecoveryException) { keepBackup = true; throw; }
        finally
        {
            if (!keepBackup)
            {
                try { Directory.Delete(work, recursive: true); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* Only our staging folder remains. */ }
            }
        }
    }

    private static void Apply(string incoming, string previous, string target, Func<string, bool> keepExisting)
    {
        var undo = new Stack<(string From, string To)>();
        var created = new Stack<string>();
        void Move(string from, string to)
        {
            File.Move(from, to);
            undo.Push((to, from));
        }

        try
        {
            foreach (var dir in Directory.EnumerateDirectories(incoming, "*", SearchOption.AllDirectories))
            {
                var destination = Path.Combine(target, Path.GetRelativePath(incoming, dir));
                RequireRealFolder(destination);
                if (Directory.Exists(destination)) continue;
                Directory.CreateDirectory(destination);
                created.Push(destination);
            }
            foreach (var file in Directory.EnumerateFiles(incoming, "*", SearchOption.AllDirectories)
                         .OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
            {
                var name = Path.GetRelativePath(incoming, file);
                var path = Path.Combine(target, name);
                if (Directory.Exists(path) || new FileInfo(path).LinkTarget != null)
                    throw new IOException("Cannot replace a linked file or folder: " + path);
                if (File.Exists(path))
                {
                    if (keepExisting(name)) continue;
                    var backup = Path.Combine(previous, name);
                    Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
                    Move(path, backup);
                }
                Move(file, path);
            }
        }
        catch (Exception error)
        {
            var failed = false;
            while (undo.TryPop(out var step))
            {
                try { File.Move(step.From, step.To); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { failed = true; }
            }
            while (created.TryPop(out var dir))
            {
                try { Directory.Delete(dir); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* Leave a nonempty folder alone. */ }
            }
            if (failed) throw new RecoveryException(Path.GetDirectoryName(previous)!, error);
            throw;
        }
    }
}
