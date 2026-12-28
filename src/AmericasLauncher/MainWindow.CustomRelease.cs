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
    private readonly CustomReleaseCache _customReleases = new(profile => GitHubReleases.ListAsync(profile));

    private bool CustomHasReleases(RunnerProfile? profile) =>
        HasReleaseMenu(profile) && _customReleases.Cached(profile).Any(release => release.Usable != null);

    /// <summary>Reads the releases in the background; the card's buttons follow once the answer is there.</summary>
    private async Task LoadCustomReleasesAsync(RunnerProfile profile)
    {
        try
        {
            var releases = await _customReleases.ReadAsync(profile);
            if (releases != null && SelectedProfile == profile) UpdateRunnerLegendAndButtons(profile);
        }
        catch { /* Keep the last known release options while offline or rate-limited. */ }
    }

    /// <summary>
    /// The Install Release button: shown on a Custom Runner whose repository has releases with a Windows zip or exe,
    /// or that has a release installed. Called from the Launch page's button update (ApplyPageRunnerUi).
    /// </summary>
    private void ApplyCustomReleaseButton()
    {
        if (CustomReleaseButton == null) return;
        var profile = SelectedProfile;
        var installed = HasReleaseMenu(profile) ? RunnerService.ReadRelease(profile) : null;
        // Vodka Continued: the dock's Install / Update button already opens the release menu, so no second button.
        var show = HasReleaseMenu(profile) && profile.Definition.Id != RunnerIds.VodkaContinued
            && profile.Definition.Offers(InstallationKind.GitHubRelease)
            && RunnerService.LinkedExe(profile) == null && !IsMissingCustomUrl(profile) && (CustomHasReleases(profile) || installed != null);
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
            CustomReleaseButton.IsEnabled = !RunnerOperationInProgress && !IsMissingCustomUrl(SelectedProfile);
    }

    private async void CustomRelease_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProfile is { } profile && HasReleaseMenu(profile))
            await InstallerFor(profile, InstallationKind.GitHubRelease).InstallFromCard();
    }

    /// <summary>Custom Runners, and Vodka Continued, which installs its release zip through the same menu.</summary>
    private static bool HasReleaseMenu(RunnerProfile? profile) =>
        profile is { IsCustom: true } || profile?.Definition.Id == RunnerIds.VodkaContinued;

    private Task ShowCustomReleaseMenuAsync(RunnerProfile profile)
    {
        var installedRelease = RunnerService.ReadRelease(profile);
        var latestRelease = GitHubReleases.Latest(_customReleases.Cached(profile), installedRelease?.Prerelease ?? false);
        CustomReleaseLatestButton.Content = latestRelease == null ? "Install latest release"
            : installedRelease != null && string.Equals(latestRelease.Tag, installedRelease.Tag, StringComparison.OrdinalIgnoreCase)
                ? $"Reinstall latest release ({latestRelease.Tag})"
                : $"Install latest release ({latestRelease.Tag})";
        CustomReleaseMenu.PlacementTarget = CustomReleaseButton.IsVisible ? CustomReleaseButton : LaunchButton;
        CustomReleaseMenu.IsOpen = true;
        return Task.CompletedTask;
    }

    /// <summary>The latest release: stable, or the newest of any kind when a pre-release is installed (or there is no stable one).</summary>
    private async void CustomReleaseLatest_Click(object sender, RoutedEventArgs e)
    {
        CustomReleaseMenu.IsOpen = false;
        if (SelectedProfile is not { } profile || !HasReleaseMenu(profile)) return;
        var url = profile.GitUrl;
        var log = _runnerLogs.WriterFor(profile.Id);
        GitHubReleases.Release? latest;
        try
        {
            var releases = await _customReleases.ReadAsync(profile, force: true);
            if (releases == null || SelectedProfile != profile || profile.GitUrl != url) return;
            latest = GitHubReleases.Latest(releases, RunnerService.ReadRelease(profile)?.Prerelease ?? false);
        }
        catch (Exception ex)
        {
            log("Could not read the releases from GitHub: " + ex.Message);
            return;
        }
        if (latest == null)
        {
            log("The repository has no release with a Windows zip or exe. Use Update Source, then Build.");
            return;
        }
        await InstallGitHubReleaseAsync(profile, latest);
    }

    /// <summary>Choose a release: every release with a Windows zip or exe, pre-releases included.</summary>
    private async void CustomReleasePick_Click(object sender, RoutedEventArgs e)
    {
        CustomReleaseMenu.IsOpen = false;
        if (SelectedProfile is not { } profile || !HasReleaseMenu(profile)) return;
        var log = _runnerLogs.WriterFor(profile.Id);
        var url = profile.GitUrl;
        IReadOnlyList<GitHubReleases.Release>? releases;
        try { releases = await _customReleases.ReadAsync(profile, force: true); }
        catch (Exception ex)
        {
            log("Could not read the releases from GitHub: " + ex.Message);
            return;
        }
        if (releases == null || profile.GitUrl != url || SelectedProfile != profile) return;
        var usable = releases.Where(r => r.Usable != null).ToList();
        if (usable.Count == 0)
        {
            LocBox.Show("No releases with a Windows zip or exe were found.",
                profile.DisplayName, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var installedTag = RunnerService.ReadRelease(profile)?.Tag;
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
                if (SelectedProfile == profile && profile.GitUrl == url)
                    await InstallGitHubReleaseAsync(profile, release);
            };
            list.Children.Add(button);
        }
        var scroll = new ScrollViewer { Content = list, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[]
        {
            Txt($"Choose a {profile.DisplayName} release to download:", 14, "Text.Heading"),
            scroll
        }, close);
        win.ShowDialog();
    }

    private async Task<bool> InstallGitHubReleaseAsync(RunnerProfile profile, GitHubReleases.Release release,
        SharedSaves.PrivateMutation? vodkaLease = null)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        if (!profile.Definition.Offers(InstallationKind.GitHubRelease) || RunnerOperationInProgress) return false;
        SetBusy(true);
        try
        {
            var isFirstInstall = !_runners.IsInstalled(profile);
            var ok = await _runners.InstallReleaseAsync(profile, release, DownloadHttp, log, vodkaLease: vodkaLease);
            _configService.Save(_config);
            if (ok)
            {
                log("Done. You can launch the game now.");
                SyncCardInstallState(profile, installed: true);
                // A first Vodka Continued install opens Use Pre-Settings, like the first Vodka install.
                if (isFirstInstall) OfferFirstInstallPresets(profile);
            }
            else
            {
                log("The release was not installed. Check the messages above.");
            }
            VodkaSslNote.Visibility = !ok && profile.Definition.Id == RunnerIds.Vodka && _runners.LastInstallSslFailed
                ? Visibility.Visible : Visibility.Collapsed;
            if (SelectedProfile == profile) await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();
            return ok;
        }
        catch (Exception ex)
        {
            log("ERROR: " + ex.Message);
            return false;
        }
        finally
        {
            SetBusy(false);
            UpdateRunnerLegendAndButtons(SelectedProfile);
        }
    }

    /// <summary>
    /// Show the installed GitHub release tag and update status for Vodka or a custom slot.
    /// Return false when no release is active so the caller can check a checkout or a local
    /// executable. A stale response still counts as handled to avoid updating another card.
    /// </summary>
    private async Task<bool> RefreshReleaseVersionAsync(RunnerProfile profile, int ticket)
    {
        if (RunnerService.GetActiveRelease(profile) is not { } rel)
            return false;
        VersionText.Text = profile.Definition.Id == RunnerIds.Vodka
            ? $"Version: {rel.Tag}"
            : $"Release: {rel.Tag}" + (rel.Prerelease ? " (pre-release)" : "");
        SetStatus("Checking for updates...", "Text.StatusIdle");
        var status = await _runners.CheckForUpdateAsync(profile);
        if (ticket != _refreshCounter || SelectedProfile != profile || RunnerService.GetActiveRelease(profile) != rel)
            return true;
        SyncCardInstallState(profile, installed: true,
            updateAvailable: status == UpdateStatus.UpdateAvailable,
            checkedUpstream: status != UpdateStatus.Unknown);
        switch (status)
        {
            case UpdateStatus.UpToDate:
                SetStatus("Up to date", "Status.SuccessVivid");
                break;
            case UpdateStatus.UpdateAvailable:
                SetStatus("New release available", "Status.WarningVivid");
                break;
            case UpdateStatus.NotChecked when rel.Prerelease:
                SetStatus("Pre-release installed", "Text.StatusIdle");
                break;
            default:
                SetStatus("Could not check for updates", "Text.StatusIdle");
                break;
        }
        return true;
    }

    /// <summary>Check for updates on a Custom Runner: reads the releases again, checks, and says in the log what it found.</summary>
    private async Task CheckCustomRunnerAsync(RunnerProfile profile)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        var url = profile.GitUrl;
        IReadOnlyList<GitHubReleases.Release>? releases = [];
        try { releases = await _customReleases.ReadAsync(profile, force: true); }
        catch (Exception ex) { log("Could not read the releases from GitHub: " + ex.Message); }
        if (releases == null || SelectedProfile != profile || profile.GitUrl != url) return;
        await RefreshVersionAsync();
        if (SelectedProfile != profile || profile.GitUrl != url) return;

        var installed = RunnerService.ReadRelease(profile);
        var latest = GitHubReleases.Latest(releases, installed?.Prerelease ?? false);
        if (latest == null) return;   // no releases: the git check said it in the pill
        if (installed is { Active: true })
            log(string.Equals(latest.Tag, installed.Tag, StringComparison.OrdinalIgnoreCase)
                ? $"Up to date (release {installed.Tag})."
                : $"A new release is available ({installed.Tag} -> {latest.Tag}). Use Update Release to install it.");
        else
            log($"Latest release: {latest.Tag}. Install Release installs it without building.");
        UpdateRunnerLegendAndButtons(profile);
    }
}
