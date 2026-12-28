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
    private void UseMiniXsFolder(string folder)
    {
        _storage.UsePlayerFolder(RunnerIds.MiniXs, folder);
        _configService.Save(_config);
        SyncPageRunnerStates();
        _ = RefreshMiniXsPageAsync();
        RefreshLocationBars();
    }

    /// <summary>Folders: Move folder. The minixs folder (MiniXS.exe, its runtimes and logs) moves into the folder picked.</summary>
    private async void MoveMiniXsFolder()
    {
        if (_mxBusy || _mxRunning)
        {
            LocBox.Show("Wait until MiniXS has finished.", "Folders", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var current = string.IsNullOrWhiteSpace(MiniXsService.BaseFolder)
            ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
            : MiniXsService.BaseFolder;
        try
        {
            var source = _storage.MoveSource(RunnerIds.MiniXs);
            var picked = PickFolder("Choose the folder for MiniXS (a minixs folder is created inside it)", current);
            if (picked == null) return;
            var plan = _storage.PlanMove(RunnerIds.MiniXs, source.Path, picked);
            if (plan.IsNoOp) return;
            await _storage.MoveAsync(plan);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            LocBox.Show("Could not move the MiniXS folder: " + ex.Message, "Folders", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        try { _configService.Save(_config); } catch { }
        RefreshLocationBars();
        SyncPageRunnerStates();
    }
}
