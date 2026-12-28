// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// VIctory - Bogdy's Game Settings: the rows of its own F10 menu that work on the GPUs in this PC (the same rows and
/// filters as its launcher's f10.rs), written to the game's settings.ini under %LOCALAPPDATA%\VIctoryBogdy\data\7952987A.
/// </summary>
public partial class MainWindow
{
    private enum BogdyNeed { Any, RayTracing, Radeon, Rdna, GeForce, Rtx }

    private sealed record BogdyRow(string Group, string Key, BogdyNeed Need, string[] Values);

    private static readonly string[] BogdyOffOn = ["off", "on"];
    private static readonly string[] BogdyDensity = ["25%", "50%", "75%", "100%", "125%", "150%"];
    private static readonly string[] BogdyDetail = ["0.5", "0.75", "1", "1.5", "2", "4"];
    private static readonly string[] BogdyLevels = ["low", "medium", "high", "ultra"];
    private static readonly string[] BogdyStrength = ["strong", "medium", "weak", "off"];

    // The rows of the game's menu, in the order its launcher lists them.
    private static readonly BogdyRow[] BogdyRows =
    [
        new("picture", "resolution", BogdyNeed.Any, ["1280x720", "1920x1080", "1920x1200", "2560x1080", "2560x1440", "2560x1600", "3440x1440", "3840x1600", "3840x2160", "3840x2400", "5120x1440"]),
        new("picture", "display_mode", BogdyNeed.Any, ["borderless", "windowed"]),
        new("picture", "vsync", BogdyNeed.Any, BogdyOffOn),
        new("picture", "frame_rate", BogdyNeed.Any, ["20", "30", "40", "60", "120", "unlimited"]),
        new("picture", "exposure", BogdyNeed.Any, ["-1.0", "-0.5", "-0.25", "0.0", "+0.25", "+0.5", "+1.0"]),
        new("picture", "gamma", BogdyNeed.Any, ["9", "11", "13", "15", "17", "19", "21"]),
        new("upscaling", "upscaler", BogdyNeed.Any, ["off", "fsr", "xess", "dlss"]),
        new("upscaling", "upscaler_mode", BogdyNeed.Any, ["native", "ultra quality", "quality", "balanced", "performance", "ultra performance"]),
        new("upscaling", "upscaler_sharpening", BogdyNeed.Any, ["off", "0.2", "0.4", "0.6", "0.8", "1"]),
        new("upscaling", "fsr_version", BogdyNeed.Radeon, ["4", "3.1"]),
        new("upscaling", "upscaler_sharpener", BogdyNeed.Rtx, ["rcas", "cas"]),
        new("upscaling", "ray_reconstruction", BogdyNeed.Rtx, BogdyOffOn),
        new("upscaling", "dlss_preset", BogdyNeed.Rtx, ["J", "K", "L", "M"]),
        new("latency", "antilag2", BogdyNeed.Rdna, BogdyOffOn),
        new("latency", "antilag2_max_fps", BogdyNeed.Rdna, ["off", "30", "40", "60", "90", "120", "144"]),
        new("latency", "reflex", BogdyNeed.GeForce, ["off", "on", "boost"]),
        new("performance", "fps_mode", BogdyNeed.Any, ["off", "on", "max"]),
        new("performance", "crowd_density", BogdyNeed.Any, BogdyDensity),
        new("performance", "traffic_density", BogdyNeed.Any, BogdyDensity),
        new("performance", "draw_scale", BogdyNeed.Any, ["40%", "60%", "80%", "100%", "125%", "150%"]),
        new("detail", "texture_detail", BogdyNeed.Any, ["full", "1 level down", "2 levels down"]),
        new("detail", "anisotropy", BogdyNeed.Any, ["2x", "4x", "8x", "16x"]),
        new("detail", "lod_scale", BogdyNeed.Any, BogdyDetail),
        new("rt", "ray_tracing", BogdyNeed.RayTracing, ["off", "lite", "full"]),
        new("rt", "rt_directional_shadows", BogdyNeed.RayTracing, BogdyLevels),
        new("rt", "rt_local_shadows", BogdyNeed.RayTracing, BogdyLevels),
        new("effects", "motion_blur", BogdyNeed.Any, BogdyOffOn),
        new("effects", "depth_of_field", BogdyNeed.Any, BogdyOffOn),
        new("effects", "vignette", BogdyNeed.Any, BogdyOffOn),
        new("effects", "aim_vignette", BogdyNeed.Any, BogdyOffOn),
        new("effects", "dark_edges", BogdyNeed.Any, BogdyOffOn),
        new("effects", "heat_haze", BogdyNeed.Any, BogdyOffOn),
        new("game", "first_person", BogdyNeed.Any, BogdyOffOn),
        new("game", "first_person_fov", BogdyNeed.Any, ["80", "90", "100", "110", "120"]),
        new("game", "weather_fix", BogdyNeed.Any, BogdyOffOn),
        new("other", "language", BogdyNeed.Any, ["en", "es"]),
        new("other", "discord_presence", BogdyNeed.Any, BogdyOffOn),
        new("other", "panel_scale", BogdyNeed.Any, ["75%", "100%", "125%", "150%", "200%"]),
        new("controller", "ds_triggers", BogdyNeed.Any, ["on", "off", "auto"]),
        new("controller", "ds_haptics", BogdyNeed.Any, ["auto", "on", "off"]),
        new("controller", "ds_lightbar", BogdyNeed.Any, ["blue", "red", "amber", "magenta", "white", "off"]),
        new("controller", "ds_strength_left", BogdyNeed.Any, BogdyStrength),
        new("controller", "ds_strength_right", BogdyNeed.Any, BogdyStrength),
    ];

