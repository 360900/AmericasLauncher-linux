// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// The PandaMart card on the Mods page. PandaMart v8 is a VISE plugin: it goes into the plugins folder beside
/// vise_core.dll of each runner that has VISE. The Install button only offers runners where VISE is installed.
/// The launcher keeps the tag it installed, so the card can tell when a newer release is out.
/// </summary>
public partial class MainWindow
{
    private bool _pandaBusy;
    private string? _pandaLatestTag;
    private string? _pandaCheckError;

    private const string PandaMartViseMissing =
        "PandaMart is a VISE plugin, and VISE is not installed in any runner. Install VISE 0.9.8 or newer first "
        + "(the VISE card on the Mods page), then press Install again.";

    /// <summary>The runners where VISE is installed, with the folder that holds vise_core.dll.</summary>
    private List<(ViseTarget T, string Dir)> PandaMartViseRows() => ViseInstalledRows();

    /// <summary>The VISE runners that also have PandaMart in their plugins folder.</summary>
    private List<(ViseTarget T, string Dir)> PandaMartInstalledRows() =>
        PandaMartViseRows().Where(r => PandaMartService.InstalledInVise(r.Dir)).ToList();

    private void RefreshPandaMartPanel()
    {
        if (PandaMartStatusText == null) return;
        var viseRows = PandaMartViseRows();
        var installedRows = PandaMartInstalledRows();
        bool installed = installedRows.Count > 0;
        var installedTag = _config.PandaMartInstalledTag;
        string text;
        if (viseRows.Count == 0) text = PandaMartViseMissing;
        else if (installed)
        {
            text = string.IsNullOrEmpty(installedTag) ? "Installed." : $"Installed: {installedTag}.";
            if (_pandaLatestTag != null)
                text += string.Equals(installedTag, _pandaLatestTag, StringComparison.OrdinalIgnoreCase)
                    ? " Up to date."
                    : $" Newer version {_pandaLatestTag} is out: press Install.";
        }
        else
        {
            text = "Not installed.";
            if (_pandaLatestTag != null) text += $" Latest version: {_pandaLatestTag}.";
        }
        if (_pandaCheckError != null) text = _pandaCheckError;
        PandaMartStatusText.Text = text;
        PandaMartRunnersText.Text = installed
            ? "Installed for: " + string.Join(", ", installedRows.Select(r => r.T.Runner.Title))
            : "Not installed for any runner.";
        PandaMartInstallButton.IsEnabled = !_pandaBusy;
        PandaMartCheckButton.IsEnabled = !_pandaBusy;
        PandaMartDeleteButton.IsEnabled = !_pandaBusy && installed;
    }

    private void PandaMartGitHub_Click(object sender, RoutedEventArgs e) =>
        AmericasLauncher.Services.ExternalLink.Open(PandaMartService.RepoUrl);

