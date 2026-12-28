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
    private string ReVIctoryExe => StoragePaths.Executable(RunnerIds.ReVictory);

    private bool ReVIctoryInstalled => ReVIctoryExe != "" && File.Exists(ReVIctoryExe);

    private static string ReVIctoryLocalFolder => StoragePaths.Local(RunnerIds.ReVictory);

    private void UseReVIctoryFolder(string folder)
    {
        _storage.UsePlayerFolder(RunnerIds.ReVictory, folder);
        _configService.Save(_config);
        UpdateReVIctoryState();
    }

    private static readonly StorageRequest ReVictoryRemoval = new(RunnerIds.ReVictory, StorageTarget.Executable);

    private async void ReVIctoryDeleteExe_Click(object sender, RoutedEventArgs e)
    {
        await RemoveRunnerFilesAsync(ReVictoryRemoval);
    }

    private async void ReVIctoryDeleteAll_Click(object sender, RoutedEventArgs e)
    {
        ReVIctoryGearMenu.IsOpen = false;
        await RemoveTargetAsync(new(RunnerIds.ReVictory, StorageTarget.Installation), BuiltInRunners.ReVictory.Title);
    }
}
