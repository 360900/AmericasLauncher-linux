// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The truekeys card on the Mods page, for Vodka. The release's own installer does the work: the launcher downloads and
/// checks the zip, extracts it, and runs "--install" or "--uninstall" on the game's folder. The launcher keeps the tag of
/// the release it installed, so the card can tell when a newer one is out.
/// On Linux the release has a native installer, run directly (Proton is not involved).
/// </summary>
public partial class MainWindow
{
    private bool _trueKeysBusy;
    private string? _trueKeysLatestTag;

    /// <summary>
    /// The game's folder, the one with the supported game.exe (the launcher's game setting). truekeys' installer looks
    /// for that exe by its SHA-256 there; vodka.exe is the host and is not the game, so it is not used. Null when the game is not set.
    /// </summary>
    private string? TrueKeysGameFolder() =>
        GamePathProblem() == null && Directory.Exists(_config.GameFolder) ? _config.GameFolder : null;

    private static bool TrueKeysInstalledIn(string dir) =>
        File.Exists(Path.Combine(dir, "truekeys.ini")) && File.Exists(Path.Combine(dir, "input_icons_truekeys.gfx"));

    private void RefreshTrueKeysPanel()
    {
        if (TrueKeysStatusText == null) return;
        var dir = TrueKeysGameFolder();
        bool installed = dir != null && TrueKeysInstalledIn(dir);
        var installedTag = _config.TrueKeysInstalledTag;
        string text;
        if (dir == null) text = "Set the game first: its folder and game.exe.";
        else if (installed)
        {
            text = string.IsNullOrEmpty(installedTag) ? "Installed: version unknown." : $"Installed: {installedTag}.";
            if (_trueKeysLatestTag != null)
                text += string.Equals(installedTag, _trueKeysLatestTag, StringComparison.OrdinalIgnoreCase)
                    ? " Up to date."
                    : $" Newer version {_trueKeysLatestTag} is out: press Install.";
        }
        else
        {
            text = "Not installed.";
            if (_trueKeysLatestTag != null) text += $" Latest version: {_trueKeysLatestTag}.";
        }
        TrueKeysStatusText.Text = text;
        TrueKeysInstallButton.IsEnabled = !_trueKeysBusy;
        TrueKeysCheckButton.IsEnabled = !_trueKeysBusy;
        TrueKeysDeleteButton.IsEnabled = !_trueKeysBusy && installed;
        TrueKeysSettingsButton.IsEnabled = installed;
    }

    /// <summary>Asks GitHub for the newest truekeys release and shows whether it is newer than the installed one.</summary>
    private async void TrueKeysCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_trueKeysBusy) return;
        _trueKeysBusy = true;
        RefreshTrueKeysPanel();
        try
        {
            var release = await TrueKeysService.FetchLatestAsync();
            _trueKeysLatestTag = release.Tag;
            var installed = _config.TrueKeysInstalledTag;
            if (string.IsNullOrEmpty(installed))
                LocBox.Show($"Latest version: {release.Tag}. Press Install to install it.", "truekeys",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            else if (string.Equals(installed, release.Tag, StringComparison.OrdinalIgnoreCase))
                LocBox.Show($"You have the latest version ({release.Tag}).", "truekeys",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            else
                LocBox.Show($"A newer version is out: {release.Tag} (you have {installed}). Press Install to update.",
                    "truekeys", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            Log($"truekeys check: {ex.Message}");
            LocBox.Show("Could not check for updates: " + ex.Message, "truekeys",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _trueKeysBusy = false;
            RefreshTrueKeysPanel();
        }
    }

    /// <summary>Opens truekeys.ini (the bindings and settings) in the default editor.</summary>
    private void TrueKeysSettings_Click(object sender, RoutedEventArgs e)
    {
        var dir = TrueKeysGameFolder();
        var file = dir == null ? null : Path.Combine(dir, "truekeys.ini");
        if (file == null || !File.Exists(file))
        {
            LocBox.Show("truekeys is not installed in the game folder yet.", "truekeys",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not open truekeys.ini: " + ex.Message, "truekeys",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async void TrueKeysInstall_Click(object sender, RoutedEventArgs e) => await TrueKeysRunAsync(install: true);

    private async void TrueKeysDelete_Click(object sender, RoutedEventArgs e)
    {
        if (LocBox.Show(
                "Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it.",
                "truekeys", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        await TrueKeysRunAsync(install: false);
    }

    private async Task TrueKeysRunAsync(bool install)
    {
        if (_trueKeysBusy) return;
        var dir = TrueKeysGameFolder();
        if (dir == null)
        {
            LocBox.Show("Set the game first (its folder and game.exe). truekeys goes into the game's folder.", "truekeys",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (_launchCts != null)
        {
            LocBox.Show("Close the game first, then install or remove truekeys.", "truekeys",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _trueKeysBusy = true;
        RefreshTrueKeysPanel();
        try
        {
            string installer;
            string? tag = null;
            if (install)
                (installer, tag) = await TrueKeysInstallerAsync();
            else
                installer = TrueKeysService.FindAnyInstaller() ?? (await TrueKeysInstallerAsync()).Installer;

            // The game runs under Vodka, so VODKA's own keyboard and mouse mode is switched off for truekeys (--vodka).
            var options = install ? new[] { "--vodka" } : Array.Empty<string>();
            var (code, output) = await TrueKeysInstallerRunAsync(installer, install ? "--install" : "--uninstall", dir, options);
            Log($"truekeys {(install ? "install" : "uninstall")} (exit {code}): {output}");
            if (code == 0)
            {
                _config.TrueKeysInstalledTag = install ? tag ?? "" : "";
                _configService.Save(_config);
            }
            LocBox.Show(string.IsNullOrWhiteSpace(output) ? "Done." : output, "truekeys",
                MessageBoxButton.OK, code == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
        }
        catch (OperationCanceledException)
        {
            // The user did not accept a release without a hash list.
        }
        catch (Exception ex)
        {
            Log($"truekeys: {ex.Message}");
            LocBox.Show(ex.Message, "truekeys", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _trueKeysBusy = false;
            RefreshTrueKeysPanel();
        }
    }

    /// <summary>Downloads the newest release. Returns its installer and tag. Asks first when the release has no hash list.</summary>
    private async Task<(string Installer, string Tag)> TrueKeysInstallerAsync()
    {
        var release = await TrueKeysService.FetchLatestAsync();
        _trueKeysLatestTag = release.Tag;
        try
        {
            return (await TrueKeysService.PrepareAsync(release), release.Tag);
        }
        catch (TrueKeysService.UnverifiedReleaseException)
        {
            if (LocBox.Show(
                    "This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway?",
                    "truekeys", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                throw new OperationCanceledException();
            return (await TrueKeysService.PrepareAsync(release, allowUnverified: true), release.Tag);
        }
    }

    private static async Task<(int Code, string Output)> TrueKeysInstallerRunAsync(string installer, string flag, string gameDir, string[] options)
    {
        var psi = new ProcessStartInfo(installer)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            WorkingDirectory = Path.GetDirectoryName(installer) ?? "",
        };
        psi.ArgumentList.Add(flag);
        psi.ArgumentList.Add(gameDir);
        foreach (var option in options) psi.ArgumentList.Add(option);
        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("truekeys-installer.exe did not start.");
        var stdout = proc.StandardOutput.ReadToEndAsync();
        var stderr = proc.StandardError.ReadToEndAsync();
        await proc.WaitForExitAsync();
        var text = (await stdout) + (await stderr);
        return (proc.ExitCode, text.Trim());
    }
}
