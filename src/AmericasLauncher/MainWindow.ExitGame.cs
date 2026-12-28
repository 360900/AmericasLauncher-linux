// SPDX-License-Identifier: GPL-2.0-only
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
/// The Exit Game card on the Mods page. The mod works on the game's own code in memory, so it does not depend on the
/// runner: Install asks which installed runner gets it (Vodka, Vodka-RDNA, Larpcity, Larp More Better, VIctory - Bogdy)
/// and copies larp_exit_game.dll into that runner's mods folder.
/// </summary>
public partial class MainWindow
{
    private const string ExitGameCaption = "Exit Game";
    private bool _exitGameBusy;
    private string? _exitGameLatestTag;
    private string? _exitGameCheckError;

    /// <summary>One runner the mod can go into: its name and its mods folder.</summary>
    private sealed record ExitGameTarget(BuiltInRunner Runner, string ModsFolder);

    /// <summary>The runners that are installed right now. Folders come from the runner's own settings.</summary>
    private List<ExitGameTarget> ExitGameTargets()
    {
        var list = new List<ExitGameTarget>();
        var vodka = RuntimeVodkaProfile();
        var vodkaFolder = vodka == null ? null : VodkaOutputDir(vodka);
        if (vodkaFolder != null && File.Exists(Path.Combine(vodkaFolder, "vodka.exe")))
            list.Add(new ExitGameTarget(BuiltInRunners.Vodka, Path.Combine(vodkaFolder, "mods")));

        var rdna = RuntimeVodkaRdnaProfile();
        var rdnaFolder = rdna == null ? null : VodkaOutputDir(rdna);
        if (rdnaFolder != null && File.Exists(Path.Combine(rdnaFolder, "vodka.exe")))
            list.Add(new ExitGameTarget(BuiltInRunners.VodkaRdna, Path.Combine(rdnaFolder, "mods")));
            var continuedFolder = RuntimeVodkaContinuedProfile() is { } continued ? VodkaOutputDir(continued) : null;
            if (continuedFolder != null && File.Exists(Path.Combine(continuedFolder, "vodka-continued.exe")))
                list.Add(new ExitGameTarget(BuiltInRunners.VodkaContinued, Path.Combine(continuedFolder, "mods")));

        var community = CnfCommunityFolder;
        if (File.Exists(Path.Combine(community, "bin", "larp.exe")))
            list.Add(new ExitGameTarget(BuiltInRunners.CnfCommunity, Path.Combine(community, "mods")));

        if (LmbService.IsInstalled)
            list.Add(new ExitGameTarget(BuiltInRunners.Lmb, Path.Combine(LmbService.Root, "mods")));

        if (File.Exists(BogdyPackage.ExePath))
            list.Add(new ExitGameTarget(BuiltInRunners.Bogdy, Path.Combine(BogdyPackage.Root, "mods")));

        if (TequilaService.IsInstalled)
            list.Add(new ExitGameTarget(BuiltInRunners.Tequila, TequilaService.ModsDir));
        return list;
    }

    private void RefreshExitGamePanel()
    {
        if (ExitGameStatusText == null) return;
        var targets = ExitGameTargets();
        var installed = targets.Where(t => ExitGameService.DllInstalled(t.ModsFolder)).Select(t => t.Runner.Title).ToList();
        var tag = _config.ExitGameInstalledTag;
        var where = string.Join(", ", installed);
        string text;
        if (targets.Count == 0) text = "No supported runner is installed yet (Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy).";
        else if (installed.Count == 0)
            text = _exitGameLatestTag == null ? "Not installed." : $"Not installed. Latest version: {_exitGameLatestTag}.";
        else if (string.IsNullOrEmpty(tag)) text = $"Installed in {where}.";
        else if (_exitGameLatestTag == null) text = $"Installed in {where}: {tag}.";
        else if (string.Equals(tag, _exitGameLatestTag, StringComparison.OrdinalIgnoreCase)) text = $"Installed in {where}: {tag}. Up to date.";
        else text = $"Installed in {where}: {tag}. Newer version {_exitGameLatestTag} is out: press Install.";
        if (_exitGameCheckError != null) text = _exitGameCheckError;
        ExitGameStatusText.Text = text;
        ExitGameInstallButton.IsEnabled = !_exitGameBusy && targets.Count > 0;
        ExitGameCheckButton.IsEnabled = !_exitGameBusy;
        ExitGameDeleteButton.IsEnabled = !_exitGameBusy && installed.Count > 0;
    }

