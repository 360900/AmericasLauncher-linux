// SPDX-License-Identifier: GPL-2.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Larp More Better (LMB) supplies its own controls in the shared detail area.
/// Leaving the page keeps the panel alive so returning to it preserves work in progress.
/// </summary>
public partial class MainWindow
{
    /// <summary>LMB's runtime list: Vodka's list without the NVIDIA DLSS and DLSS INT8 rows, which LMB does not use.</summary>
    // A property, not a field: the static order of partial files is not fixed, so VodkaRuntimes may not be set yet.
    private static VodkaRuntime[] LmbRuntimes =>
        VodkaRuntimes.Where(r => r.Key is not ("DLSS" or "DLSSINT8")).ToArray();

    private LmbPanel? _lmbPanel;

    /// <summary>
    /// Whether LMB has this runtime file. The v0.9.0 package ships D3D12 and SDL3 in the install folder and NVIDIA's
    /// DLSS files in bin\streamline, so those places count too.
    /// </summary>
    private static bool LmbRuntimeInstalled(VodkaRuntime runtime) =>
        RuntimeInstalled(LmbService.BinDir, runtime)
        || LmbService.UsesNativeSetup && runtime.Key switch
        {
            "D3D12" or "SDL3" => File.Exists(Path.Combine(LmbService.Root, runtime.Marker)),
            "DLSS" or "DLSSRR" => File.Exists(Path.Combine(LmbService.BinDir, "streamline", Path.GetFileName(runtime.Marker))),
            _ => false,
        };

