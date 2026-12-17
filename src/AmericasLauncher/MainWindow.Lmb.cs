// SPDX-License-Identifier: GPL-2.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// CNF page: Larp More Better (LMB). Its card shows <see cref="LmbPanel"/> in the detail area, the same place as Vodka's
/// and Larpcity's panels. Other CNF cards give that area back.
/// </summary>
public partial class MainWindow
{
    private LmbPanel? _lmbPanel;

    private void CnfCardLmb_Click(object sender, RoutedEventArgs e)
    {
        if (_lmbPanel?.IsBusy == true) { LmbBusyNotice(); return; }
        if (_cnfChecking || CnfHoldsPage)
        {
            LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (_vodkaOnCnf) SetVodkaOnCnf(false);
        ShowLmbPanel();
    }

    private bool _lmbLatestRequested;

    /// <summary>The card: green when installed, yellow when a newer release exists, dimmed when not installed.</summary>
    private void RefreshLmbCard()
    {
        if (CnfCardLmbTint != null)
        {
            var installed = LmbService.IsInstalled;
            var installedVersion = LmbService.InstalledVersion();
            var update = installed && installedVersion != null && LmbService.LatestVersion != null && LmbService.LatestVersion != installedVersion;
            if (installed) CnfCardLmbTint.SetResourceReference(Border.BackgroundProperty, update ? "Status.Warning" : "Status.Success");
            else CnfCardLmbTint.Background = Brushes.Transparent;
            DimPortrait(CnfCardLmbTint, installed);
        }
        if (CnfCardLmb != null) CnfCardLmb.Tag = _lmbPanel != null ? "Selected" : null;
        if (!_lmbLatestRequested && LmbService.LatestVersion == null)
        {
            _lmbLatestRequested = true;
            _ = LoadLmbLatestAsync();
        }
    }

    /// <summary>One release lookup at startup, so the card shows an update without opening LMB.</summary>
    private async Task LoadLmbLatestAsync()
    {
        try { await LmbService.ListAsync(ApiHttp); }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException or InvalidOperationException or System.Text.Json.JsonException)
        {
            return;
        }
        RefreshLmbCard();
    }

    private static void LmbBusyNotice() =>
        LocBox.Show("Wait until LMB has finished.", "Larp More Better", MessageBoxButton.OK, MessageBoxImage.Information);

    /// <summary>Called when another CNF card is opened: gives the detail area back to the normal CNF panel.</summary>
    private bool HideLmbPanel()
    {
        if (_lmbPanel == null) return true;
        if (_lmbPanel.IsBusy) { LmbBusyNotice(); return false; }
        _lmbPanel = null;
        if (CnfLmbHost != null) { CnfLmbHost.Content = null; CnfLmbHost.Visibility = Visibility.Collapsed; }
        if (CnfDetailScroll != null) CnfDetailScroll.Visibility = Visibility.Visible;
        RefreshLmbCard();
        return true;
    }

    private void ShowLmbPanel()
    {
        if (CnfLmbHost == null || CnfDetailScroll == null) return;
        var panel = new LmbPanel(_keyArtCover, () => _config.GameFolder, ApiHttp, LmbPickVersion);
        panel.StateChanged += RefreshLmbCard;
        panel.GameSettingsRequested += ShowLmbGameSettings;
        panel.RuntimeRequested += ShowLmbRuntimeDialog;
        panel.ExportRequested += () => ExportLog_Click(new Button { Tag = panel.Output }, new RoutedEventArgs());
        _lmbPanel = panel;
        CnfDetailScroll.Visibility = Visibility.Collapsed;
        CnfLmbHost.Content = panel;
        CnfLmbHost.Visibility = Visibility.Visible;
        RefreshLmbCard();
    }

