// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Controls;
using AmericasLauncher.Services;
using AmericasLauncher.Models;

namespace AmericasLauncher;

public partial class MainWindow
{
    private bool ModInstallBusy => LauncherBusy || _keroseneBusy || _achBusy || _radioBusy;

    private async void BrowsePortwatch_Click(object sender, RoutedEventArgs e)
    {
        if (PortwatchHost.Content != null || !ModsView.IsVisible) return;
        var browser = new PortwatchBrowser(PortwatchRunners, CheckRunner);
        // Browsing can be left at any time. Only the short file commit needs exclusive access.
        browser.InstallingChanged += installing => SidebarPanel.IsEnabled = !installing;
        bool closeAfterCleanup = false;
        void OnClosing(object? source, System.ComponentModel.CancelEventArgs args)
        {
            if (browser.IsBusy) args.Cancel = closeAfterCleanup = true;
            browser.Close();
        }

        Closing += OnClosing;
        ModsHeader.Visibility = ModsLibrary.Visibility = Visibility.Collapsed;
        PortwatchHost.Content = browser;
        PortwatchHost.Visibility = Visibility.Visible;
        try { await browser.BrowseAsync(); }
        finally
        {
            Closing -= OnClosing;
            PortwatchHost.Visibility = Visibility.Collapsed;
            PortwatchHost.Content = null;
            ModsHeader.Visibility = ModsLibrary.Visibility = Visibility.Visible;
        }
        if (closeAfterCleanup) { Close(); return; }
        if (!ModsView.IsVisible) return;
        BrowsePortwatchButton.Focus();
        RefreshModsPage();

        // Only launcher-owned commands can start the dedicated setup flows. They retain their own
        // runner choices, prompts and package verification. The catalog cannot supply a command.
        if (browser.BuiltIn == null) return;
        if (ModInstallBusy)
        {
            LocBox.Show("Wait for the current operation or game to finish.", "Mods", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        switch (browser.BuiltIn)
        {
            case "Menyoo DX12": MenyooInstall_Click(sender, e); break;
            case "Kerosene": KeroseneInstall_Click(sender, e); break;
            case "World Smith": WorldSmithInstallLatest_Click(sender, e); break;
            case "SumoNoir Achievements": AchievementsInstallLatest_Click(sender, e); break;
            case "Custom Radio": RadioInstallLatest_Click(sender, e); break;
        }

        PortwatchRunner? CheckRunner(string build)
        {
            if (ModInstallBusy) return null;
            var installed = PortwatchRunners();
            var runner = installed.FirstOrDefault(r => r.Build == build);
            if (runner == null) return null;
            // A VIctory runner started outside the launcher can be using the same mods directory.
            foreach (var other in installed)
            {
                if (other != runner && (runner.Mods == null ||
                    !runner.Mods.Equals(other.Mods, StringComparison.OrdinalIgnoreCase))) continue;
                if (CheckCnfProcesses(other.Exe, Process.GetProcessesByName(Path.GetFileNameWithoutExtension(other.Exe)),
                    onMatch: null)) return null;
            }
            return runner;
        }
    }

    private IReadOnlyList<PortwatchRunner> PortwatchRunners()
    {
        var runners = new List<PortwatchRunner>();
        void Add(string build, string name, string exe, string? folder)
        {
            if (!Path.IsPathFullyQualified(exe) || exe.StartsWith(@"\\", StringComparison.Ordinal) ||
                !Path.GetExtension(exe).Equals(".exe", StringComparison.OrdinalIgnoreCase) || !File.Exists(exe)) return;
            exe = Path.GetFullPath(exe);
            var bin = Path.GetDirectoryName(exe)!;
            // A custom location must not turn a game, saves or launcher folder into a plugin destination.
            bool Protected(string target)
            {
                foreach (var path in new[] { _config.GameFolder, Path.GetDirectoryName(_config.GameExe),
                    LocalSavesRoot, VodkaDataHome(), RedirectedVodkaRoot(RuntimeVodkaProfile()), Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                    Environment.GetEnvironmentVariable("VICTORY_DATA_DIR"), Environment.GetEnvironmentVariable("DARNER_DATA_DIR"),
                    Environment.GetEnvironmentVariable("LARP_DATA_DIR") })
                    if (!string.IsNullOrWhiteSpace(path) && (AtOrUnder(target, path) || AtOrUnder(path, target))) return true;
                return AtOrUnder(target, AppContext.BaseDirectory) && !(Paths.IsPortable && AtOrUnder(target, Paths.DataHome));
            }
            // Darner and ReVIctory can live in the game directory while their mods live in AppData.
            bool plugins = !Protected(Path.Combine(bin, "plugins")) && !Protected(Path.Combine(bin, "scripts"));
            if (folder != null && (Protected(folder) || !DedicatedModsFolder(folder))) folder = null;
            if (folder == null && (!plugins || !File.Exists(Path.Combine(bin, "vise.ini")) ||
                !File.Exists(Path.Combine(bin, "vise_core.dll")))) return;
            runners.Add(new(build, name, exe, folder, plugins));
        }

        void AddProfile(Models.RunnerProfile profile, string build, string? folder)
        {
            string exe = RunnerService.ExePath(profile);
            // User-editable runner entries and build markers can contain absolute or parent-relative paths.
            if (AtOrUnder(exe, RunnerService.SourceDir(profile)) || AtOrUnder(exe, RunnerService.ReleaseDir(profile))) Add(build, profile.DisplayName, exe, folder);
        }

        // Portwatch calls LarpCity "cnf". Its "larp" entry is Smoothlarp, not Original CNF.
        Add("cnf", BuiltInRunners.CnfCommunity.Title, Path.Combine(CnfCommunityFolder, "bin", "larp.exe"), CnfCommunityModsPath);
        if (RunnerRegistry.IsOffered(RunnerIds.Lmb)) Add("lmb", BuiltInRunners.Lmb.Title, LmbService.EngineExe, LmbModsPath);
        Add("larp-amd", BuiltInRunners.CnfAmd.Title, Path.Combine(CnfAmdFolder, "bin", "larp.exe"), CnfAmdModsPath);
        Add("minixs", BuiltInRunners.MiniXs.Title, MiniXsService.Exe, Path.Combine(MiniXsService.Dir, "mods"));
        if (RuntimeVodkaProfile() is { } vodka)
        {
            // Do not silently write to the default folder when Launch Options point elsewhere.
            string? folder = RunnerService.VodkaModsDirectory;
            var option = VodkaOption(vodka, "LARP_MODS_DIR");
            if (option != null && !string.Equals(folder, VodkaOptionPath(vodka, option), StringComparison.OrdinalIgnoreCase))
                folder = null;
            AddProfile(vodka, "vodka", folder);
        }
        if (RuntimeVodkaContinuedProfile() is { } continued)
            AddProfile(continued, "vodka-continued", RunnerService.VodkaModsFor(continued));
        Add("darner", BuiltInRunners.Darner.Title, DarnerExe, Path.Combine(VictoryHome(), "mods"));
        string shared = Path.Combine(VictoryBasedHome(), "mods");
        Add("revictory", BuiltInRunners.ReVictory.Title, ReVIctoryExe, shared);
        foreach (var profile in _profiles.Where(profile => profile.Id is RunnerIds.Sandbar or RunnerIds.Bogdy))
            AddProfile(profile, profile.Id == RunnerIds.Sandbar ? "victory-sandbar" : profile.Id, shared);

        // Original CNF and Gimzzy do not load a generic mods folder. Require a working plugin loader.
        Add("cnf-original", BuiltInRunners.CnfOriginal.Title, Path.Combine(CnfOriginalFolder, "bin", "larp.exe"), null);
        Add("gimmzy", BuiltInRunners.CnfGimzzy.Title, Path.Combine(CnfGimzzyFolder, "bin", "larp.exe"), null);
        // A shared executable or plugin directory cannot be targeted independently.
        return runners.Where(r => runners.Count(x => x.Build == r.Build ||
                string.Equals(x.Exe, r.Exe, StringComparison.OrdinalIgnoreCase)) == 1)
            .Select(r => runners.Any(x => x != r && string.Equals(Path.GetDirectoryName(x.Exe),
                Path.GetDirectoryName(r.Exe), StringComparison.OrdinalIgnoreCase)) ? r with { AllowPlugins = false } : r)
            .Where(r => r.Mods != null || r.AllowPlugins).ToList();
    }
}
