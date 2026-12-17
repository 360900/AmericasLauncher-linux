// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>
/// The file copies of the mod installers. Kerosene, Menyoo DX12, GTA6 Custom Radio and VISE ship Windows batch and
/// PowerShell installers, and Proton has no PowerShell, so on Linux the launcher puts the same files in place itself.
/// Everything here works on folders that are already downloaded and checked.
/// </summary>
public static class ModInstallers
{
    /// <summary>
    /// The path under root for a relative path, using the names already on disk whatever their case: Windows programs
    /// see one "XInput1_4.dll" and "xinput1_4.dll", and two of them side by side would leave Wine to pick.
    /// </summary>
    public static string Under(string root, string relative)
    {
        var path = root;
        foreach (var part in relative.Split('/', '\\'))
        {
            if (part.Length == 0 || part == ".") continue;
            if (part == ".." || Path.IsPathRooted(part)) throw new InvalidDataException("Unsafe path in the mod: " + relative);
            var next = Path.Combine(path, part);
            if (!File.Exists(next) && !Directory.Exists(next) && Directory.Exists(path))
                next = Directory.EnumerateFileSystemEntries(path)
                    .FirstOrDefault(e => Path.GetFileName(e).Equals(part, StringComparison.OrdinalIgnoreCase)) ?? next;
            path = next;
        }
        return path;
    }

    private static IEnumerable<(string Source, string Relative)> Files(string folder) =>
        Directory.Exists(folder)
            ? Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Select(f => (f, Path.GetRelativePath(folder, f)))
            : [];

    private static bool SameContent(string a, string b) =>
        new FileInfo(a).Length == new FileInfo(b).Length && File.ReadAllBytes(a).AsSpan().SequenceEqual(File.ReadAllBytes(b));