    /// <summary>The version list: only vX.X.X is shown for each release.</summary>
    private LmbService.Release? LmbPickVersion(List<LmbService.Release> releases)
    {
        var win = NewDialog("Select version", 300, 380);
        win.SizeToContent = SizeToContent.Height;
        win.ResizeMode = ResizeMode.NoResize;
        var list = new ListBox { Height = 220, Margin = new Thickness(0, 0, 0, 4) };
        foreach (var r in releases) list.Items.Add("v" + r.Version);
        list.SelectedIndex = 0;
        var ok = new Button { Content = "Install", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 0), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        ok.Click += (_, _) => win.DialogResult = true;
        list.DoubleTapped += (_, _) => win.DialogResult = true;
        win.Content = DialogLayout(new UIElement[] { Txt("Choose a release to install.", 13, "Text.BodyMuted"), list }, ok, cancel);
        return win.ShowDialog() == true && list.SelectedIndex >= 0 ? releases[list.SelectedIndex] : null;
    }

    /// <summary>The game's settings.ini: one row per key, with its own values and the description from the file.</summary>
    private void ShowLmbGameSettings()
    {
        var path = LmbSettingsFile.Path;
        if (!File.Exists(path))
        {
            LocBox.Show("The game's settings file is not there yet. Run Configure and start the game once.",
                "Game settings", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        List<LmbSetting> settings;
        try { settings = LmbSettingsFile.Read(path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LocBox.Show("The settings file could not be read: " + ex.Message, "Game settings", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        var win = NewDialog("Game settings", 680, 620);
        win.ResizeMode = ResizeMode.CanResize;
        var rows = new StackPanel { Margin = new Thickness(0, 0, 12, 0) };
        var editors = new List<(LmbSetting Setting, Func<string> Read)>();
        var section = (string?)null;
        foreach (var s in settings)
        {
            if (s.Section != section)
            {
                section = s.Section;
                rows.Children.Add(Txt(section, 14, "Text.Heading"));
            }
            var grid = new Grid { Margin = new Thickness(0, 6, 0, 10) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(210) });
            var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0) };
            text.Children.Add(Txt(s.Key, 13, "Text.Heading"));
            if (!string.IsNullOrWhiteSpace(s.Description))
            {
                var d = Txt(s.Description, 11.5, "Text.BodyMuted");
                d.TextWrapping = TextWrapping.Wrap;
                text.Children.Add(d);
            }
            grid.Children.Add(text);

            Func<string> read;
            if (s.Values.Length > 0)
            {
                var items = s.Values.ToList();
                if (!items.Contains(s.Value)) items.Insert(0, s.Value);
                var combo = new ComboBox { ItemsSource = items, SelectedItem = s.Value, VerticalAlignment = VerticalAlignment.Center };
                read = () => combo.SelectedItem as string ?? s.Value;
                Grid.SetColumn(combo, 1);
                grid.Children.Add(combo);
            }
            else
            {
                var box = new TextBox { Text = s.Value, VerticalAlignment = VerticalAlignment.Center, Padding = new Thickness(6, 4, 6, 4) };
                read = () => box.Text.Trim();
                Grid.SetColumn(box, 1);
                grid.Children.Add(box);
            }
            rows.Children.Add(grid);
            editors.Add((s, read));
        }

        var status = Txt("", 12, "Text.BodyMuted");
        var save = new Button { Content = "Save", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 0), IsDefault = true };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        save.Click += (_, _) =>
        {
            var changes = editors.Select(e => (e.Setting, e.Read())).Where(c => c.Item2 != c.Setting.Value).ToList();
            try
            {
                LmbSettingsFile.Write(path, changes);
                status.Text = changes.Count == 0 ? "Nothing changed." : $"Saved {changes.Count} setting(s). They apply the next time the game starts.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                status.Text = "Could not save: " + ex.Message;
            }
        };
        var scroll = new ScrollViewer { Content = rows, Height = 480, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        win.Content = DialogLayout(new UIElement[] { scroll, status }, save, close);
        win.ShowDialog();
    }

    /// <summary>
    /// The runtime files for LMB, like Vodka's dialog: one row per file with Install or Reinstall, and "Download all" on top.
    /// The files come from LMB's own get-runtimes.ps1 and go into its bin folder, next to larp.exe.
    /// </summary>
    private void ShowLmbRuntimeDialog()
    {
        if (!LmbService.IsInstalled || !Directory.Exists(LmbService.BinDir))
        {
            LocBox.Show("Install Larp More Better first.", "Runtime - Larp More Better", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var script = Path.Combine(AppContext.BaseDirectory, "assets", "lmb", "get-runtimes.ps1");
        var win = NewDialog("Runtime - Larp More Better", 580, 600);
        var rows = new StackPanel();
        var status = Txt("", 12, "Text.BodyMuted");
        var busy = false;
        var downloadAll = new Button
        {
            Content = "Download all", Style = (Style)FindResource("PatriotBlueButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 0, 12), HorizontalAlignment = HorizontalAlignment.Left
        };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };

        async System.Threading.Tasks.Task RunAsync(string[] keys)
        {
            busy = true;
            Refresh();
            status.Text = "Downloading...";
            try
            {
                // -Command gives the script a real array for -Components (-File would pass one string)
                string Q(string v) => "'" + v.Replace("'", "''") + "'";
                var components = string.Join(",", keys.Select(Q));
                var command = $"& {Q(script)} -Destination {Q(LmbService.BinDir)} -Components {components}";
                var code = await ProcessRunner.RunAsync("powershell.exe",
                    $"-NoProfile -ExecutionPolicy Bypass -Command \"{command}\"",
                    LmbService.Root, line => win.Dispatcher.BeginInvoke(new Action(() => status.Text = line)));
                status.Text = code == 0 ? $"Done. The runtime files are in {LmbService.BinDir}." : $"Did not finish (exit code {code}). Check the log.";
            }
            catch (Exception ex)
            {
                status.Text = ex.Message;
            }
            finally
            {
                busy = false;
                Refresh();
            }
        }

        void Refresh()
        {
            downloadAll.IsEnabled = !busy;
            rows.Children.Clear();
            foreach (var runtime in VodkaRuntimes)
            {
                if (runtime.Key == DlssNeuralRendering.Key) continue;
                var installed = File.Exists(Path.Combine(LmbService.BinDir, MarkerOf(runtime)));
                var grid = new Grid { Margin = new Thickness(0, 0, 0, 8) };
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var label = Txt(runtime.Label, 12.5, "Text.Body");
                label.VerticalAlignment = VerticalAlignment.Center;
                grid.Children.Add(label);
                var state = Txt(installed ? "Installed" : "Missing", 12, installed ? "Status.Success" : "Status.Attention");
                state.FontWeight = FontWeights.SemiBold;
                state.VerticalAlignment = VerticalAlignment.Center;
                state.Margin = new Thickness(10, 0, 10, 0);
                Grid.SetColumn(state, 1);
                grid.Children.Add(state);
                var install = new Button
                {
                    Content = installed ? "Reinstall" : "Install", Style = (Style)FindResource("SecondaryButton"),
                    Padding = new Thickness(12, 4, 12, 4), IsEnabled = !busy
                };
                var key = runtime.Key;
                install.Click += async (_, _) => await RunAsync(new[] { key });
                Grid.SetColumn(install, 2);
                grid.Children.Add(install);
                rows.Children.Add(grid);
            }
        }

        downloadAll.Click += async (_, _) => await RunAsync(VodkaRuntimes.Select(r => r.Key).Where(k => k != DlssNeuralRendering.Key).ToArray());
        Refresh();
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Download the runtime files for Larp More Better. \"Download all\" puts every file in its bin folder, next to larp.exe.", 13, "Text.Heading"),
            downloadAll,
            new ScrollViewer { Content = rows, Height = 310, VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
            status
        }, close);
        win.ShowDialog();
    }
}
