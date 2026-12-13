// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

internal sealed record PortwatchRunner(string Build, string Name, string Exe, string? Mods, bool AllowPlugins = true)
{
    // VISE loads plugins/scripts next to the executable. A runner's mods directory may be elsewhere.
    internal string Destination(string relative)
    {
        if (!Path.IsPathFullyQualified(Exe) || !File.Exists(Exe))
            throw new IOException("The selected runner is no longer installed.");
        string bin = Path.GetDirectoryName(Exe)!;
        string? mods = Mods;
        bool vise = File.Exists(Path.Combine(bin, "vise.ini")) && File.Exists(Path.Combine(bin, "vise_core.dll"));
        bool viceHook = mods != null && File.Exists(Path.Combine(mods, "ViceHook.dll"));
        int slash = relative.IndexOf('/');
        string area = slash < 0 ? "" : relative[..slash].ToLowerInvariant();
        string name = relative[(slash + 1)..];
        string ext = Path.GetExtension(name).ToLowerInvariant();
        // Proxy DLLs belong beside the executable and often replace a loader. Never infer a mods layout for them.
        if (Path.GetFileName(name).ToLowerInvariant() is "hid.dll" or "dinput8.dll" or "dxgi.dll" or "d3d12.dll"
            or "d3d11.dll" or "winmm.dll" or "version.dll" or "xinput1_3.dll" or "xinput1_4.dll" or "dsound.dll"
            or "winhttp.dll" or "wininet.dll" or "vcruntime140.dll" or "d3dcompiler_47.dll" or "vise_core.dll")
            throw Manual();
        if (area == "")
        {
            area = ext switch
            {
                ".dll" => "mods",
                ".asi" when vise && !viceHook => "plugins",
                ".asi" when viceHook && !vise => "mods",
                ".asi" => throw new InvalidDataException("This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook."),
                ".luau" => "scripts",
                _ => throw Manual()
            };
        }
        if (ext == ".luau" && area != "scripts" || ext == ".asi" && area == "scripts" || ext == ".dll" && area != "mods")
            throw Manual();
        string folder;
        if (area == "mods")
        {
            if (mods == null || !Path.IsPathFullyQualified(mods) ||
                !Path.GetFileName(mods).Equals("mods", StringComparison.OrdinalIgnoreCase))
                throw new IOException("This runner has no dedicated mods folder. Check its settings or use the creator’s instructions.");
            if (ext == ".asi" && !viceHook) throw new InvalidDataException("This package needs ViceHook in the runner’s mods folder.");
            folder = mods;
        }
        else if (area is "plugins" or "scripts")
        {
            if (!AllowPlugins) throw Manual();
            if (!vise || ext == ".luau" && !File.Exists(Path.Combine(bin, "plugins", "vise-luau.asi")))
                throw new InvalidDataException("Install VISE with the required plugins in this runner first.");
            folder = Path.Combine(bin, area);
        }
        else throw Manual();
        string root = Path.GetFullPath(folder);
        string target = Path.GetFullPath(Path.Combine(root, name));
        if (!target.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw Manual();
        return target;
    }

    internal static InvalidDataException Manual() =>
        new("This package needs a custom setup. Open the creator’s page for installation instructions.");
}

/// <summary>Inspect the entire release in temporary files before asking to create anything under a runner.</summary>
internal sealed class PortwatchPackage : IDisposable
{
    private sealed record Part(string Relative, string Target, FileStream Content);
    private readonly List<Part> _parts = new();
    private readonly PortwatchRunner _runner;
    private PortwatchPackage(PortwatchRunner runner) => _runner = runner;
    internal IEnumerable<string> Paths => _parts.Select(p => p.Target);
    internal bool UsesModsFolder => _runner.Mods != null &&
        Paths.Any(path => path.StartsWith(_runner.Mods + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));
    private const long ExpandedLimit = 192L * 1024 * 1024;
    private static readonly StringComparer IgnoreCase = StringComparer.OrdinalIgnoreCase;
    private static readonly Regex Device = new(@"^(?:con|prn|aux|nul|conin\$|conout\$|com[0-9¹²³]|lpt[0-9¹²³])(?:\.|$)",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    public void Dispose()
    {
        foreach (var part in _parts) part.Content.Dispose();
        _parts.Clear();
    }

    internal static PortwatchPackage Prepare(Stream file, string assetName, PortwatchRunner runner, CancellationToken token)
    {
        var package = new PortwatchPackage(runner);
        try
        {
            token.ThrowIfCancellationRequested();
            CheckLinks(runner.Exe);
            if (Path.GetExtension(assetName).Equals(".zip", StringComparison.OrdinalIgnoreCase))
            {
                using var zip = new ZipArchive(file, ZipArchiveMode.Read, leaveOpen: true);
                var entries = SelectFiles(zip);
                var buffer = new byte[81920];
                foreach (var (entry, relative) in entries)
                {
                    token.ThrowIfCancellationRequested();
                    using var input = entry.Open();
                    package.Add(relative, output => VerifiedZip.CopyChecked(entry, input, output, buffer));
                }
            }
            else
            {
                if (file.Length > ExpandedLimit || assetName != Path.GetFileName(assetName)) throw PortwatchRunner.Manual();
                ValidatePath(assetName);
                package.Add(assetName, output => file.CopyTo(output));
            }
            // Every data folder must accompany an entry point in the same area. A lone nested
            // DLL or an unrelated configuration directory is not an installable mod.
            var roots = package._parts.Select(p => Area(p.Relative)).Distinct().ToArray();
            if (roots.Length == 0 || roots.Any(area => !package._parts.Any(p =>
                    Area(p.Relative) == area && IsCode(p.Relative) && p.Relative.Count(c => c == '/') <= 1)))
                throw PortwatchRunner.Manual();
            token.ThrowIfCancellationRequested();
            return package;
        }
        catch { package.Dispose(); throw; }
    }

    private static string Area(string path)
    {
        int slash = path.IndexOf('/');
        return slash < 0 ? "" : path[..slash].ToLowerInvariant();
    }

    private static bool IsCode(string path) => Path.GetExtension(path).ToLowerInvariant() is ".dll" or ".asi" or ".luau";

    private static void ValidatePath(string path)
    {
        if (path.Length is 0 or > 240 || path.Split('/').Any(segment =>
            segment.Length == 0 || segment != segment.Trim() || segment.EndsWith('.') || segment.StartsWith('.') ||
            segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || Device.IsMatch(segment) ||
            segment.Any(c => char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.Format)))
            throw new InvalidDataException("The archive contains an unsafe file name.");
    }

    private static List<(ZipArchiveEntry Entry, string Relative)> SelectFiles(ZipArchive zip)
    {
        if (zip.Entries.Count > 512) throw new InvalidDataException("Too many files in the mod archive.");
        var files = new List<(ZipArchiveEntry Entry, string Path)>();
        long total = 0;
        foreach (var entry in zip.Entries)
        {
            string path = entry.FullName.Replace('\\', '/');
            bool directory = path.EndsWith('/');
            ValidatePath(directory ? path[..^1] : path);
            int type = (entry.ExternalAttributes >> 16) & 0xf000;
            if ((entry.ExternalAttributes & (int)FileAttributes.ReparsePoint) != 0 || type is not (0 or 0x8000 or 0x4000))
                throw new InvalidDataException("The archive contains a link or a special file.");
            if (entry.Length > ExpandedLimit - total) throw new InvalidDataException("The mod archive is too large.");
            total += entry.Length;
            if (!directory) files.Add((entry, path));
        }

        // A release often has one versioned wrapper folder. Never flatten arbitrary subdirectories.
        string prefix = files.Count == 0 ? "" : files[0].Path.Split('/')[0] + "/";
        if (prefix.ToLowerInvariant() is "bin/" or "mods/" or "plugins/" or "scripts/" or "larp/" ||
            !files.All(x => x.Path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) ||
            !files.Any(x => Area(x.Path[prefix.Length..]) is "bin" or "mods" or "plugins" or "scripts" or "larp"))
            prefix = "";

        var result = new List<(ZipArchiveEntry, string)>();
        foreach (var (entry, path) in files)
        {
            var relative = path[prefix.Length..];
            var first = relative.Split('/')[0].ToLowerInvariant();
            if (relative.Contains('/') && first is "source" or "src" or "licenses" or "docs") continue;
            if (!relative.Contains('/') && (first.EndsWith(".md", StringComparison.Ordinal) ||
                Path.GetExtension(first) is "" or ".txt" && Path.GetFileNameWithoutExtension(first) is
                    "license" or "readme" or "changelog" or "notice" or "third_party_notices")) continue;
            if (first == "bin")
            {
                if (!relative.Contains('/') || Area(relative[4..]) is not ("plugins" or "scripts")) throw PortwatchRunner.Manual();
                relative = relative[4..];
            }
            if (relative.StartsWith("larp/mods/", StringComparison.OrdinalIgnoreCase)) relative = relative[5..];
            if (!IsCode(relative) && Path.GetExtension(relative).ToLowerInvariant() is not
                (".ini" or ".json" or ".toml" or ".cfg" or ".txt" or ".png" or ".dds" or ".wav"))
                throw PortwatchRunner.Manual();
            if (result.Count >= 256) throw new InvalidDataException("Too many files to install.");
            result.Add((entry, relative));
        }
        return result;
    }

    private void Add(string relative, Action<Stream> extract)
    {
        string target = _runner.Destination(relative);
        if (_parts.Any(p => IgnoreCase.Equals(p.Target, target))) throw new InvalidDataException("Duplicate mod file in the archive.");
        CheckFree(target);
        var file = new FileStream(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()), FileMode.CreateNew,
            FileAccess.ReadWrite, FileShare.None, 81920, FileOptions.DeleteOnClose);
        _parts.Add(new(relative, target, file));
        extract(file);
        if (file.Length == 0) throw new InvalidDataException("A mod file is empty.");
        file.Position = 0;
        switch (Path.GetExtension(relative).ToLowerInvariant())
        {
            case ".dll":
            case ".asi":
                ModPackage.CheckDll(file, requireX64: true);
                break;
            case ".luau":
                if (file.Length > 4 * 1024 * 1024) throw PortwatchRunner.Manual();
                using (var reader = new StreamReader(file, new UTF8Encoding(false, true), false, leaveOpen: true))
                {
                    string text = reader.ReadToEnd().TrimStart();
                    if (text.Length == 0 || text.Contains('\0') || text.StartsWith('<')) throw PortwatchRunner.Manual();
                }
                break;
        }
    }

