// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    // A move or reset can change the installation folder while the panel stays
    // open. Each action reads the current path from the runner's settings.
    private sealed record RunnerFolderActions(
        Func<string> GetFolder,
        Action<string> Use,
        Action Move,
        string MoveLabel = "Move…",
        Func<bool>? IsLinked = null,
        Action? Unlink = null,
        Func<List<(string, Action)>>? ExtraActions = null);

    private RunnerFolderActions DarnerFolderActions() => new(
        GetFolder: () => _config.DarnerFolder,
        Use: folder =>
        {
            SetPlayerDarnerFolder(folder);
            _configService.Save(_config);
            UpdateDarnerState();
        },
        Move: () => MoveRunnerExe(_config.DarnerFolder, "darner.exe", (folder, moved) =>
        {
            var owned = moved && OwnsRunnerExecutable(DarnerExe, _config.LauncherInstalledDarnerExe);
            var playerCopy = IsPlayerRunnerPath(_config.DarnerFolder);
            _config.DarnerFolder = folder;
            _config.LauncherInstalledDarnerExe = owned ? DarnerExe : "";
            if (moved && playerCopy) RememberPlayerRunnerFolder(folder);
        }),
        ExtraActions: () =>
        {
            var actions = new List<(string, Action)>();
            if (DarnerDataHome() is { } data && Directory.Exists(data))
                actions.Add(("Open saves folder", () => Reveal(data)));
            var mods = Path.Combine(VictoryHome(), "mods");
            if (Directory.Exists(mods)) actions.Add(("Open mods folder", () => Reveal(mods)));
            return actions;
        });

    private RunnerFolderActions ReVictoryFolderActions() => new(
        GetFolder: () => _config.ReVIctoryFolder,
        Use: folder =>
        {
            SetPlayerReVictoryFolder(folder);
            _configService.Save(_config);
            UpdateReVIctoryState();
        },
        Move: () => MoveRunnerExe(_config.ReVIctoryFolder, ReVIctoryExeName, (folder, moved) =>
        {
            var owned = moved && OwnsRunnerExecutable(ReVIctoryExe, _config.LauncherInstalledReVIctoryExe);
            var playerCopy = IsPlayerRunnerPath(_config.ReVIctoryFolder);
            _config.ReVIctoryFolder = folder;
            _config.LauncherInstalledReVIctoryExe = owned ? ReVIctoryExe : "";
            if (moved && playerCopy) RememberPlayerRunnerFolder(folder);
        }));

    // Both importing a folder and identifying an exe by its release hash select a
    // player's copy. Uninstall must never treat that file as a launcher download.
    private void SetPlayerDarnerFolder(string folder)
    {
        RememberPlayerRunnerFolder(folder);
        _config.LauncherInstalledDarnerExe = "";
        _config.DarnerFolder = folder;
    }

    private void SetPlayerReVictoryFolder(string folder)
    {
        RememberPlayerRunnerFolder(folder);
        _config.LauncherInstalledReVIctoryExe = "";
        _config.ReVIctoryFolder = folder;
    }

    private RunnerFolderActions FoxHoundFolderActions() => new(
        GetFolder: () => FoxHoundRoot,
        Use: folder =>
        {
            RememberPlayerRunnerFolder(folder);
            FoxHoundFolderOverride = _config.FoxHoundFolder = folder;
            _configService.Save(_config);
            UpdateFoxHoundState();
        },
        Move: MoveFoxHoundFolder);

    private RunnerFolderActions MiniXsFolderActions() => new(
        GetFolder: () => MiniXsService.Dir,
        Use: UseMiniXsFolder,
        Move: MoveMiniXsFolder,
        MoveLabel: "Move folder…",
        IsLinked: () => MiniXsService.LinkedDir != "",
        Unlink: () => UseMiniXsFolder(""));

    private void UseMiniXsFolder(string folder)
    {
        MiniXsService.LinkedDir = _config.MiniXsLinkedDir = folder;
        _configService.Save(_config);
        SyncPageRunnerStates();
        _ = RefreshMiniXsPageAsync();
        RefreshLocationBars();
    }
}