    /// <summary>Copies a file, first saving what it replaces into backup (the earlier save is never overwritten).</summary>
    private static void Replace(string source, string target, string? backup, string relative)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        if (File.Exists(target))
        {
            if (SameContent(source, target)) return;
            if (backup != null)
            {
                var kept = Path.Combine(backup, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(kept)!);
                if (!File.Exists(kept)) File.Copy(target, kept);
            }
        }
        File.Copy(source, target, overwrite: true);
    }

    // ---- Kerosene -------------------------------------------------------------------------------------------------

    /// <summary>Where Kerosene puts its two halves. LoaderDir is null where the runner loads the mods folder by itself.</summary>
    public sealed record KerosenePlace(string ModsDir, string? LoaderDir);

    /// <summary>
    /// The larp zip into a larp or Vodka folder: the loader (bin/xinput1_4.dll) beside the runner's exe and mods/ in the
    /// folder. Files that are replaced go into Kerosene-backup next to the mods folder. The settings, bookmarks and
    /// outfits are not in the zip, so they stay.
    /// </summary>
    public static void Kerosene(string package, KerosenePlace place)
    {
        var backup = Path.Combine(Path.GetDirectoryName(place.ModsDir)!, "Kerosene-backup", DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        var mods = Under(package, "mods");
        if (!Directory.Exists(mods)) throw new InvalidDataException("The Kerosene zip has no mods folder.");
        foreach (var (source, relative) in Files(mods))
            Replace(source, Under(place.ModsDir, relative), backup, Path.Combine("mods", relative));
        if (place.LoaderDir == null) return;
        var loader = Under(package, "bin/xinput1_4.dll");
        if (!File.Exists(loader)) throw new InvalidDataException("This Kerosene zip has no bin/xinput1_4.dll loader.");
        Replace(loader, Under(place.LoaderDir, "xinput1_4.dll"), backup, "xinput1_4.dll");
    }

    /// <summary>darner loads its mods folder only when darner-settings.txt has DARNER_MODS=1.</summary>
    public static void EnableDarnerMods(string dataDir)
    {
        var file = Under(dataDir, "darner-settings.txt");
        var lines = File.Exists(file) ? File.ReadAllLines(file).ToList() : [];
        var at = lines.FindIndex(l => l.TrimStart().StartsWith("DARNER_MODS=", StringComparison.OrdinalIgnoreCase));
        if (at >= 0) lines[at] = "DARNER_MODS=1";
        else lines.Add("DARNER_MODS=1");
        Directory.CreateDirectory(dataDir);
        File.WriteAllLines(file, lines);
    }

    // ---- Menyoo DX12 ----------------------------------------------------------------------------------------------

    private const string MenyooRecord = ".americas-launcher/menyoo";

    /// <summary>The proxy DLL the launcher installed in this exe folder ("dxgi.dll" or "version.dll"), or null.</summary>
    public static string? MenyooProxy(string exeDir)
    {
        var record = Under(exeDir, MenyooRecord + "/proxy.txt");
        return File.Exists(record) ? File.ReadAllText(record).Trim() : null;
    }

    /// <summary>
    /// Menyoo DX12 into the folder with the runner's exe: its proxy DLL and the menyooStuff folder. Another mod's
    /// dxgi.dll is left alone and Menyoo goes in as version.dll; if both names are taken, nothing is changed. Files of
    /// menyooStuff the player already has (settings, saves, outfits) are kept, apart from the address table.
    /// </summary>
    public static string Menyoo(string package, string exeDir, string mode, string version)
    {
        var dll = new[] { $"bins/{mode}/dxgi.dll", "dxgi.dll" }.Select(p => Under(package, p)).FirstOrDefault(File.Exists)
            ?? throw new InvalidDataException("The Menyoo zip has no dxgi.dll.");
        var proxy = MenyooProxy(exeDir)
            ?? new[] { "dxgi.dll", "version.dll" }.FirstOrDefault(n => !File.Exists(Under(exeDir, n)))
            ?? throw new IOException("The runner folder already has a dxgi.dll and a version.dll from other mods, so Menyoo was not installed.");
        Replace(dll, Under(exeDir, proxy), null, proxy);
        Directory.CreateDirectory(Under(exeDir, MenyooRecord));
        File.WriteAllText(Under(exeDir, MenyooRecord + "/proxy.txt"), proxy);

        var stuff = Under(exeDir, "menyooStuff");
        foreach (var folder in new[] { "Outfits", "Vehicles", "Loadouts", "Spooner", "Maps", "Sounds", "Fonts", "Headers",
                     "Previews", "Captures", "plugins", "languages", "scripts" })
            Directory.CreateDirectory(Under(stuff, folder));

        // The package's menyooStuff, then the defaults in config/. A file the player has stays as it is.
        void Add(string source, string relative, bool update = false)
        {
            var target = Under(stuff, relative);
            if (File.Exists(target) && !update) return;
            Replace(source, target, Under(exeDir, MenyooRecord + "/backup"), relative);
        }
        bool Ships(string name) => name.Equals("rvas.json", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("names.json", StringComparison.OrdinalIgnoreCase);
        foreach (var (source, relative) in Files(Under(package, "menyooStuff")))
            Add(source, relative, update: Ships(relative));
        foreach (var sub in new[] { "languages", "scripts" })
            foreach (var (source, relative) in Files(Under(package, "config/" + sub)))
                Add(source, Path.Combine(sub, relative));
        foreach (var (from, to) in new[] { ("menyooConfig.example.ini", "menyooConfig.ini"), ("rvas.json", "rvas.json"),
                     ("rvas.example.json", "rvas.example.json"), ("names.json", "names.json"),
                     ("names.example.json", "names.example.json"), ("keybinds.example.ini", "keybinds.example.ini") })
            if (File.Exists(Under(package, "config/" + from)))
                Add(Under(package, "config/" + from), to, update: Ships(to) || to.Contains(".example."));

        File.WriteAllText(Under(stuff, "install_proxy.txt"), proxy);
        File.WriteAllText(Under(stuff, "install_mode.txt"), mode);
        File.WriteAllText(Under(stuff, "version.txt"), version);
        return proxy;
    }

    /// <summary>Removes Menyoo's proxy DLL. menyooStuff (settings, saves, outfits) is kept.</summary>
    public static bool RemoveMenyoo(string exeDir)
    {
        var proxy = MenyooProxy(exeDir);
        if (proxy is not ("dxgi.dll" or "version.dll")) return false;
        File.Delete(Under(exeDir, proxy));
        File.Delete(Under(exeDir, MenyooRecord + "/proxy.txt"));
        return true;
    }

    // ---- VISE and GTA6 Custom Radio -------------------------------------------------------------------------------

    private const string RadioName = "gta6-custom-radio";

    /// <summary>
    /// VISE's Windows runner bundle into the exe folder. An existing vise.ini and the player's plugin settings stay; an
    /// xinput1_4.dll or ViceHook.dll that VISE did not write is saved as *.pre-vise.bak first, as VISE's installer does.
    /// </summary>
    public static void Vise(string bundle, string exeDir)
    {
        if (!File.Exists(Under(bundle, "vise_core.dll")) || !File.Exists(Under(bundle, "xinput1_4.dll")))
            throw new InvalidDataException("The VISE download has no vise_core.dll and xinput1_4.dll.");
        var had = File.Exists(Under(exeDir, "vise_core.dll"));
        foreach (var name in new[] { "xinput1_4.dll", "ViceHook.dll" })
        {
            var target = Under(exeDir, name);
            var source = Under(bundle, name);
            if (had || !File.Exists(source) || !File.Exists(target) || SameContent(source, target)) continue;
            var backup = target + ".pre-vise.bak";
            for (var n = 2; File.Exists(backup) && !SameContent(backup, target); n++) backup = target + ".pre-vise.bak-" + n;
            if (!File.Exists(backup)) File.Copy(target, backup);
        }
        foreach (var (source, relative) in Files(bundle))
        {
            var rel = relative.Replace('\\', '/');
            var runtime = rel is "xinput1_4.dll" or "vise_core.dll" or "ViceHook.dll" or "vise.ini" or "vise-bundle.json" or "SHA256SUMS.txt" ||
                rel.StartsWith("profiles/", StringComparison.Ordinal) || rel.StartsWith("plugins/", StringComparison.Ordinal) ||
                rel.StartsWith("scripts/", StringComparison.Ordinal) || rel.StartsWith("mods/", StringComparison.Ordinal) ||
                rel.StartsWith("tools/", StringComparison.Ordinal);
            if (!runtime) continue;
            var target = Under(exeDir, rel);
            var mine = rel == "vise.ini" || rel is "plugins/vise-menu-settings.json" or "plugins/vise-mnk.ini" ||
                rel.StartsWith("plugins/locales/", StringComparison.Ordinal);
            if (mine && File.Exists(target)) continue;
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(source, target, overwrite: true);
        }
    }

    /// <summary>enable_overlay = true under [vise]: the radio draws its song bar through VISE's overlay.</summary>
    public static void EnableViseOverlay(string exeDir)
    {
        var file = Under(exeDir, "vise.ini");
        var lines = File.Exists(file) ? File.ReadAllLines(file).ToList() : [];
        var at = lines.FindIndex(l => l.TrimStart().StartsWith("enable_overlay", StringComparison.OrdinalIgnoreCase));
        if (at >= 0) lines[at] = "enable_overlay = true";
        else
        {
            var section = lines.FindIndex(l => l.Trim().Equals("[vise]", StringComparison.OrdinalIgnoreCase));
            if (section < 0) { lines.InsertRange(0, ["[vise]", "enable_overlay = true"]); }
            else lines.Insert(section + 1, "enable_overlay = true");
        }
        File.WriteAllLines(file, lines);
    }

    /// <summary>
    /// The radio's plugin and its data folder into the exe folder's plugins. radio.ini, youtube.txt and the music folder
    /// are the player's: they are only added when missing.
    /// </summary>
    public static void Radio(string package, string exeDir, string version)
    {
        var asi = Directory.EnumerateFiles(package, RadioName + ".asi", SearchOption.AllDirectories)
            .OrderBy(f => f.Length).FirstOrDefault()
            ?? throw new InvalidDataException("The zip has no plugins/gta6-custom-radio.asi.");
        var plugins = Path.GetDirectoryName(asi)!;
        var root = Path.GetDirectoryName(plugins)!;
        var data = Under(exeDir, "plugins/" + RadioName);
        Directory.CreateDirectory(Under(data, "music"));
        File.Copy(asi, Under(exeDir, $"plugins/{RadioName}.asi"), overwrite: true);
        foreach (var (source, relative) in Files(Path.Combine(plugins, RadioName)))
        {
            var target = Under(data, relative);
            var first = relative.Split('/', '\\')[0];
            var mine = first.Equals("radio.ini", StringComparison.OrdinalIgnoreCase) ||
                first.Equals("youtube.txt", StringComparison.OrdinalIgnoreCase) ||
                first.Equals("music", StringComparison.OrdinalIgnoreCase) ||
                first.Equals("radio-menu-theme", StringComparison.OrdinalIgnoreCase);
            if (mine && File.Exists(target)) continue;
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(source, target, overwrite: true);
        }
        foreach (var name in new[] { "README.txt", "LICENSE-NativeUI.txt", "LICENSE-MinHook.txt" })
            if (File.Exists(Under(root, name))) File.Copy(Under(root, name), Under(data, name), overwrite: true);
        File.WriteAllText(Under(data, ".installed-version"), version);
    }

    /// <summary>Removes the radio's plugin. Its folder (music, settings, links) and VISE stay.</summary>
    public static bool RemoveRadio(string exeDir)
    {
        var asi = Under(exeDir, $"plugins/{RadioName}.asi");
        if (!File.Exists(asi)) return false;
        File.Delete(asi);
        return true;
    }

    /// <summary>Removes VISE's own files from a runner's exe folder.</summary>
    public static void RemoveVise(string exeDir)
    {
        foreach (var name in new[] { "vise_core.dll", "ViceHook.dll", "vise.ini", "vise-bundle.json", "xinput1_4.dll" })
            if (File.Exists(Under(exeDir, name))) File.Delete(Under(exeDir, name));
        foreach (var dir in new[] { "plugins/vise-menu", "plugins/vise-mnk", "profiles", "scripts", "tools" })
        {
            var path = Under(exeDir, dir);
            if (Directory.Exists(path)) Directory.Delete(path, true);
        }
    }
}
