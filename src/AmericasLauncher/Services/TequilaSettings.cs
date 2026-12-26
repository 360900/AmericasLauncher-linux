using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AmericasLauncher.Services;

public sealed record TequilaChoice(string Value, string Label);

/// <summary>One setting of GameSetup (game folder not included). Id is the key the value is stored under in this file.</summary>
public sealed record TequilaField(string Id, string Label, TequilaChoice[] Choices);

/// <summary>
/// The GameSetup settings of Tequila, written the way GameSetup writes them: runner\options.ini and
/// runner\data\7952987A\settings.ini. launch.exe reads both at each start.
/// </summary>
public static class TequilaSettings
{
    public static string OptionsPath => Path.Combine(TequilaService.RunnerDir, "options.ini");
    public static string SettingsPath => Path.Combine(TequilaService.RunnerDir, "data", "7952987A", "settings.ini");

    // Keys that live in settings.ini; every other key here is in options.ini.
    private static readonly HashSet<string> SettingsKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "resolution", "upscaler", "upscaler_mode", "frame_generation", "reflex", "frame_rate", "motion_blur",
        "texture_detail", "global_illumination_quality",
    };

    private static TequilaChoice[] Ch(params (string V, string L)[] items) =>
        items.Select(i => new TequilaChoice(i.V, i.L)).ToArray();

    public static readonly TequilaField[] Fields =
    {
        new("ram_tier", "RAM", Ch(
            ("8gb", "8-12 GB RAM (<16 GB)"), ("16gb", "16 GB RAM"), ("24gb", "24 GB RAM"), ("32gb+", "32 GB+ RAM"))),
        new("vram_tier", "VRAM", Ch(
            ("6gb", "6 GB VRAM"), ("8gb", "8 GB VRAM"), ("12gb", "10-12 GB VRAM"), ("16gb+", "16 GB+ VRAM"), ("uma-auto", "UMA Auto (Unified)"))),
        new("resolution", "Resolution", Ch(
            ("3840x2160", "3840 x 2160 (4K UHD)"), ("3440x1440", "3440 x 1440 (Ultrawide QHD)"), ("2560x1440", "2560 x 1440 (1440p QHD)"),
            ("1920x1080", "1920 x 1080 (1080p FHD)"), ("1664x936", "1664 x 936 (936p Series S)"), ("1280x720", "1280 x 720 (720p HD)"))),
        new("upscaler", "Upscaler", Ch(
            ("dlss", "NVIDIA DLSS (RTX GPUs)"), ("fsr", "AMD FSR Upscaling (All GPUs)"), ("xess", "Intel XeSS Upscaling (All GPUs)"), ("off", "Off (Title Built-In Upscaler)"))),
        new("upscaler_mode", "Upscaler Mode", Ch(
            ("native", "Native AA (100%)"), ("ultra quality", "Ultra Quality (77%)"), ("quality", "Quality (67%)"),
            ("balanced", "Balanced (58%)"), ("performance", "Performance (50%)"), ("ultra performance", "Ultra Performance (33%)"))),
        new("fsr_version", "FSR Version", Ch(
            ("default", "Auto (FSR 3.1.6 on RDNA 2/3/3.5; FSR 4 on RX 9000)"), ("3.1.6", "FSR 3.1.6"), ("4-int8", "FSR 4 INT8 (RDNA 2 / 3 / 3.5)"), ("4", "FSR 4 FP8 (RX 9000 / RDNA 4)"))),
        new("frame_generation", "Frame Gen", Ch(
            ("off", "Off (Lowest Latency / Native VRR)"), ("2x", "2x Frame Generation"), ("3x", "3x Multi-Frame Gen (RTX 50 / XeSS)"), ("4x", "4x Multi-Frame Gen (RTX 50 / XeSS)"))),
        new("frame_generator", "Frame Generator", Ch(
            ("auto", "Auto (DLSS-G RTX 40/50, else FSR)"), ("dlss", "NVIDIA DLSS-G (RTX 40 / 50)"), ("fsr", "AMD FSR 3.1 FG (All GPUs)"), ("xess", "Intel XeSS FG (runner\\bin\\xess)"))),
        new("reflex", "Low Latency", Ch(
            ("off", "Off (Default)"), ("on", "NVIDIA Reflex On"), ("boost", "NVIDIA Reflex + Boost"))),
        new("frame_rate", "FPS Cap", Ch(
            ("60", "60 FPS"), ("40", "40 FPS"), ("30", "30 FPS (Console Lock)"), ("default", "Default"))),
        new("motion_blur", "Motion Blur", Ch(
            ("default", "Default (Native Series X On)"), ("off", "Off (Crisp)"), ("on", "On"))),
        new("panel_corner", "HUD Position", Ch(
            ("top-left", "Top Left"), ("top-center", "Top Center"), ("top-right", "Top Right"), ("left-center", "Left Centered"),
            ("right-center", "Right Centered"), ("bottom-left", "Bottom Left"), ("bottom-center", "Bottom Center"), ("bottom-right", "Bottom Right"))),
        new("panel_opacity", "HUD Opacity", Ch(
            ("75", "75% (Glass Default)"), ("0", "0% (Clear)"), ("25", "25%"), ("50", "50%"), ("85", "85%"), ("100", "100% (Opaque)"))),
        new("console", "Console Mode", Ch(
            ("default", "Auto (Series S <=6 GB / Series X >=8 GB)"), ("series-x", "Xbox Series X (High Fidelity)"), ("series-s", "Xbox Series S (6 GB Low-VRAM Saver)"))),
        new("card_budget", "VRAM / UMA Limit", Ch(
            ("uma-auto", "UMA Auto (Full Unified - BIOS Auto)"), ("default", "GPU Default (Uncapped)"), ("6144", "6 GB Strict"),
            ("8192", "8 GB Strict"), ("12288", "12 GB Strict"), ("16384", "16 GB Strict"))),
        new("texture_detail", "Texture Detail", Ch(
            ("full", "Full Resolution (Lossless Series X)"), ("1 level down", "Medium - 1 Level Down (6 GB Saver)"), ("2 levels down", "Low - 2 Levels Down (Max Saver)"))),
        new("stream_budget", "Stream Budget", Ch(
            ("default", "Auto (Scale by UMA / GPU Memory)"), ("2400", "2400 MB (6 GB Strict Preset)"), ("2600", "2600 MB (8 GB Balanced Preset)"),
            ("2800", "2800 MB (8 GB Quality Preset)"), ("4200", "4200 MB (12 GB Strict Preset)"), ("5400", "5400 MB (16 GB Strict Preset)"), ("6236", "6236 MB (Full Series X)"))),
        new("kept_mips_mb", "Kept Mip Cache", Ch(
            ("default", "Auto (128..2048 MB by UMA / GPU Memory)"), ("128", "128 MB"), ("256", "256 MB"), ("512", "512 MB"),
            ("1024", "1024 MB"), ("1536", "1536 MB"), ("2048", "2048 MB"))),
        new("shadows", "Shadow Quality", Ch(
            ("default", "High (Native Xbox Series X)"), ("medium", "Medium (8-12 GB Balanced)"), ("low", "Low (6 GB VRAM Saver)"))),
        new("global_illumination_quality", "Global Illum.", Ch(
            ("medium", "Medium (Native Xbox Series X)"), ("high", "High (Above Series X - 16 GB+)"))),
        new("controls", "Input Mode", Ch(
            ("default", "Auto (KB+M & Controller Switch)"), ("mnk", "Keyboard & Mouse Only"), ("pad", "Controller Only"))),
        new("pipeline_hold", "Shader Startup", Ch(
            ("all", "Preload All Shaders (Zero Hitch)"), ("drawn", "Preload Drawn Only (Faster Boot)"))),
        new("cpu_cores", "CPU Affinity", Ch(
            ("fast", "Fast (Auto Best Cores)"), ("all", "All Cores"), ("pcores", "P-Cores Only (Intel Hybrid)"),
            ("ccd0", "CCD0 Only (Ryzen Dual-CCD / X3D)"), ("ccd1", "CCD1 Only (Ryzen Dual-CCD)"))),
        new("recording_threads", "Rec. Threads", Ch(
            ("default", "Default (8T-SQ)"), ("5", "5 Threads"), ("6", "6 Threads"), ("7", "7 Threads"), ("8", "8 Threads"))),
    };

    /// <summary>Reads the key-value lines of an ini file. Comments and blank lines are skipped.</summary>
    public static Dictionary<string, string> ReadIni(string path)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(path)) return values;
        foreach (var raw in File.ReadAllLines(path))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] == ';' || line[0] == '#') continue;
            int eq = line.IndexOf('=');
            if (eq <= 0) continue;
            values[line[..eq].Trim()] = line[(eq + 1)..].Trim();
        }
        return values;
    }

    /// <summary>Changes the keys that are listed, keeps every other line, and adds the keys that are missing.</summary>
    public static void Upsert(string path, IReadOnlyDictionary<string, string> updates)
    {
        var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : new List<string>();
        var pending = new Dictionary<string, string>(updates, StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < lines.Count; i++)
        {
            var t = lines[i].Trim();
            if (t.Length == 0 || t[0] == ';' || t[0] == '#') continue;
            int eq = t.IndexOf('=');
            if (eq <= 0) continue;
            var key = t[..eq].Trim();
            if (pending.Remove(key, out var value)) lines[i] = $"{key} = {value}";
        }
        foreach (var kv in pending) lines.Add($"{kv.Key} = {kv.Value}");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, string.Join("\r\n", lines) + "\r\n");
    }

    /// <summary>The current values, one per field. A missing or unknown value shows the first choice.</summary>
    public static Dictionary<string, string> LoadValues()
    {
        var opts = ReadIni(OptionsPath);
        var sets = ReadIni(SettingsPath);
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in Fields)
        {
            var stored = f.Id switch
            {
                "card_budget" => opts.GetValueOrDefault("uma_mode") == "on" ? "uma-auto" : opts.GetValueOrDefault("card_budget"),
                "frame_generator" => sets.GetValueOrDefault("frame_generator") switch
                {
                    "dlss" => "dlss",
                    "fsr" => opts.GetValueOrDefault("xess_fg") is { } x && x != "off" ? "xess" : "fsr",
                    _ => "auto",
                },
                "shadows" => sets.GetValueOrDefault("directional_shadow_quality"),
                _ => SettingsKeys.Contains(f.Id) ? sets.GetValueOrDefault(f.Id) : opts.GetValueOrDefault(f.Id),
            };
            values[f.Id] = stored != null && f.Choices.Any(c => c.Value == stored) ? stored : f.Choices[0].Value;
        }
        return values;
    }

    /// <summary>The two files' keys for the chosen values, as GameSetup writes them.</summary>
    public static (Dictionary<string, string> Options, Dictionary<string, string> Settings) Build(
        IReadOnlyDictionary<string, string> v, bool safeguardsOn, bool fourK)
    {
        var settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["resolution"] = v["resolution"],
            ["upscaler"] = v["upscaler"],
            ["upscaler_mode"] = v["upscaler_mode"],
            ["frame_generation"] = v["frame_generation"],
            ["reflex"] = v["reflex"],
            ["frame_rate"] = v["frame_rate"],
            ["motion_blur"] = v["motion_blur"],
            ["texture_detail"] = v["texture_detail"],
            ["directional_shadow_quality"] = v["shadows"],
            ["local_shadow_quality"] = v["shadows"],
            ["global_illumination_quality"] = v["global_illumination_quality"],
            ["antilag2"] = "off",
        };

        // "Intel XeSS FG" runs through FSR's frame generation path; its multiplier goes to options.ini.
        string xessFg = "off";
        switch (v["frame_generator"])
        {
            case "xess":
                settings["frame_generator"] = "fsr";
                xessFg = v["frame_generation"] switch { "2x" => "2", "3x" => "3", "4x" => "4", _ => "off" };
                break;
            case "dlss":
                settings["frame_generator"] = "dlss";
                break;
            case "fsr":
                settings["frame_generator"] = "fsr";
                break;
            // auto: GameSetup leaves frame_generator out, so the game chooses.
        }

        var (um, cb, rb, al, dc, pd) = v["card_budget"] switch
        {
            "uma-auto" => ("on", "default", "default", "default", "default", "default"),
            "6144" => ("off", "6144", "12288", "on", "2048", "on"),
            "8192" => ("off", "8192", "16384", "off", "4096", "on"),
            "12288" => ("off", "12288", "16384", "off", "8192", "on"),
            "16384" => ("off", "16384", "32768", "off", "16384", "default"),
            _ => ("default", "default", "default", "default", "default", "default"),
        };

        var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["configured"] = "1",
            ["safeguards"] = safeguardsOn ? "on" : "off",
            ["four_k_output_test"] = fourK ? "on" : "off",
            ["console"] = v["console"],
            ["uma_mode"] = um,
            ["card_budget"] = cb,
            ["ram_budget"] = rb,
            ["fsr_version"] = v["fsr_version"],
            ["xess_fg"] = xessFg,
            ["stream_budget"] = v["stream_budget"],
            ["kept_mips_mb"] = v["kept_mips_mb"],
            ["alias_share"] = al,
            ["drawn_cap"] = dc,
            ["purge_dxil"] = pd,
            ["controls"] = v["controls"],
            ["pipeline_hold"] = v["pipeline_hold"],
            ["panel_corner"] = v["panel_corner"],
            ["panel_opacity"] = v["panel_opacity"],
            ["cpu_cores"] = v["cpu_cores"],
            ["recording_threads"] = v["recording_threads"],
            ["fg_proxy"] = "off",
            ["ram_tier"] = v["ram_tier"],
            ["vram_tier"] = v["vram_tier"],
        };
        return (options, settings);
    }

    /// <summary>Writes both files. The new values apply the next time the game starts.</summary>
    public static void Save(IReadOnlyDictionary<string, string> chosen, bool safeguardsOn, bool fourK)
    {
        var (options, settings) = Build(chosen, safeguardsOn, fourK);
        Upsert(OptionsPath, options);
        Upsert(SettingsPath, settings);
    }
}