    private async void PandaMartCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_pandaBusy) return;
        _pandaBusy = true;
        _pandaCheckError = null;
        RefreshPandaMartPanel();
        try
        {
            var release = await PandaMartService.FetchLatestAsync();
            _pandaLatestTag = release.Tag;
        }
        catch (Exception ex)
        {
            _runnerLogs.Get(RunnerIds.Vodka).Write($"PandaMart check: {ex.Message}");
            _pandaCheckError = "Could not check for updates: " + ex.Message;
        }
        finally
        {
            _pandaBusy = false;
            RefreshPandaMartPanel();
        }
    }

    private async void PandaMartInstall_Click(object sender, RoutedEventArgs e) => await PandaMartInstallAsync();

    private async Task PandaMartInstallAsync()
    {
        if (_pandaBusy) return;
        var viseRows = PandaMartViseRows();
        if (viseRows.Count == 0)
        {
            LocBox.Show(PandaMartViseMissing, "PandaMart", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (_launchCts != null)
        {
            LocBox.Show("Close the game first, then install PandaMart.", "PandaMart",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var chosen = PandaMartAskRunners(viseRows);
        if (chosen == null || chosen.Count == 0) return;

        _pandaBusy = true;
        _pandaCheckError = null;
        RefreshPandaMartPanel();
        try
        {
            var release = await PandaMartService.FetchLatestAsync();
            _pandaLatestTag = release.Tag;
            void Show(string line) => _runnerLogs.Get(RunnerIds.Vodka).Write("PandaMart: " + line);
            try
            {
                await PandaMartRunInstallAsync(release, chosen, allowUnverified: false, Show);
            }
            catch (PandaMartService.UnverifiedReleaseException)
            {
                if (LocBox.Show(
                        "GitHub gave no SHA-256 digest for this PandaMart download, so it cannot be checked. Install it anyway?",
                        "PandaMart", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    return;
                await PandaMartRunInstallAsync(release, chosen, allowUnverified: true, Show);
            }
        }
        catch (Exception ex)
        {
            _runnerLogs.Get(RunnerIds.Vodka).Write($"PandaMart install: {ex.Message}");
            _pandaCheckError = "Install failed: " + ex.Message;
            LocBox.Show(ex.Message, "PandaMart", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _pandaBusy = false;
            RefreshPandaMartPanel();
        }
    }

    /// <summary>Asks which VISE runners get PandaMart. Only runners that have VISE installed are listed.</summary>
    private List<(ViseTarget T, string Dir)>? PandaMartAskRunners(List<(ViseTarget T, string Dir)> rows)
    {
        var boxes = rows.Select(r => new CheckBox
        {
            Content = $"{r.T.Runner.Title}   ({r.Dir})",
            IsChecked = true,
            Margin = new Thickness(0, 0, 0, 8),
            FontSize = 13,
            Foreground = ThemeBrushes.Get("Text.Primary"),
        }).ToList();

        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("PandaMart", 560, 220 + boxes.Count * 36);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (boxes.All(b => b.IsChecked != true))
            {
                LocBox.Show(win, "Choose at least one runner.", "PandaMart", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        var body = new List<UIElement> { Txt("Install PandaMart into the VISE runners you pick.", 14, "Text.Heading") };
        body.AddRange(boxes);
        win.Content = DialogLayout(body, ok, cancel);
        win.ShowDialog();
        if (!picked) return null;
        return rows.Where((r, i) => boxes[i].IsChecked == true).ToList();
    }

    private async Task PandaMartRunInstallAsync(PandaMartService.Release release,
        List<(ViseTarget T, string Dir)> rows, bool allowUnverified, Action<string> log)
    {
        foreach (var row in rows)
            await PandaMartService.InstallToViseAsync(release, row.Dir, allowUnverified, log);
        _config.PandaMartInstalledTag = release.Tag;
        _configService.Save(_config);
        _pandaCheckError = null;
        LocBox.Show(
            $"PandaMart {release.Tag} is installed for {string.Join(", ", rows.Select(r => r.T.Runner.Title))}. "
            + "Start story mode and open the phone. pandamart.ini (your settings) is kept.",
            "PandaMart", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void PandaMartDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_pandaBusy) return;
        var rows = PandaMartInstalledRows();
        if (rows.Count == 0) return;
        if (_launchCts != null)
        {
            LocBox.Show("Close the game first, then remove PandaMart.", "PandaMart",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (LocBox.Show(
                "Remove PandaMart from the VISE plugins folder? Its DLL, .asi and catalog are deleted. pandamart.ini (your settings) and your saves are kept.",
                "PandaMart", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try
        {
            foreach (var row in rows) PandaMartService.DeleteFromVise(row.Dir);
            _config.PandaMartInstalledTag = "";
            _configService.Save(_config);
            _runnerLogs.Get(RunnerIds.Vodka).Write("PandaMart removed.");
        }
        catch (Exception ex)
        {
            _runnerLogs.Get(RunnerIds.Vodka).Write($"PandaMart remove: {ex.Message}");
            LocBox.Show(ex.Message, "PandaMart", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        RefreshPandaMartPanel();
    }
}