    private void SelectLmbRunner()
    {
        if (CnfHoldsPage)
        {
            OpenCnfCard(CnfActive);
            LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var wasBusy = _lmbPanel?.IsBusy == true;
        if (TryShowCard(_runnerRegistry.LmbCard) && wasBusy) LmbBusyNotice();
    }

    private bool _lmbLatestRequested;

    /// <summary>The card: green when installed, yellow when a newer release exists, dimmed when not installed.</summary>
    private void RefreshLmbCard()
    {
        var installedVersion = LmbService.InstalledVersion();
        var latest = LmbService.LatestVersion;
        var hasUpdate = installedVersion != null && latest != null && latest != installedVersion;
        var installed = LmbService.IsInstalled;
        _runnerRegistry.LmbCard.SetPanelStatus(installed, hasUpdate);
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
        LocBox.Show("Wait until LMB has finished.", BuiltInRunners.Lmb.Title, MessageBoxButton.OK, MessageBoxImage.Information);

    /// <summary>
    /// Release the LMB panel when switching to another runner. If LMB is still busy,
    /// return false so the caller leaves its controls and console accessible.
    /// </summary>
    private bool HideLmbPanel()
    {
        if (_lmbPanel == null) return true;
        if (_lmbPanel.IsBusy) { LmbBusyNotice(); return false; }
        _lmbPanel = null;
        CnfLmbHost.Content = null;
        return true;
    }

    // A restored list selection can open LMB without going through a click handler.
    private void EnsureLmbPanel()
    {
        if (_lmbPanel != null) return;
        var log = _runnerLogs.Get(RunnerIds.Lmb);
        var panel = new LmbPanel(_keyArtCover, () => _config.GameFolder, ApiHttp, LmbPickVersion, log);
        panel.MoveFolderRequested = MoveLmbFolder;
        panel.StateChanged += RefreshLmbCard;
        panel.RuntimeRequested += ShowLmbRuntimeDialog;
        panel.ShortcutRequested += LmbShortcut_Requested;
        _lmbPanel = panel;
        CnfLmbHost.Content = panel;
    }

    /// <summary>The version list: only vX.X.X is shown for each release.</summary>
    private LmbService.Package? LmbPickVersion(List<LmbService.Release> releases)
    {
        // Full installs first, then the drop-in updates, each newest first.
        var entries = new List<(string Label, LmbService.Package Pick)>();
        foreach (var r in releases) entries.Add(("v" + r.Version + "  (full install)", LmbService.Package.Full(r)));
        foreach (var r in releases)
            foreach (var d in r.Dropins) entries.Add(("v" + d.Version + "  (update from v" + d.From + ")", LmbService.Package.Of(d)));
        var win = NewDialog("Select version", 340, 380);
        win.SizeToContent = SizeToContent.Height;
        win.ResizeMode = ResizeMode.NoResize;
        var list = new ListBox { Height = 220, Margin = new Thickness(0, 0, 0, 4) };
        foreach (var e in entries) list.Items.Add(e.Label);
        list.SelectedIndex = 0;
        var ok = new Button { Content = "Install", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 0), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        ok.Click += (_, _) => win.DialogResult = true;
#if AVALONIA
        list.DoubleTapped += (_, _) => win.DialogResult = true;
#else
        list.MouseDoubleClick += (_, _) => win.DialogResult = true;
#endif
        win.Content = DialogLayout(new UIElement[] { Txt("Choose a release to install.", 13, "Text.BodyMuted"), list }, ok, cancel);
        return win.ShowDialog() == true && list.SelectedIndex >= 0 ? entries[list.SelectedIndex].Pick : null;
    }


    /// <summary>
    /// The runtime files for LMB, like Vodka's dialog: one row per file with Install or Reinstall, and "Download all" on top.
    /// The files come from LMB's own get-runtimes.ps1 and go into its bin folder, next to larp.exe.
    /// </summary>
    private const string MfgKey = "MFG";

    private void ShowLmbRuntimeDialog()
    {
        if (!LmbService.IsInstalled || !Directory.Exists(LmbService.BinDir))
        {
            LocBox.Show("Install Larp More Better first.", "Runtime - Larp More Better", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var script = Path.Combine(AppContext.BaseDirectory, "assets", "lmb", "get-runtimes.ps1");
        var win = NewDialog("Runtime - Larp More Better", 640, 640);
        var rows = new StackPanel();
        var status = Txt("", 12, "Text.BodyMuted");
        var busy = false;
        var downloadAll = new Button
        {
            Content = "Download all", Style = (Style)FindResource("PatriotBlueButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 8)
        };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };

        var heap = new Button
        {
            Content = "NVIDIA shader heap", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 8),
            ToolTip = "Sets the NVIDIA shader heap to 2048 MB. Windows asks for administrator permission."
        };
        var ultimate = new CheckBox
        {
            Content = "DLC: Ultimate Edition", IsChecked = LmbToml.Read(LmbToml.UltimateEdition),
            Foreground = Themed("Text.Body"), Margin = new Thickness(0, 0, 14, 8), VerticalAlignment = VerticalAlignment.Center
        };
        var vice = new CheckBox
        {
            Content = "DLC: Vice City", IsChecked = LmbToml.Read(LmbToml.ViceCityPack),
            Foreground = Themed("Text.Body"), Margin = new Thickness(0, 0, 14, 8), VerticalAlignment = VerticalAlignment.Center
        };

        async System.Threading.Tasks.Task HeapAsync()
        {
            busy = true;
            Refresh();
            status.Text = "Reading the NVIDIA shader heap...";
            try
            {
                var current = await NvHeapService.ReadAsync(LmbService.Root, LmbService.EngineDir);
                if (current == null)
                {
                    status.Text = "The NVIDIA shader heap cannot be read here. It needs an NVIDIA GPU and the game files.";
                    return;
                }
                if (current >= NvHeapService.TargetMb)
                {
                    status.Text = $"The NVIDIA shader heap is already {current} MB.";
                    return;
                }
                if (LocBox.Show($"Set the NVIDIA shader heap to {NvHeapService.TargetMb} MB now? Windows will ask for administrator permission.",
                        "NVIDIA shader heap", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                {
                    status.Text = "";
                    return;
                }
                status.Text = "Waiting for administrator permission...";
                var accepted = await NvHeapService.SetAsync(LmbService.Root, LmbService.EngineDir);
                var after = await NvHeapService.ReadAsync(LmbService.Root, LmbService.EngineDir);
                status.Text = accepted && after >= NvHeapService.TargetMb
                    ? $"The NVIDIA shader heap is set to {after} MB."
                    : "The shader heap was not set. Accept the administrator prompt and try again.";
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

        async System.Threading.Tasks.Task RunAsync(string[] keys)
        {
            busy = true;
            Refresh();
            status.Text = "Downloading...";
            try
            {
                // The MFG-Unlocker's DLL is LMB's own: it goes into the mods folder (see InstallMfgToModsAsync).
                // DLSS 5 Neural Rendering has its own pinned archive, so the LMB script never sees it.
                var scriptKeys = keys.Where(k => k != MfgKey && k != DlssNeuralRendering.Key).ToArray();
                var code = 0;
                if (scriptKeys.Length > 0)
                    code = await ScriptAsync(scriptKeys, LmbService.BinDir);
                if (code == 0 && keys.Contains(MfgKey))
                    code = await InstallMfgToModsAsync();
                if (code == 0 && keys.Contains(DlssNeuralRendering.Key))
                {
                    code = Directory.Exists(LmbService.BinDir)
                        && await DlssNeuralRendering.InstallForLmbAsync(LmbService.BinDir,
                            line => _runnerLogs.Get(RunnerIds.Lmb).Write(line), System.Threading.CancellationToken.None)
                        ? 0 : 1;
                }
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

        async System.Threading.Tasks.Task<int> ScriptAsync(string[] components, string destination)
        {
#if AVALONIA
            try
            {
                await VodkaRuntimeDownload.DownloadAsync(script, components, destination, line =>
                {
                    _runnerLogs.Get(RunnerIds.Lmb).Write(line);
                    win.Dispatcher.BeginInvoke(new Action(() => status.Text = line));
                });
                return 0;
            }
            catch (Exception ex)
            {
                _runnerLogs.Get(RunnerIds.Lmb).Write($"[!!] {ex.Message}");
                win.Dispatcher.BeginInvoke(new Action(() => status.Text = ex.Message));
                return 1;
            }
#else
            // -Command gives the script a real array for -Components (-File would pass one string)
            string Q(string v) => "'" + v.Replace("'", "''") + "'";
            var list = string.Join(",", components.Select(Q));
            var command = $"& {Q(script)} -Destination {Q(destination)} -Components {list}";
            return await ProcessRunner.RunAsync("powershell.exe",
                $"-NoProfile -ExecutionPolicy Bypass -Command \"{command}\"",
                LmbService.Root, line =>
                {
                    _runnerLogs.Get(RunnerIds.Lmb).Write(line);
                    win.Dispatcher.BeginInvoke(new Action(() => status.Text = line));
                });
#endif
        }

        // The MFG-Unlocker is fetched by the same script into a staging folder, and only its DLL is kept, in mods.
        async System.Threading.Tasks.Task<int> InstallMfgToModsAsync()
        {
            var stage = Path.Combine(Path.GetTempPath(), "lmb-mfg-" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(stage);
                var code = await ScriptAsync(new[] { MfgKey }, stage);
                if (code != 0) return code;
                var dll = Path.Combine(stage, "mfg", "MFGUnlocker.dll");
                if (!File.Exists(dll)) return 1;
                Directory.CreateDirectory(Path.GetDirectoryName(LmbService.MfgPath)!);
                File.Copy(dll, LmbService.MfgPath, true);
                return 0;
            }
            finally
            {
                try { Directory.Delete(stage, true); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
        }

        void Refresh()
        {
            downloadAll.IsEnabled = !busy;
            heap.IsEnabled = !busy;
            rows.Children.Clear();
            foreach (var runtime in LmbRuntimes)
            {
                var installed = runtime.Key switch
                {
                    MfgKey => File.Exists(LmbService.MfgPath),
                    DlssNeuralRendering.Key => DlssNeuralRendering.InstalledForLmb(LmbService.BinDir),
                    _ => LmbRuntimeInstalled(runtime),
                };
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

        downloadAll.Click += async (_, _) => await RunAsync(LmbRuntimes.Select(r => r.Key).Where(k => k != DlssNeuralRendering.Key).ToArray());
        heap.Click += async (_, _) => await HeapAsync();
        ultimate.Click += (_, _) =>
        {
            LmbToml.WriteAddon(LmbToml.UltimateEdition, ultimate.IsChecked == true);
            status.Text = "Restart the game for the DLC change to take effect.";
        };
        vice.Click += (_, _) =>
        {
            LmbToml.WriteAddon(LmbToml.ViceCityPack, vice.IsChecked == true);
            status.Text = "Restart the game for the DLC change to take effect.";
        };
        Refresh();
        var note = Txt("Game settings change with F10 in the game.", 13, "Accent.Gold");
        note.FontWeight = FontWeights.SemiBold;
        note.Margin = new Thickness(0, 0, 0, 8);
        var intro = Txt("Download the runtime files for Larp More Better. \"Download all\" puts every file in its bin folder, next to larp.exe.", 13, "Text.Heading");
        intro.Margin = new Thickness(0, 0, 0, 12);
        var tools = new WrapPanel();
        tools.Children.Add(downloadAll);
        tools.Children.Add(heap);
        tools.Children.Add(ultimate);
        tools.Children.Add(vice);
        var top = new StackPanel();
        top.Children.Add(note);
        top.Children.Add(intro);
        top.Children.Add(tools);
        var list = new ScrollViewer { Content = rows, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var body = new Grid();
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(top, 0);
        Grid.SetRow(list, 1);
        Grid.SetRow(status, 2);
        body.Children.Add(top);
        body.Children.Add(list);
        body.Children.Add(status);
        win.Content = DialogLayout(body, close);
        win.ShowDialog();
    }

    /// <summary>The panel's Shortcut: a Desktop / Start menu shortcut that starts LMB for the console the panel shows.</summary>
    private void LmbShortcut_Requested(string selection)
    {
        var console = selection switch { "X" => "x", "PS5P" => "ps5p", "LOW8" => "low8", "HEPC" => "hepc", _ => "s" };
        CreatePlayShortcut(_runnerRegistry.LmbCard, console, LmbPanel.LabelFor(selection));
    }

    /// <summary>--play lmb starts larp-launcher.exe with the requested preset or the last selection on the LMB card.</summary>
    private async Task PlayLmbFromCommandLineAsync()
    {
        var selection = _argConsole switch { "x" => "X", "s" => "S", "ps5p" => "PS5P", "low8" => "LOW8", "hepc" => "HEPC", _ => LmbPanel.LmbSelection() };
        if (!LmbService.IsInstalled)
        {
            CommandLineProblem("Larp More Better is not installed. Install it in the launcher first.");
            return;
        }
        _argGameStarted = true;
        var lmbLog = _runnerLogs.WriterFor(RunnerIds.Lmb);
        lmbLog($"Launching {LmbPanel.LabelFor(selection)}...");
        var code = await LmbService.PlayAsync(LmbPanel.ProfileFor(selection), lmbLog, "The game has closed.");
        lmbLog(code == 0 ? "Launch finished." : $"Launch ended with exit code {code}.");
        CommandLineGameEnded();
    }

    /// <summary>Quick Play's Play for Larp More Better: starts it with the console its panel shows.</summary>
    private async Task PlayQuickLmbAsync()
    {
        if (!LmbService.IsInstalled)
        {
            LocBox.Show("Install Larp More Better first.", "Quick Play", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (_lmbPanel?.IsBusy == true) { LmbBusyNotice(); return; }
        var selection = LmbPanel.LmbSelection();
        var lmbLog = _runnerLogs.WriterFor(RunnerIds.Lmb);
        lmbLog($"Launching {LmbPanel.LabelFor(selection)}...");
        var code = await LmbService.PlayAsync(LmbPanel.ProfileFor(selection), lmbLog, "The game has closed.");
        lmbLog(code == 0 ? "Launch finished." : $"Launch ended with exit code {code}.");
    }
}
