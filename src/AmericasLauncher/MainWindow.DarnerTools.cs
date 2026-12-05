// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Windows;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Darner's own download commands (darner get-dlss, darner get-fsr) and the settings file, from the Nvidia page.
/// </summary>
public partial class MainWindow
{
    private void NvGetDlss_Click(object sender, RoutedEventArgs e) => RunDarnerCommand("get-dlss");

    private void NvGetFsr_Click(object sender, RoutedEventArgs e) => RunDarnerCommand("get-fsr");

    /// <summary>
    /// Runs "darner.exe &lt;command&gt;" in its own window, which stays open after it finishes.
    /// Linux has no cmd.exe: there it runs through Proton like the game does, with its output in the Darner log.
    /// </summary>
    private void RunDarnerCommand(string command)
    {
        if (!NvidiaInstalled)
        {
            LocBox.Show("Install darner.exe first (Install last or Install old).", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (OperatingSystem.IsLinux())
        {
            _ = RunDarnerCommandInLogAsync(command);
            return;
        }
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe", $"/k \"\"{NvidiaExe}\" {command}\"")
            {
                UseShellExecute = true,
                WorkingDirectory = _config.NvidiaFolder
            });
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not start darner.exe: " + ex.Message, "Darner", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>Linux: "darner.exe &lt;command&gt;" through umu-run, its output in the Darner log; Stop and the input box work as for the game.</summary>
    private async Task RunDarnerCommandInLogAsync(string command)
    {
        if (_nvidiaRunning || _nvidiaBusy)
        {
            LocBox.Show("Stop the game before running this.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var exe = NvidiaExe;
        var cts = new CancellationTokenSource();
        _nvidiaCts = cts;
        _nvidiaRunning = true;
        UpdateNvidiaState();
        NvidiaLog($"> {exe} {command}");
        try
        {
            var code = await ProcessRunner.RunInteractiveAsync(
                exe, command, _config.NvidiaFolder, NvidiaLog, send => { _nvidiaSend = send; }, cts.Token);
            NvidiaLog($"darner.exe {command} exited with code {code}.");
        }
        catch (OperationCanceledException)
        {
            NvidiaLog("Stopped.");
        }
        catch (Exception ex)
        {
            NvidiaLog("ERROR: " + ex.Message);
        }
        finally
        {
            _nvidiaSend = null;
            _nvidiaCts = null;
            cts.Dispose();
            _nvidiaRunning = false;
            UpdateNvidiaState();
        }
    }

    private void NvOpenSettingsTxt_Click(object sender, RoutedEventArgs e)
    {
        var path = NvSettingsPath();
        if (!File.Exists(path))
        {
            LocBox.Show("darner-settings.txt does not exist yet. Start Darner once: the game creates it.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not open the file: " + ex.Message, "Darner", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
