// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Darner's own download commands (darner get-dlss, darner get-fsr) and the settings file, from the Darner page.
/// </summary>
public partial class MainWindow
{
    private void NvGetDlss_Click(object sender, RoutedEventArgs e) => RunDarnerCommand("get-dlss");

    private void NvGetFsr_Click(object sender, RoutedEventArgs e) => RunDarnerCommand("get-fsr");

    private void DarnerRuntime_Click(object sender, RoutedEventArgs e) => ShowDarnerRuntimeDialog();

    /// <summary>The Darner card's Runtime window: NVIDIA's and AMD's files through darner.exe, and SDL3.dll beside it.</summary>
    private void ShowDarnerRuntimeDialog()
    {
        var dlss = RuntimeChoice("Get DLSS Runtime");
        var fsr = RuntimeChoice("Get FSR Runtime");
        var sdl = RuntimeChoice("Get SDL3 (Controller Support)");
        var status = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0), Foreground = ThemeBrushes.Get("Text.Body") };
        dlss.Click += (_, _) => RunDarnerCommand("get-dlss");
        fsr.Click += (_, _) => RunDarnerCommand("get-fsr");
        sdl.Click += async (_, _) =>
        {
            sdl.IsEnabled = false;
            status.Text = Localizer.T("Downloading SDL3...");
            var ok = await DownloadDarnerSdlAsync();
            status.Text = Localizer.T(ok ? "SDL3.dll is in the Darner folder." : "SDL3 download failed. See the log.");
            sdl.IsEnabled = true;
        };
        var window = NewDialog(BuiltInRunners.Darner.Title + " - Runtime", 420, 300);
        window.Content = new StackPanel { Margin = new Thickness(20), Children = { dlss, fsr, sdl, status } };
        window.ShowDialog();
    }

    private Button RuntimeChoice(string text) => new()
    {
        Content = text,
        Style = (Style)FindResource("SecondaryButton"),
        Padding = new Thickness(18, 8, 18, 9),
        Margin = new Thickness(0, 0, 0, 10),
    };

    /// <summary>SDL3.dll from Vodka's runtime download (same file and hash check), placed directly beside darner.exe.</summary>
    private async Task<bool> DownloadDarnerSdlAsync()
    {
        if (!DarnerInstalled || _runnerRegistry.FindProfile(RunnerIds.Vodka) is not { } vodka) return false;
        try
        {
            return await DownloadVodkaRuntimesAsync(vodka, ["SDL3"], _ => { }, _config.DarnerFolder, RunnerIds.Darner);
        }
        catch (Exception ex)
        {
            DarnerLog("SDL3 download failed: " + ex.Message);
            return false;
        }
    }

    /// <summary>Runs "darner.exe &lt;command&gt;" in its own window, which stays open after it finishes.</summary>
    private void RunDarnerCommand(string command)
    {
        if (!DarnerInstalled)
        {
            LocBox.Show("Install darner.exe first (Install last or Install old).", BuiltInRunners.Darner.Title, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe", $"/k \"\"{DarnerExe}\" {command}\"")
            {
                UseShellExecute = true,
                WorkingDirectory = _config.DarnerFolder
            });
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not start darner.exe: " + ex.Message, BuiltInRunners.Darner.Title, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void NvOpenSettingsTxt_Click(object sender, RoutedEventArgs e)
    {
        var path = NvSettingsPath();
        if (!File.Exists(path))
        {
            LocBox.Show("darner-settings.txt does not exist yet. Start Darner once: the game creates it.", BuiltInRunners.Darner.Title, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not open the file: " + ex.Message, BuiltInRunners.Darner.Title, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