    private static void CheckFree(string path)
    {
        CheckLinks(path);
        if (File.Exists(path) || Directory.Exists(path))
            throw new IOException("This file already exists. No existing files will be replaced.\n" + path);
    }

    private static void CheckLinks(string path)
    {
        if (!Path.IsPathFullyQualified(path) || path.StartsWith(@"\\", StringComparison.Ordinal))
            throw new IOException("Select a local runner folder.");
        FileSystemInfo? part = new FileInfo(path);
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + Path.DirectorySeparatorChar;
        // Links above the home folder are the system's own layout (Fedora Atomic, Bazzite: /home -> /var/home).
        while (part != null && !(OperatingSystem.IsLinux() && home.StartsWith(part.FullName.TrimEnd('/') + '/', StringComparison.Ordinal)))
        {
            if (part.LinkTarget != null || (part.Exists && (part.Attributes & FileAttributes.ReparsePoint) != 0))
                throw new IOException("Cannot install through a linked file or folder.\n" + part.FullName);
            part = part is DirectoryInfo dir ? dir.Parent : ((FileInfo)part).Directory;
        }
    }

    // The launcher re-resolves the selected runner both after confirmation and before publishing the staged files.
    internal void Install(Func<PortwatchRunner?> current, CancellationToken token)
    {
        var staged = new List<(string Temp, string Target)>();
        var added = new Stack<string>();
        var created = new Stack<string>();
        void Recheck()
        {
            token.ThrowIfCancellationRequested();
            if (_runner != current()) throw new IOException("The runner changed or is busy. Check the selection and try again.");
            CheckLinks(_runner.Exe);
            foreach (var part in _parts)
            {
                if (!IgnoreCase.Equals(_runner.Destination(part.Relative), part.Target))
                    throw new IOException("The runner’s mod loader changed. Review the files again.");
                CheckFree(part.Target);
            }
        }

        Recheck();
        try
        {
            foreach (var part in _parts)
            {
                token.ThrowIfCancellationRequested();
                CheckFree(part.Target);
                var parent = new DirectoryInfo(Path.GetDirectoryName(part.Target)!);
                var missing = new Stack<string>();
                for (var dir = parent; dir != null && !dir.Exists; dir = dir.Parent) missing.Push(dir.FullName);
                foreach (var dir in missing)
                {
                    Directory.CreateDirectory(dir);
                    created.Push(dir);
                }
                CheckFree(part.Target);
                var temp = Path.Combine(parent.FullName, Path.GetRandomFileName() + ".tmp");
                using var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                staged.Add((temp, part.Target));
                part.Content.Position = 0;
                part.Content.CopyTo(output);
            }
            Recheck();
            foreach (var (temp, target) in staged)
            {
                token.ThrowIfCancellationRequested();
                CheckFree(target);
                File.Move(temp, target); // No overwrite, including files created after the preview.
                added.Push(target);
            }
        }
        catch (Exception failure)
        {
            var remaining = new List<string>();
            foreach (var path in added.Concat(staged.Skip(added.Count).Select(p => p.Temp)))
            {
                try { CheckLinks(path); File.Delete(path); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { remaining.Add(path); }
            }
            foreach (var dir in created)
            {
                try { CheckLinks(dir); Directory.Delete(dir, recursive: false); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
            if (remaining.Count > 0)
                throw new IOException("Some new files could not be removed. Review these paths before retrying.\n" +
                    string.Join("\n", remaining), failure);
            throw;
        }
    }
}
