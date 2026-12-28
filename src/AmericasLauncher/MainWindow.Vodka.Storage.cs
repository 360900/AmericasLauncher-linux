// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Linq;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    /// <summary>What the Vodka folder holds: the pipeline / shader cache, the data (saves) and the mods.</summary>
    private static readonly string[] VodkaFolderParts = { "cache", "data", "mods" };

    private bool _vodkaMoving;

    private List<(string, Action)> VodkaFolderActions()
    {
        var more = new List<(string, Action)>
        {
            OpenDataFolderAction(() => RunnerService.VodkaRootDirectory),
            ("Use another saves folder…", AddVodkaFolder),
            ("Move runner folder…", MoveVodkaFolder),
        };
        if (!string.IsNullOrWhiteSpace(RunnerService.VodkaRoot)) more.Add(("Reset saves folder", ResetVodkaFolder));
        return more;
    }

    private bool CanChangeVodkaFolder()
    {
        if (!_vodkaMoving && !RunnerOperationInProgress && !_autoSaveBusy && !_saveBackupBusy && !_wsBusy) return true;
        LocBox.Show("Wait for the current operation or game to finish before changing the folder.", "Folders",
            MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    private void AddVodkaFolder()
    {
        if (!CanChangeVodkaFolder()) return;
        var folder = PickFolder("Choose the Vodka folder containing data, cache or mods", RunnerService.VodkaRootDirectory);
        if (folder == null) return;
        if (new DirectoryInfo(folder).Parent == null || !VodkaFolderParts.Any(part => Directory.Exists(Path.Combine(folder, part))))
        {
            LocBox.Show("Choose the parent folder of Vodka's data, cache or mods folder.", "Folders",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        ConfirmVodkaFolder(folder);
    }

    private void ResetVodkaFolder() => ConfirmVodkaFolder(RunnerService.DefaultVodkaRoot);

    private void ConfirmVodkaFolder(string folder)
    {
        if (!CanChangeVodkaFolder()) return;
        var current = RunnerService.VodkaRootDirectory;
        if (LocBox.Show($"Use this folder for Vodka's saves, cache and mods?\n\n{folder}\n\n" +
                $"The current folder will stay where it is. No files will be moved or deleted.\n\n{current}",
                BuiltInRunners.Vodka.Title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes && CanChangeVodkaFolder())
            SetVodkaFolder(folder);
    }

    private void SetVodkaFolder(string folder)
    {
        _storage.UseVodkaDataFolder(folder);
        _configService.Save(_config);
        RefreshVodkaFolders();
    }

    /// <summary>Show modal progress while moving the release. A separate data directory stays in place.</summary>
    private async void MoveVodkaFolder()
    {
        if (!CanChangeVodkaFolder()) return;
        MovePlan plan;
        try
        {
            var source = _storage.MoveSource(RunnerIds.Vodka);
            if (!source.Exists)
            {
                LocBox.Show("Vodka is not installed in " + source.Path + ".", "Folders", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var chosen = PickFolder("Choose the new folder for the Vodka runner", source.Path);
            if (chosen == null || !CanChangeVodkaFolder()) return;
            plan = _storage.PlanMove(RunnerIds.Vodka, source.Path, chosen);
            if (plan.IsNoOp) return;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            LocBox.Show("Could not move the Vodka folder: " + ex.Message, "Folders", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        var (win, progress) = CreateMoveProgressDialog("Move Vodka folder", "Moving Vodka: {0}% ({1} of {2})");

        // Keep the modal window open until the release move and publication finish.
        _vodkaMoving = true;
        var finished = false;
        win.Closing += (_, e) => { if (!finished) e.Cancel = true; };
        async Task<MoveResult> MoveAsync()
        {
            await Task.Yield();
            try
            {
                return await _storage.MoveAsync(plan, progress, launchOptionsChanged =>
                {
                    _configService.Save(_config);
                    if (launchOptionsChanged) _launchStore.Save();
                });
            }
            finally
            {
                finished = true;
                win.Close();
            }
        }

        MoveResult result;
        try
        {
            var work = MoveAsync();
            win.ShowDialog();
            result = await work;
            RefreshVodkaFolders();
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not move the Vodka folder: " + ex.Message, "Folders", MessageBoxButton.OK, MessageBoxImage.Error);
            RefreshLocationBars();
            return;
        }
        finally { _vodkaMoving = false; }

        if (result.Warnings.Count > 0)
            LocBox.Show("Vodka now uses " + result.Destination + ". " + string.Join(" ", result.Warnings), "Folders", MessageBoxButton.OK, MessageBoxImage.Warning);
        else
            LocBox.Show("The Vodka runner was moved to: " + result.Destination, "Folders", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void RefreshVodkaFolders()
    {
        RefreshVodkaSavePage();
        RefreshLmbSavePage();
        RefreshModsPage();
        UpdateAutoSaveButtons();
        RefreshLocationBars();
    }

    private async void DeleteVodkaContinuedCache_Click(object sender, RoutedEventArgs e) =>
        await RemoveTargetAsync(new(RunnerIds.VodkaContinued, StorageTarget.Cache), BuiltInRunners.VodkaContinued.Title,
            VodkaContinuedCachePathText.Text);

    private async void DeleteVodkaCache_Click(object sender, RoutedEventArgs e) =>
        await RemoveTargetAsync(new(RunnerIds.Vodka, StorageTarget.Cache), BuiltInRunners.Vodka.Title, VodkaCachePathText.Text);
}
