// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>VIctory - Bogdy as a ready-made package (BogdyPackage): install, check for updates and play, for AMD or Nvidia.</summary>
public partial class MainWindow
{
    private bool _bogdyBusy;
    private void BogdyLog(string message) => _runnerLogs.Get(RunnerIds.Bogdy).Write(message);

    /// <summary>Install / Update: downloads the newest v-release and unpacks it into the VIctoryBogdy folder.</summary>
    private async void BogdyInstallLast_Click(object sender, RoutedEventArgs e)
    {
        BogdyInstallMenu.IsOpen = false;
        await BogdyInstallAsync(null);
    }

    private async void BogdyInstallSelect_Click(object sender, RoutedEventArgs e)
    {
        BogdyInstallMenu.IsOpen = false;
        if (_bogdyBusy || _launchCts != null) return;
        var nvidia = RunnerService.BogdyNvidia;
        IReadOnlyList<BogdyPackage.Release> releases;
        try { releases = await BogdyPackage.ListAsync(nvidia); }
        catch (Exception ex)
        {
            BogdyLog("Could not load releases: " + ex.Message);
            return;
        }
        if (releases.Count == 0)
        {
            LocBox.Show("No release with a zip was found on the release page.", BuiltInRunners.Bogdy.Title, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (nvidia != RunnerService.BogdyNvidia) return;   // the card was switched while the list loaded
        var installed = BogdyPackage.InstalledTagFor(nvidia);
        var win = NewDialog("Select Version - VIctory - Bogdy", 560, 560);
        var list = new StackPanel();
        foreach (var release in releases)
        {
            var label = release.Tag + (string.Equals(release.Tag, installed, StringComparison.OrdinalIgnoreCase) ? "  (installed)" : "");
            var button = new Button
            {
                Content = label,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6),
            };
            button.Click += async (_, _) =>
            {
                win.Close();
                await BogdyInstallAsync(release, releases[0].Tag);
            };
            list.Children.Add(button);
        }
        var scroll = new ScrollViewer { Content = list, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { Txt("Choose a VIctory - Bogdy release to install:", 14, "Text.Heading"), scroll }, close);
        win.ShowDialog();
    }

    // The version picker already has the newest release. Keep its tag separate from
    // the chosen one so installing an older version leaves the update badge visible.
    private async Task<bool> BogdyInstallAsync(BogdyPackage.Release? chosen, string? latestTag = null)
    {
        if (_bogdyBusy || _launchCts != null) return false;
        if (!RequireGamePaths()) return false;
        _bogdyBusy = true;
        SetBusy(true);
        var nvidia = RunnerService.BogdyNvidia;
        try
        {
            var release = chosen ?? (await BogdyPackage.ListAsync(nvidia)).FirstOrDefault();
            if (release == null)
            {
                BogdyLog("[!!] No release with a zip was found.");
                return false;
            }
            BogdyLog($"=== Installing release {release.Tag} ===");
            await BogdyPackage.InstallAsync(release, nvidia, _config.GameFolder, BogdyLog);
            UpdateBogdyCard(RunnerService.BogdyUpdate.Read(latestTag ?? release.Tag, nvidia));
            BogdyLog($"[ok] Installed release {release.Tag} in {BogdyPackage.RootFor(nvidia)}.");
            return true;
        }
        catch (Exception ex)
        {
            BogdyLog("[!!] Installation failed: " + ex.Message);
            return false;
        }
        finally
        {
            _bogdyBusy = false;
            SetBusy(false);
            UpdateRunnerLegendAndButtons(SelectedProfile);
        }
    }

    /// <summary>Check for updates: compares the newest v-release with the installed tag. Nothing is downloaded.</summary>
    private async Task BogdyCheckAsync()
    {
        if (_bogdyBusy) return;
        _bogdyBusy = true;
        try
        {
            var update = await RunnerService.CheckBogdyPackageAsync();
            UpdateBogdyCard(update);
            BogdyLog(update.Status switch
            {
                UpdateStatus.NotInstalled => "Not installed yet. Click Install.",
                UpdateStatus.NotChecked => $"The installed version is unknown. Latest release: {update.LatestTag}. Click Install to get it.",
                UpdateStatus.UpToDate => $"Up to date ({update.InstalledTag}).",
                UpdateStatus.UpdateAvailable => $"A new release is available ({update.InstalledTag} -> {update.LatestTag}). Click Install / Update.",
                _ => "No release with a zip was found."
            });
        }
        catch (Exception ex)
        {
            BogdyLog("Could not check for updates: " + ex.Message);
        }
        finally
        {
            _bogdyBusy = false;
        }
    }

    // Bogdy installs runtimes from the Runtime page. The card only offers its package menu.
    private void ApplyBogdyButtons()
    {
        RuntimeButton.Visibility = Visibility.Collapsed;
        RunnerCheckButton.ToolTip = "Checks the newest VIctory - Bogdy release against the installed one. Nothing is downloaded.";
        BogdyGameSettingsButton.IsEnabled = true;
        var nvidia = RunnerService.BogdyNvidia;
        var installed = BogdyPackage.InstalledTagFor(nvidia) != null && File.Exists(BogdyPackage.ExePathFor(nvidia));
        InstallButton.Content = installed ? "↻  Update" : "⬇  Install";
        InstallButton.ToolTip = "Downloads the newest VIctory - Bogdy release and unpacks it into " + BogdyPackage.RootFor(nvidia) +
            ". Your saves, settings, data and mods are kept.";
    }

    /// <summary>Shows the AMD | NVIDIA switch on the Bogdy card.</summary>
    private void ApplyBogdyGpu(RunnerProfile? profile)
    {
        BogdyGpuPanel.Visibility = IsBogdy(profile) ? Visibility.Visible : Visibility.Collapsed;
        if (!IsBogdy(profile)) return;
        var nvidia = RunnerService.BogdyNvidia;
        BogdyAmdButton.SetResourceReference(ForegroundProperty, nvidia ? "Text.Secondary" : "Text.OnAccent");
        BogdyNvidiaButton.SetResourceReference(ForegroundProperty, nvidia ? "Text.OnAccent" : "Text.Secondary");
#if AVALONIA
        Anim.Run(BogdyGpuThumbOffset, TranslateTransform.XProperty, null, nvidia ? 98 : 0, 180);
#else
        BogdyGpuThumbOffset.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty,
            new System.Windows.Media.Animation.DoubleAnimation(nvidia ? 98 : 0, TimeSpan.FromMilliseconds(180)));
#endif
    }

