using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AmericasLauncher.Services;

public sealed record TequilaField(string Id, string Label, string[] Choices);

/// <summary>
/// The graphics options of data\7952987A\settings.ini, which tequila.exe, its in-game menu and its own launcher share.
/// "default" leaves the choice to the game, and is stored by removing the key.
/// </summary>
public static class TequilaSettings
{
    public const string Default = "default";

    public static string SettingsPath => Path.Combine(TequilaService.DataDir, "7952987A", "settings.ini");

    private static readonly string[] Switch = { Default, "on", "off" };

    public static readonly TequilaField[] Fields =
    {
        new("upscaler", "Upscaler", new[] { Default, "dlss", "fsr", "xess", "off" }),
        new("upscaler_mode", "Upscaler mode", new[] { Default, "native", "ultra quality", "quality", "balanced", "performance", "ultra performance" }),
        new("ray_reconstruction", "Ray Reconstruction", Switch),
        new("beer_rr", "Max Ray Tracing", Switch),
        new("frame_generation", "Frame generation", new[] { Default, "off", "2x", "3x", "4x" }),
        new("frame_generator", "Frame generator", new[] { Default, "dlss", "fsr", "xess" }),
        new("frame_rate", "Frame-rate cap", new[] { Default, "20", "30", "40", "60", "80", "100", "120", "144", "240" }),
        new("reflex", "NVIDIA Reflex", new[] { Default, "off", "on", "boost" }),
        new("display_mode", "Window mode", new[] { Default, "borderless", "windowed" }),
        new("hdr", "HDR10", Switch),
        new("motion_blur", "Motion blur", Switch),
        new("first_person", "First-person view", Switch),
    };

    /// <summary>Resolution is set when the game starts, so it is kept with the launch options, not in settings.ini.</summary>
    public static readonly string[] Resolutions =
    {
        Default, "5120x2160", "5120x1440", "3840x2400", "3840x2160", "3840x1600", "3840x1080", "3440x1440", "2880x1920",
        "2880x1800", "2560x1600", "2560x1440", "2560x1080", "2160x1440", "1920x1200", "1920x1080", "1920x800", "1680x1050",
        "1664x936", "1600x1200", "1600x900", "1440x1080", "1440x900", "1280x960", "1280x800", "1280x720",
    };

    private static string? KeyOf(string line)
    {
        var t = line.Trim();
        if (t.Length == 0 || t[0] is ';' or '#' or '[') return null;
        int eq = t.IndexOf('=');
        return eq <= 0 ? null : t[..eq].Trim();
    }

    /// <summary>The values in the file, lower case. The last line of a key wins.</summary>
    public static Dictionary<string, string> Load()
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(SettingsPath)) return values;
        foreach (var line in File.ReadAllLines(SettingsPath))
        {
            if (KeyOf(line) is not { } key) continue;
            var value = line[(line.IndexOf('=') + 1)..].Split(';', '#')[0].Trim();
            values[key] = value.ToLowerInvariant();
        }
        return values;
    }

    /// <summary>Writes the listed keys and keeps every other line.</summary>
    public static void Save(IReadOnlyDictionary<string, string> changes)
    {
        var lines = File.Exists(SettingsPath) ? File.ReadAllLines(SettingsPath).ToList() : new List<string>();
        foreach (var (key, value) in changes)
        {
            lines.RemoveAll(line => string.Equals(KeyOf(line), key, StringComparison.OrdinalIgnoreCase));
            if (value != Default) lines.Add($"{key} = {value}");
        }
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
        File.WriteAllText(SettingsPath, string.Join("\r\n", lines) + "\r\n");
    }
}
