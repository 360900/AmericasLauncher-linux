// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    // Each entry point needs a different result. InstallFromCard may finish after opening
    // a version menu. New Setup awaits PrepareSetup before it can build or enable Save.
    // A shortcut awaits UpdateBeforePlay before starting the game. Null means the method
    // has no action for that entry point.
    private sealed record ProfileInstaller(
        Func<Task> InstallFromCard,
        Action? ConfigureButtons = null,
        Func<Task>? UpdateSource = null,
        Func<Task<bool>>? PrepareSetup = null,
        Func<Task<bool>>? UpdateBeforePlay = null);

    // Quick Play and --update follow the copy that Play would launch. For example, a
    // custom runner can have a release in use and a source checkout waiting for review.
    private ProfileInstaller? InstallerForUpdate(RunnerProfile profile) =>
        RunnerService.InstallationMethodForUpdate(profile) is { } method ? InstallerFor(profile, method) : null;

    // The main Install button uses the first method in the definition. A separate
    // action such as Install Release can request a different method for this click.
    private ProfileInstaller InstallerFor(RunnerProfile profile, InstallationKind? requestedMethod = null)
    {
        var method = requestedMethod ?? profile.Definition.DefaultInstallationMethod;
        if (!profile.Definition.Offers(method))
            throw new ArgumentException($"{profile.Id} does not offer {method}.", nameof(requestedMethod));

        // Dedicated cards have their own action bar. A custom release has a
        // separate button, so selecting one leaves the source build controls intact.
        return method switch
        {
            InstallationKind.GitSource => new(
                InstallFromCard: () => BuildFromCardAsync(profile),
                ConfigureButtons: ApplyGitSourceButtons,
                UpdateSource: () => UpdateGitSourceAsync(profile),
                PrepareSetup: () => _runners.UpdateSourceAsync(profile, _runnerLogs.WriterFor(profile.Id), reviewStep: false)),

            InstallationKind.ChannelSource => new(
                InstallFromCard: () => _config.ReviewBeforeBuild ? BuildFromCardAsync(profile) : ShowSourceChannelMenuAsync(),
                ConfigureButtons: () => ApplyChannelSourceButtons(profile),
                UpdateSource: ShowSourceChannelMenuAsync,
                PrepareSetup: () => _runners.UpdateVodkaSourceAsync(profile, VodkaSource.Stable, _runnerLogs.WriterFor(profile.Id)),
                UpdateBeforePlay: () => UpdateSourceChannelBeforePlayAsync(profile)),

            // Vodka shares the version picker menu with channel builds but installs a Windows ZIP.
            // New Setup still installs the latest stable release without opening the menu.
            InstallationKind.GitHubRelease when profile.Definition.Id == RunnerIds.Vodka => new(
                InstallFromCard: () => ShowVodkaInstallMenuAsync(InstallButton),
                ConfigureButtons: () => ApplyVodkaReleaseButtons(profile),
                PrepareSetup: () => InstallVodkaReleaseAsync(profile),
                UpdateBeforePlay: () => InstallVodkaReleaseAsync(profile, updateBeforePlay: true)),

            InstallationKind.GitHubRelease => new(
                InstallFromCard: () => ShowCustomReleaseMenuAsync(profile)),

            InstallationKind.BogdyPackage => new(
                InstallFromCard: ShowBogdyInstallMenuAsync,
                ConfigureButtons: ApplyBogdyButtons,
                PrepareSetup: () => BogdyInstallAsync(null)),

            InstallationKind.DedicatedRelease => new(
                InstallFromCard: () =>
                {
                    BeginPageRunnerInstall(profile);
                    return Task.CompletedTask;
                }),

            _ => throw new InvalidOperationException($"No profile installer for {profile.Id} using {method}.")
        };
    }

    /// <summary>
    /// The same controls are reused when the player switches cards. Restore the selected
    /// runner's console options, then choose release or source actions. Review Before Build
    /// separates the source download from compilation.
    /// </summary>
    private void ConfigureRunnerCardActions(RunnerProfile? profile)
    {
        DarnerActionDock.Visibility = profile != null && IsDarnerProfile(profile) ? Visibility.Visible : Visibility.Collapsed;   // Darner's own actions only
        LostSavesButton.Visibility = Visibility.Collapsed;
        BogdyGameSettingsButton.Visibility = IsBogdy(profile) ? Visibility.Visible : Visibility.Collapsed;
        CoroqGameSettingsButton.Visibility = profile?.Definition.Id == RunnerIds.Coroq ? Visibility.Visible : Visibility.Collapsed;
        VodkaGameSettingsButton.Visibility = IsBogdy(profile) || profile?.Definition.Id is RunnerIds.Coroq or RunnerIds.PengVIn
            ? Visibility.Collapsed : Visibility.Visible;   // VIctory - Bogdy has its own, on its action dock
        ApplyConsolePicker(profile);
        ApplyBogdyGpu(profile);
        UpdateRuntimeButtonColor(profile);
        RuntimeButton.Visibility = profile?.Supports(RunnerCapability.DirectRuntime) == true
            ? Visibility.Visible : Visibility.Collapsed;
        VodkaNoteBorder.Visibility = Visibility.Collapsed;
        VodkaSslNote.Visibility = Visibility.Collapsed;
        VodkaFirstLaunchCard.Visibility = profile != null && profile.Supports(RunnerCapability.FirstLaunchNotice)
            && FirstLaunchNoticeShown(profile.Id) ? Visibility.Visible : Visibility.Collapsed;

        // These buttons are shared. Discard the previous card's build indicator,
        // highlight and package-specific tooltip before applying the next method.
        VodkaBuildDot.Visibility = Visibility.Collapsed;
        RunnerCheckButton.ToolTip = Localizer.T("Checks whether a newer release or commit is available.");
        InstallButton.ClearValue(OpacityProperty);
        InstallButton.ClearValue(Control.BackgroundProperty);
        InstallButton.ClearValue(Control.ForegroundProperty);
        InstallButton.Tag = "\uE896";

        UpdateSourceButton.Visibility = Visibility.Collapsed;
        if (profile != null && RunnerService.LinkedExe(profile) == null)
            InstallerFor(profile).ConfigureButtons?.Invoke();
    }

    private void ApplyGitSourceButtons()
    {
        var review = _config.ReviewBeforeBuild;
        InstallButton.Tag = review ? "\uE90F" : "\uE896";
        UpdateSourceButton.Visibility = review ? Visibility.Visible : Visibility.Collapsed;
        UpdateSourceButton.Content = "↻  Update Source";
        UpdateSourceButton.ToolTip = "Download or update the runner's source with git. Nothing is built or run.";
        InstallButton.Content = review ? "⚙  Build" : "Install / Update";
        InstallButton.ToolTip = review ? "Build the source that is already downloaded. The source is not updated." : null;
    }

    private Task ShowSourceChannelMenuAsync() =>
        ShowVodkaInstallMenuAsync(_config.ReviewBeforeBuild ? UpdateSourceButton : InstallButton);

    private Task ShowVodkaInstallMenuAsync(Button target)
    {
        VodkaSourceMenu.PlacementTarget = target;
        VodkaSourceMenu.IsOpen = true;
        return Task.CompletedTask;
    }

    private Task ShowBogdyInstallMenuAsync()
    {
        BogdyInstallMenu.PlacementTarget = InstallButton;
        BogdyInstallMenu.IsOpen = true;
        return Task.CompletedTask;
    }

    private async void Install_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProfile?.Definition.Id == RunnerIds.Tequila) { ShowTequilaInstallMenu(); return; }
        if (SelectedProfile is { } profile && RunnerService.LinkedExe(profile) == null)
            await InstallerFor(profile).InstallFromCard();
    }

    private async void UpdateSource_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProfile is { } profile && RunnerService.LinkedExe(profile) == null
            && InstallerFor(profile).UpdateSource is { } update)
            await update();
    }

    private async Task UpdateGitSourceAsync(RunnerProfile profile)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        SetBusy(true);
        try
        {
            var sourceUpdated = await _runners.UpdateSourceAsync(profile, log);
            _configService.Save(_config);
            if (!sourceUpdated) log("Source update did not finish. Check the messages above.");

            if (SelectedProfile == profile) await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();
        }
        catch (Exception ex)
        {
            log("ERROR: " + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    // A first install can finish while the user is switching cards. Only open
    // Use Pre-Settings for the runner that is still selected when the UI is idle.
    private void OfferFirstInstallPresets(RunnerProfile profile)
    {
        if (!profile.Supports(RunnerCapability.FirstInstallPresets)) return;
        Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, () =>
        {
            if (SelectedProfile == profile) ShowVodkaPreSettings(profile);
        });
    }

    private async Task BuildFromCardAsync(RunnerProfile profile)
    {
        if (SelectedProfile != profile || RunnerOperationInProgress) return;
        if (!RequireGamePaths()) return;
        if (RunnerService.LinkedExe(profile) != null) return;
        if (profile.UsesSourceChannels)
        {
            if (!RunnerService.HasSource(profile))
            {
                _runnerLogs.Get(profile.Id).Write("To download the source, pick 'Install Stable' in the 'Install Source' menu, then click 'Build'.");
                VodkaSourceMenu.IsOpen = true;
                return;
            }
            // A failed build or a deleted executable still needs a rebuild, even if
            // the source commit matches the last successful build.
            if (!HasUnbuiltChannelChanges(profile) && _runners.IsInstalled(profile)) return;
        }
        await BuildRunnerAsync(profile);
    }

    /// <summary>
    /// Install / Update fetches ordinary Git sources before building. With Review Before Build
    /// enabled, Build uses the checkout the player reviewed. Channel installers always fetch
    /// the selected version before reaching this point. A shortcut waits for success to launch.
    /// </summary>
    private async Task<bool> BuildRunnerAsync(RunnerProfile profile)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        // Vodka-RDNA offers Use Pre-Settings after its first successful build, just
        // as Vodka does after its first release install. Check before the exe appears.
        var isFirstBuild = !_runners.IsInstalled(profile);
        var buildSucceeded = false;
        SetBusy(true);
        try
        {
            buildSucceeded = await _runners.BuildSourceAsync(profile, _config, log, useExistingSource: _config.ReviewBeforeBuild);
            _configService.Save(_config);
            if (buildSucceeded)
            {
                if (isFirstBuild) OfferFirstInstallPresets(profile);
                if (!profile.IsCustom) log("Done. You can launch the game now.");
                if (!string.IsNullOrWhiteSpace(profile.Notes)) log("NOTE: " + profile.Notes);
            }
            else
            {
                log("Setup did not finish. Check the messages above.");
            }

            if (SelectedProfile == profile) await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();
        }
        catch (Exception ex)
        {
            log("ERROR: " + ex.Message);
        }
        finally
        {
            SetBusy(false);
            if (profile.UsesSourceChannels) UpdateRunnerLegendAndButtons(SelectedProfile);
            RefreshRunnerCards();   // Refresh the Vodka-RDNA badge even if the player changed cards during the build.
        }
        return buildSucceeded;
    }
}
