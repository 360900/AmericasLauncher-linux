// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>Files found on disk. A null ID means the files alone do not identify their owner.</summary>
public sealed record FoundInstall(string? RunnerId, string Folder, string Exe)
{
    public bool IsCnf => Exe.Equals(Path.Combine(Folder, "bin", "larp.exe"), StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Read-only discovery. File names come from the catalog, including builds that cannot
/// be linked. Choosing which runner can use the files is a separate step.
/// </summary>
public sealed class InstallFinder
{
    private readonly Dictionary<string, string[]> _owners;

    public InstallFinder(IEnumerable<(string Id, string Exe)> executables)
    {
        _owners = executables.GroupBy(entry => entry.Exe, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.Select(entry => entry.Id).ToArray(),
                StringComparer.OrdinalIgnoreCase);
    }

    // Folders that never hold a runner, or that would make the search take minutes.
    private static readonly HashSet<string> Skipped = new(StringComparer.OrdinalIgnoreCase)
    {
        "Windows", "$Recycle.Bin", "System Volume Information", "ProgramData", "AppData", "Recovery",
        "node_modules", ".git", "target", "WindowsApps", "WinSxS",
    };

    /// <summary>
    /// The runners whose files are in <paramref name="folder"/>, the most likely first. <paramref name="gitUrls"/>
    /// maps a runner id to its repository, to tell apart the source checkouts that all build a victory.exe.
    /// </summary>
    public IReadOnlyList<FoundInstall> Identify(string folder, IReadOnlyDictionary<string, string> gitUrls)
    {
        var found = new List<FoundInstall>();
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) return found;
        // Built by the launcher on Linux, the exe is under the Windows target's own folder.
        var release = Path.Combine(folder, "target", "release");
        var cross = Path.Combine(folder, "target", Tools.Target, "release");
        if (OperatingSystem.IsLinux() && Directory.Exists(cross)) release = cross;

        foreach (var (name, owners) in _owners)
        {
            var exe = Path.Combine(folder, name);
            if (!File.Exists(exe))
            {
                exe = Path.Combine(release, name);
                if (!File.Exists(exe)) continue;
            }

            var root = RootOf(exe);
            var owner = owners.Length == 1 ? owners[0] : CheckoutOwner(root, name, owners, gitUrls);
            found.Add(new(owner, root, exe));
        }

        var larp = Path.Combine(folder, "bin", "larp.exe");
        if (File.Exists(larp) && HasCnfScript(folder))
            found.Add(new(CnfVariant(folder), folder, larp));

        // A custom runner's program is usually named like its repository (tequila.exe). The names above are left to
        // the runners they belong to.
        foreach (var (id, url) in gitUrls.Where(g => RunnerIds.IsCustomSlot(g.Key)))
        {
            var name = RepositoryName(url) + ".exe";
            if (name is ".exe" or "victory.exe" || _owners.ContainsKey(name)) continue;
            if (new[] { Path.Combine(release, name), Path.Combine(folder, name) }.FirstOrDefault(File.Exists) is { } exe)
                found.Add(new(id, RootOf(exe), exe));
        }
        return found;
    }

    internal static bool HasCnfScript(string folder) =>
        File.Exists(Path.Combine(folder, "series-s.cmd")) || File.Exists(Path.Combine(folder, "series-x.cmd"));

    // A player may pick the checkout, its target\release directory, or the parent of the install.
    internal static IEnumerable<string> CandidateFolders(string folder)
    {
        if (!Directory.Exists(folder)) yield break;
        yield return folder;
        var root = InstallRoot(folder);
        if (!root.Equals(folder, StringComparison.OrdinalIgnoreCase)) yield return root;
        foreach (var child in Children(folder)) yield return child;
    }

    /// <summary>
    /// The programs a custom runner with another name could be, for the player to confirm: the .exe files of
    /// target\release, else those of the folder itself, without installers, crash handlers, launchers and the game.
    /// </summary>
    public static IReadOnlyList<string> Programs(string folder)
    {
        foreach (var dir in new[] { Path.Combine(folder, "target", "release"), folder })
        {
            try
            {
                if (!Directory.Exists(dir)) continue;
                var programs = Directory.EnumerateFiles(dir, "*.exe").Where(f => IsProgram(Path.GetFileName(f))).ToList();
                if (programs.Count > 0) return programs;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* nothing to offer from it */ }
        }
        return [];
    }

    /// <summary>An installer, crash handler or updater that comes with a program.</summary>
    internal static bool IsHelperExe(string name)
    {
        var n = name.ToLowerInvariant();
        return n.StartsWith("unins") || n.StartsWith("vc_redist") || n.Contains("setup") || n.Contains("installer")
               || n.Contains("crashpad") || n.Contains("crash_handler") || n.Contains("updater");
    }

    private static bool IsProgram(string name) => !IsHelperExe(name)
        && !name.Contains("launcher", StringComparison.OrdinalIgnoreCase)
        && !name.Equals("game_scarlett_master.exe", StringComparison.OrdinalIgnoreCase);

    /// <summary>The last part of a repository's address without ".git": "tequila" for https://github.com/recompdev/tequila.</summary>
    private static string RepositoryName(string url)
    {
        var name = url.Trim().TrimEnd('/');
        name = name[(name.LastIndexOfAny(['/', ':']) + 1)..];
        if (name.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) name = name[..^4];
        return name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 ? name : "";
    }

    // Players may pick the directory containing the exe instead of the installation root.
    internal static string InstallRoot(string folder)
    {
        var dir = Path.TrimEndingDirectorySeparator(folder);
        if (Path.GetFileName(dir).Equals("bin", StringComparison.OrdinalIgnoreCase) && File.Exists(Path.Combine(dir, "larp.exe")))
            return Path.GetDirectoryName(dir) ?? dir;
        return CheckoutRoot(dir);
    }

    /// <summary>The checkout folder of an exe: above target\release when it was built there, else the exe's folder.</summary>
    public static string RootOf(string exe) => CheckoutRoot(Path.GetDirectoryName(exe) ?? "");

    private static string CheckoutRoot(string dir)
    {
        var parent = Path.GetDirectoryName(dir);
        // target/<target triple>/release: skip the triple's folder.
        if (parent != null && Path.GetFileName(parent).Equals(Tools.Target, StringComparison.OrdinalIgnoreCase))
            parent = Path.GetDirectoryName(parent);
        return parent != null && Path.GetFileName(dir).Equals("release", StringComparison.OrdinalIgnoreCase)
               && Path.GetFileName(parent).Equals("target", StringComparison.OrdinalIgnoreCase)
            ? Path.GetDirectoryName(parent) ?? dir
            : dir;
    }

    /// <summary>
    /// Walks <paramref name="roots"/> breadth first, so installs near the top of a drive show up first, and reports
    /// each one as it is found. A folder that holds a runner is not searched further. Each root gets the full depth
    /// and no folder is visited twice, so the folders people download to can be listed beside their drive.
    /// </summary>
    public void Search(IEnumerable<string> roots, IReadOnlyDictionary<string, string> gitUrls,
        Action<FoundInstall> found, Action<string>? visiting, CancellationToken ct, int maxDepth = 5) =>
        Walk(roots, dir =>
        {
            var installs = Identify(dir, gitUrls);
            foreach (var install in installs) found(install);
            return installs.Count > 0;
        }, visiting, ct, maxDepth);

    /// <summary>Where a search starts: the folders people download to, then every fixed drive.</summary>
    public static IReadOnlyList<string> DefaultRoots() => OperatingSystem.IsLinux() ? LinuxRoots() :
        // Desktop, Downloads and Documents first: things sit deeper there than a whole-drive search goes.
        new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"),
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            }.Where(Directory.Exists)
            .Concat(DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed && d.IsReady).Select(d => d.RootDirectory.FullName))
            .ToList();

    // "/" is not walked: the system folders hold no game. Steam's libraries are listed by name, as they sit under
    // hidden folders the walk skips.
    private static IReadOnlyList<string> LinuxRoots()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var mounts = DriveInfo.GetDrives()
            .Where(d => d.DriveType is DriveType.Fixed or DriveType.Removable && d.Name != "/" && d.IsReady)
            .Select(d => d.RootDirectory.FullName)
            .Where(d => new[] { "/mnt/", "/media/", "/run/media/", "/var/mnt/", "/var/run/media/", "/home/", "/var/home/" }
                .Any(under => d.StartsWith(under, StringComparison.Ordinal)));
        return new[] { Path.Combine(home, "Downloads"), Path.Combine(home, "Games"), Path.Combine(home, "Desktop"),
                Path.Combine(home, "Documents") }
            .Concat(SteamShortcuts.LinuxLibraries())
            .Append(home)
            .Concat(mounts).Concat(new[] { "/mnt", "/media", "/run/media" })
            .Where(Directory.Exists).Distinct(StringComparer.Ordinal).ToList();
    }

    /// <summary>The walk under a search: <paramref name="holds"/> says a folder has what is sought, so it is not entered.</summary>
    internal static void Walk(IEnumerable<string> roots, Func<string, bool> holds, Action<string>? visiting, CancellationToken ct, int maxDepth)
    {
        var seen = new HashSet<string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        var queue = new Queue<(string Dir, int Depth)>(roots.Where(r => r.Length > 0 && seen.Add(r)).Select(r => (r, 0)));
        var visited = 0;
        while (queue.Count > 0 && !ct.IsCancellationRequested)
        {
            var (dir, depth) = queue.Dequeue();
            if (visited++ % 200 == 0) visiting?.Invoke(dir);
            if (holds(dir) || depth >= maxDepth) continue;
            foreach (var child in Children(dir).Where(seen.Add)) queue.Enqueue((child, depth + 1));
        }
    }

    private static string[] Children(string dir)
    {
        try
        {
            return new DirectoryInfo(dir).EnumerateDirectories("*", new EnumerationOptions
                {
                    IgnoreInaccessible = true,
                    // Linked folders are skipped: they loop, or lead to a folder that is searched anyway.
                    AttributesToSkip = FileAttributes.Hidden | FileAttributes.System | FileAttributes.ReparsePoint
                })
                .Where(d => !Skipped.Contains(d.Name))
                .Select(d => d.FullName)
                .ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return Array.Empty<string>();
        }
    }

    // Only what the build says about itself counts. A folder named "amd" proves nothing, and a wrong guess
    // would let Update replace someone's own build with another project's release.
    private static string? CnfVariant(string folder)
    {
        var build = ReadText(Path.Combine(folder, "BUILD.txt"));
        if (build.StartsWith("LarpCity", StringComparison.OrdinalIgnoreCase)) return RunnerIds.CnfCommunity;
        if (build.Contains("iceboerg00/larp-amd", StringComparison.OrdinalIgnoreCase)
            || build.Contains("iceboerg00--larp-amd", StringComparison.OrdinalIgnoreCase)) return RunnerIds.CnfAmd;
        // The launcher keeps the original CNF-Larp in a folder of that name.
        return Path.GetFileName(Path.TrimEndingDirectorySeparator(folder)).Equals("CNF-Larp", StringComparison.OrdinalIgnoreCase)
            ? RunnerIds.CnfOriginal
            : null;
    }

    /// <summary>The first line of a build's BUILD.txt, which names it; "" without one.</summary>
    public static string Describe(string folder)
    {
        var line = ReadText(Path.Combine(folder, "BUILD.txt")).Split('\n')[0].Trim();
        var hash = line.IndexOf(" - bin", StringComparison.OrdinalIgnoreCase);   // a checksum is noise here
        return hash > 0 ? line[..hash] : line;
    }

    private static string? CheckoutOwner(string root, string exe, string[] owners,
        IReadOnlyDictionary<string, string> gitUrls)
    {
        // Only origin identifies the checkout. A fork may also list the upstream
        // repository, and one URL may be a prefix of another (vodka and vodka-rdna).
        var config = ReadText(Path.Combine(root, ".git", "config"));
        var origin = true;
        foreach (var line in config.Split('\n', StringSplitOptions.TrimEntries))
        {
            if (line.StartsWith('[')) origin = line.Equals("[remote \"origin\"]", StringComparison.OrdinalIgnoreCase);
            if (!origin || line.Split('=', 2, StringSplitOptions.TrimEntries) is not [var key, var value] ||
                !key.Equals("url", StringComparison.OrdinalIgnoreCase)) continue;

            foreach (var (id, url) in gitUrls)
            {
                if (string.IsNullOrWhiteSpace(url) || !RepositoryUrl(url).Equals(RepositoryUrl(value), StringComparison.OrdinalIgnoreCase))
                    continue;

                // Older Bogdy checkouts and user Git profiles also build victory.exe.
                // Keep their identity even if the current release has a different name.
                if (owners.Contains(id, StringComparer.OrdinalIgnoreCase) || exe.Equals("victory.exe", StringComparison.OrdinalIgnoreCase))
                    return id;
            }
        }
        return null;
    }

    private static string RepositoryUrl(string url)
    {
        url = url.Trim().TrimEnd('/');
        return url.EndsWith(".git", StringComparison.OrdinalIgnoreCase) ? url[..^4] : url;
    }

    private static string ReadText(string file)
    {
        try { return File.Exists(file) && new FileInfo(file).Length < 64 * 1024 ? File.ReadAllText(file) : ""; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return ""; }
    }
}
