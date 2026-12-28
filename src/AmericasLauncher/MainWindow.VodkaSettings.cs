// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.RegularExpressions;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Vodka's Game Settings window: the output resolution (passed to vodka.exe) and the game's own graphics settings,
/// which the game keeps in 7952987A\settings.ini under its active data folder.
/// </summary>
public partial class MainWindow
{
    private static readonly (string Tag, string Label)[] VodkaResolutions =
    [
        ("default", "Default"),
        ("ultrawide", "Ultrawide (native)"),
        ("2560x1080", "2560x1080"),
        ("3440x1440", "3440x1440"),
        ("3840x1600", "3840x1600"),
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
        new("upscaler_sharpening", "Upscaler sharpening", ["default", "off", "0.1", "0.2", "0.3", "0.4", "0.5", "0.6", "0.7", "0.8", "0.9", "1"]),
        new("upscaler_sharpener", "DLSS sharpener", ["default", "rcas", "cas"]),
        new("ray_reconstruction", "Ray Reconstruction", ["default", "off", "on"]),
        new("neural_rendering", "Neural Rendering (DLSS 5)", ["default", "off", "on"]),
        new("neural_rendering_scale", "Neural Rendering resolution", ["default", "100%", "75%", "50%", "25%"]),
        new("frame_warp", "Reflex 2 Frame Warp", ["default", "off", "on"]),
        new("frame_warp_reach", "Frame Warp reach", ["default", "1.0", "1.5", "1.9", "2.5", "3.0", "4.0"]),
        new("first_person", "First-person view", ["default", "off", "on"]),
        new("first_person_fov", "First-person FOV", ["default", "70", "71", "72", "73", "74", "75", "76", "77", "78", "79", "80", "81", "82", "83", "84", "85", "86", "87", "88", "89", "90", "91", "92", "93", "94", "95", "96", "97", "98", "99", "100", "101", "102", "103", "104", "105", "106", "107", "108", "109", "110", "111", "112", "113", "114", "115", "116", "117", "118", "119", "120"]),
        new("aim_vignette", "Aim and speed vignette", ["default", "off", "on"]),
        new("dark_edges", "Dark screen edges", ["default", "off", "on"]),
        new("heat_haze", "Heat haze", ["default", "off", "on"]),
        new("scaling_mode", "Render scale (title's)", ["default", "1/1", "1/2", "2/3", "3/4", "4/5", "5/6", "7/8", "9/10", "11/12", "14/15", "29/30"]),
        new("taa", "Temporal anti-aliasing", ["default", "0", "1", "2"]),
        new("motion_blur_limit", "Motion blur limit", ["default", "4", "8", "12", "16", "24", "32"]),
        new("motion_blur_scale", "Motion blur scale", ["default", "0.25", "0.5", "0.75", "1", "1.5", "2"]),
        new("gamma", "Gamma", ["default", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25", "26", "27", "28", "29", "30"]),
        new("sync_interval", "Sync interval", ["default", "1", "2", "3", "4"]),
        new("panel_scale", "Performance overlay size", ["default", "75%", "100%", "125%", "150%", "200%"]),
    ];

    // Do not fall back to a stale settings file if the selected data folder has no settings yet.
    private string? VodkaGameSettingsPath => VodkaSettingsFile(SelectedProfile is { } s && s.Supports(RunnerCapability.VodkaSettings) ? s : null);

    private static string? ReadGameValue(string text, string key)
    {
        var m = Regex.Match(text, $@"(?m)^\s*{Regex.Escape(key)}\s*=\s*([^\r\n]*?)\s*$");
        return m.Success ? m.Groups[1].Value : null;
    }

    // A running Vodka session already holds the save lock. Outside a session, acquire
    // it before rechecking the path so an update cannot swap the folder during a write.
    private void WriteWithVodkaLease(RunnerProfile? profile, string path, Func<bool> confirmed, Action write)
    {
        bool vodka = profile?.Definition.Id == RunnerIds.Vodka;
        using var lease = vodka && !_sharedGames.ContainsKey(RunnerIds.Vodka) ? _sharedSaves.BeginPrivateMutation() : null;
        if (!confirmed()) throw new IOException("The selected Vodka settings file changed.");
        if (vodka)
        {
            if (VodkaReleaseSwap.IsPending(RunnerService.VodkaReleaseDir))
                throw new IOException("Finish the interrupted Vodka update before writing settings.");
            lease?.VerifyTarget(path);
        }
        write();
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
        Opened("vodkasettings");   // the New badge beside the button goes away once it is opened
        var profile = SelectedProfile is { } selected && selected.Supports(RunnerCapability.VodkaSettings) ? selected : RuntimeVodkaProfile();
        // The settings dialog can outlive the card that opened it. Keep the resolution
        // and log attached to the same profile as the settings file.
        var settingsKey = profile?.Definition.Id ?? RunnerIds.Vodka;
        var log = _runnerLogs.WriterFor(settingsKey);
        var redirected = RedirectedVodkaRoot(profile);
        var path = VodkaGameSettingsPath;
        if (path == null)
        {
            LocBox.Show("Could not determine the Vodka data folder. Check LARP_DATA_DIR in Launch Options.",
                "Game Settings", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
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

        if (SelectedProfile is { } vodkaProfile && vodkaProfile.Supports(RunnerCapability.VodkaSettings))
        {
            // Skip intro is the last toggle; the two budget fields follow it, and Resolution comes after them.
            AddVodkaToggles(stack, vodkaProfile);
            AddVodkaBudgetFields(stack, vodkaProfile);
        }

        // Vodka Continued lists the settings from Window mode on in two columns; the other runners keep one column.
        var twoColumns = settingsKey == RunnerIds.VodkaContinued;
        var settingsGrid = new Grid();
        if (twoColumns)
        {
            settingsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            settingsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        }
        var settingsSlot = 0;
        if (twoColumns) stack.Children.Add(settingsGrid);
        void AddSetting(UIElement element, bool full = false)
        {
            if (!twoColumns) { stack.Children.Add(element); return; }
            if (full && settingsSlot % 2 == 1) settingsSlot++;
            var row = settingsSlot / 2;
            while (settingsGrid.RowDefinitions.Count <= row)
                settingsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(element, row);
            if (full) { Grid.SetColumn(element, 0); Grid.SetColumnSpan(element, 2); settingsSlot += 2; }
            else { Grid.SetColumn(element, settingsSlot % 2); settingsSlot++; }
            settingsGrid.Children.Add(element);
        }

        // The resolution sits right after Window mode.
        void AddResolution()
        {
            var resolutionCell = new StackPanel { Margin = new Thickness(0, 0, 12, 0) };
            resolutionCell.Children.Add(Txt("Resolution", 13, "Text.Body"));
            var resolution = new ComboBox { Style = (Style)FindResource("ModernComboBox"), Margin = new Thickness(0, 4, 0, 10) };
            foreach (var (tag, label) in VodkaResolutions) resolution.Items.Add(new ComboBoxItem { Content = label, Tag = tag });
            var savedResolution = _config.Resolution.GetValueOrDefault(settingsKey, "default");
            resolution.SelectedItem = resolution.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(i => string.Equals(i.Tag as string, savedResolution, StringComparison.OrdinalIgnoreCase))
                ?? resolution.Items[0];
            resolution.SelectionChanged += (_, _) =>
            {
                if (!ready || resolution.SelectedItem is not ComboBoxItem item || item.Tag is not string value) return;
                if (_config.Resolution.GetValueOrDefault(settingsKey, "default") == value) return;
                _config.Resolution[settingsKey] = value;
                _configService.Save(_config);
                log($"Resolution: {(value == "default" ? "the game's saved setting" : value)}. It applies from the next launch.");
            };
            resolutionCell.Children.Add(resolution);
            AddSetting(resolutionCell);
        }

        // Vodka writes the same annotated settings.ini as the other larp-based runners ("; Values: ..." above each key):
        // when it does, its own options and choices are shown. The list above is kept for a file without annotations.
        // Its resolution is left out: the launcher's Resolution above is passed at launch (LARP_RESOLUTION) and wins over it.
        var annotated = CnfIni.Rows(text).Where(r => r.Setting != null && r.Key != "resolution")
            .GroupBy(r => (r.Section, r.Key)).Select(g => g.Last()).ToList();
        bool Confirmed() => string.Equals(path, VodkaGameSettingsPath, StringComparison.OrdinalIgnoreCase)
            && string.Equals(redirected, RedirectedVodkaRoot(profile), StringComparison.OrdinalIgnoreCase);
        if (annotated.Count > 0)
        {
            if (!annotated.Any(r => r.Key == "display_mode")) AddResolution();
            string? heading = null;
            foreach (var row in annotated.OrderBy(r => r.Section == "picture" ? 0 : 1))
            {
                if (row.Section != "picture" && heading == null)
                    AddSetting(Txt("Other settings", 13, "Text.Heading"), true);
                if (row.Section != "picture" && heading != row.Section)
                {
                    heading = row.Section;
                    if (row.Section == "untested")
                        AddSetting(Txt("Untested: read by the title, their effect here is not known", 12, "Text.Secondary"), true);
                }
                var setting = row.Setting!;
                var (section, key, stored) = (row.Section, row.Key, row.Value);
                bool Save(string value)
                {
                    try
                    {
                        WriteWithVodkaLease(profile, path, Confirmed, () => CnfIni.Save(path, section, key, value, stored));
                        stored = value;
                        return true;
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
                    {
                        log($"Game settings: {ex.Message}");
                        return false;
                    }
                }
                var cell = new StackPanel { Margin = new Thickness(0, 0, 12, 0) };
                cell.Children.Add(Txt(setting.Label, 13, "Text.Body"));
                if (setting.FreeForm)
                {
                    // A value of the user's own, such as a folder: typed, then applied.
                    var line = new DockPanel { Margin = new Thickness(0, 4, 0, 10), ToolTip = setting.Hint };
                    var apply = new Button { Content = "Apply", Style = (Style)FindResource("SecondaryButton"), Margin = new Thickness(6, 0, 0, 0) };
                    DockPanel.SetDock(apply, Dock.Right);
                    var field = new TextBox { Text = stored, VerticalContentAlignment = VerticalAlignment.Center };
                    apply.Click += (_, _) =>
                    {
                        var value = field.Text.Trim();
                        if (value.Length == 0) value = "default";
                        if (value != stored && !Save(value)) field.Text = stored;
                    };
                    line.Children.Add(apply);
                    line.Children.Add(field);
                    cell.Children.Add(line);
                    AddSetting(cell);
                    continue;
                }
                var box = new ComboBox { Style = (Style)FindResource("ModernComboBox"), Margin = new Thickness(0, 4, 0, 10), ToolTip = setting.Hint };
                foreach (var (value, label) in setting.Values) box.Items.Add(new ComboBoxItem { Content = label, Tag = value });
                ComboBoxItem Item(string value) => box.Items.Cast<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag == value)
                    ?? (ComboBoxItem)box.Items[box.Items.Add(new ComboBoxItem { Content = value, Tag = value })]!;
                box.SelectedItem = Item(stored);
                box.SelectionChanged += (_, _) =>
                {
                    if (!ready || box.SelectedItem is not ComboBoxItem { Tag: string value } || value == stored) return;
                    if (!Save(value)) box.SelectedItem = Item(stored);
                };
                cell.Children.Add(box);
                AddSetting(cell);
                if (key == "display_mode") AddResolution();
            }
        }
        else foreach (var setting in GameSettings)
        {
            var current = ReadGameValue(text, setting.Key) ?? "default";
            var box = new ComboBox { Style = (Style)FindResource("ModernComboBox"), Margin = new Thickness(0, 4, 0, 10) };
            foreach (var v in setting.Values) box.Items.Add(v);
            if (!setting.Values.Contains(current)) box.Items.Add(current);
            box.SelectedItem = current;
            box.SelectionChanged += (_, _) =>
            {
                if (!ready || box.SelectedItem is not string value) return;
                try { WriteWithVodkaLease(profile, path, Confirmed, () => WriteGameValue(path, setting.Key, value)); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { log($"Game settings: {ex.Message}"); }
            };
            var cell = new StackPanel { Margin = new Thickness(0, 0, 12, 0) };
            cell.Children.Add(Txt(setting.Label, 13, "Text.Body"));
            cell.Children.Add(box);
            AddSetting(cell);
            if (setting.Key == "display_mode") AddResolution();
        }

        var win = NewDialog("Game Settings", twoColumns ? 940 : 560, 620);
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), IsDefault = true, IsCancel = true };
        close.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new ScrollViewer { Content = stack, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }, close);
        win.Loaded += (_, _) => { ready = true; close.Focus(); };
        win.ShowDialog();
    }
}