    private static readonly Dictionary<string, string> BogdyGroupTitles = new()
    {
        ["picture"] = "Picture", ["upscaling"] = "Upscaling", ["latency"] = "Latency", ["performance"] = "Performance",
        ["detail"] = "Detail", ["rt"] = "Ray tracing", ["effects"] = "Effects", ["game"] = "Game", ["other"] = "Other",
        ["controller"] = "Controller",
    };

    /// <summary>What the PC's graphics cards can do, as far as the rows care (the same test as f10.rs's Card).</summary>
    private sealed record BogdyCards(bool Radeon, bool RadeonNotBeforeRdna, bool RadeonNotBeforeRdna2, bool Rdna4, bool GeForce, bool Rtx)
    {
        public bool Has(BogdyNeed need) => need switch
        {
            BogdyNeed.Any => true,
            BogdyNeed.RayTracing => RadeonNotBeforeRdna2 || Rtx,
            BogdyNeed.Radeon => Radeon,
            BogdyNeed.Rdna => RadeonNotBeforeRdna,
            BogdyNeed.GeForce => GeForce,
            BogdyNeed.Rtx => Rtx,
            _ => false,
        };
    }

    /// <summary>The graphics cards of this PC, read from the display adapters' driver names.</summary>
    private static BogdyCards DetectBogdyCards()
    {
        bool radeon = false, notBeforeRdna = false, notBeforeRdna2 = false, rdna4 = false, geforce = false, rtx = false;
        foreach (var name in DisplayAdapterNames())
        {
            var upper = name.ToUpperInvariant();
            if (upper.Contains("NVIDIA"))
            {
                geforce = true;
                rtx |= upper.Contains("RTX");
                continue;
            }
            if (!(upper.Contains("AMD") || upper.Contains("RADEON"))) continue;
            radeon = true;
            // "RX 6700 XT": the number after "RX " (a 3 digit one is Polaris or older, a 4 digit one RX 9000 down to 5000).
            var series = Regex.Match(upper, @"RX (\d{3,4})").Groups[1].Value;
            var four = series.Length == 4 ? series[0] : '\0';
            var oldName = upper.Contains("VEGA") || upper.Contains("RADEON VII") || upper.Contains("RADEON HD")
                || upper.Contains(" R7 ") || upper.Contains(" R9 ");
            var beforeRdna = oldName || (series.Length == 3 && (series[0] == '4' || series[0] == '5'));
            var beforeRdna2 = beforeRdna || four == '5';
            notBeforeRdna |= !beforeRdna;
            notBeforeRdna2 |= !beforeRdna2;
            rdna4 |= four == '9';
        }
        return new BogdyCards(radeon, notBeforeRdna, notBeforeRdna2, rdna4, geforce, rtx);
    }

