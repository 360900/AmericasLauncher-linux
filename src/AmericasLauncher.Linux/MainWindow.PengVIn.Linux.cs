// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// PengVIn on Launch Game (Linux only). Install opens a terminal for the first install and runs "pengvin update"
/// after that; Launch Game runs "pengvin run" with the Game Folder; the gear opens PengVIn's own window.
/// </summary>
public partial class MainWindow
{
    private void PengVInLog(string message) => _runnerLogs.Get(RunnerIds.PengVIn).Write(message);

    private bool _pengBusy;
    private bool _pengRunning;
    private CancellationTokenSource? _pengCts;
    private string _pengStatus = "";

    private const string PengVInAbout = "Native Linux runner. For AMD Radeon RX 6000, 7000 and 9000 cards.";

    private PageRunnerActions PengVInActions() => new(
        IsInstalled: () => PengVInService.IsInstalled,
        IsBusy: () => _pengBusy,
        IsRunning: () => _pengRunning,
        GetExecutablePath: () => PengVInService.Exe,
        GetVersionTag: PengVInService.InstalledCommit,
        CheckInstalledVersionAsync: _ => PengVInService.CheckAsync(refresh: false, PengVInLog),
        ShowStatus: _ => RunnerColorLegendText.Text = _pengStatus.Length > 0 ? _pengStatus : Localizer.T(PengVInAbout),
        Install: () => _ = PengVInInstallAsync(),
        CheckForUpdatesAsync: CheckPengVInAsync,
        Play: PengVInPlay_Click,
        OpenSettings: _ => OpenPengVInSettings(),
        Stop: PengVInStop_Click,
        ReleasesUrl: PengVInService.Page)
    {
        PlayLabel = "▶  Launch Game",
        InstallToolTip = "Builds and installs the newest signed PengVIn release.",
        Remove = UninstallPengVIn,
    };

