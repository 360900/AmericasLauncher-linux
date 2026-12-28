// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;
using AmericasLauncher.Models;

namespace AmericasLauncher;

// The x3GPS mod on the Mods page: Install asks which runner it is for, then copies x3GPS.dll into that runner's mods folder.
public partial class MainWindow
{
    private readonly X3GpsService _x3Gps = new(ModInstallRecords.Root);
    private bool _x3GpsBusy;

    private sealed record X3GpsTarget(BuiltInRunner Runner, string ModsFolder);

    private static List<X3GpsTarget> X3GpsTargets() =>
    Offered<X3GpsTarget>(
    [
        new(BuiltInRunners.Vodka, RunnerService.VodkaModsDirectory),
        new(BuiltInRunners.VodkaRdna, Path.Combine(RunnerService.VodkaRdnaRoot, "mods")),
        new(BuiltInRunners.VodkaContinued, Path.Combine(RunnerService.VodkaContinuedRoot, "mods")),
        new(BuiltInRunners.CnfCommunity, CnfCommunityModsPath),
        new(BuiltInRunners.Lmb, LmbModsPath),
        new(BuiltInRunners.Darner, Path.Combine(VictoryHome(), "mods")),
    ], target => target.Runner);

    /// <summary>Asks which runner x3GPS is for. Null when cancelled.</summary>
    private X3GpsTarget? AskX3GpsTarget()
    {
        var targets = X3GpsTargets();
        var radios = targets.Select((t, i) => new RadioButton
        {
            Content = $"{t.Runner.Title}   ({t.ModsFolder})",
            GroupName = "X3GpsRunner",
            IsChecked = i == 0,
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = Themed("Text.Primary")
        }).ToList();
        var stack = new StackPanel();
        stack.Children.Add(Txt("Which runner is x3GPS for?", 14, "Text.Heading"));
        foreach (var radio in radios) stack.Children.Add(radio);

        X3GpsTarget? chosen = null;
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("Install x3GPS", 640, 300);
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

    private async void X3GpsInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_x3GpsBusy) return;
        var target = AskX3GpsTarget();
        if (target == null) return;
        var gameFolder = Path.GetDirectoryName(target.ModsFolder);
        if (string.IsNullOrEmpty(gameFolder) || !Directory.Exists(gameFolder))
        {
            LocBox.Show($"{target.Runner.Title} is not installed yet. Install it first, then install x3GPS.", "Install x3GPS",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _x3GpsBusy = true;
        var log = _runnerLogs.WriterFor(target.Runner.Id);
        X3GpsStatusText.Text = $"Installing for {target.Runner.Title}...";
        try
        {
            var releases = await X3GpsService.ListAsync(ApiHttp);
            if (releases.Count == 0) throw new InvalidOperationException("No x3GPS release with a vX.Y.Z tag was found.");
            var release = releases[0];
            var dll = await X3GpsService.DownloadDllAsync(ApiHttp, release, log, CancellationToken.None);
            _x3Gps.InstallFor(target.Runner.Id, target.ModsFolder, dll, release.Tag);
            X3GpsStatusText.Text = $"Installed for {target.Runner.Title}: {release.Tag}.";
            log($"[ok] x3GPS {release.Tag} installed in {target.ModsFolder}.");
        }
        catch (Exception ex)
        {
            log("[!!] x3GPS: " + ex.Message);
            X3GpsStatusText.Text = "Install did not finish. Check the log.";
        }
        finally
        {
            _x3GpsBusy = false;
            RefreshX3GpsPanel();
        }
    }

    /// <summary>Compares the installed tags with the newest vX.Y.Z release.</summary>
    private async void X3GpsCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_x3GpsBusy) return;
        _x3GpsBusy = true;
        X3GpsStatusText.Text = "Checking for updates...";
        try
        {
            var releases = await X3GpsService.ListAsync(ApiHttp);
            if (releases.Count == 0) { X3GpsStatusText.Text = "No x3GPS release with a vX.Y.Z tag was found."; return; }
            var latest = releases[0].Tag;
            var installed = _x3Gps.Installed();
            if (installed.Count == 0) X3GpsStatusText.Text = $"Latest x3GPS is {latest}. Not installed yet.";
            else if (installed.Values.All(t => t == latest)) X3GpsStatusText.Text = $"Up to date ({latest}).";
            else X3GpsStatusText.Text = $"Update available: {latest}. Click Install to update.";
        }
        catch (Exception ex)
        {
            X3GpsStatusText.Text = "Could not check for updates: " + ex.Message;
        }
        finally { _x3GpsBusy = false; }
    }

    /// <summary>Deletes only x3GPS.dll, from every runner it is installed for.</summary>
    private void X3GpsRemove_Click(object sender, RoutedEventArgs e)
    {
        if (_x3GpsBusy) return;
        var installed = _x3Gps.Installed();
        var targets = X3GpsTargets().Where(t => installed.ContainsKey(t.Runner.Id)).ToList();
        if (targets.Count == 0)
        {
            LocBox.Show("x3GPS is not installed for any runner.", "Remove x3GPS", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var names = string.Join(", ", targets.Select(t => t.Runner.Title));
        if (LocBox.Show($"Remove x3GPS from {names}?\n\nOnly x3GPS.dll is deleted. Your other mods stay.",
                "Remove x3GPS", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        var failed = false;
        foreach (var target in targets)
        {
            var log = _runnerLogs.WriterFor(target.Runner.Id);
            try { _x3Gps.RemoveFrom(target.Runner.Id, target.ModsFolder, log); }
            catch (Exception ex)
            {
                failed = true;
                log($"[!!] x3GPS: {ex.Message}");
            }
        }
        X3GpsStatusText.Text = failed ? "Could not remove x3GPS from every runner. Check the log." : "Removed x3GPS.";
        RefreshX3GpsPanel();
    }

    private void X3GpsGitHub_Click(object sender, RoutedEventArgs e) =>
        ExternalLink.Open("https://github.com/" + X3GpsService.Repo);

    /// <summary>The card's line and the detail's line: which runners have x3GPS, and at which tag.</summary>
    private void RefreshX3GpsPanel()
    {
        if (X3GpsRunnersText == null) return;
        var installed = _x3Gps.Installed();
        var names = X3GpsTargets().Where(t => installed.ContainsKey(t.Runner.Id)).Select(t => $"{t.Runner.Title} ({installed[t.Runner.Id]})").ToList();
        X3GpsRunnersText.Text = names.Count == 0 ? "Not installed for any runner." : "Installed for " + string.Join(", ", names);
    }
}