    private void ExitGameGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(ExitGameService.RepoUrl);

    private async void ExitGameCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_exitGameBusy) return;
        _exitGameBusy = true;
        _exitGameCheckError = null;
        RefreshExitGamePanel();
        try
        {
            _exitGameLatestTag = (await ExitGameService.FetchLatestAsync()).Tag;
        }
        catch (Exception ex)
        {
            _exitGameCheckError = $"Could not check for updates: {ex.Message}";
        }
        finally
        {
            _exitGameBusy = false;
            RefreshExitGamePanel();
        }
    }

    /// <summary>Asks which installed runner gets the mod. One button per runner and a Cancel; null when the user cancels.</summary>
    private ExitGameTarget? PickExitGameTarget(IReadOnlyList<ExitGameTarget> targets)
    {
        ExitGameTarget? picked = null;
        var win = NewDialog(ExitGameCaption, 380, 170 + 40 * targets.Count);
        var stack = new StackPanel();
        stack.Children.Add(Txt("Add Exit Game to which runner?"));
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

    private async void ExitGameInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_exitGameBusy) return;
        var targets = ExitGameTargets();
        if (targets.Count == 0)
        {
            LocBox.Show("No supported runner is installed yet. Install Vodka, Vodka-RDNA, Larpcity, Larp More Better or VIctory - Bogdy first.", ExitGameCaption,
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (_launchCts != null)
        {
            LocBox.Show("Close the game first, then install Exit Game.", ExitGameCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (PickExitGameTarget(targets) is not { } target) return;

        _exitGameBusy = true;
        _exitGameCheckError = null;
        RefreshExitGamePanel();
        try
        {
            var release = await ExitGameService.FetchLatestAsync();
            _exitGameLatestTag = release.Tag;
            string dll;
            try
            {
                dll = await ExitGameService.PrepareAsync(release, allowUnverified: false);
            }
            catch (ExitGameService.UnverifiedReleaseException)
            {
                if (LocBox.Show("This Exit Game release has no SHA-256 list, so its download cannot be checked. Install it anyway?",
                        ExitGameCaption, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    return;
                dll = await ExitGameService.PrepareAsync(release, allowUnverified: true);
            }

            ExitGameService.CopyDll(dll, target.ModsFolder);
            _runnerLogs.Get(target.Runner.Id).Write($"Exit Game: mods\\{ExitGameService.DllName} copied");
            _config.ExitGameInstalledTag = release.Tag;
            _configService.Save(_config);
            LocBox.Show($"Exit Game {release.Tag} is installed in {target.Runner.Title}. It shows under Pause > Game on the next start.",
                ExitGameCaption, MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            _runnerLogs.Get(target.Runner.Id).Write($"Exit Game install: {ex.Message}");
            _exitGameCheckError = $"Install failed: {ex.Message}";
            LocBox.Show(ex.Message, ExitGameCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _exitGameBusy = false;
            RefreshExitGamePanel();
        }
    }

    private void ExitGameDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_exitGameBusy) return;
        if (_launchCts != null)
        {
            LocBox.Show("Close the game first, then remove Exit Game.", ExitGameCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var targets = ExitGameTargets().Where(t => ExitGameService.DllInstalled(t.ModsFolder)).ToList();
        if (targets.Count == 0) return;
        if (LocBox.Show("Remove Exit Game? Its DLL is deleted from each runner that has it.",
                ExitGameCaption, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try
        {
            foreach (var t in targets)
            {
                ExitGameService.DeleteDll(t.ModsFolder);
                _runnerLogs.Get(t.Runner.Id).Write($"Exit Game: {ExitGameService.DllName} removed");
            }
            _config.ExitGameInstalledTag = "";
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            LocBox.Show(ex.Message, ExitGameCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        RefreshExitGamePanel();
    }
}
