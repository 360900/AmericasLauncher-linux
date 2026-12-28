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
    private string DarnerExe => StoragePaths.Executable(RunnerIds.Darner);

    private bool DarnerInstalled => DarnerExe != "" && File.Exists(DarnerExe);

    private void UseDarnerFolder(string folder)
    {
        _storage.UsePlayerFolder(RunnerIds.Darner, folder);
        _configService.Save(_config);
        UpdateDarnerState();
    }

    private List<(string, Action)> DarnerExtraFolderActions()
    {
        var actions = new List<(string, Action)>();
        if (DarnerDataHome() is { } data && Directory.Exists(data))
            actions.Add(("Open saves folder", () => Reveal(data)));
        var mods = Path.Combine(VictoryHome(), "mods");
        if (Directory.Exists(mods)) actions.Add(("Open mods folder", () => Reveal(mods)));
        return actions;
    }

    private static readonly StorageRequest DarnerRemoval = new(RunnerIds.Darner, StorageTarget.Executable);

    private async void DarnerDeleteExe_Click(object sender, RoutedEventArgs e)
    {
        await RemoveRunnerFilesAsync(DarnerRemoval);
    }

    private async void DarnerDeleteAll_Click(object sender, RoutedEventArgs e)
    {
        DarnerGearMenu.IsOpen = false;
        await RemoveTargetAsync(new(RunnerIds.Darner, StorageTarget.Installation), BuiltInRunners.Darner.Title);
    }

    private async void DarnerUninstall_Click(object sender, RoutedEventArgs e) => await RemoveRunnerFilesAsync(DarnerRemoval);

    private async void DeleteDarnerCache_Click(object sender, RoutedEventArgs e) =>
        await RemoveTargetAsync(new(RunnerIds.Darner, StorageTarget.Cache), BuiltInRunners.Darner.Title, DarnerCachePathText.Text);
}
