// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Coroq on Launch Game. Install offers Install Stable or Select Version (Coroq-windows-x64.zip from
/// git.gtahub.st/InternalEXE/coroq/releases, unpacked into %LOCALAPPDATA%\coroq).
/// Launch Game starts native\coroq-engine.exe directly without opening Coroq's own launcher.
/// </summary>
public partial class MainWindow
{
    private void CoroqLog(string message) => _runnerLogs.Get(RunnerIds.Coroq).Write(message);

    private bool _coroqBusy;
    private bool _coroqRunning;
    private CancellationTokenSource? _coroqCts;
    private Action<string>? _coroqSend;
    private string _coroqStatus = "";
    private Popup? _coroqInstallMenu;

    private PageRunnerActions CoroqActions() => new(
        IsInstalled: () => CoroqService.IsInstalled,
        IsBusy: () => _coroqBusy,
        IsRunning: () => _coroqRunning,
        GetExecutablePath: () => CoroqService.EngineExe,
        GetVersionTag: () => CoroqService.LoadState().Tag ?? "",
        CheckInstalledVersionAsync: CheckCoroqChannelAsync,
        ShowStatus: _ => RunnerColorLegendText.Text = _coroqStatus,
        Install: ShowCoroqInstallMenu,
        CheckForUpdatesAsync: CheckCoroqAsync,
        Play: CoroqPlay_Click,
        OpenSettings: _ => CoroqGameSettings_Click(this, new RoutedEventArgs()),
        Stop: CoroqStop_Click,
        ReleasesUrl: CoroqService.ReleasesPage)
    {
        PlayLabel = "▶  Launch Game",
        InstallToolTip = "Install Stable downloads the newest stable Coroq-windows-x64.zip. Select Version lets you pick any release.",
        Uninstall = new(RunnerIds.Coroq, StorageTarget.Installation)
    };

    private static async Task<UpdateStatus> CheckCoroqChannelAsync(string installedTag)
    {
        if (!CoroqService.IsInstalled) return UpdateStatus.NotInstalled;
        var channel = CoroqService.LoadState().Channel;
        var releases = await CoroqService.GetReleasesAsync().WaitAsync(TimeSpan.FromSeconds(25));
        if (releases.Count == 0) return UpdateStatus.Unknown;
        if (channel == "stable" && releases.All(r => r.PreRelease)) return UpdateStatus.Unknown;
        return CoroqService.FindUpdate(releases, installedTag, channel) != null
            ? UpdateStatus.UpdateAvailable
            : UpdateStatus.UpToDate;
    }

    private async Task CheckCoroqAsync()
    {
        if (!CoroqService.IsInstalled)
        {
            _coroqStatus = "Not installed. Click Install.";
            CoroqLog(_coroqStatus);
            UpdatePageRunnerUi();
            return;
        }
        var state = CoroqService.LoadState();
        _coroqBusy = true;
        _coroqStatus = "Checking for updates...";
        UpdatePageRunnerUi();
        try
        {
            var status = await CheckCoroqChannelAsync(state.Tag ?? "");
            if (_runnerRegistry.FindProfile(RunnerIds.Coroq) is { } profile)
                SetPageUpdate(profile, status == UpdateStatus.UpdateAvailable);
            _coroqStatus = status switch
            {
                UpdateStatus.UpdateAvailable => "A newer Coroq release is available. Use Install to update.",
                UpdateStatus.UpToDate => $"Up to date ({state.Tag}).",
                _ => "Could not check for updates right now."
            };
            CoroqLog(_coroqStatus);
        }
        catch (Exception ex)
        {
            _coroqStatus = "Could not check for updates: " + ex.Message;
            CoroqLog(_coroqStatus);
        }
        finally
        {
            _coroqBusy = false;
            UpdatePageRunnerUi();
        }
    }

    private void ShowCoroqInstallMenu()
    {
        if (_coroqBusy || _coroqRunning) return;
        var stable = new Button { Content = "Install Stable", Style = (Style)FindResource("MenuItemButton"), ToolTip = "The newest stable release." };
        var select = new Button { Content = "Select Version", Style = (Style)FindResource("MenuItemButton"), ToolTip = "Pick any release from the list, pre-releases included." };
        var menu = new Popup
        {
            Placement = PlacementMode.Bottom,
#if AVALONIA
            IsLightDismissEnabled = true,
#else
            StaysOpen = false,
            AllowsTransparency = true,
#endif
            PlacementTarget = InstallButton,
            Child = new Border
            {
                Style = (Style)FindResource("MenuSurface"),
                Child = new StackPanel { MinWidth = 220, Children = { stable, select } },
            },
        };
        stable.Click += (_, _) =>
        {
            menu.IsOpen = false;
            _ = CoroqInstallAsync(stable: true, pickedTag: null);
        };
        select.Click += async (_, _) =>
        {
            menu.IsOpen = false;
            await CoroqSelectVersionAsync();
        };
        _coroqInstallMenu = menu;
        menu.IsOpen = true;
    }

    private async Task CoroqSelectVersionAsync()
    {
        if (_coroqBusy || _coroqRunning) return;
        List<CoroqService.Release> releases;
        try { releases = await CoroqService.GetReleasesAsync(); }
        catch (Exception ex) { CoroqLog("ERROR: Could not load releases: " + ex.Message); return; }
        var tag = PickCoroqRelease(releases);
        if (tag != null) await CoroqInstallAsync(stable: false, pickedTag: tag);
    }

