// SPDX-License-Identifier: GPL-2.0-only
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The AUXVI card on the Mods page. AuxVI is a VISE plugin, so Install offers exactly the runners that have VISE.
/// </summary>
public partial class MainWindow
{
    private const string AuxViCaption = "AUXVI - Spotify/Youtube Radio";
    private static readonly Version AuxViVise = new(1, 1, 0);
    private bool _auxViBusy;
    private string? _auxViLatestTag;
    private string? _auxViError;

    private List<(ViseTarget T, string Dir)> AuxViInstalledRows() =>
        ViseInstalledRows().Where(r => AuxViService.InstalledIn(r.Dir)).ToList();

    private void RefreshAuxViPanel()
    {
        if (AuxViStatusText == null) return;
        var vise = ViseInstalledRows();
        var installed = AuxViInstalledRows();
        string text;
        if (vise.Count == 0) text = "VISE is not installed in any runner. Install it first (the Vise Mod card).";
        else if (installed.Count == 0)
            text = _auxViLatestTag == null ? "Not installed." : $"Not installed. Latest version: {_auxViLatestTag}.";
        else
        {
            text = "Installed for: " + string.Join(", ",
                installed.Select(r => $"{r.T.Runner.Title} ({AuxViService.InstalledVersion(r.Dir) ?? "?"})")) + ".";
            if (_auxViLatestTag != null)
                text += installed.Any(r => AuxViService.Outdated(r.Dir, _auxViLatestTag))
                    ? $" Update available: {_auxViLatestTag}."
                    : " Up to date.";
        }
        AuxViStatusText.Text = _auxViError ?? text;
        AuxViRunnersText.Text = installed.Count == 0
            ? "Not installed for any runner."
            : "Installed for: " + string.Join(", ", installed.Select(r => r.T.Runner.Title));
        AuxViInstallButton.IsEnabled = !_auxViBusy;
        AuxViCheckButton.IsEnabled = !_auxViBusy;
        AuxViDeleteButton.IsEnabled = !_auxViBusy && installed.Count > 0;
    }

    private void AuxViGitHub_Click(object sender, RoutedEventArgs e) => ExternalLink.Open(AuxViService.RepoUrl);

    private async void AuxViCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_auxViBusy) return;
        _auxViBusy = true;
        _auxViError = null;
        RefreshAuxViPanel();
        try { _auxViLatestTag = (await AuxViService.FetchLatestAsync(ApiHttp)).Tag; }
        catch (Exception ex) { _auxViError = "Could not check for updates: " + ex.Message; }
        finally
        {
            _auxViBusy = false;
            RefreshAuxViPanel();
        }
    }

    /// <summary>Asks which of the runners with VISE get AuxVI. Null when cancelled.</summary>
    private List<(ViseTarget T, string Dir)>? AuxViAskRunners(List<(ViseTarget T, string Dir)> rows)
    {
        var boxes = rows.Select(r =>
        {
            var old = Version.TryParse(ViseNorm(ViseInstalledVersion(r.Dir)), out var v) && v < AuxViVise;
            return new CheckBox
            {
                Content = old
                    ? $"{r.T.Runner.Title}   (VISE {v}: AuxVI asks for 1.1.0, update Vise Mod)"
                    : $"{r.T.Runner.Title}   ({r.Dir})",
                IsChecked = true,
                Margin = new Thickness(0, 0, 0, 8),
                FontSize = 13,
                Foreground = ThemeBrushes.Get("Text.Primary"),
            };
        }).ToList();
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(AuxViCaption, 640, 220 + boxes.Count * 36);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (boxes.All(b => b.IsChecked != true))
            {
                LocBox.Show(win, "Choose at least one runner.", AuxViCaption, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        var body = new List<UIElement> { Txt("Install AUXVI into the VISE runners you pick.", 14, "Text.Heading") };
        body.AddRange(boxes);
        win.Content = DialogLayout(body, ok, cancel);
        win.ShowDialog();
        return picked ? rows.Where((_, i) => boxes[i].IsChecked == true).ToList() : null;
    }

    /// <summary>Downloads the release once and unpacks it into each runner. Throws when any step fails.</summary>
    private async Task AuxViInstallIntoAsync(List<(ViseTarget T, string Dir)> rows)
    {
        var release = await AuxViService.FetchLatestAsync(ApiHttp);
        _auxViLatestTag = release.Tag;
        var zip = await AuxViService.DownloadAsync(DownloadHttp, release);
        foreach (var row in rows)
        {
            AuxViService.Install(zip, row.Dir);
            _runnerLogs.Get(row.T.Runner.Id).Write($"[AUXVI] installed {release.Tag} into {row.Dir}");
        }
    }

    private async void AuxViInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_auxViBusy) return;
        var vise = ViseInstalledRows();
        if (vise.Count == 0)
        {
            LocBox.Show("AUXVI is a VISE plugin, and VISE is not installed in any runner. Install VISE first (the Vise Mod card).",
                AuxViCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (_launchCts != null)
        {
            LocBox.Show("Close the game first, then install AUXVI.", AuxViCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (AuxViAskRunners(vise) is not { Count: > 0 } chosen) return;

        _auxViBusy = true;
        _auxViError = null;
        RefreshAuxViPanel();
        try
        {
            await AuxViInstallIntoAsync(chosen);
            LocBox.Show($"AUXVI {_auxViLatestTag} is installed for {string.Join(", ", chosen.Select(r => r.T.Runner.Title))}. "
                + "In a car, hold the radio button and pick the Spotify tile.", AuxViCaption, MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            _auxViError = "Install failed: " + ex.Message;
            LocBox.Show(ex.Message, AuxViCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _auxViBusy = false;
            RefreshAuxViPanel();
        }
    }

    private void AuxViDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_auxViBusy) return;
        var rows = AuxViInstalledRows();
        if (rows.Count == 0) return;
        if (_launchCts != null)
        {
            LocBox.Show("Close the game first, then remove AUXVI.", AuxViCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (LocBox.Show("Remove AUXVI from: " + string.Join(", ", rows.Select(r => r.T.Runner.Title))
                + "? The plugin is deleted. Your AUXVI settings and logins, VISE and your saves are kept.",
                AuxViCaption, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        var errors = new List<string>();
        foreach (var row in rows)
        {
            try
            {
                AuxViService.Delete(row.Dir);
                _runnerLogs.Get(row.T.Runner.Id).Write("[AUXVI] removed");
            }
            catch (Exception ex) { errors.Add($"{row.T.Runner.Title}: {ex.Message}"); }
        }
        RefreshAuxViPanel();
        if (errors.Count > 0)
            LocBox.Show(string.Join(Environment.NewLine, errors), AuxViCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
