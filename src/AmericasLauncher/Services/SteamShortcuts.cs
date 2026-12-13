// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Win32;

namespace AmericasLauncher.Services;

/// <summary>
/// Adds a non-Steam shortcut to each Steam account's shortcuts.vdf (Steam's binary VDF). Steam must be closed while the
/// file is written, because a running Steam rewrites it. Before writing, the file is read and written back unchanged in
/// memory; if that does not give the same bytes, the file is left alone.
/// </summary>
public static class SteamShortcuts
{
    private const byte TypeMap = 0x00, TypeString = 0x01, TypeInt = 0x02, TypeEnd = 0x08;

    public sealed record Node(byte Type, string Name, object Value);

    public static string? SteamDir()
    {
        if (!OperatingSystem.IsWindows())
            return LinuxSteamDirs().FirstOrDefault(d => Directory.Exists(Path.Combine(d, "userdata")));
        try
        {
            var path = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam")?.GetValue("SteamPath") as string;
            if (!string.IsNullOrWhiteSpace(path) && Directory.Exists(path)) return path.Replace('/', '\\');
        }
        catch (Exception) { }
        return null;
    }

    /// <summary>Steam from a package, Valve's installer or a snap. A Flatpak Steam is not listed: its sandbox cannot
    /// start a program of the host, so a shortcut in it would not work.</summary>
    internal static IEnumerable<string> LinuxSteamDirs()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return new[] { ".steam/steam", ".local/share/Steam", "snap/steam/common/.local/share/Steam" }
            .Select(d => Path.Combine(home, d));
    }

    /// <summary>The steamapps/common folder of every Steam library (where a copy of the game is often kept).</summary>
    internal static IEnumerable<string> LinuxLibraries()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        foreach (var steam in LinuxSteamDirs().Append(Path.Combine(home, ".var/app/com.valvesoftware.Steam/.local/share/Steam")))
        {
            var list = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
            string text;
            try { if (!File.Exists(list)) continue; text = File.ReadAllText(list); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { continue; }
            foreach (System.Text.RegularExpressions.Match m in
                     System.Text.RegularExpressions.Regex.Matches(text, "\"path\"\\s+\"([^\"]+)\""))
                yield return Path.Combine(m.Groups[1].Value, "steamapps", "common");
        }
    }

    public static bool IsRunning() => Process.GetProcessesByName("steam").Length > 0;

    /// <summary>The shortcut's app id Steam derives from its quoted exe path and its name (CRC-32, high bit set).</summary>
    public static uint AppId(string quotedExe, string name) => Crc32(Encoding.UTF8.GetBytes(quotedExe + name)) | 0x80000000u;

    /// <summary>The shortcuts.vdf of every account that has a userdata folder. Missing config folders are created.</summary>
    public static List<string> ShortcutFiles(string steam)
    {
        var list = new List<string>();
        var userdata = Path.Combine(steam, "userdata");
        if (!Directory.Exists(userdata)) return list;
        foreach (var account in Directory.GetDirectories(userdata))
        {
            var config = Path.Combine(account, "config");
            Directory.CreateDirectory(config);
            list.Add(Path.Combine(config, "shortcuts.vdf"));
        }
        return list;
    }

    /// <summary>Added: new shortcuts. Updated: an existing shortcut for the same exe and options was replaced (its name may have changed).</summary>
    public sealed record AddResult(int Added, int Updated, List<string> Errors);

    /// <summary>
    /// Adds the shortcut to every account. Earlier shortcuts to the same launcher are replaced, so a changed name is picked up.
    /// </summary>
    public static AddResult AddShortcut(string steam, string quotedExe, string quotedStartDir, string name, string launchOptions)
    {
        int added = 0, updated = 0;
        var errors = new List<string>();
        foreach (var file in ShortcutFiles(steam))
        {
            try
            {
                var top = File.Exists(file) ? ReadFile(file) : new List<Node> { new(TypeMap, "shortcuts", new List<Node>()) };
                var shortcuts = top.FirstOrDefault(n => n.Type == TypeMap && n.Name == "shortcuts")?.Value as List<Node>
                    ?? throw new InvalidDataException("no shortcuts section");

                int before = shortcuts.Count;
                shortcuts.RemoveAll(e => e.Value is List<Node> l && IsSame(l, quotedExe, launchOptions));
                bool replaced = shortcuts.Count != before;

                var appId = AppId(quotedExe, name);
                var entry = new List<Node>
                {
                    new(TypeInt, "appid", unchecked((int)appId)),
                    new(TypeString, "appname", name),
                    new(TypeString, "exe", quotedExe),
                    new(TypeString, "StartDir", quotedStartDir),
                    new(TypeString, "icon", ""),
                    new(TypeString, "ShortcutPath", ""),
                    new(TypeString, "LaunchOptions", launchOptions),
                    new(TypeInt, "IsHidden", 0),
                    new(TypeInt, "AllowDesktopConfig", 1),
                    new(TypeInt, "AllowOverlay", 1),
                    new(TypeInt, "openvr", 0),
                    new(TypeInt, "Devkit", 0),
                    new(TypeString, "DevkitGameID", ""),
                    new(TypeInt, "DevkitOverrideAppID", 0),
                    new(TypeInt, "LastPlayTime", 0),
                    new(TypeString, "FlatpakAppID", ""),
                    new(TypeMap, "tags", new List<Node>())
                };
                shortcuts.Add(new Node(TypeMap, "", entry));
                for (int i = 0; i < shortcuts.Count; i++) shortcuts[i] = shortcuts[i] with { Name = i.ToString() };

                if (File.Exists(file))
                    File.Copy(file, file + ".bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"), overwrite: false);
                File.WriteAllBytes(file, WriteFile(top));
                if (replaced) updated++; else added++;
            }
            catch (Exception ex)
            {
                errors.Add($"{file}: {ex.Message}");
            }
        }
        return new AddResult(added, updated, errors);
    }

    private static bool IsSame(List<Node> entry, string quotedExe, string launchOptions) =>
        string.Equals(Str(entry, "exe"), quotedExe, StringComparison.OrdinalIgnoreCase);   // any earlier shortcut to this launcher

    private static string? Str(List<Node> l, string name) =>
        l.FirstOrDefault(n => n.Type == TypeString && n.Name == name)?.Value as string;

    /// <summary>Reads the file. Throws when the file does not read back to the same bytes (so it is never rewritten wrongly).</summary>
    public static List<Node> ReadFile(string path)
    {
        var bytes = File.ReadAllBytes(path);
        var top = ParseMap(new BinaryReader(new MemoryStream(bytes), Encoding.UTF8, leaveOpen: false));
        if (!WriteFile(top).AsSpan().SequenceEqual(bytes))
            throw new InvalidDataException("shortcuts.vdf has a layout this launcher does not know, so it was not changed.");
        return top;
    }

    private static List<Node> ParseMap(BinaryReader r)
    {
        var list = new List<Node>();
        while (true)
        {
            var type = r.ReadByte();
            if (type == TypeEnd) return list;
            var name = ReadCString(r);
            switch (type)
            {
                case TypeMap: list.Add(new Node(type, name, ParseMap(r))); break;
                case TypeString: list.Add(new Node(type, name, ReadCString(r))); break;
                case TypeInt: list.Add(new Node(type, name, r.ReadInt32())); break;
                default: throw new InvalidDataException("unknown VDF value type " + type);
            }
        }
    }

    public static byte[] WriteFile(List<Node> top)
    {
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
            WriteMap(w, top);
        return ms.ToArray();
    }

    private static void WriteMap(BinaryWriter w, List<Node> nodes)
    {
        foreach (var n in nodes)
        {
            w.Write(n.Type);
            WriteCString(w, n.Name);
            switch (n.Type)
            {
                case TypeMap: WriteMap(w, (List<Node>)n.Value); break;
                case TypeString: WriteCString(w, (string)n.Value); break;
                case TypeInt: w.Write((int)n.Value); break;
            }
        }
        w.Write(TypeEnd);
    }

    private static string ReadCString(BinaryReader r)
    {
        var bytes = new List<byte>();
        byte b;
        while ((b = r.ReadByte()) != 0) bytes.Add(b);
        return Encoding.UTF8.GetString(bytes.ToArray());
    }

    private static void WriteCString(BinaryWriter w, string s)
    {
        w.Write(Encoding.UTF8.GetBytes(s));
        w.Write((byte)0);
    }

    private static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(i =>
    {
        var c = (uint)i;
        for (var k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
        return c;
    }).ToArray();

    private static uint Crc32(byte[] data)
    {
        var crc = 0xFFFFFFFFu;
        foreach (var b in data) crc = CrcTable[(crc ^ b) & 0xFF] ^ (crc >> 8);
        return crc ^ 0xFFFFFFFFu;
    }
}
