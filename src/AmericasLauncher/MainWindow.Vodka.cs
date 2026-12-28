// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Vodka uses a stable Windows release. Vodka-RDNA and Kovak use the source channel
/// controls below. Older Vodka builds can still launch until the user installs a release.
/// Its runtime files (D3D12, DLSS, Streamline, MFG, ...) are downloaded next to vodka.exe with the
/// repository's own scripts/get-runtimes.ps1, which checks every file's SHA-256 before it is kept.
/// </summary>
public partial class MainWindow
{
    private sealed record VodkaRuntime(string Key, string Label, string Marker);

    /// <summary>The runtime files VIctory - Bogdy uses (AMD and Intel; the NVIDIA rows are Vodka's).</summary>
    private static readonly string[] BogdyRuntimeKeys = ["D3D12", "SDL3", "FSR", "XeSS"];

    // The -Components names of scripts/get-runtimes.ps1, with a file that shows the component is there.
    private static readonly VodkaRuntime[] VodkaRuntimes =
    [
        new("D3D12", "Direct3D 12 Agility SDK 1.620.2", @"D3D12\D3D12Core.dll"),
        new("SDL3", "SDL3 3.4.20", "SDL3.dll"),
        new("DLSS", "NVIDIA DLSS 310.9.16", @"dlss\nvngx_dlss.dll"),
        new("DLSSRR", "NVIDIA DLSS Ray Reconstruction 310.9.16 (optional)", @"dlss\nvngx_dlssd.dll"),
        new("DLSSINT8", "DLSS INT8 Accelerator 0.4.3-bugfix2 (optional)", @"dlss-int8\dlssg_sm86.dll"),
        new("Streamline", "NVIDIA Streamline 2.14.16", @"streamline\sl.interposer.dll"),
        new("MFG", "Universal MFG-Unlocker 1.7.3", @"mfg\MFGUnlocker.dll"),
        new("FSR", "AMD FidelityFX SDK 2.4.0", @"fsr\amd_fidelityfx_loader_dx12.dll"),
        new("XeSS", "Intel XeSS SDK 3.0.2", @"xess\libxess.dll"),
        new("DLSSLATEWARP", "NVIDIA Reflex 2 Frame Warp 310.7 (optional)", @"dlss\nvngx_latewarp.dll"),
        // DLSSNR has one marker per applicable build and uses its own pinned archive.
        new(DlssNeuralRendering.Key, "NVIDIA DLSS 5 Neural Rendering 310.9.16 (experimental, optional)", ""),
    ];

    private static bool RuntimeInstalled(string dir, VodkaRuntime runtime) =>
        runtime.Key == DlssNeuralRendering.Key
            ? DlssNeuralRendering.Installed(dir)
            : File.Exists(Path.Combine(dir, runtime.Marker.Replace('\\', Path.DirectorySeparatorChar)));

