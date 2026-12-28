// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    // Other Runners shares one set of controls across all cards. Read each runner's
    // installation and process state when drawing the card or handling a click.
    private sealed record PageRunnerActions(
        Func<bool> IsInstalled,
        Func<bool> IsBusy,
        Func<bool> IsRunning,
        Func<string> GetExecutablePath,
        Func<string> GetVersionTag,
        Func<string, Task<UpdateStatus>> CheckInstalledVersionAsync,
        Action<bool> ShowStatus,
        Action Install,
        Func<Task> CheckForUpdatesAsync,
        RoutedEventHandler Play,
        Action<RunnerProfile> OpenSettings,
        RoutedEventHandler? Stop = null,
        string? ReleasesUrl = null)
    {
        public RunnerFolderActions? Folders { get; init; }
        public string? PlayLabel { get; init; }
        public string? ConsoleTip { get; init; }
        public string? InstallToolTip { get; init; }
        public StorageRequest? Uninstall { get; init; }
        /// <summary>For a runner the launcher's storage does not manage: asks, then removes it.</summary>
        public Action? Remove { get; init; }

        public RunnerPrimaryAction GetPrimaryAction(bool installed, bool running)
        {
            if (running && Stop != null) return RunnerPrimaryAction.Stop;
            return installed ? RunnerPrimaryAction.Play : RunnerPrimaryAction.Install;
        }
    }

    private readonly Dictionary<string, PageRunnerActions> _pageRunnerActions;

    private PageRunnerActions? DedicatedActionsFor(RunnerProfile? profile) =>
        profile == null ? null : _pageRunnerActions.GetValueOrDefault(profile.Definition.Id);

    private PageRunnerActions GetPageRunnerActions(RunnerProfile profile) => _pageRunnerActions[profile.Definition.Id];

    private static readonly Dictionary<string, Func<MainWindow, PageRunnerActions>> DedicatedReleaseFactories =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [RunnerIds.Darner] = window => window.DarnerActions(),
            [RunnerIds.FoxHound] = window => window.FoxHoundActions(),
            [RunnerIds.ReVictory] = window => window.ReVictoryActions(),
            [RunnerIds.MiniXs] = window => window.MiniXsActions(),
            [RunnerIds.Tequila] = window => window.TequilaActions(),
            [RunnerIds.Coroq] = window => window.CoroqActions(),
#if AVALONIA
            [RunnerIds.PengVIn] = window => window.PengVInActions(),
