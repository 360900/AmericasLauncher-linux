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
/// The Skip Player Inputs card on the Mods page. The mod works on the game's own code in memory, so it does not depend on
/// the runner: Install asks which installed runner gets it (Vodka, Vodka-RDNA, Larpcity, Larp More Better, VIctory -
/// Bogdy) and copies larp_skip_player_inputs.dll into that runner's mods folder.
/// </summary>
public partial class MainWindow
{
    private const string SkipInputsCaption = "Skip Player Inputs";
    private bool _skipInputsBusy;
    private string? _skipInputsLatestTag;
    private string? _skipInputsCheckError;

    /// <summary>One runner the mod can go into: its name and its mods folder.</summary>
    private sealed record SkipInputsTarget(BuiltInRunner Runner, string ModsFolder);

    /// <summary>The runners that are installed right now. Folders come from the runner's own settings.</summary>
    private List<SkipInputsTarget> SkipInputsTargets()
    {
        var list = new List<SkipInputsTarget>();
        var vodka = RuntimeVodkaProfile();
        var vodkaFolder = vodka == null ? null : VodkaOutputDir(vodka);
        if (vodkaFolder != null && File.Exists(Path.Combine(vodkaFolder, "vodka.exe")))
            list.Add(new SkipInputsTarget(BuiltInRunners.Vodka, Path.Combine(vodkaFolder, "mods")));

        var rdna = RuntimeVodkaRdnaProfile();
        var rdnaFolder = rdna == null ? null : VodkaOutputDir(rdna);
        if (rdnaFolder != null && File.Exists(Path.Combine(rdnaFolder, "vodka.exe")))
            list.Add(new SkipInputsTarget(BuiltInRunners.VodkaRdna, Path.Combine(rdnaFolder, "mods")));
            var continuedFolder = RuntimeVodkaContinuedProfile() is { } continued ? VodkaOutputDir(continued) : null;
            if (continuedFolder != null && File.Exists(Path.Combine(continuedFolder, "vodka-continued.exe")))
                list.Add(new SkipInputsTarget(BuiltInRunners.VodkaContinued, Path.Combine(continuedFolder, "mods")));

        var community = CnfCommunityFolder;
        if (File.Exists(Path.Combine(community, "bin", "larp.exe")))
            list.Add(new SkipInputsTarget(BuiltInRunners.CnfCommunity, Path.Combine(community, "mods")));

        if (LmbService.IsInstalled)
            list.Add(new SkipInputsTarget(BuiltInRunners.Lmb, Path.Combine(LmbService.Root, "mods")));

        if (File.Exists(BogdyPackage.ExePath))
            list.Add(new SkipInputsTarget(BuiltInRunners.Bogdy, Path.Combine(BogdyPackage.Root, "mods")));

        if (File.Exists(Path.Combine(TequilaService.BinDir, "tequila.exe")))
            list.Add(new SkipInputsTarget(BuiltInRunners.Tequila, TequilaService.ModsDir));
        return list;
    }

    private void RefreshSkipInputsPanel()
    {
        if (SkipInputsStatusText == null) return;
        var targets = SkipInputsTargets();
        var installed = targets.Where(t => SkipPlayerInputsService.DllInstalled(t.ModsFolder)).Select(t => t.Runner.Title).ToList();
        var tag = _config.SkipInputsInstalledTag;
        var where = string.Join(", ", installed);
        string text;
        if (targets.Count == 0) text = "No supported runner is installed yet (Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy).";
        else if (installed.Count == 0)
            text = _skipInputsLatestTag == null ? "Not installed." : $"Not installed. Latest version: {_skipInputsLatestTag}.";
        else if (string.IsNullOrEmpty(tag)) text = $"Installed in {where}.";
        else if (_skipInputsLatestTag == null) text = $"Installed in {where}: {tag}.";
        else if (string.Equals(tag, _skipInputsLatestTag, StringComparison.OrdinalIgnoreCase)) text = $"Installed in {where}: {tag}. Up to date.";
        else text = $"Installed in {where}: {tag}. Newer version {_skipInputsLatestTag} is out: press Install.";
        if (_skipInputsCheckError != null) text = _skipInputsCheckError;
        SkipInputsStatusText.Text = text;
        SkipInputsInstallButton.IsEnabled = !_skipInputsBusy && targets.Count > 0;
        SkipInputsCheckButton.IsEnabled = !_skipInputsBusy;
        SkipInputsDeleteButton.IsEnabled = !_skipInputsBusy && installed.Count > 0;
        SkipInputsLogButton.IsEnabled = !_skipInputsBusy;
    }

    private void SkipInputsGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(SkipPlayerInputsService.RepoUrl);

