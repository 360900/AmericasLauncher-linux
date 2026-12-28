using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Tequila's Game Settings: the start options AL passes to tequila.exe, and the graphics options of settings.ini.</summary>
public partial class MainWindow
{
    private void TequilaGameSettings_Click(object sender, RoutedEventArgs e) => ShowTequilaGameSettings();

    private void TequilaRuntime_Click(object sender, RoutedEventArgs e) => ShowTequilaRuntimeDialog();

    private void ShowTequilaGameSettings()
    {
        // First, so that the settings of the old Tequila are copied over before this window reads or writes them.
        try { TequilaService.PrepareFolder(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { TequilaLog("ERROR: " + ex.Message); }

        var state = TequilaService.LoadState();
        var values = TequilaSettings.Load();

        static string Label(string value) => value switch
        {
            "default" => "Default",
            "dlss" => "DLSS", "fsr" => "FSR", "xess" => "XeSS",
            "series-s" => "Series S", "series-x" => "Series X",
            _ => value.Length > 0 && char.IsLetter(value[0]) ? char.ToUpperInvariant(value[0]) + value[1..] : value,
        };

        ComboBox Combo(string[] choices, string current)
        {
            var combo = new ComboBox { Width = 220, HorizontalAlignment = HorizontalAlignment.Left };
            foreach (var choice in choices) combo.Items.Add(new ComboBoxItem { Content = Label(choice), Tag = choice });
            combo.SelectedIndex = Math.Max(0, Array.IndexOf(choices, current));
            return combo;
        }
        static string Chosen(ComboBox combo) => (string)((ComboBoxItem)combo.SelectedItem).Tag;

        UIElement Row(string label, ComboBox combo)
        {
            var row = new Grid { Margin = new Thickness(0, 4, 0, 4) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.Children.Add(new TextBlock
            {
                Text = label, FontSize = 13, VerticalAlignment = VerticalAlignment.Center,
                Foreground = ThemeBrushes.Get("Text.Body"), TextWrapping = TextWrapping.Wrap,
            });
            Grid.SetColumn(combo, 1);
            row.Children.Add(combo);
            return row;
        }

        TextBlock Header(string text) => new()
        {
            Text = text, FontSize = 14, FontWeight = FontWeights.SemiBold,
            Foreground = ThemeBrushes.Get("Text.Heading"), Margin = new Thickness(0, 0, 0, 8),
        };

        CheckBox Check(string text, bool value) => new() { Content = text, IsChecked = value, Margin = new Thickness(0, 6, 0, 0) };

        var console = Combo(new[] { "series-s", "series-x" }, state.SeriesS ? "series-s" : "series-x");
        var resolution = Combo(TequilaSettings.Resolutions, state.Resolution);
        var native = Check("Experimental: Native PC renderer", state.Native);
        native.ToolTip = "Makes a Windows version of the game from your copy. The first start needs 7.5 GB and can take half an hour or more.";
        var skipIntro = Check("Skip intro", state.SkipIntro);
        var vsync = Check("VSync", state.Vsync);
        var overlay = Check("Performance overlay", state.PerfOverlay);
        var trophies = Check("Trophies", state.Trophies);
        var weather = Check("Dynamic weather fix", state.WeatherFix);

        var left = new StackPanel { Margin = new Thickness(0, 0, 20, 0) };
        left.Children.Add(Header("Start options"));
        left.Children.Add(Row("Console", console));
        left.Children.Add(Row("Resolution", resolution));
        foreach (var box in new[] { native, skipIntro, vsync, overlay, trophies, weather }) left.Children.Add(box);

        var right = new StackPanel();
        right.Children.Add(Header("Graphics"));
        var combos = new Dictionary<string, ComboBox>();
        foreach (var field in TequilaSettings.Fields)
        {
            combos[field.Id] = Combo(field.Choices, values.GetValueOrDefault(field.Id, TequilaSettings.Default));
            right.Children.Add(Row(field.Label, combos[field.Id]));
        }

        var columns = new Grid();
        columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(right, 1);
        columns.Children.Add(left);
        columns.Children.Add(right);

        var status = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap, FontSize = 12, Margin = new Thickness(0, 12, 0, 0),
            Foreground = ThemeBrushes.Get("Text.Muted"),
            Text = "Changes apply the next time the game starts. More options are in Tequila Launcher.",
        };
        Button Dock(string text) => new()
        {
            Content = text, Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 6, 18, 7), Margin = new Thickness(0, 14, 10, 0),
        };
        var save = Dock("Save");
        save.IsDefault = true;
        var heap = Dock("Set NVIDIA shader heap");
        var close = Dock("Close");
        close.IsCancel = true;

        var window = new Window
        {
            Title = "Tequila game settings",
            Owner = this,
            Width = 860,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = ThemeBrushes.Get("Surface.Card"),
        };
        ThemeService.ApplyWindowTheme(window);

        save.Click += (_, _) =>
        {
            try
            {
                var next = TequilaService.LoadState();
                next.SeriesS = Chosen(console) == "series-s";
                next.Resolution = Chosen(resolution);
                next.Native = native.IsChecked == true;
                next.SkipIntro = skipIntro.IsChecked == true;
                next.Vsync = vsync.IsChecked == true;
                next.PerfOverlay = overlay.IsChecked == true;
                next.Trophies = trophies.IsChecked == true;
                next.WeatherFix = weather.IsChecked == true;
                TequilaService.SaveState(next);
                var changes = new Dictionary<string, string>();
                foreach (var (id, combo) in combos)
                {
                    // An untouched box keeps the file's line, also a value this list does not have.
                    var chosen = Chosen(combo);
                    var before = values.GetValueOrDefault(id, TequilaSettings.Default);
                    if (chosen != before && !(chosen == TequilaSettings.Default && Array.IndexOf(Array.Find(TequilaSettings.Fields, f => f.Id == id)!.Choices, before) < 0))
                        changes[id] = chosen;
                }
                if (changes.Count > 0) TequilaSettings.Save(changes);
                status.Text = "Saved. The new settings apply the next time the game starts.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                status.Text = "Could not save: " + ex.Message;
            }
        };
        heap.Click += async (_, _) => status.Text = await SetTequilaShaderHeapAsync();
        close.Click += (_, _) => window.Close();

        window.Content = new ScrollViewer
        {
            MaxHeight = 800,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new StackPanel
            {
                Margin = new Thickness(20),
                Children =
                {
                    columns, status,
                    new StackPanel { Orientation = Orientation.Horizontal, Children = { save, heap, close } },
                },
            },
        };
        window.ShowDialog();
    }

    /// <summary>tequila.exe nvprofile with administrator permission: it puts NVIDIA's shader heap setting into its driver profile.</summary>
    private static async Task<string> SetTequilaShaderHeapAsync()
    {
        if (!TequilaService.IsInstalled) return "Install Tequila first.";
        var start = new System.Diagnostics.ProcessStartInfo(TequilaService.EngineExe, "nvprofile")
        {
            UseShellExecute = true,
            Verb = "runas",
            WorkingDirectory = TequilaService.Dir,
            WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden,
        };
        try
        {
            using var process = System.Diagnostics.Process.Start(start);
            if (process == null) return "tequila.exe could not be started.";
            await Task.Run(() => process.WaitForExit(30000));
            if (!process.HasExited) return "tequila.exe did not finish.";
            return process.ExitCode switch
            {
                0 => "The NVIDIA shader heap is set. It applies the next time the game starts.",
                3 => "There is nothing to set on this PC.",
                var code => $"The shader heap was not set (exit code {code}).",
            };
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return "Administrator permission was cancelled or failed.";
        }
    }
}