    private void BogdyGpu_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProfile is not { } profile || !IsBogdy(profile)) return;
        var nvidia = sender == BogdyNvidiaButton;
        if (nvidia == RunnerService.BogdyNvidia) return;
        if (_bogdyBusy || _launchCts != null || RunnerOperationInProgress) return;
        RunnerService.BogdyNvidia = nvidia;
        _config.RunnerGpu[RunnerIds.Bogdy] = nvidia ? "nvidia" : "amd";
        _configService.Save(_config);
        profile.HealthState = RunnerHealthState.NotInstalled;   // the other install's state does not apply
        ApplyBogdyGpu(profile);
        UpdateRunnerView();
    }

    /// <summary>
    /// The Nvidia package has no PLAY.cmd. As its own launcher does, bogdy-cli.exe prepares the shaders and then
    /// starts the game; exit code 3011 means the game's menu asked for a restart.
    /// </summary>
    private async Task BogdyNvidiaLaunchAsync(bool seriesX, CancellationToken ct)
    {
        var root = BogdyPackage.NvidiaRoot;
        var cli = Path.Combine(root, BogdyPackage.NvidiaExe);
        var game = BogdyNvidiaGame;
        if (!File.Exists(game))
        {
            BogdyLog($"[!!] {game} was not found. Choose the game folder that holds it.");
            return;
        }
        var environment = BogdyNvidiaEnvironment();
        Task<int> Run(string command) => ProcessRunner.RunAsync(cli, $"{command} \"{game}\" --json", root, BogdyLog, ct, environment);

        // Yellow (ANSI 33): the progress lines below can run for hours before the game window appears.
        BogdyLog("\u001b[33mThe game is not frozen: shaders are being prepared before it starts. " +
            "The progress lines below show how far it is. The first time can take hours; keep the launcher open.\u001b[0m");
        await BogdyNvidiaApplyConsoleAsync(seriesX, ct);

        for (var restarts = 0; restarts <= 5; restarts++)
        {
            BogdyLog("=== Preparing shaders ===");
            var code = await Run("prepare --level essential");
            if (code == 0)
            {
                code = await Run("prepare --level complete");
                if (code != 0) code = await Run("prepare --level complete");
            }
            if (code != 0)
            {
                BogdyLog($"[!!] Shader preparation ended with code {code}. See the messages above.");
                return;
            }
            BogdyLog($"=== Running {BogdyPackage.NvidiaExe} launch ===");
            code = await Run("launch");
            BogdyLog($"{BogdyPackage.NvidiaExe} exited with code {code}.");
            if (code != 3011) return;
        }
    }

    /// <summary>Starts the game with the package's own PLAY.cmd. Its output goes to the launcher's log, with no console window.</summary>
    private async Task BogdyLaunchAsync(RunnerProfile profile, CancellationToken ct)
    {
        if (RunnerService.BogdyNvidia)
        {
            await BogdyNvidiaLaunchAsync(ConsoleModeFor(profile) == "x", ct);
            return;
        }
        var play = Path.Combine(BogdyPackage.Root, BogdyPackage.Play);
        if (!File.Exists(play))
        {
            BogdyLog($"[!!] {BogdyPackage.Play} is not in {BogdyPackage.Root}. Click Install / Update again.");
            return;
        }
        var mode = BogdyPackage.PictureMode(ConsoleModeFor(profile) != "x");
        BogdyPackage.SaveConsole(mode);
        BogdyLog($"=== Running {BogdyPackage.Play} ({mode}) ===");
        var environment = new Dictionary<string, string?> { ["VICTORY_PICTURE_MODE"] = mode };
        var code = await ProcessRunner.RunAsync("cmd.exe", $"/d /c \"\"{play}\"\"", BogdyPackage.Root, BogdyLog, ct, environment);
        BogdyLog($"{BogdyPackage.Play} exited with code {code}.");
    }

    private void BogdyAddMod_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Choose a VIctory - Bogdy mod",
            Filter = "Mods (*.zip;*.dll;*.asi)|*.zip;*.dll;*.asi",
        };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var written = BogdyMods.Install(dialog.FileName);
            BogdyLog($"[ok] Mod installed: {string.Join(", ", written)}");
        }
        catch (Exception ex)
        {
            BogdyLog("[!!] Mod was not installed: " + ex.Message);
        }
    }

    /// <summary>
    /// Runtime rows of VIctory - Bogdy: its package's own CHECK_DEPS_AMD.ps1 fetches the missing pinned files (D3D12 from
    /// NuGet, FSR and SDL3 from the game's release). XeSS comes with the package; a missing XeSS needs Install / Update.
    /// </summary>
    private static async Task<bool> RunBogdyRuntimeAsync(string[] keys, Action<string> log)
    {
        if (keys.Contains("XeSS") && !File.Exists(Path.Combine(BogdyPackage.Root, "xess", "libxess.dll")))
            log("[!!] XeSS is part of the package: click Install / Update to get it again.");
        var script = Path.Combine(BogdyPackage.Root, "scripts", "CHECK_DEPS_AMD.ps1");
        if (!File.Exists(script))
        {
            log("[!!] scripts\\CHECK_DEPS_AMD.ps1 is not in the install folder. Click Install / Update again.");
            return false;
        }
        log("=== Runtime: checking the files, downloading the missing pinned ones ===");
        var code = await ProcessRunner.RunAsync("pwsh.exe",
            $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"{script}\" -Root \"{BogdyPackage.Root}\"",
            BogdyPackage.Root, log, CancellationToken.None);
        log(code == 0 ? "Runtime: all files are in place." : $"Runtime: the check ended with code {code}. See the messages above.");
        return code == 0;
    }
}
