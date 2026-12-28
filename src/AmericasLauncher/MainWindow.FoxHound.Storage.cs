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
    /// <summary>The configured FoxHound folder or the default installation path.</summary>
    private static string FoxHoundRoot => StoragePaths.FoxHoundRoot;
    private static string FoxHoundExe => StoragePaths.Executable(RunnerIds.FoxHound);
    private static bool FoxHoundInstalled => File.Exists(FoxHoundExe);

    private void UseFoxHoundFolder(string folder)
    {
        _storage.UsePlayerFolder(RunnerIds.FoxHound, folder);
        _configService.Save(_config);
        UpdateFoxHoundState();
    }

    /// <summary>Moves everything in FoxHound's folder (its exe and files) to a folder the user picks.</summary>
    private async void MoveFoxHoundFolder()
    {
        if (_foxBusy) return;
        var source = _storage.MoveSource(RunnerIds.FoxHound);
        if (!source.Exists) return;
        var target = PickFolder("Choose the new folder for FoxHound", source.Path);
        if (target == null) return;
        try
        {
            var plan = _storage.PlanMove(RunnerIds.FoxHound, source.Path, target);
            if (plan.IsNoOp) return;
            await _storage.MoveAsync(plan);
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not move everything: " + ex.Message, "Folders", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        _configService.Save(_config);
        UpdateFoxHoundState();
        RefreshLocationBars();
    }
}
