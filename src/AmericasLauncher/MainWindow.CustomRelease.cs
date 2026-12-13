// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Custom Runners from a GitHub repository that publishes releases. Besides Update Source and Build, the Launch page
/// offers Install Release: the release's Windows zip or exe is downloaded into the runner's release folder
/// (RunnerService.InstallReleaseAsync) and Launch Game starts it, with nothing built. Check for updates compares the
/// installed release with the latest one. Whichever was installed last, the release or a build, is what Launch starts.
/// </summary>
public partial class MainWindow
{
    /// <summary>The releases last read for each Custom Runner: its URL at the time, when, and the list.</summary>
    private readonly Dictionary<string, (string Url, DateTime At, IReadOnlyList<GitHubReleases.Release> List)> _customReleases =
        new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The releases of a Custom Runner, read again after 10 minutes, after a URL change, or with <paramref name="force"/>.</summary>
    private async Task<IReadOnlyList<GitHubReleases.Release>> CustomReleasesAsync(RunnerProfile p, bool force = false)
    {
        if (!p.IsCustom || string.IsNullOrWhiteSpace(p.GitUrl)) return Array.Empty<GitHubReleases.Release>();
        if (!force && _customReleases.TryGetValue(p.Id, out var cached)
                   && cached.Url == p.GitUrl && DateTime.UtcNow - cached.At < TimeSpan.FromMinutes(10))
            return cached.List;
        var list = await GitHubReleases.ListAsync(p.GitUrl);
        _customReleases[p.Id] = (p.GitUrl, DateTime.UtcNow, list);
        return list;
    }

    /// <summary>True when the last read of this Custom Runner's releases found one the launcher can install.</summary>
    private bool CustomHasReleases(RunnerProfile? p) =>
        p is { IsCustom: true } && _customReleases.TryGetValue(p.Id, out var c) && c.Url == p.GitUrl
        && c.List.Any(r => r.Usable != null);

    /// <summary>Reads the releases in the background; the card's buttons follow once the answer is there.</summary>
    private async Task LoadCustomReleasesAsync(RunnerProfile p, bool force = false)
    {
        if (!p.IsCustom) return;
        try { await CustomReleasesAsync(p, force); }
        catch { /* offline or rate-limited: the card offers what it offered before */ }
        if (ReferenceEquals(Selected, p)) UpdateRunnerLegendAndButtons(p);
    }

    /// <summary>
    /// The Install Release button: shown on a Custom Runner whose repository has releases with a Windows zip or exe,
    /// or that has a release installed. Called from the Launch page's button update (ApplyPageRunnerUi).
    /// </summary>
    private void ApplyCustomReleaseButton()
    {
        if (CustomReleaseButton == null) return;
        var p = Selected;
        var installed = p is { IsCustom: true } ? RunnerService.ReadRelease(p) : null;
        var show = p is { IsCustom: true } && !IsMissingCustomUrl(p) && (CustomHasReleases(p) || installed != null);
        CustomReleaseButton.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        if (!show) return;
        CustomReleaseButton.Content = installed != null ? "Update Release ▾" : "Install Release ▾";
        CustomReleaseButton.ToolTip = installed == null
            ? "Download a ready-made build from the repository's GitHub releases. Nothing is built."
            : installed.Active
                ? $"Installed: release {installed.Tag} ({installed.Asset}). Update to a newer release or pick another one."
                : $"Release {installed.Tag} is installed, but Launch Game starts the build from source. Install a release to use it again.";
        SyncCustomReleaseButton();
    }

    /// <summary>Off while a job or a game runs, like Update Source and Build.</summary>
    private void SyncCustomReleaseButton()
    {
        if (CustomReleaseButton != null)
            CustomReleaseButton.IsEnabled = !Progress.IsIndeterminate && _launchCts == null && !IsMissingCustomUrl(Selected);
    }

