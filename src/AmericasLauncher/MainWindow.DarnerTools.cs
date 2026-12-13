// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
#endif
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
    /// Linux has no cmd.exe (nor the PowerShell darner.exe uses for these): there the launcher fetches the files itself.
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

    /// <summary>
    /// Linux: darner.exe fetches these with a Windows PowerShell script, which Proton does not have, so the launcher
    /// fetches the same files into the same folders itself. Output goes to the Darner log; Stop cancels.
    /// </summary>
    private async Task RunDarnerCommandInLogAsync(string command)
    {
        if (_nvidiaRunning || _nvidiaBusy)
        {
            LocBox.Show("Stop the game before running this.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var cts = new CancellationTokenSource();
        _nvidiaCts = cts;
        _nvidiaRunning = true;
        UpdateNvidiaState();
        NvidiaLog($"> darner {command}");
        try
        {
            var ok = command == "get-dlss"
                ? await DarnerSdkService.GetDlssAsync(NvidiaLog, cts.Token)
                : await DarnerSdkService.GetFsrAsync(NvidiaLog, cts.Token);
            if (!ok) NvidiaLog("[!!] The files did not all arrive (see above).");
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