    /// <summary>The driver names of the display adapters in the registry; empty when there are none.</summary>
    private static List<string> DisplayAdapterNames()
    {
        var names = new List<string>();
#if !AVALONIA
        try
        {
            using var classKey = Registry.LocalMachine.OpenSubKey(
                @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
            if (classKey == null) return names;
            foreach (var sub in classKey.GetSubKeyNames())
            {
                if (!Regex.IsMatch(sub, @"^\d{4}$")) continue;
                using var adapter = classKey.OpenSubKey(sub);
                if (adapter?.GetValue("DriverDesc") is string desc) names.Add(desc);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException) { }
#endif
        return names;
    }

    /// <summary>The values a row offers on this PC: a few only work on some cards (f10.rs's value_works).</summary>
    private static string[] BogdyValuesFor(BogdyRow row, BogdyCards cards) => (row.Key, row.Values) switch
    {
        ("upscaler", var values) when !cards.Rtx => values.Where(v => v != "dlss").ToArray(),
        ("fsr_version", var values) when !cards.Rdna4 => values.Where(v => v != "4").ToArray(),
        (_, var values) => values,
    };

    private static string BogdyLabel(string key) =>
        char.ToUpperInvariant(key[0]) + key[1..].Replace('_', ' ');

    private static string BogdySettingsPath() =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "VIctoryBogdy", "data", "7952987A", "settings.ini");

    private async void BogdyGameSettings_Click(object sender, RoutedEventArgs e)
    {
        if (RunnerService.BogdyNvidia)
        {
            await BogdyNvidiaGameSettingsAsync();
            return;
        }
        var path = BogdySettingsPath();
        if (!File.Exists(path))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, "");
        }
        var text = File.ReadAllText(path);
        var cards = DetectBogdyCards();
        var ready = false;

        var stack = new StackPanel { Margin = new Thickness(0, 0, 8, 0) };
        stack.Children.Add(Txt("Graphics (settings.ini)", 13, "Text.Heading"));
        stack.Children.Add(Txt("The same choices as the game's F10 menu. Changes are saved at once; the game reads them when it starts.", 12, "Text.Secondary"));

        string? group = null;
        foreach (var row in BogdyRows)
        {
            if (!cards.Has(row.Need)) continue;
            if (row.Group != group)
            {
                group = row.Group;
                stack.Children.Add(Txt(BogdyGroupTitles.GetValueOrDefault(group, group), 13, "Text.Heading"));
            }
            var current = ReadGameValue(text, row.Key);
            var values = BogdyValuesFor(row, cards);
            var box = new ComboBox { Style = (Style)FindResource("ModernComboBox"), Margin = new Thickness(0, 4, 0, 10) };
            foreach (var v in values) box.Items.Add(v);
            if (current != null && !values.Contains(current)) box.Items.Add(current);
            box.SelectedItem = current;
            var key = row.Key;
            box.SelectionChanged += (_, _) =>
            {
                if (!ready || box.SelectedItem is not string value) return;
                try { WriteGameValue(path, key, value); }
                catch (IOException ex) { BogdyLog($"Game settings: {ex.Message}"); }
            };
            stack.Children.Add(Txt(BogdyLabel(row.Key), 13, "Text.Body"));
            stack.Children.Add(box);
        }

        var win = NewDialog("Game Settings", 560, 620);
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), IsDefault = true, IsCancel = true };
        close.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new ScrollViewer { Content = stack, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }, close);
        win.Loaded += (_, _) => { ready = true; close.Focus(); };
        win.ShowDialog();
    }
}
