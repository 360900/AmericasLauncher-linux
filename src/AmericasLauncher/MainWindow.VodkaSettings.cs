// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.RegularExpressions;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Vodka's Game Settings window: the output resolution (passed to vodka.exe) and the game's own graphics settings,
/// which the game keeps in %LOCALAPPDATA%\larp\data\7952987A\settings.ini. The game creates that file when it first runs.
/// </summary>
public partial class MainWindow
{
    private static readonly (string Tag, string Label)[] VodkaResolutions =
    [
        ("default", "Default"),
        ("ultrawide", "Ultrawide (native)"),
        ("3840x2160", "3840x2160"),
        ("2560x1440", "2560x1440"),
        ("1920x1080", "1920x1080"),
        ("1664x936", "1664x936"),
        ("1280x720", "1280x720"),
        ("3840x2400", "3840x2400"),
        ("2560x1600", "2560x1600"),
        ("1920x1200", "1920x1200"),
        ("1680x1050", "1680x1050"),
        ("1280x800", "1280x800"),
    ];

    private sealed record GameSetting(string Key, string Label, string[] Values);

    // The keys and values of settings.ini's [picture] section (the values are the file's own words).
    private static readonly GameSetting[] GameSettings =
    [
        new("display_mode", "Window mode", ["default", "borderless", "windowed"]),
        new("upscaler", "Upscaler", ["default", "off", "dlss", "fsr", "xess"]),
        new("upscaler_mode", "Upscaler mode", ["default", "native", "ultra quality", "quality", "balanced", "performance", "ultra performance"]),
        new("frame_generation", "Frame generation", ["default", "off", "2x", "3x", "4x"]),
        new("frame_generator", "Frame generator", ["default", "dlss", "fsr", "xess"]),
        new("frame_rate", "Frame-rate cap", ["default", "20", "30", "40", "60"]),
        new("hdr", "HDR10", ["default", "off", "on"]),
        new("reflex", "NVIDIA Reflex", ["default", "off", "on", "boost"]),
        new("texture_detail", "Texture detail", ["default", "full", "1 level down", "2 levels down"]),
        new("draw_scale", "Draw distance", ["default", "20%", "30%", "40%", "50%", "60%", "70%", "80%", "90%", "100%", "125%", "150%"]),
        new("crowd_density", "Crowd density", ["default", "0%", "10%", "25%", "40%", "50%", "65%", "75%", "85%", "100%", "125%", "150%"]),
        new("traffic_density", "Traffic density", ["default", "0%", "10%", "25%", "40%", "50%", "65%", "75%", "85%", "100%", "125%", "150%"]),
        new("motion_blur", "Motion blur", ["default", "off", "on"]),
        new("depth_of_field", "Depth of field", ["default", "off", "on"]),
        new("vignette", "Vignette", ["default", "off", "on"]),
    ];

    // On Linux the game's data is in the Proton prefix, or wherever Vodka's data folder was moved (VodkaDataHome).
    private string VodkaGameSettingsPath => Path.Combine(
        (OperatingSystem.IsLinux() ? VodkaDataHome() : null) ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "larp", "data"),
        "7952987A", "settings.ini");

    private static string? ReadGameValue(string text, string key)
    {
        var m = Regex.Match(text, $@"(?m)^\s*{Regex.Escape(key)}\s*=\s*([^\r\n]*?)\s*$");
        return m.Success ? m.Groups[1].Value : null;
    }

    /// <summary>Changes one key's value and keeps the file's comments and other lines.</summary>
    private static void WriteGameValue(string path, string key, string value)
    {
        var text = File.ReadAllText(path);
        var pattern = $@"(?m)^(\s*{Regex.Escape(key)}\s*=\s*)[^\r\n]*";
        var updated = Regex.IsMatch(text, pattern)
            ? Regex.Replace(text, pattern, m => m.Groups[1].Value + value)
            : text + Environment.NewLine + key + " = " + value + Environment.NewLine;
        if (updated != text) File.WriteAllText(path, updated);
    }

    private void VodkaGameSettings_Click(object sender, RoutedEventArgs e)
    {
        var path = VodkaGameSettingsPath;
        if (!File.Exists(path))
        {
            LocBox.Show(
                "The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again.",
                "Game Settings", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var text = File.ReadAllText(path);
        var ready = false;

        var stack = new StackPanel { Margin = new Thickness(0, 0, 8, 0) };
        stack.Children.Add(Txt("Graphics (settings.ini)", 13, "Text.Heading"));
        stack.Children.Add(Txt("Changes are saved at once. The game reads most of them while it runs.", 12, "Text.Secondary"));

        // The resolution sits right after Window mode.
        void AddResolution()
        {
            stack.Children.Add(Txt("Resolution", 13, "Text.Body"));
            var resolution = new ComboBox { Style = (Style)FindResource("ModernComboBox"), Margin = new Thickness(0, 4, 0, 10) };
            foreach (var (tag, label) in VodkaResolutions) resolution.Items.Add(new ComboBoxItem { Content = label, Tag = tag });
            var savedResolution = _config.Resolution.GetValueOrDefault("vodka", "default");
            resolution.SelectedItem = resolution.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(i => string.Equals(i.Tag as string, savedResolution, StringComparison.OrdinalIgnoreCase))
                ?? resolution.Items[0];
            resolution.SelectionChanged += (_, _) =>
            {
                if (!ready || resolution.SelectedItem is not ComboBoxItem item || item.Tag is not string value) return;
                if (_config.Resolution.GetValueOrDefault("vodka", "default") == value) return;
                _config.Resolution["vodka"] = value;
                _configService.Save(_config);
                Log($"Vodka resolution: {(value == "default" ? "the game's saved setting" : value)}. It applies from the next launch.");
            };
            stack.Children.Add(resolution);
        }

        foreach (var setting in GameSettings)
        {
            var current = ReadGameValue(text, setting.Key) ?? "default";
            var box = new ComboBox { Style = (Style)FindResource("ModernComboBox"), Margin = new Thickness(0, 4, 0, 10) };
            foreach (var v in setting.Values) box.Items.Add(v);
            if (!setting.Values.Contains(current)) box.Items.Add(current);
            box.SelectedItem = current;
            box.SelectionChanged += (_, _) =>
            {
                if (!ready || box.SelectedItem is not string value) return;
                try { WriteGameValue(path, setting.Key, value); }
                catch (IOException ex) { Log($"Game settings: {ex.Message}"); }
            };
            stack.Children.Add(Txt(setting.Label, 13, "Text.Body"));
            stack.Children.Add(box);
            if (setting.Key == "display_mode") AddResolution();
        }

        var win = NewDialog("Game Settings", 560, 620);
        win.SizeToContent = SizeToContent.Height;
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), IsDefault = true, IsCancel = true };
        close.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new UIElement[]
        {
            new ScrollViewer { Content = stack, MaxHeight = 520, VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
        }, close);
        win.Loaded += (_, _) => { ready = true; close.Focus(); };
        win.ShowDialog();
    }
}
