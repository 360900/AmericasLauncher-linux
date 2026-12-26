using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Tequila's Game Settings: the GameSetup options (the game folder stays on Settings).</summary>
public partial class MainWindow
{
    private void TequilaGameSettings_Click(object sender, RoutedEventArgs e) => ShowTequilaGameSettings();

    private void TequilaRuntime_Click(object sender, RoutedEventArgs e) => ShowTequilaRuntimeDialog();

    private static readonly string[] TequilaLeftIds =
    {
        "resolution", "upscaler", "upscaler_mode", "fsr_version", "frame_generation", "frame_generator",
        "reflex", "frame_rate", "motion_blur", "panel_corner", "panel_opacity",
    };

    private static readonly string[] TequilaRightIds =
    {
        "card_budget", "console", "texture_detail", "stream_budget", "kept_mips_mb",
        "shadows", "global_illumination_quality", "controls", "pipeline_hold", "cpu_cores", "recording_threads",
    };

    // Locked while safeguards are on; "Disable safeguards" opens them.
    private static readonly string[] TequilaLockedIds = { "card_budget", "console", "texture_detail", "stream_budget", "kept_mips_mb" };

    private void ShowTequilaGameSettings()
    {
        var values = TequilaSettings.LoadValues();
        var options = TequilaSettings.ReadIni(TequilaSettings.OptionsPath);
        var byId = TequilaSettings.Fields.ToDictionary(f => f.Id, StringComparer.OrdinalIgnoreCase);
        var combos = new Dictionary<string, ComboBox>(StringComparer.OrdinalIgnoreCase);

        ComboBox MakeCombo(TequilaField field, double width)
        {
            var combo = new ComboBox
            {
                ItemsSource = field.Choices.Select(c => c.Label).ToList(),
                SelectedIndex = Math.Max(0, Array.FindIndex(field.Choices, c => c.Value == values[field.Id])),
                Width = width,
            };
            combos[field.Id] = combo;
            return combo;
        }

        UIElement Row(TequilaField field)
        {
            var row = new Grid { Margin = new Thickness(0, 4, 0, 4) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.Children.Add(new TextBlock
            {
                Text = field.Label, FontSize = 13, VerticalAlignment = VerticalAlignment.Center,
                Foreground = ThemeBrushes.Get("Text.Body"), TextWrapping = TextWrapping.Wrap,
            });
            var combo = MakeCombo(field, 250);
            combo.HorizontalAlignment = HorizontalAlignment.Left;
            Grid.SetColumn(combo, 1);
            row.Children.Add(combo);
            return row;
        }

        TextBlock Header(string text) => new()
        {
            Text = text, FontSize = 14, FontWeight = FontWeights.SemiBold,
            Foreground = ThemeBrushes.Get("Text.Heading"), Margin = new Thickness(0, 0, 0, 8),
        };

        var left = new StackPanel { Margin = new Thickness(0, 0, 20, 0) };
        left.Children.Add(Header("Display, Upscaling & HUD Overlay"));
        foreach (var id in TequilaLeftIds) left.Children.Add(Row(byId[id]));

        var right = new StackPanel();
        right.Children.Add(Header("Advanced Memory Limits"));
        foreach (var id in TequilaRightIds) right.Children.Add(Row(byId[id]));

        var columns = new Grid { Margin = new Thickness(0, 16, 0, 0) };
        columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(right, 1);
        columns.Children.Add(left);
        columns.Children.Add(right);

        // RAM and VRAM tiers sit at the top, beside the 4K output test, as in GameSetup.
        var ram = byId["ram_tier"];
        var vram = byId["vram_tier"];
        var fourK = new CheckBox
        {
            Content = "4K Output Test (fixed 4K, memory caps kept)",
            IsChecked = string.Equals(options.GetValueOrDefault("four_k_output_test"), "on", StringComparison.OrdinalIgnoreCase),
            Margin = new Thickness(28, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center,
        };
        var top = new StackPanel { Orientation = Orientation.Horizontal };
        top.Children.Add(new TextBlock { Text = "RAM:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0), Foreground = ThemeBrushes.Get("Text.Body") });
        top.Children.Add(MakeCombo(ram, 200));
        top.Children.Add(new TextBlock { Text = "VRAM:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(24, 0, 8, 0), Foreground = ThemeBrushes.Get("Text.Body") });
        top.Children.Add(MakeCombo(vram, 200));
        top.Children.Add(fourK);

        var safeguards = new CheckBox
        {
            Content = "Disable safeguards (unlock all)",
            IsChecked = options.GetValueOrDefault("safeguards") == "off",
            Margin = new Thickness(0, 16, 0, 0),
        };
        void ApplyLock()
        {
            bool unlocked = safeguards.IsChecked == true;
            foreach (var id in TequilaLockedIds) combos[id].IsEnabled = unlocked;
        }
#if AVALONIA
        safeguards.IsCheckedChanged += (_, _) => ApplyLock();
#else
        safeguards.Checked += (_, _) => ApplyLock();
        safeguards.Unchecked += (_, _) => ApplyLock();
#endif
        ApplyLock();

        // Detected hardware, as GameSetup shows it, and the budget for the chosen RAM/VRAM tiers.
        var hw = HardwareDetect.Current;
        var hardwareText = new TextBlock
        {
            FontSize = 11, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Right,
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom,
            MaxWidth = 560, Margin = new Thickness(0, 14, 0, 0),
            Foreground = ThemeBrushes.Get("Text.Muted"),
        };
        string ChosenValue(string id) => byId[id].Choices[combos[id].SelectedIndex].Value;
        void RefreshHardware()
        {
            var budget = TequilaPlan.Derive(TequilaPlan.CapsFrom(hw), ChosenValue("ram_tier"), ChosenValue("vram_tier"));
            static string Mb(long v) => v == 0 ? "auto" : $"{v} MB";
            var lines = new List<string> { hw.SummaryLine, hw.CpuLine, hw.AdviceLine };
            if (hw.WarningLine != null) lines.Add(hw.WarningLine);
            lines.Add($"Budget for RAM {ChosenValue("ram_tier")} / VRAM {ChosenValue("vram_tier")}: card {Mb(budget.CardBudgetMb)}, "
                + $"stream {Mb(budget.StreamBudgetMb)}, RAM {Mb(budget.RamBudgetMb)}, kept mips {Mb(budget.KeptMipsMb)}, "
                + $"max {budget.MaxResolution}, upscaler {budget.UpscalerMode}, console {budget.Console}");
            hardwareText.Text = string.Join("\n", lines);
        }
        combos["ram_tier"].SelectionChanged += (_, _) => RefreshHardware();
        combos["vram_tier"].SelectionChanged += (_, _) => RefreshHardware();
        RefreshHardware();

        var status = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap, FontSize = 12, Margin = new Thickness(0, 12, 0, 0),
            Foreground = ThemeBrushes.Get("Text.Muted"),
            Text = "Changes apply the next time the game starts.",
        };
        var save = new Button { Content = "Save", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 6, 18, 7), Margin = new Thickness(0, 14, 10, 0), IsDefault = true };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 6, 18, 7), Margin = new Thickness(0, 14, 0, 0), IsCancel = true };
        var heap = new Button { Content = "Set NVIDIA 2 GB Heap", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 6, 18, 7), Margin = new Thickness(0, 14, 10, 0) };
        heap.Click += async (_, _) =>
        {
            // Same as GameSetup.exe: tequila.exe nv-profile with administrator permission (UAC).
            var tequilaExe = Path.Combine(TequilaService.BinDir, "tequila.exe");
            if (!File.Exists(tequilaExe))
            {
                status.Text = "tequila.exe not found at " + tequilaExe;
                LocBox.Show(status.Text, "NVIDIA shader heap", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            status.Text = "Waiting for administrator permission...";
            const string exeName = "game_scarlett_master.exe";
            int? exitCode;
            try
            {
                // Hidden window: tequila.exe is a console tool, and a visible one closes before its output can be read.
                var elevated = new System.Diagnostics.ProcessStartInfo(tequilaExe, $"nv-profile --mb 2048 --exe \"{exeName}\"")
                {
                    UseShellExecute = true,
                    Verb = "runas",
                    WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden,
                };
                using var proc = System.Diagnostics.Process.Start(elevated);
                if (proc == null) throw new InvalidOperationException("tequila.exe could not be started.");
                await Task.Run(() => proc.WaitForExit(30000));
                exitCode = proc.HasExited ? proc.ExitCode : null;
            }
            catch (System.ComponentModel.Win32Exception)
            {
                status.Text = "UAC elevation was cancelled or failed.";
                LocBox.Show(status.Text, "NVIDIA shader heap", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Read the value back without administrator rights, so a silent failure is visible.
            int? heapMb = null;
            try
            {
                var check = new System.Diagnostics.ProcessStartInfo(tequilaExe, $"nv-profile --exe \"{exeName}\"")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };
                using var proc = System.Diagnostics.Process.Start(check);
                if (proc != null)
                {
                    var stdout = proc.StandardOutput.ReadToEndAsync();
                    var stderr = proc.StandardError.ReadToEndAsync();
                    var finished = await Task.Run(() => proc.WaitForExit(15000));
                    if (!finished) { try { proc.Kill(true); } catch (InvalidOperationException) { } }
                    var text = await stdout + "\n" + await stderr;
                    var m = System.Text.RegularExpressions.Regex.Match(text, @"shader heap (\d+) MiB");
                    if (finished && m.Success) heapMb = int.Parse(m.Groups[1].Value);
                }
            }
            catch (System.ComponentModel.Win32Exception) { }

            if (heapMb >= 2048)
            {
                status.Text = $"The NVIDIA shader heap is set to {heapMb} MB. Start the game again for it to apply.";
            }
            else
            {
                status.Text = $"The shader heap was not set (exit code {exitCode?.ToString() ?? "unknown"}, heap {(heapMb is int h ? h + " MB" : "unknown")}). Accept the administrator prompt and try again.";
                LocBox.Show(status.Text, "NVIDIA shader heap", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        };
        var window = new Window
        {
            Title = "Tequila game settings",
            Owner = this,
            Width = 1000,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = ThemeBrushes.Get("Surface.Card"),
        };
        ThemeService.ApplyWindowTheme(window);

        save.Click += (_, _) =>
        {
            var chosen = TequilaSettings.Fields.ToDictionary(
                f => f.Id, f => f.Choices[combos[f.Id].SelectedIndex].Value, StringComparer.OrdinalIgnoreCase);
            bool safeguardsOn = safeguards.IsChecked != true;
            if (safeguardsOn)
            {
                // GameSetup's automatic values for the locked limits.
                chosen["card_budget"] = "default";
                chosen["console"] = "default";
                chosen["texture_detail"] = "full";
                chosen["stream_budget"] = "default";
                chosen["kept_mips_mb"] = "default";
            }
            try
            {
                TequilaSettings.Save(chosen, safeguardsOn, fourK: fourK.IsChecked == true);
                status.Text = "Saved. The new settings apply the next time the game starts.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                status.Text = "Could not save: " + ex.Message;
            }
        };
        close.Click += (_, _) => window.Close();

        // Buttons bottom-left, hardware information bottom-right.
        var buttonRow = new Grid();
        buttonRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttonRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        buttonRow.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Bottom, Children = { save, heap, close } });
        Grid.SetColumn(hardwareText, 1);
        buttonRow.Children.Add(hardwareText);

        window.Content = new ScrollViewer
        {
            MaxHeight = 800,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new StackPanel
            {
                Margin = new Thickness(20),
                Children =
                {
                    top, columns, safeguards, status,
                    buttonRow,
                },
            },
        };
        window.ShowDialog();
    }
}
