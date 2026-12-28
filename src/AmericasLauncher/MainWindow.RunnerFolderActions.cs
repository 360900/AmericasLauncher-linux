// SPDX-License-Identifier: GPL-2.0-only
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

    private List<(string, Action)> GetProfileFolderActions(RunnerProfile profile)
    {
        if (profile.Definition.Id == RunnerIds.Vodka) return VodkaFolderActions();
        if (RunnerService.SeparateDataRoot(profile) is not { } root) return [];
        if (profile.Definition.Id == RunnerIds.VodkaContinued && RunnerService.LinkedExe(profile) == null)
            return [OpenDataFolderAction(() => root), ("Move Runner folder to another location", MoveVodkaContinuedFolder)];
        return [OpenDataFolderAction(() => root)];
    }

    private RunnerFolderActions DarnerFolderActions() => new(
        GetFolder: () => _config.DarnerFolder,
        Use: UseDarnerFolder,
        Move: () => MoveRunnerExe(RunnerIds.Darner),
        ExtraActions: DarnerExtraFolderActions);

    private RunnerFolderActions ReVictoryFolderActions() => new(
        GetFolder: () => _config.ReVIctoryFolder,
        Use: UseReVIctoryFolder,
        Move: () => MoveRunnerExe(RunnerIds.ReVictory));

    private RunnerFolderActions FoxHoundFolderActions() => new(
        GetFolder: () => FoxHoundRoot,
        Use: UseFoxHoundFolder,
        Move: MoveFoxHoundFolder);

    private RunnerFolderActions MiniXsFolderActions() => new(
        GetFolder: () => MiniXsService.Dir,
        Use: UseMiniXsFolder,
        Move: MoveMiniXsFolder,
        MoveLabel: "Move folder…",
        IsLinked: () => MiniXsService.LinkedDir != "",
        Unlink: () => UseMiniXsFolder(""));
}