    private void CustomRelease_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { IsCustom: true } p) return;
        var installed = RunnerService.ReadRelease(p);
        var latest = _customReleases.TryGetValue(p.Id, out var c)
            ? GitHubReleases.Latest(c.List, installed?.Prerelease ?? false)
            : null;
        CustomReleaseLatestButton.Content = latest == null ? "Install latest release"
            : installed != null && string.Equals(latest.Tag, installed.Tag, StringComparison.OrdinalIgnoreCase)
                ? $"Reinstall latest release ({latest.Tag})"
                : $"Install latest release ({latest.Tag})";
        CustomReleaseMenu.PlacementTarget = CustomReleaseButton.IsVisible ? CustomReleaseButton : LaunchButton;
        CustomReleaseMenu.IsOpen = true;
    }

    /// <summary>The latest release: stable, or the newest of any kind when a pre-release is installed (or there is no stable one).</summary>
    private async void CustomReleaseLatest_Click(object sender, RoutedEventArgs e)
    {
        CustomReleaseMenu.IsOpen = false;
        if (Selected is not { IsCustom: true } p) return;
        GitHubReleases.Release? latest;
        try
        {
            latest = GitHubReleases.Latest(await CustomReleasesAsync(p, force: true), RunnerService.ReadRelease(p)?.Prerelease ?? false);
        }
        catch (Exception ex)
        {
            Log("Could not read the releases from GitHub: " + ex.Message);
            return;
        }
        if (latest == null)
        {
            Log($"{p.Name}: the repository has no release with a Windows zip or exe. Use Update Source, then Build.");
            return;
        }
        await InstallCustomReleaseAsync(p, latest);
    }

    /// <summary>Choose a release: every release with a Windows zip or exe, pre-releases included.</summary>
    private async void CustomReleasePick_Click(object sender, RoutedEventArgs e)
    {
        CustomReleaseMenu.IsOpen = false;
        if (Selected is not { IsCustom: true } p) return;
        IReadOnlyList<GitHubReleases.Release> releases;
        try { releases = await CustomReleasesAsync(p, force: true); }
        catch (Exception ex)
        {
            Log("Could not read the releases from GitHub: " + ex.Message);
            return;
        }
        var usable = releases.Where(r => r.Usable != null).ToList();
        if (usable.Count == 0)
        {
            LocBox.Show("No releases with a Windows zip or exe were found.", p.Name, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var installedTag = RunnerService.ReadRelease(p)?.Tag;
        var win = NewDialog("Choose a release", 560, 560);
        var list = new StackPanel();
        foreach (var release in usable)
        {
            var installed = string.Equals(release.Tag, installedTag, StringComparison.OrdinalIgnoreCase);
            var label = release.Tag + (release.Prerelease ? "  " + Localizer.T("(pre-release)") : "")
                                    + (installed ? "  " + Localizer.T("(installed)") : "");
            var button = new Button
            {
                Content = label,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6),
                ToolTip = release.Usable!.Name + (release.Usable.Size > 0 ? $" ({RunnerService.FormatBytes(release.Usable.Size)})" : "")
            };
            button.Click += async (_, _) =>
            {
                win.Close();
                await InstallCustomReleaseAsync(p, release);
            };
            list.Children.Add(button);
        }
        var scroll = new ScrollViewer { Content = list, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { Txt($"Choose a {p.Name} release to download:", 14, "Text.Heading"), scroll }, close);
        win.ShowDialog();
    }

    private async Task InstallCustomReleaseAsync(RunnerProfile p, GitHubReleases.Release release)
    {
        if (Progress.IsIndeterminate || _launchCts != null) return;
        SetBusy(true);
        try
        {
            var ok = await _runners.InstallReleaseAsync(p, release, NvidiaHttp, Log);
            _config.SelectedRunnerId = p.Id;
            _configService.Save(_config);
            if (ok)
            {
                Log("Done. You can launch the game now.");
                SyncCardInstallState(p, installed: true);
            }
            else
            {
                Log("The release was not installed. Check the messages above.");
            }
            await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();
        }
        catch (Exception ex)
        {
            Log("ERROR: " + ex.Message);
        }
        finally
        {
            SetBusy(false);
            UpdateRunnerLegendAndButtons(Selected);
        }
    }

    /// <summary>
    /// The version line and pill of a Custom Runner that runs its installed release: the release, and whether a newer
    /// one is out. Returns false when the runner does not run a release (the git check applies then).
    /// </summary>
    private async Task<bool> RefreshReleaseVersionAsync(RunnerProfile profile, int ticket)
    {
        if (!profile.IsCustom || !RunnerService.UsesRelease(profile) || RunnerService.ReadRelease(profile) is not { } rel)
            return false;
        VersionText.Text = $"Release: {rel.Tag}" + (rel.Prerelease ? " (pre-release)" : "");
        SetStatus("Checking for updates...", ThemeBrushes.Get("Text.StatusIdle"));
        var status = await _runners.CheckForUpdateAsync(profile);
        if (ticket != _refreshCounter) return true;
        SyncCardInstallState(profile, installed: true,
            updateAvailable: status == UpdateStatus.UpdateAvailable,
            checkedUpstream: status != UpdateStatus.Unknown);
        switch (status)
        {
            case UpdateStatus.UpToDate:
                SetStatus("Up to date", ThemeBrushes.Get("Status.SuccessVivid"));
                break;
            case UpdateStatus.UpdateAvailable:
                SetStatus("New release available", ThemeBrushes.Get("Status.WarningVivid"));
                break;
            default:
                SetStatus("Could not check for updates", ThemeBrushes.Get("Text.StatusIdle"));
                break;
        }
        return true;
    }

    /// <summary>Check for updates on a Custom Runner: reads the releases again, checks, and says in the log what it found.</summary>
    private async Task CheckCustomRunnerAsync(RunnerProfile p)
    {
        IReadOnlyList<GitHubReleases.Release> releases = Array.Empty<GitHubReleases.Release>();
        try { releases = await CustomReleasesAsync(p, force: true); }
        catch (Exception ex) { Log("Could not read the releases from GitHub: " + ex.Message); }
        await RefreshVersionAsync();
        if (!ReferenceEquals(Selected, p)) return;

        var installed = RunnerService.ReadRelease(p);
        var latest = GitHubReleases.Latest(releases, installed?.Prerelease ?? false);
        if (latest == null) return;   // no releases: the git check said it in the pill
        if (installed is { Active: true })
            Log(string.Equals(latest.Tag, installed.Tag, StringComparison.OrdinalIgnoreCase)
                ? $"{p.Name}: up to date (release {installed.Tag})."
                : $"{p.Name}: a new release is available ({installed.Tag} -> {latest.Tag}). Use Update Release to install it.");
        else
            Log($"{p.Name}: latest release {latest.Tag}. Install Release installs it without building.");
        UpdateRunnerLegendAndButtons(p);
    }
}
