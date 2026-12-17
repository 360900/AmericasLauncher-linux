// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>A runner that is already on disk: which one, the folder to use and the exe that starts it.</summary>
public sealed record FoundInstall(string RunnerId, string Folder, string Exe);

/// <summary>
/// Recognises runner installs by their files, and looks for them on the PC. It only ever reads: it lists folder
/// names, checks for the runners' file names, and opens two small text files (BUILD.txt beside a larp.exe and
/// .git/config beside a victory.exe) to tell builds apart. Nothing leaves the PC.
/// </summary>
public static class InstallFinder
{
    public const string CnfOriginal = "cnf-original";
    public const string CnfCommunity = "cnf-community";
    public const string CnfAmd = "cnf-amd";
    /// <summary>A Larp build none of the three releases signed: the player says which runner runs it.</summary>
    public const string CnfOwn = "cnf-own";
    /// <summary>A victory.exe that does not say which runner it is: the player says.</summary>
    public const string VictoryOwn = "victory-own";

    /// <summary>The runners a <see cref="VictoryOwn"/> install can be. ReVIctory starts victory.exe from the folder
    /// itself, so a source build (target\release) cannot be it.</summary>
    public static IReadOnlyList<string> VictorySlots(FoundInstall found) =>
        string.Equals(Path.GetDirectoryName(found.Exe), found.Folder, StringComparison.OrdinalIgnoreCase)
            ? new[] { "revictory", "sandbar", "victory-bogdy" }
            : new[] { "sandbar", "victory-bogdy" };

    private static readonly (string Exe, string Id)[] NamedExes =
    {
        ("vodka.exe", "vodka"), ("darner.exe", "nvidia"), ("foxhound.exe", "foxhound"),
        ("MiniXS.exe", "minixs"),
        
    };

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
    public static IReadOnlyList<FoundInstall> Identify(string folder, IReadOnlyDictionary<string, string> gitUrls)
    {
        var found = new List<FoundInstall>();
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) return found;
        // Built by the launcher on Linux, the exe is under the Windows target's own folder.
        var release = Path.Combine(folder, "target", "release");
        var cross = Path.Combine(folder, "target", Tools.Target, "release");
        if (OperatingSystem.IsLinux() && Directory.Exists(cross)) release = cross;

        foreach (var (name, id) in NamedExes)
        {
            var exe = File.Exists(Path.Combine(folder, name)) ? Path.Combine(folder, name) : Path.Combine(release, name);
            if (!File.Exists(exe)) continue;
            var root = RootOf(exe);
            var resolved = id;
            if (id == "vodka")
            {
                // Tell Vodka forks (e.g. vodka-rdna) apart from official Vodka when a git checkout is present.
                var origin = ReadText(Path.Combine(root, ".git", "config"));
                if (origin != "")
                {
                    var fork = gitUrls.FirstOrDefault(g => g.Key is "vodka-rdna" or "vodka" && Matches(origin, g.Value)).Key;
                    if (fork != null) resolved = fork;
                }
            }
            found.Add(new(resolved, root, exe));
        }

        var larp = Path.Combine(folder, "bin", "larp.exe");
        if (File.Exists(larp) && (File.Exists(Path.Combine(folder, "series-s.cmd")) || File.Exists(Path.Combine(folder, "series-x.cmd"))))
            found.Add(new(CnfVariant(folder), folder, larp));

        var built = File.Exists(Path.Combine(release, "victory.exe"));
        var victory = built ? Path.Combine(release, "victory.exe") : Path.Combine(folder, "victory.exe");
        if (File.Exists(victory))
        {
            var root = RootOf(victory);
            var origin = ReadText(Path.Combine(root, ".git", "config"));
            var owner = origin == "" ? null : gitUrls.FirstOrDefault(g => g.Key is not ("vodka" or "vodka-rdna" or "kovak") && Matches(origin, g.Value)).Key;
            // One entry, not one per runner it could be: listing all of them claims installs that are not there.
            found.Add(new(owner ?? VictoryOwn, root, victory));
        }
        return found;
    }

    /// <summary>
    /// The install of one runner in the folder the player picked, or one level below it (people often pick the parent).
    /// Null when it is not there.
    /// </summary>
    public static FoundInstall? Find(string runnerId, string folder, IReadOnlyDictionary<string, string> gitUrls)
    {
        if (!Directory.Exists(folder)) return null;
        // target\release itself was picked: the checkout is two levels up.
        foreach (var dir in new[] { folder, RootOf(Path.Combine(folder, "x")) }.Concat(Children(folder)))
        {
            var identified = Identify(dir, gitUrls);
            var match = identified.FirstOrDefault(f => f.RunnerId == runnerId)
                ?? identified.FirstOrDefault(f =>
                    (f.RunnerId == VictoryOwn && VictorySlots(f).Contains(runnerId))
                    // Prebuilt Vodka-RDNA releases ship vodka.exe without .git/config; honor the slot the player picked.
                    || (runnerId is "vodka" or "vodka-rdna" && f.RunnerId is "vodka" or "vodka-rdna"));
            if (match != null) return match with { RunnerId = runnerId };
            // A custom runner's exe can have any runner's name: trust the slot the player is filling.
            if (runnerId.StartsWith("custom", StringComparison.Ordinal) && dir == folder)
            {
                var exe = new[] { Path.Combine(dir, "target", "release", "victory.exe"), Path.Combine(dir, "victory.exe") }
                    .FirstOrDefault(File.Exists);
                if (exe != null) return new(runnerId, RootOf(exe), exe);
            }
        }
        return null;
    }

    /// <summary>The checkout folder of an exe: above target\release when it was built there, else the exe's folder.</summary>
    public static string RootOf(string exe)
    {
        var dir = Path.GetDirectoryName(exe) ?? "";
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
    public static void Search(IEnumerable<string> roots, IReadOnlyDictionary<string, string> gitUrls,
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
    private static string CnfVariant(string folder)
    {
        var build = ReadText(Path.Combine(folder, "BUILD.txt"));
        if (build.StartsWith("LarpCity", StringComparison.OrdinalIgnoreCase)) return CnfCommunity;
        if (build.Contains("iceboerg00/larp-amd", StringComparison.OrdinalIgnoreCase)
            || build.Contains("iceboerg00--larp-amd", StringComparison.OrdinalIgnoreCase)) return CnfAmd;
        // The launcher keeps the original CNF-Larp in a folder of that name.
        return Path.GetFileName(Path.TrimEndingDirectorySeparator(folder)).Equals("CNF-Larp", StringComparison.OrdinalIgnoreCase)
            ? CnfOriginal
            : CnfOwn;
    }

    /// <summary>The first line of a build's BUILD.txt, which names it; "" without one.</summary>
    public static string Describe(string folder)
    {
        var line = ReadText(Path.Combine(folder, "BUILD.txt")).Split('\n')[0].Trim();
        var hash = line.IndexOf(" - bin", StringComparison.OrdinalIgnoreCase);   // a checksum is noise here
        return hash > 0 ? line[..hash] : line;
    }

    private static bool Matches(string gitConfig, string url)
    {
        url = url.Trim().TrimEnd('/');
        if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) url = url[..^4];
        return url.Length > 0 && gitConfig.Contains(url, StringComparison.OrdinalIgnoreCase);
    }

    private static string ReadText(string file)
    {
        try { return File.Exists(file) && new FileInfo(file).Length < 64 * 1024 ? File.ReadAllText(file) : ""; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return ""; }
    }
}