    private string? PickCoroqRelease(List<CoroqService.Release> releases)
    {
        if (releases.Count == 0)
        {
            CoroqLog("No Coroq releases with Coroq-windows-x64.zip were found.");
            return null;
        }
        string? picked = null;
        var list = new ListBox
        {
            Height = 300,
            Margin = new Thickness(0, 0, 0, 12),
            ItemsSource = releases.Select(r => r.Tag + (r.PreRelease ? "   (pre-release)" : "")).ToList(),
            SelectedIndex = 0,
        };
        var install = new Button
        {
            Content = "Install",
            Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 6, 18, 7),
            IsDefault = true,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        var window = new Window
        {
            Title = "Select Coroq version",
            Owner = this,
            Width = 380,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = ThemeBrushes.Get("Surface.Card"),
        };
        ThemeService.ApplyWindowTheme(window);
        install.Click += (_, _) =>
        {
            if (list.SelectedIndex < 0) return;
            picked = releases[list.SelectedIndex].Tag;
            window.Close();
        };
        window.Content = new StackPanel { Margin = new Thickness(20), Children = { list, install } };
        window.ShowDialog();
        return picked;
    }

    private async Task CoroqInstallAsync(bool stable, string? pickedTag)
    {
        bool first = CoroqService.LoadState().Tag == null;
        bool installed = false;
        _coroqBusy = true;
        _coroqStatus = "Preparing Coroq installation...";
        UpdatePageRunnerUi();
        try
        {
            var releases = await CoroqService.GetReleasesAsync();
            var chosen = stable
                ? CoroqService.LatestStable(releases) ?? throw new InvalidOperationException("No stable release was found.")
                : releases.FirstOrDefault(r => r.Tag == pickedTag) ?? throw new InvalidOperationException("No version was picked.");

            await CoroqService.InstallAsync(chosen, msg => Dispatcher.BeginInvoke(() =>
            {
                _coroqStatus = msg;
                CoroqLog(msg);
            }));

            var state = CoroqService.LoadState();
            state.Channel = stable ? "stable" : "select";
            CoroqService.SaveState(state);
            _coroqStatus = $"Installed {chosen.Tag}.";
            CoroqLog($"Installed {chosen.Tag} ({(stable ? "Install Stable" : "Select Version")}) in {CoroqService.Dir}.");
            SyncPageRunnerStates();
            RefreshLocationBars();
            installed = true;
        }
        catch (Exception ex)
        {
            _coroqStatus = "Installation failed: " + ex.Message;
            CoroqLog("ERROR: " + _coroqStatus);
        }
        finally
        {
            _coroqBusy = false;
            UpdatePageRunnerUi();
        }
        if (installed && first)
            CoroqGameSettings_Click(this, new RoutedEventArgs());
    }

    private string? ResolveCoroqGameExe()
    {
        if (!string.IsNullOrWhiteSpace(_config.GameExe) && File.Exists(_config.GameExe))
            return _config.GameExe;
        if (!string.IsNullOrWhiteSpace(_config.GameFolder))
        {
            var candidate = Path.Combine(_config.GameFolder, "game_scarlett_master.exe");
            if (File.Exists(candidate)) return candidate;
        }
        return null;
    }

    private async void CoroqPlay_Click(object sender, RoutedEventArgs e)
    {
        if (!CoroqService.IsInstalled || _coroqRunning || _coroqBusy || BlockedByRunningGame()) return;
        var gameExe = ResolveCoroqGameExe();
        if (gameExe == null)
        {
            LocBox.Show("Set your Game Folder / Game Executable in Settings first.", BuiltInRunners.Coroq.Title,
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!BeginSharedPlay(BuiltInRunners.Coroq)) return;

        var exe = CoroqService.EngineExe;
        var args = $"play -- \"{gameExe}\"";
        var cts = new CancellationTokenSource();
        _coroqCts = cts;
        _coroqRunning = true;
        _coroqStatus = "Running...";
        UpdatePageRunnerUi();
        DiscordRpcService.SetBuild(BuiltInRunners.Coroq.Title);
        PlayTimeStart(BuiltInRunners.Coroq);
        CoroqLog($"> \"{exe}\" {args}");
        HideRunProblem();
        var diagnosis = new RunDiagnosis(gameExe);
        var source = _runnerLogs.Get(RunnerIds.Coroq);
        void SetCoroqPrompt(string text) => Dispatcher.BeginInvoke(() => RunnerConsole.SetPromptFor(source, text));
        string? lastShown = null;
        try
        {
            void Line(string line)
            {
                CoroqLog(line);
                diagnosis.Watch(line);
                lastShown = null;
                SetCoroqPrompt("");
            }
            void Partial(string text)
            {
                var plain = TerminalText.StripControlSequences(text).Trim();
                if (plain.Length == 0 || plain == lastShown) return;
                lastShown = plain;
                SetCoroqPrompt(plain);
                Dispatcher.BeginInvoke(() => RunnerConsole.FocusInputFor(RunnerIds.Coroq));
            }
            var code = await ProcessRunner.RunInteractiveAsync(
                exe, args, CoroqService.Dir, Line,
                send => { _coroqSend = send; },
                cts.Token,
                partial: Partial);
            CoroqLog($"coroq-engine.exe exited with code {code}.");
            ShowRunProblem(diagnosis.Finish(code), CoroqLog);
        }
        catch (OperationCanceledException)
        {
            CoroqLog("Stopped.");
        }
        catch (Exception ex)
        {
            CoroqLog("ERROR: " + ex.Message);
        }
        finally
        {
            _coroqSend = null;
            _coroqCts = null;
            cts.Dispose();
            _coroqRunning = false;
            _coroqStatus = "";
            SetCoroqPrompt("");
            UpdatePageRunnerUi();
            DiscordRpcService.ClearBuild();
            if (PlayTimeStop(RunnerIds.Coroq) is { } played) CoroqLog(played);
        }
    }

    private void CoroqStop_Click(object sender, RoutedEventArgs e) => CoroqStop();

    private void CoroqStop() => _coroqCts?.Cancel();
}
