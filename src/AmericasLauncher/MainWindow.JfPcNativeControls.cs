// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The JF PC Native Controls card on the Mods page. Install puts mods\native_input.dll into every runner that is installed
/// and supported (Vodka, Vodka-RDNA, Larpcity, Larp More Better, VIctory - Bogdy); no choice is asked. The runners that read
/// an env.ini get the mod's lines, and their own env.ini is kept as env-old.ini until the mod is removed.
/// </summary>
public partial class MainWindow
{
    private bool _jfBusy;
    private string? _jfLatestTag;
    private string? _jfCheckError;

    /// <summary>One runner the mod can go into: its mods folder, and the folder its env.ini goes in when it reads one.</summary>
    private sealed record JfTarget(BuiltInRunner Runner, string RunnerFolder, string ModsFolder, bool UsesEnv);

    /// <summary>The runners that are installed right now. Folders come from the runner's own settings.</summary>
    private List<JfTarget> JfTargets()
    {
        var list = new List<JfTarget>();
        var vodka = RuntimeVodkaProfile();
        var vodkaFolder = vodka == null ? null : VodkaOutputDir(vodka);
        if (vodkaFolder != null && File.Exists(Path.Combine(vodkaFolder, "vodka.exe")))
            list.Add(new JfTarget(BuiltInRunners.Vodka, vodkaFolder, Path.Combine(vodkaFolder, "mods"), false));

        var vodkaRdna = RuntimeVodkaRdnaProfile();
        var vodkaRdnaFolder = vodkaRdna == null ? null : VodkaOutputDir(vodkaRdna);
        if (vodkaRdnaFolder != null && File.Exists(Path.Combine(vodkaRdnaFolder, "vodka.exe")))
            list.Add(new JfTarget(BuiltInRunners.VodkaRdna, vodkaRdnaFolder, Path.Combine(vodkaRdnaFolder, "mods"), false));
            var vodkaContinued = RuntimeVodkaContinuedProfile();
            var vodkaContinuedFolder = vodkaContinued == null ? null : VodkaOutputDir(vodkaContinued);
            if (vodkaContinuedFolder != null && File.Exists(Path.Combine(vodkaContinuedFolder, "vodka-continued.exe")))
                list.Add(new JfTarget(BuiltInRunners.VodkaContinued, vodkaContinuedFolder, Path.Combine(vodkaContinuedFolder, "mods"), false));

        var community = CnfCommunityFolder;
        if (File.Exists(Path.Combine(community, "bin", "larp.exe")))
            list.Add(new JfTarget(BuiltInRunners.CnfCommunity, community, Path.Combine(community, "mods"), true));

        if (LmbService.IsInstalled)
            list.Add(new JfTarget(BuiltInRunners.Lmb, LmbService.Root, Path.Combine(LmbService.Root, "mods"), true));

        if (File.Exists(BogdyPackage.ExePath))
            list.Add(new JfTarget(BuiltInRunners.Bogdy, BogdyPackage.Root, Path.Combine(BogdyPackage.Root, "mods"), true));

        if (TequilaService.IsInstalled)
            list.Add(new JfTarget(BuiltInRunners.Tequila, TequilaService.RunnerDir, TequilaService.ModsDir, false));
        return list;
    }

    private void RefreshJfPanel()
    {
        if (JfPcStatusText == null) return;
        var targets = JfTargets();
        var installed = targets.Where(t => JfPcNativeControlsService.DllInstalled(t.ModsFolder)).Select(t => t.Runner.Title).ToList();
        var installedTag = _config.JfPcInstalledTag;
        string text;
        if (targets.Count == 0) text = "No supported runner is installed yet (Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy).";
        else if (installed.Count == 0)
        {
            text = "Not installed.";
            if (_jfLatestTag != null) text += $" Latest version: {_jfLatestTag}.";
        }
        else
        {
            text = $"Installed in {string.Join(", ", installed)}" + (string.IsNullOrEmpty(installedTag) ? "." : $": {installedTag}.");
            if (_jfLatestTag != null)
                text += string.Equals(installedTag, _jfLatestTag, StringComparison.OrdinalIgnoreCase)
                    ? " Up to date."
                    : $" Newer version {_jfLatestTag} is out: press Install.";
        }
        if (_jfCheckError != null) text = _jfCheckError;
        JfPcStatusText.Text = text;
        JfPcRunnersText.Text = installed.Count == 0 ? "Not installed for any runner." : "Installed for: " + string.Join(", ", installed);
        JfPcInstallButton.IsEnabled = !_jfBusy && targets.Count > 0;
        JfPcCheckButton.IsEnabled = !_jfBusy;
        JfPcDeleteButton.IsEnabled = !_jfBusy && installed.Count > 0;
        JfPcKeybindsButton.IsEnabled = !_jfBusy;
    }

    private void JfPcGitHub_Click(object sender, RoutedEventArgs e) =>
        AmericasLauncher.Services.ExternalLink.Open(JfPcNativeControlsService.RepoUrl);