    private void UninstallPengVIn()
    {
        if (_pengBusy || _pengRunning || !PengVInService.IsInstalled) return;
        if (LocBox.Show(
                $"Uninstall PengVIn?\n\nThis removes the program, its source and build files and its menu entries from {PengVInService.DataDir}.\n\nYour saves, mods and settings are kept. Radicle, Rust and the other tools it uses stay.",
                BuiltInRunners.PengVIn.Title, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try
        {
            PengVInService.Uninstall();
            _pengStatus = "Uninstalled. Your saves, mods and settings were kept.";
            if (_runnerRegistry.FindProfile(RunnerIds.PengVIn) is { } profile) SetPageUpdate(profile, false);
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            _pengStatus = "Could not uninstall PengVIn: " + ex.Message;
        }
        PengVInLog(_pengStatus);
        SyncPageRunnerStates();
        RefreshLocationBars();
        UpdatePageRunnerUi();
    }

    /// <summary>PengVIn says its NVIDIA support can take the whole PC down, so an NVIDIA player is told each time.</summary>
    private bool AcceptPengVInRisk() => !Proton.HasNvidia || LocBox.Show(
        "PengVIn's NVIDIA support is a preview. Its own notes say it is not ready to play and can freeze or restart the whole PC.\n\nContinue?",
        BuiltInRunners.PengVIn.Title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;

    private async Task PengVInInstallAsync()
    {
        if (_pengBusy || _pengRunning || !AcceptPengVInRisk()) return;
        var update = PengVInService.IsInstalled;
        _pengBusy = true;
        _pengStatus = update ? "Updating PengVIn..." : "Installing PengVIn in a terminal window...";
        PengVInLog(_pengStatus);
        UpdatePageRunnerUi();
        try
        {
            if (update)
            {
                var code = await PengVInService.UpdateAsync(PengVInLog);
                _pengStatus = code == 0 ? $"Up to date ({PengVInService.InstalledCommit()})." : PengVInService.UpdateProblem(code);
                if (code == 0 && _runnerRegistry.FindProfile(RunnerIds.PengVIn) is { } profile) SetPageUpdate(profile, false);
            }
            else
            {
                await InstallPengVInInTerminalAsync();
            }
        }
        catch (Exception ex)
        {
            _pengStatus = "Installation failed: " + ex.Message;
        }
        finally
        {
            _pengBusy = false;
            PengVInLog(_pengStatus);
            SyncPageRunnerStates();
            RefreshLocationBars();
            UpdatePageRunnerUi();
        }
    }

    private async Task InstallPengVInInTerminalAsync()
    {
        if (!PengVInService.StartInstall(out var script, out var statusFile, out var pidFile))
        {
            _pengStatus = $"No terminal program was found. Run this in a terminal: bash \"{script}\" \"{System.IO.Path.GetDirectoryName(script)}\"";
            return;
        }
        // Many terminals hand the command to an already running window and return at once, so the script itself
        // says when it is done (its status file), and whether it is still there (its process id).
        var started = DateTime.UtcNow;
        while (!System.IO.File.Exists(statusFile))
        {
            await Task.Delay(1500);
            if (System.IO.File.Exists(pidFile))
            {
                var pid = System.IO.File.ReadAllText(pidFile).Trim();
                if (pid.Length > 0 && !System.IO.Directory.Exists("/proc/" + pid)) break;
            }
            else if (DateTime.UtcNow - started > TimeSpan.FromSeconds(30))
            {
                _pengStatus = $"The terminal did not start. Run this in a terminal: bash \"{script}\" \"{System.IO.Path.GetDirectoryName(script)}\"";
                return;
            }
        }
        _pengStatus = PengVInService.IsInstalled
            ? $"Installed ({PengVInService.InstalledCommit()})."
            : "PengVIn was not installed. The terminal window says why.";
    }

    private async Task CheckPengVInAsync()
    {
        if (_pengBusy || _pengRunning) return;
        if (!PengVInService.IsInstalled)
        {
            _pengStatus = "Not installed. Click Install.";
            UpdatePageRunnerUi();
            return;
        }
        _pengBusy = true;
        _pengStatus = "Checking for updates...";
        UpdatePageRunnerUi();
        try
        {
            var status = await PengVInService.CheckAsync(refresh: true, PengVInLog);
            if (_runnerRegistry.FindProfile(RunnerIds.PengVIn) is { } profile)
                SetPageUpdate(profile, status == UpdateStatus.UpdateAvailable);
            _pengStatus = status switch
            {
                UpdateStatus.UpdateAvailable => "A newer PengVIn release is available. Press Update.",
                UpdateStatus.UpToDate => $"Up to date ({PengVInService.InstalledCommit()}).",
                _ => "Could not check for updates. The log says why."
            };
        }
        catch (Exception ex)
        {
            _pengStatus = "Could not check for updates: " + ex.Message;
        }
        finally
        {
            _pengBusy = false;
            PengVInLog(_pengStatus);
            UpdatePageRunnerUi();
        }
    }

    private void OpenPengVInSettings()
    {
        if (!PengVInService.IsInstalled)
        {
            _pengStatus = "Not installed. Click Install.";
            UpdatePageRunnerUi();
            return;
        }
        try { PengVInService.OpenSettings(); }
        catch (Exception ex) { PengVInLog("ERROR: Could not open PengVIn's window: " + ex.Message); }
    }

    private async void PengVInPlay_Click(object sender, RoutedEventArgs e)
    {
        if (!PengVInService.IsInstalled || _pengRunning || _pengBusy || BlockedByRunningGame()) return;
        var folder = !string.IsNullOrWhiteSpace(_config.GameFolder) ? _config.GameFolder
            : System.IO.Path.GetDirectoryName(_config.GameExe) ?? "";
        if (PengVInService.GameFolderProblem(folder) is { } problem)
        {
            LocBox.Show(problem, BuiltInRunners.PengVIn.Title, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!AcceptPengVInRisk() || !BeginSharedPlay(BuiltInRunners.PengVIn)) return;

        var cts = new CancellationTokenSource();
        _pengCts = cts;
        _pengRunning = true;
        _pengStatus = "Running...";
        UpdatePageRunnerUi();
        DiscordRpcService.SetBuild(BuiltInRunners.PengVIn.Title);
        PlayTimeStart(BuiltInRunners.PengVIn);
        HideRunProblem();
        PengVInLog($"> \"{PengVInService.Exe}\" run --game \"{folder}\"");
        IDisposable? awake = null;
        try
        {
            awake = await IdleInhibit.HoldAsync("A game is running", PengVInLog);
            var code = await PengVInService.RunAsync(folder, PengVInLog, cts.Token);
            PengVInLog($"PengVIn exited with code {code}.");
            if (PengVInService.RunProblemText(code) is { } why) PengVInLog("[!!] " + why);
        }
        catch (OperationCanceledException)
        {
            PengVInLog("Stopped.");
        }
        catch (Exception ex)
        {
            PengVInLog("ERROR: " + ex.Message);
        }
        finally
        {
            awake?.Dispose();
            _pengCts = null;
            cts.Dispose();
            _pengRunning = false;
            _pengStatus = "";
            UpdatePageRunnerUi();
            DiscordRpcService.ClearBuild();
            EndSharedPlay(RunnerIds.PengVIn);
            if (PlayTimeStop(RunnerIds.PengVIn) is { } played) PengVInLog(played);
        }
    }

    private void PengVInStop_Click(object sender, RoutedEventArgs e) => PengVInStop();

    private void PengVInStop() => _pengCts?.Cancel();
}
