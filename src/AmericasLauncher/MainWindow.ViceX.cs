// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;
using AmericasLauncher.Models;

namespace AmericasLauncher;

// The ViceX mod on the Mods page: Install asks which runner it is for, then copies ViceX's mods folder into that runner.
public partial class MainWindow
{
    private readonly ViceXService _viceX = new(ModInstallRecords.Root);
    private bool _viceXBusy;

    private sealed record ViceXTarget(BuiltInRunner Runner, string ModsFolder);

    private static List<ViceXTarget> ViceXTargets() =>
    Offered<ViceXTarget>(
    [
        new(BuiltInRunners.Vodka, RunnerService.VodkaModsDirectory),
        new(BuiltInRunners.VodkaRdna, Path.Combine(RunnerService.VodkaRdnaRoot, "mods")),
        new(BuiltInRunners.VodkaContinued, Path.Combine(RunnerService.VodkaContinuedRoot, "mods")),
        new(BuiltInRunners.CnfCommunity, CnfCommunityModsPath),
        new(BuiltInRunners.Lmb, LmbModsPath),
        new(BuiltInRunners.Darner, Path.Combine(VictoryHome(), "mods")),
    ], target => target.Runner);

    private static List<T> Offered<T>(List<T> targets, Func<T, BuiltInRunner> runner) =>
        targets.Where(target => RunnerRegistry.IsOffered(runner(target).Id)).ToList();

    /// <summary>Asks which runner ViceX is for. Null when cancelled.</summary>
    private ViceXTarget? AskViceXTarget()
    {
        var targets = ViceXTargets();
        var radios = targets.Select((t, i) => new RadioButton
        {
            Content = $"{t.Runner.Title}   ({t.ModsFolder})",
            GroupName = "ViceXRunner",
            IsChecked = i == 0,
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = Themed("Text.Primary")
        }).ToList();
        var stack = new StackPanel();
        stack.Children.Add(Txt("Which runner is ViceX for?", 14, "Text.Heading"));
        foreach (var radio in radios) stack.Children.Add(radio);

        ViceXTarget? chosen = null;
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("Install ViceX", 640, 300);
        ok.Click += (_, _) =>
        {
            var index = radios.FindIndex(r => r.IsChecked == true);
            if (index >= 0) chosen = targets[index];
            win.Close();
        };
        win.Content = DialogLayout(stack, ok, cancel);
        win.ShowDialog();
        return chosen;
    }

    private async void ViceXInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_viceXBusy) return;
        var target = AskViceXTarget();
        if (target == null) return;
        var gameFolder = Path.GetDirectoryName(target.ModsFolder);
        if (string.IsNullOrEmpty(gameFolder) || !Directory.Exists(gameFolder))
        {
            LocBox.Show($"{target.Runner.Title} is not installed yet. Install it first, then install ViceX.", "Install ViceX",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _viceXBusy = true;
        var log = _runnerLogs.WriterFor(target.Runner.Id);
        ViceXStatusText.Text = $"Installing for {target.Runner.Title}...";
        try
        {
            var releases = await ViceXService.ListAsync(ApiHttp);
            if (releases.Count == 0) throw new InvalidOperationException("No ViceX release with a vX.Y.Z tag was found.");
            var release = releases[0];
            var mods = await ViceXService.DownloadModsAsync(ApiHttp, release, log, CancellationToken.None);
            var copied = _viceX.InstallFor(target.Runner.Id, target.ModsFolder, mods, release.Tag, log);
            ViceXStatusText.Text = $"Installed for {target.Runner.Title}: {release.Tag} ({copied.Count} files).";
            log($"[ok] ViceX {release.Tag} installed in {target.ModsFolder}.");
        }
        catch (Exception ex)
        {
            log("[!!] ViceX: " + ex.Message);
            ViceXStatusText.Text = "Install did not finish. Check the log.";
        }
        finally
        {
            _viceXBusy = false;
            RefreshViceXPanel();
        }
    }

    /// <summary>Compares the installed tags with the newest vX.Y.Z release.</summary>
    private async void ViceXCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_viceXBusy) return;
        _viceXBusy = true;
        ViceXStatusText.Text = "Checking for updates...";
        try
        {
            var releases = await ViceXService.ListAsync(ApiHttp);
            if (releases.Count == 0) { ViceXStatusText.Text = "No ViceX release with a vX.Y.Z tag was found."; return; }
            var latest = releases[0].Tag;
            var installed = _viceX.Installed();
            if (installed.Count == 0) ViceXStatusText.Text = $"Latest ViceX is {latest}. Not installed yet.";
            else if (installed.Values.All(t => t == latest)) ViceXStatusText.Text = $"Up to date ({latest}).";
            else ViceXStatusText.Text = $"Update available: {latest}. Click Install to update.";
        }
        catch (Exception ex)
        {
            ViceXStatusText.Text = "Could not check for updates: " + ex.Message;
        }
        finally { _viceXBusy = false; }
    }

    /// <summary>Deletes only the files ViceX copied, from every runner it is installed for.</summary>
    private void ViceXRemove_Click(object sender, RoutedEventArgs e)
    {
        if (_viceXBusy) return;
        var installed = _viceX.Installed();
        var targets = ViceXTargets().Where(t => installed.ContainsKey(t.Runner.Id)).ToList();
        if (targets.Count == 0)
        {
            LocBox.Show("ViceX is not installed for any runner.", "Remove ViceX", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var names = string.Join(", ", targets.Select(t => t.Runner.Title));
        if (LocBox.Show($"Remove the ViceX files from {names}?\n\nOnly the files ViceX added are deleted. Your other mods stay.",
                "Remove ViceX", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        var failed = false;
        foreach (var target in targets)
        {
            var log = _runnerLogs.WriterFor(target.Runner.Id);
            try
            {
                var removed = _viceX.RemoveFrom(target.Runner.Id, target.ModsFolder, log);
                log($"[ok] ViceX removed {removed} files.");
            }
            catch (Exception ex)
            {
                failed = true;
                log("[!!] ViceX: " + ex.Message);
            }
        }
        ViceXStatusText.Text = failed ? "Could not remove all ViceX files. Check the log." : "Removed the ViceX files.";
        RefreshViceXPanel();
    }

    private void ViceXGitHub_Click(object sender, RoutedEventArgs e) =>
        AmericasLauncher.Services.ExternalLink.Open("https://github.com/" + ViceXService.Repo);

    /// <summary>The card's line and the detail's line: which runners have ViceX, and at which tag.</summary>
    private void RefreshViceXPanel()
    {
        if (ViceXRunnersText == null) return;
        var installed = _viceX.Installed();
        var names = ViceXTargets().Where(t => installed.ContainsKey(t.Runner.Id)).Select(t => $"{t.Runner.Title} ({installed[t.Runner.Id]})").ToList();
        ViceXRunnersText.Text = names.Count == 0 ? "Not installed for any runner." : "Installed for " + string.Join(", ", names);
    }
}