    /// <summary>Files changed on this PC block a source update: ask before they are replaced.</summary>
    private bool AskReplaceLocalChanges(string runner, IReadOnlyList<string> files) => Dispatcher.Invoke(() =>
    {
        const int shown = 8;
        var list = string.Join("\n", files.Take(shown)) + (files.Count > shown ? $"\n… (+{files.Count - shown})" : "");
#if AVALONIA
        var owner = this;
#else
        var owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? this;
#endif
        return LocBox.Show(owner,
            Localizer.T("Some files in this runner's source were changed on this PC, and the update changes them too:")
            + "\n\n" + list + "\n\n"
            + Localizer.T("Replace them with the new version? A copy of your files is saved first."),
            runner, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    });

    private static bool IsKovak(RunnerProfile? profile) => profile?.Definition.Id == RunnerIds.Kovak;

    private static string EnvPrefix(RunnerProfile? profile) => profile?.Definition.EnvironmentPrefix ?? "LARP_";

    private void ApplyConsolePicker(RunnerProfile? profile)
    {
        if (profile == null || !profile.Supports(RunnerCapability.ConsolePicker))
        {
            VodkaConsolePanel.Visibility = Visibility.Collapsed;
            return;
        }
        VodkaConsolePanel.Visibility = Visibility.Visible;
        var supportsProPreset = profile.Supports(RunnerCapability.ProPreset);
        VodkaConsoleSwitch.Visibility = supportsProPreset ? Visibility.Collapsed : Visibility.Visible;
        VodkaConsoleSwitch3.Visibility = supportsProPreset ? Visibility.Visible : Visibility.Collapsed;
        if (supportsProPreset) ApplyVodkaConsole3(SavedVodkaConsole(profile));
        else ApplyVodkaConsoleThumb(ConsoleModeFor(profile) != "x");
    }

    /// <summary>
    /// Vodka-RDNA and Project-Kovak offer Install Stable and Select Version. With Review
    /// Before Build enabled, the source menu and Build are separate. Highlight Build until
    /// the selected commit has produced an executable.
    /// </summary>
    private void ApplyChannelSourceButtons(RunnerProfile profile)
    {
        var dir = RunnerService.SourceDir(profile);
        var hasSource = RunnerService.HasSource(profile);
        var state = VodkaSource.ReadState(dir);
        // A deleted executable needs rebuilding even when the commit has stayed the same.
        var buildPending = HasUnbuiltChannelChanges(profile) || (hasSource && !_runners.IsInstalled(profile));

        UpdateSourceButton.Visibility = Visibility.Visible;
        UpdateSourceButton.Content = hasSource ? "Update Source ▾" : "Install Source ▾";
        UpdateSourceButton.ToolTip = hasSource
            ? (state.Channel == VodkaSource.Experimental
                ? "Installed: Experimental (latest commit). Update to the latest Stable or Experimental."
                : $"Installed: Stable {state.Tag}. Update to the latest Stable or Experimental.")
            : "Download the source: Stable (latest release) or Experimental (latest commit). Nothing is built.";
        VodkaSourceStableButton.Content = hasSource ? "Update Stable" : "Install Stable";
        VodkaSourceVersionButton.Content = "Select Version";

        // A string, so the dock button shows its icon (Tag) and the word "Build"; a panel as Content would show only the icon.
        InstallButton.Content = "⚙  Build";
        InstallButton.Tag = "\uE90F";   // the wrench: a page runner selected before leaves its download icon here
        VodkaBuildDot.Visibility = buildPending ? Visibility.Visible : Visibility.Collapsed;
        InstallButton.ToolTip = !hasSource ? "Install the source first."
            : buildPending ? "New source is downloaded. Build it to get vodka.exe."
            : "Already built. Update the source to build a newer version.";
        InstallButton.Opacity = buildPending ? 1 : 0.6;
        if (!_config.ReviewBeforeBuild)
        {
            // Without a review pause, Install / Update opens the source menu and
            // RunVodkaSourceAsync queues the build after the download succeeds.
            UpdateSourceButton.Visibility = Visibility.Collapsed;
            VodkaSourceMenu.PlacementTarget = InstallButton;
            InstallButton.Content = "Install / Update";
            InstallButton.Tag = "\uE896";
            InstallButton.Opacity = 1;
            InstallButton.ToolTip = "Download the newest Stable or Experimental source and build it.";
        }
        else
        {
            VodkaSourceMenu.PlacementTarget = UpdateSourceButton;
        }
        // Build is blue with the yellow dot once a new source is downloaded; otherwise the normal dock colour.
        if (buildPending)
        {
            InstallButton.SetResourceReference(Control.BackgroundProperty, "Accent.Blue");
            InstallButton.SetResourceReference(Control.ForegroundProperty, "Text.OnAccent");
        }
        else
        {
            InstallButton.ClearValue(Control.BackgroundProperty);
            InstallButton.ClearValue(Control.ForegroundProperty);
        }
    }

    private void ApplyVodkaReleaseButtons(RunnerProfile profile)
    {
        LostSavesButton.Visibility = Visibility.Visible;
        VodkaSourceStableButton.Content = "Install Stable";
        InstallButton.Content = RunnerService.UsesRelease(profile) ? "Update" : "Install";
        InstallButton.ToolTip = $"Download the newest stable Vodka release (its Windows zip) into {RunnerService.VodkaReleaseDir}. Nothing is built.";
    }

    private void LostSaves_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProfile is not { Definition.Id: RunnerIds.Vodka } profile || RunnerOperationInProgress) return;
        var destination = RunnerService.VodkaReleaseDir;
        try
        {
            using var lease = _sharedSaves.BeginPrivateMutation();
            VodkaReleaseSwap.Recover(destination, lease);
            if (!string.IsNullOrWhiteSpace(RunnerService.VodkaRoot) ||
                VodkaOption(profile, "LARP_DATA_DIR") != null)
                throw new IOException("Use Vodka's default data location before recovering legacy saves.");
            var moved = VodkaFolderMigration.MovePlayerData(RunnerService.LegacyVodkaRoot, destination, lease, savesOnly: true);
            LocBox.Show(this, moved == 0 ? "No saves were found in the old larp folder."
                : "Your saves were recovered.\n\nThey are now in " + Path.Combine(destination, "data") + ".",
                "Vodka", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException)
        {
            LocBox.Show(this, "Your saves could not be moved: " + ex.Message,
                "Vodka", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    /// <summary>
    /// On the first release install, move cache and data from %LOCALAPPDATA%\larp into the
    /// release folder. Leave mods, settings and any user-selected data folder in place.
    /// </summary>
    private void MigrateLegacyVodkaFolder(Action<string> log, SharedSaves.PrivateMutation lease)
    {
        var legacy = RunnerService.LegacyVodkaRoot;
        var chosen = RunnerService.VodkaRoot;
        bool isDefault = string.IsNullOrWhiteSpace(chosen)
            || string.Equals(Path.GetFullPath(chosen).TrimEnd('\\'), Path.GetFullPath(legacy).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);
        if (!isDefault)
        {
            log($"Not moving {legacy}: the Vodka folder is set to {chosen}.");
            return;
        }
        // Only cache and data move. Mods and other files stay in the old folder.
        var moved = VodkaFolderMigration.MovePlayerData(legacy, RunnerService.VodkaReleaseDir, lease);
        log($"Moved {moved} item(s) (cache, data) from {legacy} to {RunnerService.VodkaReleaseDir}.");
        if (Directory.Exists(Path.Combine(legacy, "cache")))
            log($"Kept the old cache in {legacy}: {RunnerService.VodkaReleaseDir} already has one.");
        if (!string.IsNullOrWhiteSpace(chosen))
        {
            RunnerService.VodkaRoot = "";
            _config.VodkaRoot = "";
        }
    }

    /// <summary>
    /// Install the chosen Windows ZIP or the latest stable release. The card
    /// and setup wizard handle migration and first-install dialogs. A shortcut with
    /// --update can only update an existing release and skips an identical tag.
    /// </summary>
    private async Task<bool> InstallVodkaReleaseAsync(RunnerProfile profile, GitHubReleases.Release? chosen = null, bool updateBeforePlay = false)
    {
        if (RunnerOperationInProgress || RunnerService.LinkedExe(profile) != null) return false;
        var log = _runnerLogs.WriterFor(profile.Id);
        // Old shortcuts can still start a local build. Switching it to a release moves
        // user data and opens setup dialogs, so leave that decision on the runner card.
        var installedRelease = RunnerService.GetActiveRelease(profile);
        if (updateBeforePlay && installedRelease == null)
        {
            log("--update: Skipped. Install the first Vodka release from its card.");
            return true;
        }

        if (updateBeforePlay && installedRelease?.Prerelease == true)
        {
            log("--update: Skipped. A pre-release is installed.");
            return true;
        }

        var release = chosen;
        if (release == null)
        {
            IReadOnlyList<GitHubReleases.Release> releases;
            try
            {
                releases = await GitHubReleases.ListAsync(profile);
            }
            catch (Exception ex)
            {
                log("[!!] Could not read the releases from GitHub: " + ex.Message);
                return false;
            }
            release = RunnerService.FindLatestStableVodkaRelease(releases);
        }
        if (release == null)
        {
            log("[!!] No stable Vodka release with a Windows zip was found.");
            return false;
        }
        if (updateBeforePlay && string.Equals(installedRelease?.Tag, release.Tag, StringComparison.OrdinalIgnoreCase))
        {
            log("--update: Up to date.");
            return true;
        }
        if (RunnerOperationInProgress) return false;
        var isFirstInstall = !_runners.IsInstalled(profile);
        try
        {
            using var lease = _sharedSaves.BeginPrivateMutation();
            if (!await InstallGitHubReleaseAsync(profile, release, lease)) return false;
            if (updateBeforePlay) return true;
            if (!_config.VodkaLegacyFolderMoved)
            {
                var priorRoot = RunnerService.VodkaRoot;
                MigrateLegacyVodkaFolder(log, lease);
                _config.VodkaLegacyFolderMoved = true;
                try { _configService.SaveOrThrow(_config); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or AggregateException)
                {
                    _config.VodkaLegacyFolderMoved = false;
                    RunnerService.VodkaRoot = _config.VodkaRoot = priorRoot;
                    throw new IOException("Could not save the Vodka migration status. Retry Install / Update.", ex);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException)
        {
            log("[!!] Vodka data migration failed: " + ex.Message);
            LocBox.Show(ex.Message, "Vodka", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        // Once: the notice that the build-based mods were removed.
        if (!_config.VodkaReleaseNoticeShown && RunnerService.UsesRelease(profile))
        {
            _config.VodkaReleaseNoticeShown = true;
            _configService.Save(_config);
            LocBox.Show("Vodka no longer runs from builds, so your mods have been deleted. Download the mods again from the Mods page.",
                BuiltInRunners.Vodka.Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        // Once: the first install shows the runtime window, since the DLSS, FSR and other runtimes are not in the release.
        if (!_config.VodkaRuntimePromptShown && RunnerService.UsesRelease(profile))
        {
            _config.VodkaRuntimePromptShown = true;
            _configService.Save(_config);
            ShowVodkaRuntimeDialog(profile);
        }

        if (isFirstInstall) OfferFirstInstallPresets(profile);
        return true;
    }

    /// <summary>Compare the downloaded channel commit with the last successful build recorded on disk.</summary>
    private static bool HasUnbuiltChannelChanges(RunnerProfile profile)
    {
        if (!RunnerService.HasSource(profile)) return false;
        var state = VodkaSource.ReadState(RunnerService.SourceDir(profile));
        return state.Head != "" && state.Head != state.Built;
    }

    /// <summary>Install Stable downloads a ZIP for Vodka or checks out the latest stable source tag for a channel build.</summary>
    private async void VodkaSource_Click(object sender, RoutedEventArgs e)
    {
        VodkaSourceMenu.IsOpen = false;
        if (SelectedProfile is not { } profile) return;
        if (profile.Definition.Id == RunnerIds.VodkaContinued) { CustomReleaseLatest_Click(sender, e); return; }
        if (profile.Definition.Id == RunnerIds.Vodka) await InstallVodkaReleaseAsync(profile);
        else if (profile.UsesSourceChannels) await RunVodkaSourceAsync(profile, VodkaSource.Stable, null);
    }

    /// <summary>Select Version installs a chosen release for Vodka or pins a source tag for a channel build.</summary>
    private async void VodkaSourceVersion_Click(object sender, RoutedEventArgs e)
    {
        VodkaSourceMenu.IsOpen = false;
        if (SelectedProfile is not { } profile) return;
        if (profile.Definition.Id == RunnerIds.VodkaContinued) { CustomReleasePick_Click(sender, e); return; }
        if (profile.Definition.Id == RunnerIds.Vodka)
        {
            await PickVodkaReleaseAsync(profile);
            return;
        }
        if (!profile.UsesSourceChannels) return;
        var log = _runnerLogs.WriterFor(profile.Id);
        IReadOnlyList<VodkaSource.ReleaseTag> tags;
        try
        {
            tags = await VodkaSource.ReleaseTagsAsync(profile.GitUrl);
        }
        catch (Exception ex)
        {
            log("[!!] Could not read the releases from GitHub: " + ex.Message);
            return;
        }
        if (SelectedProfile != profile || RunnerOperationInProgress) return;
        if (tags.Count == 0)
        {
            log("[!!] No release has been published yet.");
            return;
        }
        var picked = PickVodkaVersion(tags, VodkaSource.ReadState(RunnerService.SourceDir(profile)).Tag);
        if (picked is null) return;
        await RunVodkaSourceAsync(profile, VodkaSource.Version, picked);
    }

    /// <summary>Check for updates on Vodka: the newest stable release against the installed one. Pre-releases are not checked.</summary>
    private async Task CheckVodkaReleaseAsync(RunnerProfile profile)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        if (RunnerService.GetActiveRelease(profile) is not { } installed)
        {
            log("Install Vodka first, then check for updates.");
            return;
        }
        SetStatus("Checking for updates...", "Text.StatusIdle");
        var ticket = ++_refreshCounter;
        var status = await _runners.CheckForUpdateAsync(profile);
        if (RunnerService.GetActiveRelease(profile) != installed) return;
        var showing = ticket == _refreshCounter && SelectedProfile == profile && !RunnerOperationInProgress;
        SyncCardInstallState(profile, installed: true,
            updateAvailable: status == UpdateStatus.UpdateAvailable,
            checkedUpstream: status != UpdateStatus.Unknown);
        switch (status)
        {
            case UpdateStatus.UpToDate:
                if (showing) SetStatus("Up to date", "Status.SuccessVivid");
                log($"Up to date: {installed.Tag} is the newest stable release.");
                break;
            case UpdateStatus.UpdateAvailable:
                if (showing) SetStatus("New release available", "Status.WarningVivid");
                log("A newer stable release is available. Use Install / Update to get it.");
                break;
            case UpdateStatus.NotChecked:
                if (showing) SetStatus("Pre-release installed", "Text.StatusIdle");
                log("A pre-release is installed, so it is not compared with the stable releases.");
                break;
            default:
                if (showing) SetStatus("Could not check for updates", "Text.StatusIdle");
                log("Could not check for updates.");
                break;
        }
    }

    /// <summary>Vodka's Select Version: every release with a Windows zip, pre-releases included; the one picked is installed.</summary>
    private async Task PickVodkaReleaseAsync(RunnerProfile profile)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        IReadOnlyList<GitHubReleases.Release> releases;
        try
        {
            releases = await GitHubReleases.ListAsync(profile);
        }
        catch (Exception ex)
        {
            log("[!!] Could not read the releases from GitHub: " + ex.Message);
            return;
        }
        if (SelectedProfile != profile || RunnerOperationInProgress) return;
        var usable = releases.Where(r => r.Usable?.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) == true).ToList();
        if (usable.Count == 0)
        {
            LocBox.Show("No releases with a Windows zip were found.", BuiltInRunners.Vodka.Title, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var installedTag = RunnerService.ReadRelease(profile)?.Tag;
        var win = NewDialog("Select version", 560, 560);
        var list = new StackPanel();
        foreach (var release in usable)
        {
            var installed = string.Equals(release.Tag, installedTag, StringComparison.OrdinalIgnoreCase);
            var label = release.Tag + (release.Prerelease ? "   (pre-release)" : "   (release)")
                                    + (installed ? "   • installed" : "");
            var button = new Button
            {
                Content = label,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6),
                ToolTip = release.Usable!.Name,
            };
            button.Click += async (_, _) =>
            {
                win.Close();
                await InstallVodkaReleaseAsync(profile, release);
            };
            list.Children.Add(button);
        }
        var scroll = new ScrollViewer { Content = list, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { Txt("Choose a Vodka release to download:", 14, "Text.Heading"), scroll }, close);
        win.ShowDialog();
    }

    /// <summary>Small list window: the releases, newest first. Returns the picked tag, or null when cancelled.</summary>
    private string? PickVodkaVersion(IReadOnlyList<VodkaSource.ReleaseTag> tags, string current)
    {
        string? result = null;
        var list = new ListBox
        {
            MinHeight = 200, MaxHeight = 360, Margin = new Thickness(0, 0, 0, 12),
            Background = Themed("Surface.Input"), Foreground = Themed("Text.Body"), BorderBrush = Themed("Border.Input")
        };
        foreach (var t in tags)
        {
            var text = t.Tag + (t.PreRelease ? "   (pre-release)" : "   (release)")
                       + (string.Equals(t.Tag, current, StringComparison.OrdinalIgnoreCase) ? "   • installed" : "");
            list.Items.Add(new ListBoxItem { Content = text, Tag = t.Tag });
        }
        list.SelectedIndex = 0;

        var select = new Button { Content = "Select", Padding = new Thickness(20, 6, 20, 6), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Padding = new Thickness(20, 6, 20, 6), IsCancel = true };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(select);
        buttons.Children.Add(cancel);

        var panel = new StackPanel { Margin = new Thickness(16) };
        panel.Children.Add(new TextBlock
        {
            Text = "Pick a release. Its commit is downloaded and built. Pre-releases are included.",
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10), Foreground = Themed("Text.BodyMuted")
        });
        panel.Children.Add(list);
        panel.Children.Add(buttons);

        var win = new Window
        {
            Title = "Select Version", Owner = this, Width = 420, SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = Themed("Surface.Card"), Content = panel
        };
        ThemeService.ApplyWindowTheme(win);
        select.Click += (_, _) =>
        {
            if (list.SelectedItem is ListBoxItem { Tag: string tag })
            {
                result = tag;
                win.DialogResult = true;
            }
        };
        return win.ShowDialog() == true ? result : null;
    }

    // With Review Before Build off, queue the build so the download's finally block
    // can clear the busy flag first. BuildFromCardAsync rechecks the selection in case
    // the player switched cards while WPF was processing the queue.
    private void QueueBuildAfterDownload(RunnerProfile profile) =>
        Dispatcher.BeginInvoke(new Action(() => _ = BuildFromCardAsync(profile)),
            DispatcherPriority.ApplicationIdle);

    private async Task RunVodkaSourceAsync(RunnerProfile profile, string channel, string? version)
    {
        if (SelectedProfile != profile || !profile.UsesSourceChannels || RunnerOperationInProgress) return;
        var log = _runnerLogs.WriterFor(profile.Id);
        var state = VodkaSource.ReadState(RunnerService.SourceDir(profile));
        if (channel == VodkaSource.Version && RunnerService.HasSource(profile)
            && state.Channel == VodkaSource.Version
            && string.Equals(state.Tag, version, StringComparison.OrdinalIgnoreCase))
        {
            // Same release already on disk: nothing to download. A newer release still shows up as an update.
            log($"No update: {version} is already the selected version.");
            return;
        }
        SetBusy(true);
        try
        {
            var ok = await _runners.UpdateVodkaSourceAsync(profile, channel, log, version: version);
            _configService.Save(_config);
            if (!ok) log("Source update did not finish. Check the messages above.");

            await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();
            if (ok && !_config.ReviewBeforeBuild) QueueBuildAfterDownload(profile);
        }
        catch (Exception ex)
        {
            log("ERROR: " + ex.Message);
        }
        finally
        {
            SetBusy(false);
            UpdateRunnerLegendAndButtons(SelectedProfile);
            RefreshRunnerCards();
        }
    }

    /// <summary>The selected output size or mode. "default" leaves the game's own saved size.</summary>
    private string ResolutionFor(RunnerProfile profile) =>
        profile.Supports(RunnerCapability.VodkaSettings) ? _config.Resolution.GetValueOrDefault(profile.Definition.Id, "default") : "default";

    /// <summary>Slides the Series S / Series X thumb to the console Vodka starts with (same travel as the MiniXS switch).</summary>
    private void ApplyVodkaConsoleThumb(bool seriesS)
    {
        VodkaSeriesSButton.SetResourceReference(Control.ForegroundProperty, seriesS ? "Text.OnAccent" : "Text.Secondary");
        VodkaSeriesXButton.SetResourceReference(Control.ForegroundProperty, seriesS ? "Text.Secondary" : "Text.OnAccent");
        double target = seriesS ? 0 : 101;
        if (Math.Abs(VodkaConsoleThumbOffset.X - target) < 0.5) return;
#if AVALONIA
        Anim.Run(VodkaConsoleThumbOffset, TranslateTransform.XProperty, null, target, 180, new Avalonia.Animation.Easings.QuadraticEaseOut());
#else
        var anim = new System.Windows.Media.Animation.DoubleAnimation(target, TimeSpan.FromMilliseconds(180))
        {
            EasingFunction = new System.Windows.Media.Animation.QuadraticEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut }
        };
        VodkaConsoleThumbOffset.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, anim);
#endif
    }

    /// <summary>The saved choice for VODKA: "s", "x" or "pro" (Series S is the default).</summary>
    private string SavedVodkaConsole(RunnerProfile profile)
    {
        var mode = _config.ConsoleMode.GetValueOrDefault(profile.Definition.Id);
        return mode is ("x" or "pro") ? mode : "s";
    }

    /// <summary>
    /// PS5 Pro in VODKA 0.8.0 is Series X plus these graphics settings (VODKA's launcher, graphics-presets.ts proDetail).
    /// The game starts with --console series-x; the launcher writes these values into the game's settings.ini first.
    /// Switching back to Series S or X sets back the ones that still hold these values, as VODKA does.
    /// </summary>
    private static readonly (string Key, string Value)[] VodkaProSettings =
    [
        ("bvh_quality", "ultra"),
        ("rt_directional_shadows", "low"),
        ("rt_lod_light_shadows", "on"),
        ("rt_dynamic_shadows", "on"),
        ("global_illumination_quality", "high"),
        ("reflection_quality", "high"),
        ("mirror_quality", "high"),
        ("directional_shadow_quality", "high"),
        ("local_shadow_quality", "high"),
        ("shadow_soft_shadows", "high"),
        ("directional_screen_space_shadow_quality", "2"),
        ("lighting_quality", "high"),
        ("particle_quality", "high"),
        ("subsurface_scatter_quality", "high"),
        ("tessellation", "high"),
        ("texture_quality", "high"),
        ("volumetrics_quality", "medium"),
        ("water_quality", "high"),
        ("async_compute_enabled", "on"),
        ("damage_models_enabled", "on"),
        ("decal_quality", "high"),
        ("decoration_resolution_shift", "0"),
        ("deepsurface_quality", "high"),
        ("fur_display_quality", "high"),
        ("hair_gpu_memory_budget", "high"),
        ("hair_simulation_quality", "high"),
        ("texture_streaming_quality", "medium"),
        ("ped_max_texture_quality", "high"),
        ("ped_prop_max_texture_quality", "high"),
        ("pom_quality", "high"),
        ("shadow_alpha_shadow_quality", "high"),
        ("shadow_alpha_tinted_shadows", "on"),
        ("shadow_grass_shadows", "high"),
        ("shadow_long_shadows", "on"),
        ("shadow_particle_shadows", "on"),
        ("tree_tessellation_enabled", "off"),
        ("vehicle_max_texture_quality", "ultra"),
        ("vehicle_hd_count", "2"),
        ("volumetrics_lighting_quality", "medium"),
        ("volumetrics_raymarch_resolution_unclamped", "on"),
        ("water_lighting_quality", "high"),
        ("water_simulation_quality", "high"),
        ("water_surface_wave_sim_quality", "high"),
        ("weapon_max_texture_quality", "medium"),
        ("map_msaa", "on"),
        ("vrs_enabled", "on"),
        ("timecycle_quality", "medium"),
    ];

    /// <summary>Vodka Continued's own PS5 Pro values (its launcher, graphics-presets.ts proDetail), where they
    /// differ from VODKA 0.8.0.</summary>
    private static readonly (string Key, string Value)[] VodkaContinuedProSettings = VodkaProSettings
        .Select(s => (s.Key, Value: s.Key switch
        {
            "reflection_quality" or "ped_max_texture_quality" or "ped_prop_max_texture_quality" => "ultra",
            "volumetrics_quality" or "texture_streaming_quality" or "weapon_max_texture_quality" => "high",
            "vrs_enabled" => "off",
            _ => s.Value,
        }))
        .Append(("full_reflections", "on"))
        .ToArray();

    /// <summary>Slides the three-way VODKA switch to the saved console.</summary>
    private void ApplyVodkaConsole3(string mode)
    {
        VodkaConsole3SeriesSButton.SetResourceReference(Control.ForegroundProperty, mode == "s" ? "Text.OnAccent" : "Text.Secondary");
        VodkaConsole3SeriesXButton.SetResourceReference(Control.ForegroundProperty, mode == "x" ? "Text.OnAccent" : "Text.Secondary");
        VodkaConsole3Ps5ProButton.SetResourceReference(Control.ForegroundProperty, mode == "pro" ? "Text.OnAccent" : "Text.Secondary");
        double target = mode switch { "x" => 80, "pro" => 160, _ => 0 };
        if (Math.Abs(VodkaConsole3ThumbOffset.X - target) < 0.5) return;
#if AVALONIA
        Anim.Run(VodkaConsole3ThumbOffset, TranslateTransform.XProperty, null, target, 180, new Avalonia.Animation.Easings.QuadraticEaseOut());
#else
        var anim = new System.Windows.Media.Animation.DoubleAnimation(target, TimeSpan.FromMilliseconds(180))
        {
            EasingFunction = new System.Windows.Media.Animation.QuadraticEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut }
        };
        VodkaConsole3ThumbOffset.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, anim);
#endif
    }

    /// <summary>Writes (or, when turning PS5 Pro off, clears) the PS5 Pro settings in VODKA's settings.ini.</summary>
    private void ApplyVodkaProSettings(RunnerProfile profile, bool on)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        var path = VodkaSettingsFile(profile);
        if (path == null || !File.Exists(path))
        {
            log("PS5 Pro: settings.ini is missing. Start the game once, then choose PS5 Pro again.");
            return;
        }
        var continued = profile.Definition.Id == RunnerIds.VodkaContinued;
        var nvidia = continued && HardwareDetect.Current.Gpu.Family == HardwareDetect.GpuFamily.Nvidia;
        // Vodka Continued's launcher also sets Ray Reconstruction and Reflex with PS5 Pro, by graphics card.
        (string Key, string Value)[] settings = continued
            ? [.. VodkaContinuedProSettings, ("ray_reconstruction", nvidia ? "on" : "default"), ("reflex", nvidia ? "boost" : "default")]
            : VodkaProSettings;
        WriteWithVodkaLease(profile, path, () => string.Equals(path, VodkaSettingsFile(profile), StringComparison.OrdinalIgnoreCase), () =>
        {
            var text = File.ReadAllText(path);
            // As in its launcher, leaving PS5 Pro keeps Reflex on when DLSS is the upscaler.
            var dlss = nvidia && ReadGameValue(text, "upscaler") is null or "default" or "dlss";
            foreach (var (key, pro) in settings)
            {
                if (on) WriteGameValue(path, key, pro);
                else if (ReadGameValue(text, key) == pro) WriteGameValue(path, key, key == "reflex" && dlss ? "on" : "default");
            }
        });
        log(on ? "PS5 Pro: its settings are set in settings.ini. They apply from this start." : "PS5 Pro settings set back to default.");
    }

    /// <summary>Series S / Series X / PS5 Pro for VODKA. PS5 Pro is saved as "pro" and starts with --console series-x.</summary>
    private void VodkaConsole3_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProfile is not { } profile || !profile.Supports(RunnerCapability.ProPreset)) return;
        var mode = (sender as FrameworkElement)?.Tag as string ?? "s";
        var previous = SavedVodkaConsole(profile);
        _config.ConsoleMode[profile.Definition.Id] = mode;
        _configService.Save(_config);
        ApplyVodkaConsole3(mode);
        if (previous == "pro" && mode != "pro")
        {
            try { ApplyVodkaProSettings(profile, on: false); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _runnerLogs.Get(profile.Id).Write("PS5 Pro: " + ex.Message);
            }
        }
        _runnerLogs.Get(profile.Id).Write($"Console: {(mode == "pro" ? "PS5 Pro (Series X with the PS5 Pro settings)" : mode == "x" ? "Xbox Series X" : "Xbox Series S")}. It applies from the next launch.");
    }

    /// <summary>Remembers the console Vodka starts with. Series S is the default.</summary>
    private void VodkaConsole_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProfile is not { } profile || !profile.Supports(RunnerCapability.ConsolePicker)) return;
        var mode = ReferenceEquals(sender, VodkaSeriesXButton) ? "x" : "s";
        _config.ConsoleMode[profile.Definition.Id] = mode;
        _configService.Save(_config);
        ApplyVodkaConsoleThumb(mode == "s");
        if (IsBogdy(profile) && !RunnerService.BogdyNvidia) BogdyPackage.SaveConsole(BogdyPackage.PictureMode(mode == "s"));
        _runnerLogs.Get(profile.Id).Write($"Console: {(mode == "x" ? "Xbox Series X" : "Xbox Series S")}. It applies from the next launch.");
    }

    /// <summary>Gold while no runtime file is downloaded yet, the normal grey once at least one is.</summary>
    private void UpdateRuntimeButtonColor(RunnerProfile? profile)
    {
        var dir = profile?.Supports(RunnerCapability.DirectRuntime) == true ? VodkaOutputDir(profile) : null;
        var anyInstalled = dir != null && VodkaRuntimes.Any(r => RuntimeInstalled(dir, r));
        if (anyInstalled)
        {
            RuntimeButton.ClearValue(Control.BackgroundProperty);
            RuntimeButton.ClearValue(Control.ForegroundProperty);
            RuntimeButton.ClearValue(Control.BorderBrushProperty);
            return;
        }
        RuntimeButton.SetResourceReference(Control.BackgroundProperty, "Badge.AttentionSurface");
        RuntimeButton.SetResourceReference(Control.ForegroundProperty, "Status.AttentionStrong");
        RuntimeButton.SetResourceReference(Control.BorderBrushProperty, "Accent.Gold");
    }

    private void Runtime_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProfile is { } mini && IsMiniXs(mini)) { ShowMiniXsRuntimeDialog(); return; }
        if (SelectedProfile?.Definition.Id == RunnerIds.Tequila) { ShowTequilaRuntimeDialog(); return; }
        if (SelectedProfile is not { } profile || !profile.Supports(RunnerCapability.DirectRuntime)) return;
        ShowVodkaRuntimeDialog(profile);
    }

    /// <summary>
    /// Runtime files go beside the executable that Play uses. If a build failed, look
    /// for an older Bogdy build or use Cargo's target\release folder so the player
    /// can still download runtimes. Return null if there is no executable or checkout.
    /// </summary>
    private static string? VodkaOutputDir(RunnerProfile profile)
    {
        var exe = RunnerService.ExePath(profile);
        if (File.Exists(exe)) return Path.GetDirectoryName(exe);
        var source = RunnerService.SourceDir(profile);
        if (!Directory.Exists(source)) return null;
        if (IsBogdy(profile))
        {
            var artifactsDir = Path.Combine(source, "build", "artifacts");
            if (Directory.Exists(artifactsDir))
            {
                var found = Directory.EnumerateFiles(artifactsDir, "victory-amd.exe", SearchOption.AllDirectories)
                    .OrderByDescending(File.GetLastWriteTimeUtc)
                    .FirstOrDefault();
                if (found != null) return Path.GetDirectoryName(found);
            }
            foreach (var cpu in new[] { "generic", "znver2" })
            {
                var cargoExe = Path.Combine(source, "build", $"cargo-{cpu}", "release", "victory-amd.exe");
                if (File.Exists(cargoExe)) return Path.GetDirectoryName(cargoExe);
            }
        }
        var dir = Path.Combine(source, "target", "release");
        Directory.CreateDirectory(dir);
        return dir;
    }

    // Vodka provides "nvprofile". LarpCity's "nv-profile --mb" is a different command.
    // Only offer the built-in output, never an executable from a custom runner or a redirected marker.
    private static string? VodkaProfileExe(RunnerProfile profile)
    {
        if (!profile.Supports(RunnerCapability.NvidiaProfile) || profile.IsCustom) return null;
        // Vodka's vodka.exe and Project-Kovak's kovak.exe both take "nvprofile" (Kovak's own setup check runs it too).
        var exe = RunnerService.ExePath(profile);
        if (!File.Exists(exe) || !Path.IsPathFullyQualified(exe)) return null;
        if (exe.StartsWith(RunnerService.SourceDir(profile), StringComparison.OrdinalIgnoreCase)) return exe;
        if (profile.Definition.Id == RunnerIds.Vodka &&
            exe.StartsWith(RunnerService.VodkaReleaseDir, StringComparison.OrdinalIgnoreCase)) return exe;
        return null;
    }

    private bool ConfirmVodkaProfile(Window owner, string exe, bool asAdmin, string name)
    {
        var dialog = NewDialog("NVIDIA driver profile", 510, 280);
        dialog.Owner = owner;
        dialog.SizeToContent = SizeToContent.Height;
        var apply = new Button { Content = asAdmin ? "Run as administrator" : "Apply", Style = (Style)FindResource("PatriotBlueButton"),
            Padding = new Thickness(16, 8, 16, 8), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(16, 8, 16, 8), IsDefault = true, IsCancel = true };
        apply.Click += (_, _) => dialog.DialogResult = true;
        dialog.Content = DialogLayout(new UIElement[] {
            Txt(asAdmin ? $"{name} needs administrator access to change the driver profile. Allow Windows to ask for permission?"
                        : $"Apply {name}'s NVIDIA shader heap setting?", 15, "Text.Heading"),
            Txt($"This runs the program below with nvprofile. It changes the NVIDIA driver profile for {Path.GetFileName(exe)} and any other applications sharing it. The setting stays after uninstalling {name}."),
            Txt(exe, 12, "Text.Secondary")
        }, apply, cancel);
        dialog.Loaded += (_, _) => cancel.Focus();
        return dialog.ShowDialog() == true;
    }

    private static string VodkaProfileResult(int code, string name) => code switch
    {
        0 => $"NVIDIA profile ready. The setting applies the next time you start {name}.",
        2 => $"{name} could not change the NVIDIA profile without administrator access.",
        3 => "No NVIDIA profile change is needed on this PC.",
        _ => $"{name}'s NVIDIA profile command failed (exit code {code}). Check the log and your {name} version."
    };

    private async Task<string> ApplyVodkaProfileAsync(Window owner, RunnerProfile profile)
    {
        var exe = VodkaProfileExe(profile);
        if (exe == null || RunnerOperationInProgress) return "Finish building Vodka and close the game first.";
        if (!ConfirmVodkaProfile(owner, exe, false, profile.DisplayName)) return "Cancelled.";
        var dir = Path.GetDirectoryName(exe)!;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var code = await ProcessRunner.RunAsync(exe, "nvprofile", dir, _runnerLogs.WriterFor(profile.Id), timeout.Token);
        if (code == 2 && ConfirmVodkaProfile(owner, exe, true, profile.DisplayName) && VodkaProfileExe(profile) == exe)
        {
            var start = new ProcessStartInfo(exe, "nvprofile") { WorkingDirectory = dir, UseShellExecute = true, Verb = "runas" };
            using var process = Process.Start(start) ?? throw new InvalidOperationException("Could not start Vodka.");
            await process.WaitForExitAsync();
            code = process.ExitCode;
        }
        return VodkaProfileResult(code, profile.DisplayName);
    }

    /// <summary>Ultimate Edition Upgrade and Vice City Pack store ids, read by the game's xstore module from LARP_OWNED (KOVAK_OWNED for Project-Kovak).</summary>
    private const string VodkaOwnedIds = "9PN4LLBR8RCH,9PLVSSH8849X";

    /// <summary>
    /// Adds LARP_OWNED (KOVAK_OWNED for Project-Kovak) with both store ids to the launch options, keeping the other variables and arguments.
    /// The launch options editor reads the same store, so the change shows there too.
    /// </summary>
    private void AddVodkaOwnedDurables(RunnerProfile profile)
    {
        var options = _launchStore.Get(profile.Id);
        var env = new Dictionary<string, string>(options?.Env ?? new(), StringComparer.OrdinalIgnoreCase);
        env[EnvPrefix(profile) + "OWNED"] = VodkaOwnedIds;
        _launchStore.Set(profile.Id, new RunnerLaunchOptions { Env = env, ExtraArgs = options?.ExtraArgs ?? "" });
        if (_launchStore.Save() is { } saveError)
        {
            LocBox.Show("Not saved: " + saveError, BuiltInRunners.Vodka.Title, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        LocBox.Show("Ultimate Edition and Vice City Pack added in your game.", BuiltInRunners.Vodka.Title,
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ShowVodkaRuntimeDialog(RunnerProfile profile)
    {
        var log = _runnerLogs.WriterFor(profile.Id);
        var win = NewDialog("Runtime - " + profile.DisplayName, 700, 600);
        var exeName = Path.GetFileName(RunnerService.ExePath(profile));
        var rows = new StackPanel();
        var status = Txt("", 12, "Text.BodyMuted");
        var busy = false;
        var applyingProfile = false;
        var driver = new Button
        {
            Content = "NVIDIA profile…", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(8, 0, 0, 12),
            ToolTip = $"After building {profile.DisplayName}, apply its NVIDIA shader heap setting."
        };

        var ownedDurables = new Button
        {
            Content = "Ultimate Edition", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(8, 0, 0, 12),
            ToolTip = "Adds the Ultimate Edition and Vice City Pack store ids to the launch options (" + EnvPrefix(profile) + "OWNED)."
        };
        ownedDurables.Click += (_, _) => AddVodkaOwnedDurables(profile);

        var isRdna = profile.Definition.Id == RunnerIds.VodkaRdna;
        var shaderReplace = new Button
        {
            Content = "Shader Replace", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(8, 0, 0, 12),
            ToolTip = isRdna
                ? "Installs the replacement shaders for this version of Vodka-RDNA next to vodka.exe."
                : "Installs the shader replacements the build made (target\\shader-replace) next to vodka.exe, each one checked against its hash."
        };
        // The release zip already ships shader-replace beside vodka.exe, so the button is not needed for Vodka.
        shaderReplace.Visibility = profile.Supports(RunnerCapability.ShaderReplacement) ? Visibility.Visible : Visibility.Collapsed;

        var downloadAll = new Button
        {
            Content = "Download all", Style = (Style)FindResource("PatriotBlueButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        var close = new Button
        {
            Content = "Close", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), IsCancel = true
        };

        async Task RunAsync(string[] keys)
        {
            busy = true;
            Refresh();
            status.Text = keys is ["Shaders"] ? "Installing replacement shaders..." : "Downloading...";
            try
            {
                var dest = IsBogdy(profile) ? VodkaOutputDir(profile) : null;
                var scriptProfile = IsBogdy(profile) ? (RuntimeVodkaProfile() ?? profile) : profile;
                var ok = await DownloadVodkaRuntimesAsync(scriptProfile, keys, line =>
                    win.Dispatcher.BeginInvoke(new Action(() => status.Text = line)), dest, profile.Id);
                status.Text = ok ? $"Done. The runtime files are next to {exeName}." : "Did not finish. Check the log.";
            }
            catch (Exception ex)
            {
                log("ERROR: " + ex.Message);
                status.Text = ex.Message;
            }
            finally
            {
                busy = false;
                Refresh();
            }
        }

        void Refresh()
        {
            driver.IsEnabled = !busy && !RunnerOperationInProgress && VodkaProfileExe(profile) != null;
            close.IsEnabled = !applyingProfile;
            rows.Children.Clear();
            var dir = VodkaOutputDir(profile);
            // The files are fetched by the source's own get-runtimes.ps1. Without the source the buttons are grey and
            // the reason is shown, instead of a click that seems to do nothing.
            var hasSource = IsBogdy(profile)
                ? dir != null
                : File.Exists(Path.Combine(RuntimeScriptRoot(profile), "scripts", "get-runtimes.ps1"));
            downloadAll.IsEnabled = !busy && hasSource;
            shaderReplace.IsEnabled = !busy && _launchCts == null && (!isRdna || hasSource);
            if (!hasSource)
            {
                status.Text = IsBogdy(profile) ? "VIctory - Bogdy is not installed. Click Install / Update first." : $"{profile.DisplayName}'s source is not downloaded. Pick 'Install Stable' in the 'Install Source' menu first.";
                status.Foreground = Themed("Status.Attention");
            }
            foreach (var runtime in VodkaRuntimes)
            {
                var installed = dir != null && RuntimeInstalled(dir, runtime);
                var grid = new Grid { Margin = new Thickness(0, 0, 0, 8) };
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                grid.Children.Add(new TextBlock
                {
                    Text = runtime.Label, FontSize = 12.5, Foreground = Themed("Text.Body"),
                    TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center
                });
                var state = new TextBlock
                {
                    Text = installed ? "Installed" : "Missing", FontSize = 12, FontWeight = FontWeights.SemiBold,
                    Foreground = Themed(installed ? "Status.Success" : "Status.Attention"),
                    VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 10, 0)
                };
                Grid.SetColumn(state, 1);
                grid.Children.Add(state);

                var install = new Button
                {
                    Content = installed ? "Reinstall" : "Install",
                    Style = (Style)FindResource("SecondaryButton"),
                    Padding = new Thickness(12, 4, 12, 4),
                    IsEnabled = !busy && hasSource
                };
                var key = runtime.Key;
                install.Click += async (_, _) => await RunAsync(new[] { key });
                Grid.SetColumn(install, 2);
                grid.Children.Add(install);

                rows.Children.Add(grid);
            }
        }

        shaderReplace.Click += async (_, _) =>
        {
            if (isRdna)
            {
                await RunAsync(["Shaders"]);
                return;
            }

            // The same pack the install step copies (RunnerService): target\shader-replace -> beside vodka.exe
            var dir = RunnerService.SourceDir(profile);
            var ok = VodkaShaderPack.Install(Path.Combine(dir, "target", "shader-replace"), Path.Combine(dir, "target", "release"), dir, log);
            status.Text = ok ? $"Shader Replace: the pack is installed next to {exeName}." : "Shader Replace did not finish. Check the log.";
        };

        driver.Click += async (_, _) =>
        {
            if (busy) return;
            applyingProfile = busy = true;
            Refresh();
            try { status.Text = await ApplyVodkaProfileAsync(win, profile); }
            catch (Win32Exception ex) when (ex.NativeErrorCode == 1223) { status.Text = "Cancelled."; }
            catch (OperationCanceledException) { status.Text = "NVIDIA profile command timed out."; }
            catch (Exception ex) { status.Text = ex.Message; }
            finally { applyingProfile = busy = false; Refresh(); }
        };
        win.Closing += (_, e) => { if (applyingProfile) e.Cancel = true; };
        // Neural Rendering is left out of "download all": it is experimental, off by default and a 745 MB archive.
        downloadAll.Click += async (_, _) => await RunAsync(VodkaRuntimes.Select(r => r.Key).Where(k => k != DlssNeuralRendering.Key).ToArray());

        Refresh();
        win.Content = DialogLayout(new UIElement[]
        {
            Txt($"Download the runtime files that {profile.DisplayName} uses. \"Download all\" puts every file next to {exeName}. " +
                "Each file is checked against its SHA-256 before it is kept.", 13, "Text.Heading"),
            new WrapPanel { Children = { downloadAll, driver, ownedDurables, shaderReplace } },
            new ScrollViewer { Content = rows, Height = 310, VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
            status
        }, close);
        win.ShowDialog();
        UpdateRuntimeButtonColor(profile);
    }

    private bool _vodkaD3D12Downloading;

    /// <summary>
    /// vodka.exe asks Windows for the Agility SDK in the D3D12 folder beside it. Without D3D12Core.dll there,
    /// Windows makes no D3D12 device (0x887E0003) and the game closes at once. So before Vodka starts, a missing
    /// D3D12 runtime is downloaded the way the Runtime dialog does it. False: the game is not started.
    /// </summary>
    private async Task<bool> EnsureVodkaD3D12Async(RunnerProfile profile)
    {
        var d3d12 = VodkaRuntimes.First(r => r.Key == "D3D12");
        var dir = VodkaOutputDir(profile);
        if (dir != null && File.Exists(Path.Combine(dir, d3d12.Marker.Replace('\\', Path.DirectorySeparatorChar)))) return true;
        if (_vodkaD3D12Downloading) return false;   // a second click while it downloads

        var log = _runnerLogs.WriterFor(profile.Id);
        log($"The {d3d12.Label} is missing next to vodka.exe. Downloading it before the game starts...");
        _vodkaD3D12Downloading = true;
        try
        {
            // DownloadVodkaRuntimesAsync writes every line to the log already.
            if (await DownloadVodkaRuntimesAsync(profile, [d3d12.Key], _ => { })) return true;
        }
        catch (Exception ex)
        {
            log("ERROR: " + ex.Message);
        }
        finally
        {
            _vodkaD3D12Downloading = false;
            UpdateRuntimeButtonColor(profile);
        }

        log($"Launch failed. Install the {d3d12.Label} in 'Runtime' before starting the game.");
        return false;
    }

    /// <summary>Runs the repository's get-runtimes.ps1 for the given components, into the folder of vodka.exe.</summary>
    private async Task<bool> DownloadVodkaRuntimesAsync(RunnerProfile profile, string[] keys, Action<string> show, string? destination = null, string? targetId = null)
    {
        // The script can come from Vodka even when the files belong to another runner.
        var write = _runnerLogs.WriterFor(targetId ?? profile.Id);
        void Report(string line)
        {
            write(line);
            show(line);
        }
        _runtimeDownloads++;
        try { return await RunVodkaRuntimeDownloadAsync(profile, keys, Report, destination); }
        finally { _runtimeDownloads--; }
    }

    /// <summary>
    /// The folder whose scripts/get-runtimes.ps1 is used. A release install may not ship the script, so the
    /// source checkout is used when it has one.
    /// </summary>
    private static string RuntimeScriptRoot(RunnerProfile profile)
    {
        var run = RunnerService.RunDir(profile);
        if (File.Exists(Path.Combine(run, "scripts", "get-runtimes.ps1"))) return run;
        var source = RunnerService.SourceDir(profile);
        return File.Exists(Path.Combine(source, "scripts", "get-runtimes.ps1")) ? source : run;
    }

    private async Task<bool> RunVodkaRuntimeDownloadAsync(RunnerProfile profile, string[] keys, Action<string> log, string? destination)
    {
        if (IsBogdy(profile))
        {
            // AMD and Intel files: the package's own script. NVIDIA files (DLSS, Streamline, MFG): the same downloads Vodka
            // uses, from its get-runtimes.ps1, placed into the VIctory - Bogdy folder.
            var own = keys.Where(k => BogdyRuntimeKeys.Contains(k)).ToArray();
            var nvidia = keys.Except(own).ToArray();
            var ok = own.Length == 0 || await RunBogdyRuntimeAsync(own, log);
            if (nvidia.Length == 0) return ok;
            var vodka = _runnerRegistry.FindProfile(RunnerIds.Vodka);
            if (vodka == null || !File.Exists(Path.Combine(RunnerService.SourceDir(vodka), "scripts", "get-runtimes.ps1")))
            {
                log("[!!] DLSS, Streamline and MFG require Vodka's scripts/get-runtimes.ps1. Download the Vodka source first.");
                return false;
            }
            return await RunVodkaRuntimeDownloadAsync(vodka, nvidia, log, BogdyPackage.Root) && ok;
        }

        if (keys.Contains(DlssNeuralRendering.Key))
        {
            // Neural Rendering comes from its own pinned archive; the rest still goes through get-runtimes.ps1.
            var nrDir = destination ?? VodkaOutputDir(profile);
            if (nrDir == null)
            {
                log(MissingRuntimeSource);
                return false;
            }
            log($"=== Runtime: {DlssNeuralRendering.Key} into {nrDir} ===");
            var nrOk = await DlssNeuralRendering.InstallAsync(nrDir, log, CancellationToken.None);
            var rest = keys.Where(k => k != DlssNeuralRendering.Key).ToArray();
            if (rest.Length == 0) return nrOk;
            return nrOk && await RunVodkaRuntimeDownloadAsync(profile, rest, log, destination);
        }

        var source = RuntimeScriptRoot(profile);
        // The oldest RDNA release builds its own pack. A newer runtime script would install a different one.
        if (profile.Definition.Id == RunnerIds.VodkaRdna && keys is ["Shaders"])
        {
            var output = destination ?? VodkaOutputDir(profile);
            if (output == null) return false;
            return await VodkaShaderPack.InstallRdnaAsync(source, output, log, CancellationToken.None);
        }

        var script = Path.Combine(source, "scripts", "get-runtimes.ps1");
        if (File.Exists(script) && !RuntimeScriptLacks(script, keys))
            return await RunRuntimeScriptAsync(profile, script, source, keys, log, destination);

        // Only Vodka itself has no destination, and it needs its source anyway.
        if (destination == null && !File.Exists(script))
        {
            log(MissingRuntimeSource);
            return false;
        }
        var folder = Path.Combine(Path.GetTempPath(), "AmericasLauncher-runtime-script-" + Guid.NewGuid().ToString("N"));
        try
        {
            // The downloaded source is older than a component the launcher asks for (its script does not list it yet):
            // the newest release's script has it, and its download addresses and hashes are the ones to use.
            log(File.Exists(script)
                ? "The Vodka source on disk has an older runtime list. Getting the newest runtime script..."
                : "Vodka is not installed. Getting its runtime download script...");
            try { script = await VodkaSource.DownloadRuntimeScriptAsync(profile.GitUrl, folder); }
            catch (Exception ex) when (ex is HttpRequestException or IOException or UnauthorizedAccessException or OperationCanceledException)
            {
                log("[!!] Could not download the runtime script: " + ex.Message);
                return false;
            }
            var unknown = RuntimeScript.Unknown(await File.ReadAllTextAsync(script), keys);
            if (unknown.Length == 0) return await RunRuntimeScriptAsync(profile, script, folder, keys, log, destination);

            // Not in the runner's newest script either. The script refuses the whole request for one such name, so the
            // others are downloaded without it. Vodka-RDNA loads Reflex 2 Frame Warp from the same place as Vodka, but
            // has no download for it: Vodka's script puts it there.
            var known = keys.Except(unknown).ToArray();
            var ok = known.Length == 0 || await RunRuntimeScriptAsync(profile, script, folder, known, log, destination);
            // Vodka is the last fallback. Retrying its own script here would recurse forever.
            if (profile.Definition.Id == RunnerIds.Vodka || RuntimeVodkaProfile() is not { } vodka ||
                (destination ?? VodkaOutputDir(profile)) is not { } target)
            {
                log($"[!!] No download available for {string.Join(", ", unknown)}.");
                return false;
            }
            log($"Using Vodka's script to download {string.Join(", ", unknown)}...");
            return await RunVodkaRuntimeDownloadAsync(vodka, unknown, log, target) && ok;
        }
        finally
        {
            try { Directory.Delete(folder, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    /// <summary>True when the script does not define one of the components (an older Vodka source).</summary>
    private static bool RuntimeScriptLacks(string script, string[] keys)
    {
        string text;
        try { text = File.ReadAllText(script); }
        catch (IOException) { return false; }
        return RuntimeScript.Unknown(text, keys).Length > 0;
    }

    private const string MissingRuntimeSource =
        "[!!] Download the source first. Pick 'Install Stable' in the 'Install Source' menu.";

    private async Task<bool> RunRuntimeScriptAsync(RunnerProfile profile, string script, string workingDirectory, string[] keys,
        Action<string> log, string? destination)
    {
        var dir = destination ?? VodkaOutputDir(profile);
        if (dir == null)
        {
            log(MissingRuntimeSource);
            return false;
        }

        if (!await RuntimeScript.RunAsync(script, workingDirectory, dir, keys, log, CancellationToken.None))
            return false;

        log(destination == null ? "[ok] Runtime files are next to vodka.exe." : "[ok] Downloaded and verified.");
        return true;
    }
}