#endif
        };

    internal static IEnumerable<string> DedicatedReleaseIds => DedicatedReleaseFactories.Keys;

    private Dictionary<string, PageRunnerActions> CreatePageRunnerActions()
    {
        var actions = new Dictionary<string, PageRunnerActions>(StringComparer.OrdinalIgnoreCase);
        foreach (var profile in _runnerRegistry.DedicatedProfiles)
        {
            var definition = profile.Definition;
            var page = DedicatedReleaseFactories[definition.Id](this);
            var needsFolders = definition.ExistingInstallation.Kind == ExistingInstallationKind.Folder;
            if (needsFolders != (page.Folders != null))
                throw new InvalidOperationException($"Folder actions do not match the definition for {definition.Id}.");
            actions.Add(definition.Id, page);
        }
        return actions;
    }

    private PageRunnerActions DarnerActions() => new(
        IsInstalled: () => DarnerInstalled,
        IsBusy: () => _darnerBusy,
        IsRunning: () => _darnerRunning,
        GetExecutablePath: () => DarnerExe,
        GetVersionTag: () => _config.DarnerTag,
        CheckInstalledVersionAsync: async tag => RunnerUpdateCheck.CompareTags(tag, (await GetLatestDarnerAsync()).Tag),
        ShowStatus: ShowDarnerStatus,
        Install: () => DarnerInstall_Click(this, new RoutedEventArgs()),
        CheckForUpdatesAsync: CheckDarnerAsync,
        Play: DarnerFramegen_Click,
        OpenSettings: _ => DarnerGameSettings_Click(this, new RoutedEventArgs()),
        Stop: DarnerStop_Click,
        ReleasesUrl: DarnerReleasesUrl)
    {
        Folders = DarnerFolderActions(),
        Uninstall = DarnerRemoval
    };

    private PageRunnerActions FoxHoundActions() => new(
        IsInstalled: () => FoxHoundInstalled,
        IsBusy: () => _foxBusy,
        IsRunning: () => false, // FoxHound owns its window.
        GetExecutablePath: () => FoxHoundExe,
        GetVersionTag: () => _config.FoxHoundTag,
        CheckInstalledVersionAsync: async tag => RunnerUpdateCheck.CompareTags(tag, (await GetLatestFoxHoundAsync()).Tag),
        ShowStatus: _ => RunnerColorLegendText.Text = FoxHoundStatus,
        Install: () => ShowInstallMenu(FoxHoundInstallMenu),
        CheckForUpdatesAsync: CheckFoxHoundAsync,
        Play: FoxHoundOpen_Click,
        OpenSettings: _ => FoxHoundSettings_Click(this, new RoutedEventArgs()),
        ReleasesUrl: FoxHoundPage)
    {
        Folders = FoxHoundFolderActions(),
        ConsoleTip = "Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more).",
        InstallToolTip = "Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included.",
        Uninstall = new(RunnerIds.FoxHound, StorageTarget.Installation)
    };

    private PageRunnerActions ReVictoryActions() => new(
        IsInstalled: () => ReVIctoryInstalled,
        IsBusy: () => _reviBusy,
        IsRunning: () => _reviRunning,
        GetExecutablePath: () => ReVIctoryExe,
        GetVersionTag: () => _config.ReVIctoryTag,
        CheckInstalledVersionAsync: async tag => RunnerUpdateCheck.CompareTags(tag, (await GetLatestReVIctoryAsync()).Tag),
        ShowStatus: _ => RunnerColorLegendText.Text = ReVIctoryStatus,
        Install: () => ShowInstallMenu(ReVIctoryInstallMenu),
        CheckForUpdatesAsync: CheckReVIctoryAsync,
        Play: ReVIctoryPlay_Click,
        OpenSettings: ShowReVictorySettings,
        Stop: ReVIctoryStop_Click,
        ReleasesUrl: $"{ReVIctoryRepositoryUrl}/releases")
    {
        Folders = ReVictoryFolderActions(),
        InstallToolTip = "Install last downloads the newest victory.exe. Install old lets you pick any release.",
        Uninstall = ReVictoryRemoval
    };

    private PageRunnerActions MiniXsActions() => new(
        IsInstalled: () => MiniXsService.IsInstalled,
        IsBusy: () => _mxBusy || _mxRunning,
        IsRunning: () => false, // MiniXS has no Stop action.
        GetExecutablePath: () => MiniXsService.Exe,
        GetVersionTag: () => MiniXsService.LoadState().Tag ?? "",
        CheckInstalledVersionAsync: CheckMiniXsChannelAsync,
        ShowStatus: _ => BindMiniXsStatus(),
        Install: () => MiniXsInstallMenu.IsOpen = true,
        CheckForUpdatesAsync: CheckMiniXsAsync,
        Play: MiniXsPlay_Click,
        // MiniXS launches the Game Executable chosen in the launcher settings.
        OpenSettings: _ => ShowGameSettings())
    {
        Folders = MiniXsFolderActions(),
        PlayLabel = "▶  Play"
    };

    // The main button installs a missing runner. Once installed it starts the runner,
    // and switches to Stop Game for the two processes we control, Darner and ReVIctory.
    private void InvokePageRunnerPrimaryAction(RunnerProfile profile)
    {
        var actions = GetPageRunnerActions(profile);
        switch (actions.GetPrimaryAction(actions.IsInstalled(), actions.IsRunning()))
        {
            case RunnerPrimaryAction.Install: BeginPageRunnerInstall(profile); break;
            case RunnerPrimaryAction.Play: actions.Play(this, new RoutedEventArgs()); break;
            case RunnerPrimaryAction.Stop: actions.Stop?.Invoke(this, new RoutedEventArgs()); break;
        }
    }

    private void BeginPageRunnerInstall(RunnerProfile profile)
    {
        if (!RequireGamePaths()) return;
        // On first install the main button is visible. Later installs use the action
        // bar. A shortcut can select a card and request installation before WPF has
        // positioned either button. Wait for layout and recheck the selected card.
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            if (SelectedProfile == profile) GetPageRunnerActions(profile).Install();
        });
    }

    private void ShowInstallMenu(Popup menu)
    {
        menu.PlacementTarget = InstallButton.IsVisible ? InstallButton : LaunchButton;
        menu.IsOpen = true;
    }


    private void ShowReVictorySettings(RunnerProfile profile)
    {
        // ReVIctory keeps its options in the card banner. A request from Home
        // must reveal the card before the gear menu has a visible anchor.
        if (!TryShowRunnerProfile(profile)) return;
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            if (SelectedProfile == profile && RunnerGearButton.IsVisible) ReVIctoryGearMenu.IsOpen = true;
        });
    }
}
