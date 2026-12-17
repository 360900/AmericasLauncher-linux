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
/// Vodka (github.com/skuza-oss/vodka): built from source, then run as vodka.exe with the launcher.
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
        new("D3D12", "Direct3D 12 Agility SDK 1.620.2", "D3D12/D3D12Core.dll"),
        new("SDL3", "SDL3 3.4.20", "SDL3.dll"),
        new("DLSS", "NVIDIA DLSS 310.9.16", "dlss/nvngx_dlss.dll"),
        new("DLSSRR", "NVIDIA DLSS Ray Reconstruction 310.9.16 (optional)", "dlss/nvngx_dlssd.dll"),
        new("DLSSINT8", "DLSS INT8 Accelerator 0.4.3-bugfix2 (optional)", "dlss-int8/dlssg_sm86.dll"),
        new("Streamline", "NVIDIA Streamline 2.14.16", "streamline/sl.interposer.dll"),
        new("MFG", "Universal MFG-Unlocker 1.7.3", "mfg/MFGUnlocker.dll"),
        new("FSR", "AMD FidelityFX SDK 2.4.0", "fsr/amd_fidelityfx_loader_dx12.dll"),
        new("XeSS", "Intel XeSS SDK 3.0.2", "xess/libxess.dll"),
        new("DLSSLATEWARP", "NVIDIA Reflex 2 Frame Warp 310.7 (optional)", "dlss/nvngx_latewarp.dll"),
        // The marker depends on the card (see MarkerOf); the download is the pinned archive, not get-runtimes.ps1.
        new(DlssNeuralRendering.Key, "NVIDIA DLSS 5 Neural Rendering 310.9.16 (experimental, optional)", ""),
    ];

    /// <summary>The file that shows a runtime is installed: DLSS 5 has one per card generation.</summary>
    private static string MarkerOf(VodkaRuntime runtime) =>
        runtime.Key == DlssNeuralRendering.Key ? DlssNeuralRendering.RelativePath : runtime.Marker;

    /// <summary>Files changed on this PC block a source update: ask before they are replaced.</summary>
    private bool AskReplaceLocalChanges(string runner, IReadOnlyList<string> files) => Dispatcher.Invoke(() =>
    {
        const int shown = 8;
        var list = string.Join("\n", files.Take(shown)) + (files.Count > shown ? $"\n… (+{files.Count - shown})" : "");
        #if AVALONIA
        var owner = (Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)
            ?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? this;
#else
        var owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? this;
#endif
        return LocBox.Show(owner,
            Localizer.T("Some files in this runner's source were changed on this PC, and the update changes them too:")
            + "\n\n" + list + "\n\n"
            + Localizer.T("Replace them with the new version? A copy of your files is saved first."),
            runner, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    });

    /// <summary>Vodka and Vodka-RDNA: the same launcher code, one card each (Larp Based, under Vodka).</summary>
    private static bool IsVodka(RunnerProfile? profile) => profile?.Id is "vodka" or "vodka-rdna" or "kovak";

    /// <summary>Project-Kovak: the same panel as Vodka, with its own KOVAK_* options and settings file.</summary>
    private static bool IsKovak(RunnerProfile? profile) => profile?.Id == "kovak";

    /// <summary>The environment prefix of a Vodka family runner's options: LARP_ for Vodka, KOVAK_ for Project-Kovak.</summary>
    private static string EnvPrefix(RunnerProfile? profile) => IsKovak(profile) ? "KOVAK_" : "LARP_";

    /// <summary>Only the original Vodka: the runtime, mods and settings lookups that belong to Vodka's own source.</summary>
    private static bool IsVodkaOnly(RunnerProfile? profile) => profile?.Id == "vodka";

    /// <summary>The config key Vodka and Vodka-RDNA keep their console and resolution under.</summary>
    private static string VodkaKey(RunnerProfile? profile) => IsKovak(profile) ? "kovak" : profile?.Id == "vodka-rdna" ? "vodka-rdna" : profile?.Id == "victory-bogdy" ? "victory-bogdy" : "vodka";

    /// <summary>
    /// The Install / Update source, Build and Runtime buttons. Vodka gets its own labels; other runners keep
    /// the normal buttons (Update Source and Build only with "Review Before Build").
    /// </summary>
    private void ApplyActionButtons(RunnerProfile? profile)
    {
        DarnerActionDock.Visibility = profile != null && IsNvidiaProfile(profile) ? Visibility.Visible : Visibility.Collapsed;   // Darner's own actions only
        BogdyGameSettingsButton.Visibility = IsBogdy(profile) ? Visibility.Visible : Visibility.Collapsed;
        VodkaGameSettingsButton.Visibility = IsBogdy(profile) ? Visibility.Collapsed : Visibility.Visible;   // VIctory - Bogdy has its own, on its action dock
        VodkaPreSettingsButton.Visibility = IsVodka(profile) ? Visibility.Visible : Visibility.Collapsed;
        VodkaConsolePanel.Visibility = IsVodka(profile) || IsBogdy(profile) ? Visibility.Visible : Visibility.Collapsed;
        UpdateRuntimeButtonColor(profile);
        if (IsBogdy(profile)) { ApplyBogdyButtons(profile!); return; }
        if (IsVodka(profile))
        {
            ApplyVodkaConsoleThumb(ConsoleModeFor(profile!) != "x");
            RuntimeButton.Visibility = Visibility.Visible;
            VodkaNoteBorder.Visibility = Visibility.Collapsed;
            VodkaFirstLaunchCard.Visibility = FirstLaunchNoticeShown(profile!.Id) ? Visibility.Visible : Visibility.Collapsed;
            ApplyVodkaSourceButtons(profile!);
            return;
        }

        if (RunnerService.IsChannelRunner(profile))
        {
            if (IsBogdy(profile)) ApplyVodkaConsoleThumb(ConsoleModeFor(profile!) != "x");
            RuntimeButton.Visibility = IsBogdy(profile) ? Visibility.Visible : Visibility.Collapsed;
            VodkaNoteBorder.Visibility = Visibility.Collapsed;
            VodkaFirstLaunchCard.Visibility = Visibility.Collapsed;
            ApplyVodkaSourceButtons(profile!);
            return;
        }

        var review = _config.ReviewBeforeBuild;
        RuntimeButton.Visibility = Visibility.Collapsed;
        VodkaNoteBorder.Visibility = Visibility.Collapsed;
        VodkaFirstLaunchCard.Visibility = Visibility.Collapsed;
        UpdateSourceButton.Visibility = review ? Visibility.Visible : Visibility.Collapsed;
        UpdateSourceButton.Content = "↻  Update Source";
        UpdateSourceButton.ToolTip = "Download or update the runner's source with git. Nothing is built or run.";
        InstallButton.Content = review ? "⚙  Build" : "Install / Update";
        InstallButton.ClearValue(OpacityProperty);   // Vodka greys it out when there is nothing to build
        InstallButton.ClearValue(Control.BackgroundProperty);   // ... and makes it blue with the yellow dot while a build is pending
        InstallButton.ClearValue(Control.ForegroundProperty);
        VodkaBuildDot.Visibility = Visibility.Collapsed;
        InstallButton.ToolTip = review ? "Build the source that is already downloaded. The source is not updated." : null;
    }

    /// <summary>
    /// Vodka: "Install" (no source yet) or "Update" opens the Stable / Experimental menu. Build is grey when there is
    /// nothing new to build, and green with a yellow dot once a source is downloaded or updated and not built yet.
    /// </summary>
    private void ApplyVodkaSourceButtons(RunnerProfile profile)
    {
        var dir = RunnerService.SourceDir(profile);
        var has = RunnerService.HasSource(profile);
        var state = VodkaSource.ReadState(dir);
        // Also pending when the source is there but the exe is not (failed or deleted build): Install_Click builds then too.
        var pending = VodkaBuildPending(profile) || (has && !_runners.IsInstalled(profile));

        UpdateSourceButton.Visibility = Visibility.Visible;
        UpdateSourceButton.Content = has ? "Update Source ▾" : "Install Source ▾";
        UpdateSourceButton.ToolTip = has
            ? (state.Channel == VodkaSource.Experimental
                ? "Installed: Experimental (latest commit). Update to the latest Stable or Experimental."
                : $"Installed: Stable {state.Tag}. Update to the latest Stable or Experimental.")
            : "Download the source: Stable (latest release) or Experimental (latest commit). Nothing is built.";
        VodkaSourceStableButton.Content = has ? "Update Stable" : "Install Stable";
        VodkaSourceVersionButton.Content = "Select Version";

        // A string, so the dock button shows its icon (Tag) and the word "Build"; a panel as Content would show only the icon.
        InstallButton.Content = "⚙  Build";
        InstallButton.Tag = "\uE90F";   // the wrench: a page runner selected before leaves its download icon here
        VodkaBuildDot.Visibility = pending ? Visibility.Visible : Visibility.Collapsed;
        InstallButton.ToolTip = !has ? "Install the source first."
            : pending ? (IsVodka(profile) ? "New source is downloaded. Build it to get vodka.exe." : "New source is downloaded. Click Build.")
            : "Already built. Update the source to build a newer version.";
        InstallButton.Opacity = pending ? 1 : 0.6;
        if (!_config.ReviewBeforeBuild)
        {
            // Review Before Build off: like every other runner, one Install / Update. Its menu downloads the chosen
            // release or commit, and the build follows at once (RunVodkaSourceAsync).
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
        if (pending)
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

    /// <summary>True when the downloaded Vodka source has not been built yet.</summary>
    private static bool VodkaBuildPending(RunnerProfile profile)
    {
        if (!RunnerService.HasSource(profile)) return false;
        var state = VodkaSource.ReadState(RunnerService.SourceDir(profile));
        return state.Head != "" && state.Head != state.Built;
    }

    /// <summary>Vodka's Stable / Experimental menu buttons: download or update the source, nothing is built.</summary>
    private async void VodkaSource_Click(object sender, RoutedEventArgs e)
    {
        VodkaSourceMenu.IsOpen = false;
        if (Selected is not { } profile) return;
        await RunVodkaSourceAsync(profile, VodkaSource.Stable, null);
    }

    /// <summary>Select Version: lists the GitHub releases (pre-releases included) and downloads the one picked.</summary>
    private async void VodkaSourceVersion_Click(object sender, RoutedEventArgs e)
    {
        VodkaSourceMenu.IsOpen = false;
        if (Selected is not { } profile) return;
        IReadOnlyList<VodkaSource.ReleaseTag> tags;
        try
        {
            tags = await VodkaSource.ReleaseTagsAsync(profile.GitUrl);
        }
        catch (Exception ex)
        {
            Log("[!!] Could not read the releases from GitHub: " + ex.Message);
            return;
        }
        if (Selected != profile || Progress.IsIndeterminate || _launchCts != null) return;
        if (tags.Count == 0)
        {
            Log($"[!!] {profile.Name} has no published release yet.");
            return;
        }
        var picked = PickVodkaVersion(tags, VodkaSource.ReadState(RunnerService.SourceDir(profile)).Tag);
        if (picked is null) return;
        await RunVodkaSourceAsync(profile, VodkaSource.Version, picked);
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

    private bool _vodkaBuildingAfterDownload;

    /// <summary>
    /// Review Before Build off: builds the source that was just downloaded. It runs after the download's busy state is
    /// cleared, through the normal Install / Update build path.
    /// </summary>
    private void BuildAfterDownloadLater(RunnerProfile profile) =>
        Dispatcher.BeginInvoke(new Action(() =>
        {
            if (Selected != profile) return;
            _vodkaBuildingAfterDownload = true;
            try { Install_Click(this, new RoutedEventArgs()); }
            finally { _vodkaBuildingAfterDownload = false; }
        }), DispatcherPriority.ApplicationIdle);

    private async Task RunVodkaSourceAsync(RunnerProfile profile, string channel, string? version)
    {
        if (Selected != profile || !RunnerService.IsChannelRunner(profile) || Progress.IsIndeterminate || _launchCts != null) return;
        var state = VodkaSource.ReadState(RunnerService.SourceDir(profile));
        if (channel == VodkaSource.Version && RunnerService.HasSource(profile)
            && state.Channel == VodkaSource.Version
            && string.Equals(state.Tag, version, StringComparison.OrdinalIgnoreCase))
        {
            // Same release already on disk: nothing to download. A newer release still shows up as an update.
            Log($"No update: {version} is already the selected version.");
            return;
        }
        SetBusy(true);
        try
        {
            var ok = await _runners.UpdateVodkaSourceAsync(profile, channel, Log, version: version);
            _config.SelectedRunnerId = profile.Id;
            _configService.Save(_config);
            if (!ok) Log("Source update did not finish. Check the messages above.");

            await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();
            if (ok && !_config.ReviewBeforeBuild) BuildAfterDownloadLater(profile);
        }
        catch (Exception ex)
        {
            Log("ERROR: " + ex.Message);
        }
        finally
        {
            SetBusy(false);
            UpdateRunnerLegendAndButtons(Selected);
            UpdateCnfCards();
        }
    }

    /// <summary>The selected output size or mode. "default" leaves the game's own saved size.</summary>
    private string ResolutionFor(RunnerProfile profile) =>
        IsVodka(profile) ? _config.Resolution.GetValueOrDefault(VodkaKey(profile), "default") : "default";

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

    /// <summary>Remembers the console Vodka starts with. Series S is the default.</summary>
    private void VodkaConsole_Click(object sender, RoutedEventArgs e)
    {
        var mode = ReferenceEquals(sender, VodkaSeriesXButton) ? "x" : "s";
        _config.ConsoleMode[VodkaKey(Selected)] = mode;
        _configService.Save(_config);
        ApplyVodkaConsoleThumb(mode == "s");
        if (IsBogdy(Selected)) BogdyPackage.SaveConsole(BogdyPackage.PictureMode(mode == "s"));
        Log($"Vodka console: {(mode == "x" ? "Xbox Series X" : "Xbox Series S")}. It applies from the next launch.");
    }

    /// <summary>Gold while no runtime file is downloaded yet, the normal grey once at least one is.</summary>
    private void UpdateRuntimeButtonColor(RunnerProfile? profile)
    {
        var dir = profile != null && (IsVodka(profile) || IsBogdy(profile)) ? VodkaOutputDir(profile) : null;
        var anyInstalled = dir != null && VodkaRuntimes.Any(r => File.Exists(Path.Combine(dir, MarkerOf(r))));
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
        if (Selected is { } mini && IsMiniXs(mini)) { ShowMiniXsRuntimeDialog(); return; }
        if (Selected is not { } profile || (!IsVodka(profile) && !IsBogdy(profile))) return;
        ShowVodkaRuntimeDialog(profile);
    }

    /// <summary>
    /// The folder where the runtime files go: the folder of vodka.exe, which is target\release. It is used even
    /// before the build succeeds (cargo creates it), so a failed build does not block the Runtime downloads.
    /// Null only when the source is not downloaded.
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
        // Built on Linux, vodka.exe is under the Windows target's own folder.
        var dir = OperatingSystem.IsLinux() ? Path.Combine(source, "target", Tools.Target, "release")
            : Path.Combine(source, "target", "release");
        Directory.CreateDirectory(dir);
        return dir;
    }

    // Vodka provides "nvprofile". LarpCity's "nv-profile --mb" is a different command.
    // Only offer the built-in output, never an executable from a custom runner or a redirected marker.
    private static string? VodkaProfileExe(RunnerProfile profile)
    {
        if (!IsVodka(profile) || profile.IsCustom) return null;
        // Vodka's vodka.exe and Project-Kovak's kovak.exe both take "nvprofile" (Kovak's own setup check runs it too).
        var exe = RunnerService.ExePath(profile);
        return File.Exists(exe) && Path.IsPathFullyQualified(exe)
            && exe.StartsWith(RunnerService.SourceDir(profile), StringComparison.OrdinalIgnoreCase) ? exe : null;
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
        if (exe == null || _launchCts != null || Progress.IsIndeterminate) return "Finish building Vodka and close the game first.";
        if (!ConfirmVodkaProfile(owner, exe, false, profile.Name)) return "Cancelled.";
        var dir = Path.GetDirectoryName(exe)!;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var code = await ProcessRunner.RunAsync(exe, "nvprofile", dir, Log, timeout.Token);
        if (code == 2 && ConfirmVodkaProfile(owner, exe, true, profile.Name) && VodkaProfileExe(profile) == exe)
        {
            var start = new ProcessStartInfo(exe, "nvprofile") { WorkingDirectory = dir, UseShellExecute = true, Verb = "runas" };
            using var process = Process.Start(start) ?? throw new InvalidOperationException("Could not start Vodka.");
            await process.WaitForExitAsync();
            code = process.ExitCode;
        }
        return VodkaProfileResult(code, profile.Name);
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
            LocBox.Show("Not saved: " + saveError, "Vodka", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        LocBox.Show("Ultimate Edition and Vice City Pack added in your game.", "Vodka",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ShowVodkaRuntimeDialog(RunnerProfile profile)
    {
        var win = NewDialog("Runtime - " + profile.Name, 580, 600);
        var exeName = Path.GetFileName(RunnerService.ExePath(profile));
        var rows = new StackPanel();
        var status = Txt("", 12, "Text.BodyMuted");
        var busy = false;
        var applyingProfile = false;
        var driver = new Button
        {
            Content = "NVIDIA profile…", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(8, 0, 0, 12),
            ToolTip = $"After building {profile.Name}, apply its NVIDIA shader heap setting."
        };

        var ownedDurables = new Button
        {
            Content = "Ultimate Edition", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(8, 0, 0, 12),
            ToolTip = "Adds the Ultimate Edition and Vice City Pack store ids to the launch options (" + EnvPrefix(profile) + "OWNED)."
        };
        ownedDurables.Click += (_, _) => AddVodkaOwnedDurables(profile);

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
            status.Text = "Downloading...";
            try
            {
                var dest = IsBogdy(profile) ? VodkaOutputDir(profile) : null;
                var scriptProfile = IsBogdy(profile) ? (RuntimeVodkaProfile() ?? profile) : profile;
                var ok = await DownloadVodkaRuntimesAsync(scriptProfile, keys, line =>
                    win.Dispatcher.BeginInvoke(new Action(() => status.Text = line)), dest);
                status.Text = ok ? $"Done. The runtime files are next to {exeName}." : "Did not finish. Check the log.";
            }
            catch (Exception ex)
            {
                Log("ERROR: " + ex.Message);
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
            driver.IsVisible = !OperatingSystem.IsLinux();   // the driver profile is a Windows NVIDIA setting
            driver.IsEnabled = !busy && _launchCts == null && !Progress.IsIndeterminate && VodkaProfileExe(profile) != null;
            close.IsEnabled = !applyingProfile;
            rows.Children.Clear();
            var dir = VodkaOutputDir(profile);
            // The files are fetched by the source's own get-runtimes.ps1. Without the source the buttons are grey and
            // the reason is shown, instead of a click that seems to do nothing.
            var hasSource = IsBogdy(profile)
                ? dir != null
                : File.Exists(Path.Combine(RunnerService.RunDir(profile), "scripts", "get-runtimes.ps1"));
            downloadAll.IsEnabled = !busy && hasSource;
            if (!hasSource)
            {
                status.Text = IsBogdy(profile) ? "VIctory - Bogdy is not installed. Click Install / Update first." : $"{profile.Name}'s source is not downloaded. Pick 'Install Stable' in the 'Install Source' menu first.";
                status.Foreground = Themed("Status.Attention");
            }
            foreach (var runtime in VodkaRuntimes)
            {
                var installed = dir != null && File.Exists(Path.Combine(dir, MarkerOf(runtime)));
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
            Txt($"Download the runtime files that {profile.Name} uses. \"Download all\" puts every file next to {exeName}. " +
                "Each file is checked against its SHA-256 before it is kept.", 13, "Text.Heading"),
            new WrapPanel { Children = { downloadAll, driver, ownedDurables } },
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
        if (dir != null && File.Exists(Path.Combine(dir, d3d12.Marker))) return true;
        if (_vodkaD3D12Downloading) return false;   // a second click while it downloads

        Log($"Vodka needs the {d3d12.Label} next to vodka.exe, and it is missing. Downloading it before the game starts...");
        _vodkaD3D12Downloading = true;
        try
        {
            // DownloadVodkaRuntimesAsync writes every line to the log already.
            if (await DownloadVodkaRuntimesAsync(profile, [d3d12.Key], _ => { })) return true;
        }
        catch (Exception ex)
        {
            Log("ERROR: " + ex.Message);
        }
        finally
        {
            _vodkaD3D12Downloading = false;
            UpdateRuntimeButtonColor(profile);
        }

        Log($"Vodka was not started: it cannot run without the {d3d12.Label}. Click 'Runtime' and install it.");
        return false;
    }

    /// <summary>Runs the repository's get-runtimes.ps1 for the given components, into the folder of vodka.exe.</summary>
    private async Task<bool> DownloadVodkaRuntimesAsync(RunnerProfile profile, string[] keys, Action<string> log, string? destination = null)
    {
        _runtimeDownloads++;
        try { return await RunVodkaRuntimeDownloadAsync(profile, keys, log, destination); }
        finally { _runtimeDownloads--; }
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
            var vodka = _profiles.FirstOrDefault(p => p.Id == "vodka");
            if (vodka == null || !File.Exists(Path.Combine(RunnerService.SourceDir(vodka), "scripts", "get-runtimes.ps1")))
            {
                log("[!!] VIctory - Bogdy: DLSS, Streamline and MFG need their download script, which is not in the VIctory - Bogdy package yet.");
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
                log(IsBogdy(profile) ? "[!!] VIctory - Bogdy is not installed. Click Install / Update first." : "[!!] Vodka's source is not downloaded. Pick 'Install Stable' in the 'Install Source' menu first.");
                return false;
            }
            log($"=== Runtime: {DlssNeuralRendering.Key} into {nrDir} ===");
            var nrOk = await DlssNeuralRendering.InstallAsync(nrDir, log, CancellationToken.None);
            var rest = keys.Where(k => k != DlssNeuralRendering.Key).ToArray();
            if (rest.Length == 0) return nrOk;
            return nrOk && await RunVodkaRuntimeDownloadAsync(profile, rest, log, destination);
        }

        var source = RunnerService.RunDir(profile);
        var script = Path.Combine(source, "scripts", "get-runtimes.ps1");
        if (File.Exists(script) && !RuntimeScriptLacks(script, keys))
            return await RunRuntimeScriptAsync(profile, script, source, keys, log, destination);

        // Only Vodka itself has no destination, and it needs its source anyway.
        if (destination == null && !File.Exists(script))
        {
            log(IsBogdy(profile) ? "[!!] VIctory - Bogdy is not installed. Click Install / Update first." : "[!!] Vodka's source is not downloaded. Pick 'Install Stable' in the 'Install Source' menu first.");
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
            return await RunRuntimeScriptAsync(profile, script, folder, keys, log, destination);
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
        return keys.Any(k => !System.Text.RegularExpressions.Regex.IsMatch(
            text, @"(?m)^\s*" + System.Text.RegularExpressions.Regex.Escape(k) + @"\s*=\s*@\{"));
    }

    private async Task<bool> RunRuntimeScriptAsync(RunnerProfile profile, string script, string workingDirectory, string[] keys,
        Action<string> log, string? destination)
    {
        var dir = destination ?? VodkaOutputDir(profile);
        if (dir == null)
        {
            log(IsBogdy(profile) ? "[!!] VIctory - Bogdy is not installed. Click Install / Update first." : "[!!] Vodka's source is not downloaded. Pick 'Install Stable' in the 'Install Source' menu first.");
            return false;
        }

        log($"=== Runtime: {string.Join(", ", keys)} into {dir} ===");
#if AVALONIA   // no PowerShell on Linux: the launcher follows the script's table of downloads and hashes itself
        try
        {
            await VodkaRuntimeDownload.DownloadAsync(script, keys, dir, line => { Log(line); log(line); });
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException
            or System.Net.Http.HttpRequestException or TaskCanceledException)
        {
            log("[!!] The runtime download did not finish. " + ex.Message);
            return false;
        }
#else
        // -Command gives a real PowerShell array for -Components ('A','B'); -File does not split values.
        static string Q(string s) => "'" + s.Replace("'", "''") + "'";
        var components = string.Join(",", keys.Select(Q));
        var command = $"& {Q(script)} -Destination {Q(dir)} -Components {components}";
        var args = $"-NoProfile -ExecutionPolicy Bypass -Command \"{command}\"";
        // Windows' curl (schannel) fails on PCs that cannot reach the certificate revocation servers
        // ("the revocation function was unable to check revocation"). Approved for these downloads only:
        // revocation checking is off for this one curl run, via a config file in CURL_HOME. Every file
        // is still checked against its pinned SHA-256 by the script, and nothing else is changed.
        var curlHome = Path.Combine(Path.GetTempPath(), "AmericasLauncher-curl");
        Directory.CreateDirectory(curlHome);
        await File.WriteAllTextAsync(Path.Combine(curlHome, "_curlrc"), "ssl-no-revoke\n", CancellationToken.None);
        // PSModulePath is removed: one inherited from PowerShell 7 (a pwsh or VS Code terminal) lists PS7's module
        // folders first, and Windows PowerShell 5.1 then cannot find Get-FileHash, which the script uses to check
        // every file. Without it, powershell.exe uses its own default module folders.
        var env = new Dictionary<string, string?> { ["CURL_HOME"] = curlHome, ["PSModulePath"] = null };

        var code = await ProcessRunner.RunAsync("powershell.exe", args, workingDirectory,
            line => { Log(line); log(line); }, CancellationToken.None, env);
        if (code != 0)
        {
            log($"[!!] The runtime download did not finish (exit code {code}). Check the messages above.");
            return false;
        }
#endif

        log(destination == null ? "[ok] Runtime files are next to vodka.exe." : "[ok] Downloaded and verified.");
        return true;
    }
}
