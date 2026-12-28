// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>VIctory - Bogdy on Nvidia: the engine's environment, its Game Settings and the console switch.</summary>
public partial class MainWindow
{
    // The engine keeps its data and shader cache in its own "Bogdy" folders. Do not point them into the install
    // folder: it refuses to start unless installation, data, cache and history are separate.
    private static Dictionary<string, string?> BogdyNvidiaEnvironment() => new()
    {
        ["BOGDY_HOST_LAUNCHER"] = "1",
        ["BOGDY_LAUNCHER_UPDATES"] = "0",
        ["BOGDY_PROFILE_DIR"] = null,   // also drop one inherited from the system
    };

    private string BogdyNvidiaGame => Path.Combine(_config.GameFolder, "game_scarlett_master.exe");

    /// <summary>Runs one short bogdy-cli command and returns what it printed. Throws when it fails.</summary>
    private static async Task<List<string>> BogdyCliAsync(string arguments, CancellationToken ct)
    {
        var lines = new List<string>();
        var root = BogdyPackage.NvidiaRoot;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));
        var code = await ProcessRunner.RunAsync(Path.Combine(root, BogdyPackage.NvidiaExe), arguments + " --json", root,
            line => { lock (lines) lines.Add(line); }, timeout.Token, BogdyNvidiaEnvironment());
        lock (lines)
        {
            if (code != 0) throw new IOException($"bogdy-cli {arguments} ended with code {code}. {lines.LastOrDefault()}");
            return [.. lines];
        }
    }

    /// <summary>Gives the engine the console chosen on the card, just before it starts.</summary>
    private async Task BogdyNvidiaApplyConsoleAsync(bool seriesX, CancellationToken ct)
    {
        try
        {
            var setting = BogdyNvidiaSettings.Catalogue(await BogdyCliAsync("settings --scope all", ct))
                .FirstOrDefault(s => s.Key == BogdyNvidiaSettings.ConsoleKey);
            if (setting != null && BogdyNvidiaSettings.ConsoleChoice(setting, seriesX) is { } choice)
            {
                await BogdyCliAsync($"settings set \"{BogdyNvidiaGame}\" \"{setting.Key}={choice}\"", ct);
                BogdyLog($"Console: Series {(seriesX ? "X" : "S")}.");
            }
            else BogdyLog("[!!] This version offers no Series S / Series X setting. The game keeps its own.");
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            BogdyLog("[!!] The console was not set: " + ex.Message);
        }
    }

    private async Task BogdyNvidiaGameSettingsAsync()
    {
        const string title = "Game Settings";
        if (!File.Exists(BogdyPackage.ExePathFor(nvidia: true)))
        {
            LocBox.Show("Install VIctory - Bogdy first (Install / Update).", "Not Installed", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!RequireGamePaths()) return;

        IReadOnlyList<BogdyNvidiaSettings.Setting> settings;
        IReadOnlyDictionary<string, string> values;
        BogdyGameSettingsButton.IsEnabled = false;
        try
        {
            settings = BogdyNvidiaSettings.Catalogue(await BogdyCliAsync("settings --scope all", CancellationToken.None));
            values = BogdyNvidiaSettings.Values(await BogdyCliAsync($"settings get \"{BogdyNvidiaGame}\"", CancellationToken.None));
        }
        catch (Exception ex)
        {
            BogdyLog("[!!] Game settings could not be read: " + ex.Message);
            return;
        }
        finally
        {
            BogdyGameSettingsButton.IsEnabled = true;
        }

        var stack = new StackPanel { Margin = new Thickness(0, 0, 8, 0) };
        stack.Children.Add(Txt("The game's own settings. Changes are saved at once.", 12, "Text.Secondary"));
        foreach (var setting in settings)
        {
            // The console has its switch on the card.
            if (setting.Key == BogdyNvidiaSettings.ConsoleKey || setting.Choices.Count == 0) continue;
            var current = values.GetValueOrDefault(setting.Key);
            var box = new ComboBox { Style = (Style)FindResource("ModernComboBox"), Margin = new Thickness(0, 4, 0, 10) };
            for (var i = 0; i < setting.Choices.Count; i++)
                box.Items.Add(new ComboBoxItem { Content = i < setting.Names.Count ? setting.Names[i] : setting.Choices[i], Tag = setting.Choices[i] });
            box.SelectedItem = box.Items.Cast<ComboBoxItem>().FirstOrDefault(item => (string)item.Tag == current);
            box.SelectionChanged += async (_, _) =>
            {
                if (box.SelectedItem is not ComboBoxItem { Tag: string value }) return;
                try { await BogdyCliAsync($"settings set \"{BogdyNvidiaGame}\" \"{setting.Key}={value}\"", CancellationToken.None); }
                catch (Exception ex) { BogdyLog("[!!] Game setting was not saved: " + ex.Message); }
            };
            stack.Children.Add(Txt(setting.Label, 13, "Text.Body"));
            stack.Children.Add(box);
        }
        if (stack.Children.Count == 1)
        {
            BogdyLog("[!!] The engine listed no settings.");
            return;
        }

        var win = NewDialog(title, 560, 620);
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), IsDefault = true, IsCancel = true };
        close.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new ScrollViewer { Content = stack, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }, close);
        win.ShowDialog();
    }
}
