// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Services;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// The truekeys card on the Mods page, for Vodka. The launcher downloads and checks the zip, extracts it, and runs
/// truekeys.exe "--install <game folder> --vodka" or "--uninstall <game folder>" from the command line. The game folder is
/// the launcher's game setting; nothing is asked on click. The launcher keeps the tag of the release it installed, so the
/// card can tell when a newer one is out.
/// </summary>
public partial class MainWindow
{
    private bool _trueKeysBusy;
    private string? _trueKeysLatestTag;
    private string? _trueKeysCheckError;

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
        if (_trueKeysCheckError != null) text = _trueKeysCheckError;
        TrueKeysStatusText.Text = text;
        TrueKeysInstallButton.IsEnabled = !_trueKeysBusy;
        TrueKeysCheckButton.IsEnabled = !_trueKeysBusy;
        TrueKeysDeleteButton.IsEnabled = !_trueKeysBusy && installed;
        TrueKeysSettingsButton.IsEnabled = installed;
    }

    /// <summary>Asks GitHub for the newest truekeys release and shows whether it is newer than the installed one.</summary>
    private const string TrueKeysRepoUrl = "https://github.com/FiveNine/truekeys";

    private void TrueKeysGitHub_Click(object sender, RoutedEventArgs e) =>
        AmericasLauncher.Services.ExternalLink.Open(TrueKeysRepoUrl);

    private async void TrueKeysCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_trueKeysBusy) return;
        _trueKeysBusy = true;
        _trueKeysCheckError = null;
        RefreshTrueKeysPanel();
        try
        {
            var release = await TrueKeysService.FetchLatestAsync();
            _trueKeysLatestTag = release.Tag;
        }
        catch (Exception ex)
        {
            _trueKeysCheckError = "Could not check for updates: " + ex.Message;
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
            _runnerLogs.Get(RunnerIds.Vodka).Write($"truekeys {(install ? "install" : "uninstall")} (exit {code}): {output}");
            var bindingsNote = code == 0 ? SetVodkaBindingsEnabled(install) : null;
            if (code == 0)
            {
                _config.TrueKeysInstalledTag = install ? tag ?? "" : "";
                _configService.Save(_config);
            }
            if (bindingsNote != null) _runnerLogs.Get(RunnerIds.Vodka).Write($"truekeys: {bindingsNote}");
            var text = string.IsNullOrWhiteSpace(output) ? "Done." : output;
            if (bindingsNote != null) text += "\n\n" + bindingsNote;
            LocBox.Show(text, "truekeys",
                MessageBoxButton.OK, code == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
        }
        catch (OperationCanceledException)
        {
            // The user did not accept a release without a hash list.
        }
        catch (Exception ex)
        {
            LocBox.Show(ex.Message, "truekeys", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _trueKeysBusy = false;
            RefreshTrueKeysPanel();
        }
    }

    /// <summary>
    /// VODKA's bindings.ini beside the vodka.exe that Launch Game starts: the installed release (also when its folder was
    /// moved), the player's own copy or the source build. Null when VODKA is not installed.
    /// </summary>
    private string? VodkaBindingsPath()
    {
        foreach (var profile in new[] { RuntimeVodkaProfile(), RuntimeVodkaContinuedProfile() })
        {
            if (profile is not null && VodkaOutputDir(profile) is { } dir && File.Exists(Path.Combine(dir, profile.Definition.Id == RunnerIds.VodkaContinued ? "vodka-continued.exe" : "vodka.exe")))
                return Path.Combine(dir, "bindings.ini");
        }
        return null;
    }

    /// <summary>
    /// Puts "Enabled = 0  # truekeys; before: ..." at the top of VODKA's bindings.ini on install, which switches VODKA's
    /// keyboard and mouse mode off. On uninstall it writes "Enabled = 1" at the top instead. Returns a note for the user when
    /// the file could not be changed, otherwise null.
    /// </summary>
    private string? SetVodkaBindingsEnabled(bool install)
    {
        try
        {
            var path = VodkaBindingsPath();
            if (!File.Exists(path))
                return "VODKA's bindings.ini was not found, so VODKA's keyboard mode could not be switched off. Start VODKA once, then reinstall truekeys.";

            var lines = File.ReadAllLines(path).ToList();
            string? prior = null;
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                var line = lines[i].TrimStart();
                if (!line.StartsWith("Enabled", StringComparison.OrdinalIgnoreCase) || !line.Contains('=')) continue;
                if (lines[i].Contains("truekeys", StringComparison.OrdinalIgnoreCase))
                {
                    var m = Regex.Match(lines[i], @"before:\s*(.+)$");
                    if (m.Success) prior ??= m.Groups[1].Value.Trim();
                }
                else
                {
                    prior ??= lines[i][(lines[i].IndexOf('=') + 1)..].Split('#')[0].Trim();
                }
                lines.RemoveAt(i);
            }

            if (install)
            {
                var before = string.IsNullOrEmpty(prior) ? "not set" : prior;
                lines.Insert(0, $"Enabled = 0  # truekeys; before: {before}");
            }
            else
            {
                lines.Insert(0, "Enabled = 1");
            }
            File.WriteAllLines(path, lines);
            _runnerLogs.Get(RunnerIds.Vodka).Write($"truekeys: {(install ? "Enabled = 0" : "Enabled = 1")} written to {path}");
            return null;
        }
        catch (Exception ex)
        {
            return "Could not change VODKA's bindings.ini: " + ex.Message;
        }
    }

    /// <summary>Downloads the newest release. Returns its truekeys.exe and tag. Asks first when the release has no hash list.</summary>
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
        using var proc = Process.Start(psi) ?? throw new InvalidOperationException("truekeys.exe did not start.");
        var stdout = proc.StandardOutput.ReadToEndAsync();
        var stderr = proc.StandardError.ReadToEndAsync();
        await proc.WaitForExitAsync();
        var text = (await stdout) + (await stderr);
        return (proc.ExitCode, text.Trim());
    }
}
