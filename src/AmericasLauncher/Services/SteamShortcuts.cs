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

    public static bool IsRunning()
    {
        var procs = Process.GetProcessesByName("steam");
        try { return procs.Length > 0; }
        finally { foreach (var p in procs) p.Dispose(); }
    }

    /// <summary>The shortcut's app id Steam derives from its quoted exe path and its name (CRC-32, high bit set).</summary>
    public static uint AppId(string quotedExe, string name) => Crc32(Encoding.UTF8.GetBytes(quotedExe + name)) | 0x80000000u;

    /// <summary>The shortcuts.vdf path of every numeric Steam3 account (&gt; 0) under userdata. Read-only; does not create folders.</summary>
    public static List<string> ShortcutFiles(string steam)
    {
        var list = new List<string>();
        var userdata = Path.Combine(steam, "userdata");
        if (!Directory.Exists(userdata)) return list;
        string[] accounts;
        try { accounts = Directory.GetDirectories(userdata); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return list; }
        foreach (var account in accounts)
        {
            var idName = Path.GetFileName(account);
            if (!uint.TryParse(idName, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var accountId) || accountId == 0) continue;
            list.Add(Path.Combine(account, "config", "shortcuts.vdf"));
        }
        return list;
    }

    /// <summary>
    /// Added: new shortcuts. Updated: an existing shortcut for the same launcher exe and runner was replaced (its name may
    /// have changed). ConfigDirs: the account config folders written, for the library art (grid) beside them.
    /// </summary>
    public sealed record AddResult(int Added, int Updated, List<string> Errors, uint AppId, List<string> ConfigDirs);

    /// <summary>
    /// Adds the shortcut to every account. An earlier shortcut to the same launcher that starts the same runner (the
    /// same --play id, or none) is replaced, so a changed name is picked up; shortcuts for other runners are kept.
    /// </summary>
    public static AddResult AddShortcut(string steam, string quotedExe, string quotedStartDir, string name, string launchOptions, string icon = "")
    {
        int added = 0, updated = 0;
        var errors = new List<string>();
        var dirs = new List<string>();
        var playId = PlayIdOf(launchOptions);
        foreach (var file in ShortcutFiles(steam))
        {
            var tmp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                if (Path.GetDirectoryName(file) is { } configDir)
                    Directory.CreateDirectory(configDir);
                var top = File.Exists(file) ? ReadFile(file) : new List<Node> { new(TypeMap, "shortcuts", new List<Node>()) };
                var shortcuts = top.FirstOrDefault(n => n.Type == TypeMap && string.Equals(n.Name, "shortcuts", StringComparison.OrdinalIgnoreCase))?.Value as List<Node>
                    ?? throw new InvalidDataException("no shortcuts section");

                int before = shortcuts.Count;
                shortcuts.RemoveAll(e => e.Value is List<Node> l && IsSame(l, quotedExe)
                    && string.Equals(PlayIdOf(Str(l, "LaunchOptions")), playId, StringComparison.OrdinalIgnoreCase));
                bool replaced = shortcuts.Count != before;

                var appId = AppId(quotedExe, name);
                var entry = new List<Node>
                {
                    new(TypeInt, "appid", unchecked((int)appId)),
                    new(TypeString, "appname", name),
                    new(TypeString, "exe", quotedExe),
                    new(TypeString, "StartDir", quotedStartDir),
                    new(TypeString, "icon", icon),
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
                {
                    var bak = file + ".bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                    if (File.Exists(bak)) bak += "-" + Guid.NewGuid().ToString("N")[..8];
                    File.Copy(file, bak, overwrite: false);
                }
                File.WriteAllBytes(tmp, WriteFile(top));
                File.Move(tmp, file, overwrite: true);
                if (replaced) updated++; else added++;
                if (Path.GetDirectoryName(file) is { } written) dirs.Add(written);
            }
            catch (Exception ex)
            {
                errors.Add($"{file}: {ex.Message}");
            }
            finally
            {
                try { if (File.Exists(tmp)) File.Delete(tmp); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
        }
        return new AddResult(added, updated, errors, AppId(quotedExe, name), dirs);
    }

    /// <summary>The runner id after --play in a shortcut's launch options, or null when it has none.</summary>
    public static string? PlayIdOf(string? launchOptions)
    {
        if (string.IsNullOrWhiteSpace(launchOptions)) return null;
        var parts = launchOptions.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        for (var i = 0; i < parts.Length - 1; i++)
            if (parts[i].Trim('"').ToLowerInvariant() is "--play" or "-play" or "/play")
                return parts[i + 1].Trim('"').ToLowerInvariant();
        return null;
    }

    private static bool IsSame(List<Node> entry, string quotedExe) =>
        string.Equals(NormalizeExePath(Str(entry, "exe")), NormalizeExePath(quotedExe), StringComparison.OrdinalIgnoreCase);

    private static string NormalizeExePath(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        var unquoted = value.Trim().Trim('"').Trim();
        if (unquoted.Length == 0) return "";
        try { return Path.GetFullPath(unquoted); }
        catch { return unquoted.Replace('/', '\\'); }
    }

    private static string? Str(List<Node> l, string name) =>
        l.FirstOrDefault(n => n.Type == TypeString && string.Equals(n.Name, name, StringComparison.OrdinalIgnoreCase))?.Value as string;

    /// <summary>Reads the file. Throws when the file does not read back to the same bytes (so it is never rewritten wrongly).</summary>
    public static List<Node> ReadFile(string path)
    {
        var bytes = File.ReadAllBytes(path);
        List<Node> top;
        try
        {
            using var reader = new BinaryReader(new MemoryStream(bytes), Encoding.UTF8, leaveOpen: false);
            top = ParseMap(reader);
        }
        catch (EndOfStreamException ex)
        {
            throw new InvalidDataException("shortcuts.vdf is truncated or has an unexpected layout, so it was not changed.", ex);
        }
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
        if (s.Contains('\0')) s = s.Replace("\0", "");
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