    private async void JfPcCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_jfBusy) return;
        _jfBusy = true;
        _jfCheckError = null;
        RefreshJfPanel();
        try
        {
            var release = await JfPcNativeControlsService.FetchLatestAsync();
            _jfLatestTag = release.Tag;
        }
        catch (Exception ex)
        {
            _jfCheckError = "Could not check for updates: " + ex.Message;
        }
        finally
        {
            _jfBusy = false;
            RefreshJfPanel();
        }
    }

    private async void JfPcInstall_Click(object sender, RoutedEventArgs e) => await JfPcInstallAsync();

    /// <summary>Asks which installed runner gets the mod. One button per runner and a Cancel; null when the user cancels.</summary>
    private JfTarget? PickJfTarget(IReadOnlyList<JfTarget> targets)
    {
        JfTarget? picked = null;
        var win = NewDialog("JF PC Native Controls", 380, 170 + 40 * targets.Count);
        var buttons = new List<Button>();
        foreach (var t in targets)
        {
            var target = t;
            var button = new Button
            {
                Content = t.Runner.Title, Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8),
                Margin = new Thickness(0, 0, 0, 8), HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left
            };
            button.Click += (_, _) => { picked = target; win.Close(); };
            buttons.Add(button);
        }
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        cancel.Click += (_, _) => win.Close();
        var stack = new StackPanel();
        stack.Children.Add(Txt("Add JF PC Native Controls to which runner?"));
        foreach (var b in buttons) stack.Children.Add(b);
        win.Content = DialogLayout(stack, cancel);
        win.ShowDialog();
        return picked;
    }

    private async Task JfPcInstallAsync()
    {
        if (_jfBusy) return;
        var targets = JfTargets();
        if (targets.Count == 0)
        {
            LocBox.Show("No supported runner is installed yet. Install Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy first.",
                "JF PC Native Controls", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (_launchCts != null)
        {
            LocBox.Show("Close the game first, then install JF PC Native Controls.", "JF PC Native Controls",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var chosen = PickJfTarget(targets);
        if (chosen == null) return;
        targets = [chosen];

        _jfBusy = true;
        _jfCheckError = null;
        RefreshJfPanel();
        try
        {
            var release = await JfPcNativeControlsService.FetchLatestAsync();
            _jfLatestTag = release.Tag;
            string dll;
            try
            {
                dll = await JfPcNativeControlsService.PrepareAsync(release, allowUnverified: false);
            }
            catch (JfPcNativeControlsService.UnverifiedReleaseException)
            {
                if (LocBox.Show(
                        "This JF PC Native Controls release has no SHA-256 list, so its download cannot be checked. Install it anyway?",
                        "JF PC Native Controls", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    return;
                dll = await JfPcNativeControlsService.PrepareAsync(release, allowUnverified: true);
            }

            var lines = new List<string>();
            foreach (var t in targets)
            {
                JfPcNativeControlsService.CopyDll(dll, t.ModsFolder);
                var line = "mods\\native_input.dll copied";
                if (t.UsesEnv) line += "; " + JfPcNativeControlsService.ApplyEnv(t.RunnerFolder);
                lines.Add($"{t.Runner.Title}: {line}");
                _runnerLogs.Get(t.Runner.Id).Write("JF PC Native Controls: " + line);
            }
            _config.JfPcInstalledTag = release.Tag;
            _configService.Save(_config);
            LocBox.Show(
                $"JF PC Native Controls {release.Tag} is installed.\n\n" + string.Join("\n", lines) +
                "\n\nDo not run it together with another keyboard and mouse mod.",
                "JF PC Native Controls", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            _jfCheckError = "Install failed: " + ex.Message;
            LocBox.Show(ex.Message, "JF PC Native Controls", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _jfBusy = false;
            RefreshJfPanel();
        }
    }

    private void JfPcKeybinds_Click(object sender, RoutedEventArgs e)
    {
        var file = JfTargets()
            .Select(t => Path.Combine(t.ModsFolder, "native-input", "native-bindings.ini"))
            .FirstOrDefault(File.Exists);
        if (file == null)
        {
            LocBox.Show("native-bindings.ini is made the first time the game starts with the mod. Start the game once, close it, then press this again.",
                "JF PC Native Controls", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not open native-bindings.ini: " + ex.Message, "JF PC Native Controls",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void JfPcDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_jfBusy) return;
        if (_launchCts != null)
        {
            LocBox.Show("Close the game first, then remove JF PC Native Controls.", "JF PC Native Controls",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var targets = JfTargets().Where(t => JfPcNativeControlsService.DllInstalled(t.ModsFolder)).ToList();
        if (targets.Count == 0) return;
        if (LocBox.Show(
                "Remove JF PC Native Controls? Its DLL is deleted from each runner. Where the launcher changed a runner's env.ini, the original file is put back. Your key settings in native-input\\ are kept.",
                "JF PC Native Controls", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try
        {
            foreach (var t in targets)
            {
                JfPcNativeControlsService.DeleteDll(t.ModsFolder);
                var line = "native_input.dll removed";
                if (t.UsesEnv)
                {
                    var env = JfPcNativeControlsService.RevertEnv(t.RunnerFolder);
                    if (env != null) line += "; " + env;
                }
                _runnerLogs.Get(t.Runner.Id).Write("JF PC Native Controls: " + line);
            }
            _config.JfPcInstalledTag = "";
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            LocBox.Show(ex.Message, "JF PC Native Controls", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        RefreshJfPanel();
    }
}