    private async void SkipInputsCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_skipInputsBusy) return;
        _skipInputsBusy = true;
        _skipInputsCheckError = null;
        RefreshSkipInputsPanel();
        try
        {
            _skipInputsLatestTag = (await SkipPlayerInputsService.FetchLatestAsync()).Tag;
        }
        catch (Exception ex)
        {
            _skipInputsCheckError = $"Could not check for updates: {ex.Message}";
        }
        finally
        {
            _skipInputsBusy = false;
            RefreshSkipInputsPanel();
        }
    }

    /// <summary>Asks which installed runner gets the mod. One button per runner and a Cancel; null when the user cancels.</summary>
    private SkipInputsTarget? PickSkipInputsTarget(IReadOnlyList<SkipInputsTarget> targets)
    {
        SkipInputsTarget? picked = null;
        var win = NewDialog(SkipInputsCaption, 380, 170 + 40 * targets.Count);
        var stack = new StackPanel();
        stack.Children.Add(Txt("Add Skip Player Inputs to which runner?"));
        foreach (var t in targets)
        {
            var target = t;
            var button = new Button
            {
                Content = t.Runner.Title, Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8),
                Margin = new Thickness(0, 0, 0, 8), HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left
            };
            button.Click += (_, _) => { picked = target; win.Close(); };
            stack.Children.Add(button);
        }
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(stack, cancel);
        win.ShowDialog();
        return picked;
    }

    private async void SkipInputsInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_skipInputsBusy) return;
        var targets = SkipInputsTargets();
        if (targets.Count == 0)
        {
            LocBox.Show("No supported runner is installed yet. Install Vodka, Vodka-RDNA, Larpcity, Larp More Better, VIctory - Bogdy or Tequila first.", SkipInputsCaption,
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (_launchCts != null)
        {
            LocBox.Show("Close the game first, then install Skip Player Inputs.", SkipInputsCaption,
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (PickSkipInputsTarget(targets) is not { } target) return;

        _skipInputsBusy = true;
        _skipInputsCheckError = null;
        RefreshSkipInputsPanel();
        try
        {
            var release = await SkipPlayerInputsService.FetchLatestAsync();
            _skipInputsLatestTag = release.Tag;
            string dll;
            try
            {
                dll = await SkipPlayerInputsService.PrepareAsync(release, allowUnverified: false);
            }
            catch (SkipPlayerInputsService.UnverifiedReleaseException)
            {
                if (LocBox.Show("This Skip Player Inputs release has no SHA-256 list, so its download cannot be checked. Install it anyway?",
                        SkipInputsCaption, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    return;
                dll = await SkipPlayerInputsService.PrepareAsync(release, allowUnverified: true);
            }

            SkipPlayerInputsService.CopyDll(dll, target.ModsFolder);
            _runnerLogs.Get(target.Runner.Id).Write($"Skip Player Inputs: mods\\{SkipPlayerInputsService.DllName} copied");
            _config.SkipInputsInstalledTag = release.Tag;
            _configService.Save(_config);
            LocBox.Show($"Skip Player Inputs {release.Tag} is installed in {target.Runner.Title}. The next start goes straight into the game.",
                SkipInputsCaption, MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            _runnerLogs.Get(target.Runner.Id).Write($"Skip Player Inputs install: {ex.Message}");
            _skipInputsCheckError = $"Install failed: {ex.Message}";
            LocBox.Show(ex.Message, SkipInputsCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _skipInputsBusy = false;
            RefreshSkipInputsPanel();
        }
    }

    /// <summary>Opens the log the mod writes beside its DLL, from the first runner that has one.</summary>
    private void SkipInputsLog_Click(object sender, RoutedEventArgs e)
    {
        var file = SkipInputsTargets()
            .Select(t => Path.Combine(t.ModsFolder, SkipPlayerInputsService.LogName))
            .FirstOrDefault(File.Exists);
        if (file == null)
        {
            LocBox.Show("The mod writes its log the first time the game starts with it. Start the game once, then press this again.",
                SkipInputsCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            LocBox.Show($"Could not open the log: {ex.Message}", SkipInputsCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void SkipInputsDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_skipInputsBusy) return;
        if (_launchCts != null)
        {
            LocBox.Show("Close the game first, then remove Skip Player Inputs.", SkipInputsCaption,
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var targets = SkipInputsTargets().Where(t => SkipPlayerInputsService.DllInstalled(t.ModsFolder)).ToList();
        if (targets.Count == 0) return;
        if (LocBox.Show("Remove Skip Player Inputs? Its DLL is deleted from each runner that has it. The start screen is back on the next start.",
                SkipInputsCaption, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try
        {
            foreach (var t in targets)
            {
                SkipPlayerInputsService.DeleteDll(t.ModsFolder);
                _runnerLogs.Get(t.Runner.Id).Write($"Skip Player Inputs: {SkipPlayerInputsService.DllName} removed");
            }
            _config.SkipInputsInstalledTag = "";
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            LocBox.Show(ex.Message, SkipInputsCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        RefreshSkipInputsPanel();
    }
}
