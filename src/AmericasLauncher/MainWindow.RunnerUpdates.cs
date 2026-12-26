// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    private readonly HashSet<(RunnerProfile Profile, string Url)> _checkingProfiles = new();

    private async void RunnerCheck_Click(object sender, RoutedEventArgs e)
    {
        if (_selection.Current is { } card) await CheckSelectedRunnerAsync(card);
    }

    private bool CanCheckProfile(RunnerProfile profile)
    {
        if (_checkingProfiles.Contains((profile, profile.GitUrl))) return false;
        if (DedicatedActionsFor(profile) is { } actions)
            return !actions.IsBusy() && !actions.IsRunning() && _launchCts == null;

        return !RunnerOperationInProgress && !IsMissingCustomUrl(profile)
            && RunnerService.LinkedExe(profile) == null;
    }

    // A card click can be queued while WPF changes the selection. Resolve the
    // target once and keep the request attached to that profile across awaits.
    private async Task CheckSelectedRunnerAsync(RunnerCard card)
    {
        if (_selection.Current != card) return;
        if (card.Cnf is { } variant)
        {
            await CheckCnfCardAsync(variant, userInitiated: true);
            return;
        }

        if (card.Profile is not { } profile || !CanCheckProfile(profile)) return;
        var request = (profile, profile.GitUrl);
        _checkingProfiles.Add(request);
        try
        {
            SyncRunnerCheckButton();
            await CheckProfileUpdatesAsync(profile);
        }
        catch (Exception ex) { _runnerLogs.Get(profile.Id).Write("ERROR: " + ex.Message); }
        finally
        {
            _checkingProfiles.Remove(request);
            if (SelectedProfile == profile) SyncRunnerCheckButton();
        }
    }

    private Task CheckProfileUpdatesAsync(RunnerProfile profile)
    {
        if (DedicatedActionsFor(profile) is { } actions) return actions.CheckForUpdatesAsync();
        // A custom slot checks for downloadable releases even while playing a local build.
        if (profile.IsCustom) return CheckCustomRunnerAsync(profile);
        return RunnerService.InstallationMethodForUpdate(profile) switch
        {
            InstallationKind.BogdyPackage => BogdyCheckAsync(),
            InstallationKind.GitHubRelease => CheckVodkaReleaseAsync(profile),
            InstallationKind.ChannelSource => CheckSourceChannelUpdatesAsync(profile),
            InstallationKind.GitSource => RefreshVersionAsync(),
            _ => Task.CompletedTask
        };
    }

    private async Task CheckSourceChannelUpdatesAsync(RunnerProfile profile)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        var url = profile.GitUrl;
        var dir = RunnerService.SourceDir(profile);
        if (!RunnerService.HasSource(profile))
        {
            log("Install the source before checking for updates.");
            return;
        }
        var state = VodkaSource.ReadState(dir);
        if (state.Channel != VodkaSource.Stable)
        {
            log("Only Stable releases are checked for updates. The installed source is not Stable.");
            return;
        }
        var request = ++_refreshCounter;
        var status = await _runners.CheckForUpdateAsync(profile);
        if (profile.GitUrl != url || dir != RunnerService.SourceDir(profile) || state != VodkaSource.ReadState(dir)
            || RunnerService.InstallationMethodForUpdate(profile) != InstallationKind.ChannelSource) return;

        var showing = request == _refreshCounter && SelectedProfile == profile && !RunnerOperationInProgress;
        if (status is not (UpdateStatus.UpToDate or UpdateStatus.UpdateAvailable))
        {
            if (showing) SetStatus("Could not check for updates", "Text.StatusIdle");
            log("Could not check for updates.");
            return;
        }

        var newer = status == UpdateStatus.UpdateAvailable;
        var needsBuild = HasUnbuiltChannelChanges(profile);
        profile.HealthState = newer || needsBuild ? RunnerHealthState.UpdateAvailable
            : RunnerInstalled(profile) ? RunnerHealthState.UpToDate : RunnerHealthState.NotInstalled;
        log(newer ? "A newer version is available. Use Update Source to update." : "Up to date.");
        if (!showing) return;
        ShowRunnerUpdateStatus(newer, needsBuild);
        UpdateRunnerLegendAndButtons(profile);
    }

    private async void CheckLaunchGameUpdates_Click(object sender, RoutedEventArgs e) =>
        await LaunchGameUpdates.CheckAsync(InstalledUpdateChecks(LaunchGameCardsInDisplayOrder()));

    private async void CheckOtherRunnerUpdates_Click(object sender, RoutedEventArgs e) =>
        await OtherRunnersUpdates.CheckAsync(InstalledUpdateChecks(_otherRunners));

    // Switching pages or starring a runner can reorder the list during a check.
    // Take a snapshot before starting requests so the summary keeps the original order.
    private List<RunnerUpdateCheck> InstalledUpdateChecks(IEnumerable<RunnerCard> cards) =>
        cards.Select(UpdateCheckFor).OfType<RunnerUpdateCheck>().ToList();

    /// <summary>Choose the check for one installed card, independently of the page displaying it.</summary>
    private RunnerUpdateCheck? UpdateCheckFor(RunnerCard card)
    {
        if (!CardInstalled(card)) return null;
        if (card.IsLmb) return new("LMB", CheckLmbCardAsync);
        if (card.Cnf is { } runner) return new(CnfDisplayName(runner), () => CheckCnfCardAsync(runner));
        if (card.Profile is not { } profile) return null;
        if (DedicatedActionsFor(profile) is { } actions)
            return new(profile.DisplayName, () => CheckPageCardAsync(profile, actions));
        return new(profile.DisplayName, () => CheckRunnerCardAsync(profile));
    }

    /// <summary>
    /// The panel can look up the latest release before installation. Batch checks
    /// only compare known local versions. Neither operation owns the selection.
    /// </summary>
    private async Task<UpdateStatus> CheckCnfCardAsync(CnfRunner runner, bool userInitiated = false)
    {
        if (runner == CnfActive && (_cnfBusy || _cnfRunning)) return UpdateStatus.NotChecked;
        var installedTag = CnfInstalledTag(runner);
        if (!userInitiated && !RunnerUpdateCheck.HasKnownTag(installedTag)) return UpdateStatus.NotChecked;

        bool ShowingRunner() => _selection.Current?.Cnf == runner && !_cnfBusy && !_cnfRunning;
        try
        {
            var check = _cnfReleases.CheckAsync(runner);
            if (userInitiated && ShowingRunner())
            {
                _cnfNote = null;
                _cnfUnreachable = false;
                UpdateCnfDetails();
            }

            var release = await check;
            if (release == null) return UpdateStatus.NotChecked;

            UpdateCnfCard(runner);
            if (ShowingRunner())
            {
                _cnfNote = null;
                _cnfUnreachable = false;
            }
            return release.CompareWith(installedTag);
        }
        catch (Exception ex)
        {
            if (userInitiated && ShowingRunner()) ShowCnfCheckError(runner, ex);
            else _runnerLogs.Get(RunnerRegistry.CnfId(runner)).Write("[!!] " + ex.Message);
            return UpdateStatus.Unknown;
        }
        finally
        {
            if (ShowingRunner()) UpdateCnfDetails();
        }
    }

    /// <summary>Refreshes the LMB badge and compares the installed version with the first release in the list.</summary>
    private async Task<UpdateStatus> CheckLmbCardAsync()
    {
        var releases = await LmbService.ListAsync(ApiHttp);
        RefreshLmbCard();
        return RunnerUpdateCheck.CompareTags(LmbService.InstalledVersion(), releases.FirstOrDefault()?.Version);
    }

    private void UpdateBogdyCard(RunnerService.BogdyUpdate update)
    {
        if (RuntimeBogdyProfile() is not { } profile) return;
        var hasUpdate = update.Status == UpdateStatus.UpdateAvailable;
        var compared = update.Status is UpdateStatus.UpToDate or UpdateStatus.UpdateAvailable;
        SyncCardInstallState(profile, update.Installed, hasUpdate, checkedUpstream: compared);
        if (SelectedProfile != profile || _launchCts != null) return;

        VersionText.Text = update.Installed && update.InstalledTag != null ? $"Release: {update.InstalledTag}" : "";
        if (!update.Installed) SetStatus("Not installed", "Text.StatusIdle");
        else if (compared) ShowRunnerUpdateStatus(hasUpdate, needsBuild: false);
    }

    /// <summary>
    /// Checks a source or release installation and updates its card.
    /// The badge also shows a pending local build. The returned status counts only upstream updates.
    /// </summary>
    private async Task<UpdateStatus> CheckRunnerCardAsync(RunnerProfile profile)
    {
        var url = profile.GitUrl;
        var exe = RunnerService.ExePath(profile);
        var lastWrite = File.GetLastWriteTimeUtc(exe);

        // A Vodka release or Bogdy package can coexist with an old checkout.
        // Only a runner launched from source can have a pending build.
        if (RunnerService.InstallationMethodForUpdate(profile) is not { } method) return UpdateStatus.NotChecked;
        var status = await _runners.CheckForUpdateAsync(profile);
        if (status is not (UpdateStatus.UpToDate or UpdateStatus.UpdateAvailable)) return status;
        var needsBuild = method.RequiresBuild() && await NeedsRunnerBuildAsync(profile);

        // Discard a result for a repository or executable replaced during the check.
        if (profile.GitUrl != url || RunnerService.ExePath(profile) != exe) return UpdateStatus.NotChecked;
        if (method != RunnerService.InstallationMethodForUpdate(profile)) return UpdateStatus.NotChecked;
        if (!RunnerInstalled(profile) || File.GetLastWriteTimeUtc(exe) != lastWrite) return UpdateStatus.NotChecked;

        var hasUpdate = status == UpdateStatus.UpdateAvailable;
        SyncCardInstallState(profile, installed: true, updateAvailable: hasUpdate || needsBuild, checkedUpstream: true);
        if (SelectedProfile == profile && !RunnerOperationInProgress)
            ShowRunnerUpdateStatus(hasUpdate, needsBuild);

        return status;
    }

    /// <summary>Checks whether the downloaded source revision differs from the one used for the installed build.</summary>
    private async Task<bool> NeedsRunnerBuildAsync(RunnerProfile profile)
    {
        if (profile.UsesSourceChannels) return HasUnbuiltChannelChanges(profile);
        var built = BuiltVersion(profile);
        if (built == null) return false;

        var source = await _runners.GetSourceVersionAsync(profile);
        return source != "" && !string.Equals(source, built, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Shows the selected runner's status, giving an upstream update priority over a pending local build.</summary>
    private void ShowRunnerUpdateStatus(bool hasUpdate, bool needsBuild)
    {
        if (hasUpdate) SetStatus("New update available", "Status.WarningVivid");
        else if (needsBuild) SetStatus("Source newer than build", "Status.WarningVivid");
        else SetStatus("Up to date", "Status.SuccessVivid");
    }

    /// <summary>Applies a release check only if the installed executable path and tag still match the original request.</summary>
    private async Task<UpdateStatus> CheckPageCardAsync(RunnerProfile profile, PageRunnerActions actions)
    {
        var files = PageRunnerFiles(profile);
        if (!RunnerUpdateCheck.HasKnownTag(files.Tag)) return UpdateStatus.NotChecked;

        var status = await actions.CheckInstalledVersionAsync(files.Tag);
        if (!RunnerInstalled(profile) || files != PageRunnerFiles(profile)) return UpdateStatus.NotChecked;

        if (status is UpdateStatus.UpToDate or UpdateStatus.UpdateAvailable)
            SetPageUpdate(profile, status == UpdateStatus.UpdateAvailable);

        return status;
    }

    /// <summary>
    /// Looks for a newer MiniXS release on the installed channel.
    /// Returns <see cref="UpdateStatus.Unknown"/> if the channel changes or the feed has no eligible release.
    /// </summary>
    private static async Task<UpdateStatus> CheckMiniXsChannelAsync(string installedTag)
    {
        var channel = MiniXsService.LoadState().Channel;
        var releases = await MiniXsService.GetReleasesAsync().WaitAsync(TimeSpan.FromSeconds(25));
        if (channel != MiniXsService.LoadState().Channel) return UpdateStatus.Unknown;
        if (releases.Count == 0) return UpdateStatus.Unknown;
        if (channel == "stable" && releases.All(r => r.PreRelease)) return UpdateStatus.Unknown;

        var update = MiniXsService.FindUpdate(releases, installedTag, channel);
        return update == null ? UpdateStatus.UpToDate : UpdateStatus.UpdateAvailable;
    }
}
