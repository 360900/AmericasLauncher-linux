// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;

namespace AmericasLauncher.Services;

internal static class FoxHoundPackage
{
    private const string Exe = "Foxhound.exe";

    private static void RequireRealFolder(string path)
    {
        for (var dir = new DirectoryInfo(path); dir != null; dir = OperatingSystem.IsWindows() ? dir.Parent : null)
        {
            if (File.Exists(dir.FullName)) throw new IOException("Expected a folder at " + dir.FullName);
            if (dir.LinkTarget != null || (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0))
                throw new IOException("Cannot install through a linked folder: " + dir.FullName);
        }
    }

    // Choose folder can point at a directory containing files the launcher doesn't own.
    // Only replace files shipped in this ZIP. Never swap out the whole directory or reuse .old / .new.
    internal static void Install(string archive, string target, params string[] protectedPaths)
    {
        if (!Path.IsPathFullyQualified(target))
            throw new IOException("Choose a dedicated FoxHound folder.");
        target = RunnerPackage.ResolveLinks(Path.TrimEndingDirectorySeparator(Path.GetFullPath(target)));
        if (Directory.GetParent(target) == null || protectedPaths.Where(p => !string.IsNullOrWhiteSpace(p))
            .Any(p => (Path.GetFullPath(p).TrimEnd('\\', '/') + Path.DirectorySeparatorChar)
                .StartsWith(target + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)))
            throw new IOException("Choose a dedicated FoxHound folder outside the game and launcher folders.");
        RequireRealFolder(target);
        if (Directory.Exists(target) && !File.Exists(Path.Combine(target, Exe)) &&
            new DirectoryInfo(target).EnumerateFileSystemInfos().Any(item => item is not DirectoryInfo ||
                item.Name.ToLowerInvariant() is not ("saves" or "data" or "mods")))
            throw new IOException("Choose an empty folder or a folder containing Foxhound.exe.");

        var work = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
        var incoming = Path.Combine(work, "package");
        var previous = Path.Combine(work, "previous");
        Directory.CreateDirectory(work);
        var keepBackup = false;
        try
        {
            ZipFile.ExtractToDirectory(archive, incoming);
            if (!File.Exists(Path.Combine(incoming, Exe)))
            {
                var matches = Directory.GetDirectories(incoming).Where(d => File.Exists(Path.Combine(d, Exe))).ToArray();
                if (matches.Length != 1) throw new InvalidDataException("Expected one Foxhound.exe in the downloaded package.");
                incoming = matches[0];
            }

            RequireRealFolder(target);
            if (!Directory.Exists(target))
            {
                Directory.Move(incoming, target);
                return;
            }

            // Validate every destination before replacing the first file. Keep rollback copies
            // next to the installation so moves stay on the same volume.
            var files = Directory.EnumerateFiles(incoming, "*", SearchOption.AllDirectories)
                .Select(file => Path.GetRelativePath(incoming, file)).OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray();
            var checkedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var name in files)
            {
                var path = Path.Combine(target, name);
                var parent = Path.GetDirectoryName(path)!;
                if (checkedPaths.Add(parent)) RequireRealFolder(parent);
                if (Directory.Exists(path) || new FileInfo(path).LinkTarget != null)
                    throw new IOException("Cannot replace a linked file or folder: " + path);
                if (File.Exists(path) && name.Split(Path.DirectorySeparatorChar)[0].ToLowerInvariant() is "saves" or "mods" or "data")
                    throw new IOException("The package would overwrite existing player data: " + path);
            }

            var undo = new Stack<(string From, string To)>();
            void Move(string from, string to)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(to)!);
                File.Move(from, to);
                undo.Push((to, from));
            }
            try
            {
                foreach (var name in files)
                {
                    var path = Path.Combine(target, name);
                    if (File.Exists(path)) Move(path, Path.Combine(previous, name));
                    Move(Path.Combine(incoming, name), path);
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
                if (!failed) throw;
                keepBackup = true;
                throw new IOException("FoxHound could not be restored completely. Keep the recovery files at " + work, error);
            }
        }
        finally
        {
            if (!keepBackup)
            {
                try { Directory.Delete(work, recursive: true); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* Leave the uniquely named temporary folder. */ }
            }
        }
    }
}
