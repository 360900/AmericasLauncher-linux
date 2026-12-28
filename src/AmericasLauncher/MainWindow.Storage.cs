// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;
using AmericasLauncher.Services;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif

namespace AmericasLauncher;

public partial class MainWindow
{
    private bool _storageDeleting;

    private bool StorageIdle()
    {
        if (IsEnabled && !LauncherBusy) return true;
        LocBox.Show(RemovalMessage(StorageBlockReason.Busy)!, "Delete",
            MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    // Closing the window, pressing Escape or just pressing Enter must never confirm a deletion.
    private bool ConfirmRemoval(string detail, string path, CheckBox? keep = null)
    {
        var win = NewDialog("Delete", 520, 250);
        win.SizeToContent = SizeToContent.Height;
        win.ResizeMode = ResizeMode.NoResize;
        var delete = new Button { Content = "Delete", Style = (Style)FindResource("QuietDangerButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), IsDefault = true, IsCancel = true };
        delete.Click += (_, _) => win.DialogResult = true;
        var location = Txt(path, 12, "Text.Secondary");
        location.FlowDirection = FlowDirection.LeftToRight;
        var content = new List<UIElement> { Txt(detail, 14, "Text.Heading"),
            new ScrollViewer { Content = location, MaxHeight = 140, VerticalScrollBarVisibility = ScrollBarVisibility.Auto } };
        if (keep != null) content.Add(keep);
        win.Content = DialogLayout(content, delete, cancel);
        win.Loaded += (_, _) => cancel.Focus();
        return win.ShowDialog() == true;
    }

    private CheckBox KeepPlayerFiles() => new() { Content = "Keep saves, data and mods", IsChecked = true,
        Foreground = Themed("Text.Heading"), Margin = new Thickness(0, 8, 0, 0) };

    private readonly RunnerStorageService _storage;
    // The launcher also resolves these locations from static launch/runtime callbacks.
    private static RunnerStorageResolver StoragePaths { get; set; } = new(new AppConfig());

    private static bool AtOrUnder(string path, string parent) => RunnerStoragePolicy.AtOrUnder(path, parent);

    private static string RemovalDetail(RemovalPlan plan, string name)
    {
        return plan.Request.Target switch
        {
            StorageTarget.Cache or StorageTarget.PipelineCache => AtOrUnder(plan.Folder, RunnerService.CustomCacheRoot)
                ? $"Delete the custom {name} cache? This deletes the entire selected folder, including unrelated files in it."
                : $"Delete the {name} cache? This removes the entire folder and all files in it.",
            StorageTarget.Executable => $"Delete only {Path.GetFileName(plan.Executable)}? Other files are kept.",
            StorageTarget.Source => plan.CanKeepPlayerFiles
                ? $"Delete {name}'s source and builds? Clearing the checkbox also removes saves, backups and mods."
                : $"Delete {name}'s whole source folder: the source, the builds and anything left in it?",
            StorageTarget.Release => $"Delete {name}'s installed release? Clearing the checkbox also removes saves, backups and mods.",
            StorageTarget.Installation when plan.Request.RunnerId == RunnerIds.Coroq =>
                "Delete Coroq's installed files? Clearing the checkbox also deletes saves, settings and mods in this folder.",
            StorageTarget.Installation when plan.Request.RunnerId == RunnerIds.FoxHound => "Delete FoxHound's installed files?",
            StorageTarget.Installation when plan.Request.RunnerId is RunnerIds.Darner or RunnerIds.ReVictory =>
                $"Remove {name} and its local files? The game folder is kept."
                + (plan.CanKeepPlayerFiles ? "\nClear this box to also delete saves, data and mods." : ""),
            _ => $"Delete {name}? Clearing the checkbox also deletes saves, settings and mods in this folder."
        };
    }

    private void InitializeUninstallTips()
    {
        foreach (var button in new[] { UninstallButton, DarnerUninstallButton, CnfUninstallButton })
        {
            var normal = button.ToolTip;
            ToolTipService.SetShowOnDisabled(button, true);
            void UpdateTip() => button.ToolTip = button.IsEnabled ? normal : RemovalMessage(StorageBlockReason.Busy);
#if AVALONIA
            button.PropertyChanged += (_, e) => { if (e.Property == IsEnabledProperty) UpdateTip(); };
#else
            button.IsEnabledChanged += (_, _) => UpdateTip();
#endif
            UpdateTip();
        }
    }

    // Keep English originals on controls. Localizer translates ToolTip strings and
    // restores them on a language change. LocBox handles the same text in dialogs.
    private static string? RemovalMessage(StorageBlockReason reason, StorageTarget? target = null) => reason switch
    {
        StorageBlockReason.None or StorageBlockReason.Cancelled => null,
        StorageBlockReason.Missing when target is StorageTarget.Cache or StorageTarget.PipelineCache =>
            "No cache folder was found at this location.",
        StorageBlockReason.Missing when target == StorageTarget.Executable =>
            "The runner executable was not found. Check the selected runner folder.",
        StorageBlockReason.Missing => "There is nothing to delete yet. Install the runner first.",
        StorageBlockReason.Unsupported => "The launcher does not support deleting this item from Storage & Cache.",
        StorageBlockReason.PlayerCopy => "Deleting these files could affect a runner you linked manually. The launcher keeps those files.",
        StorageBlockReason.FolderOverride => "The launcher keeps runner folders that were moved or selected manually, including their caches.",
        StorageBlockReason.Overlap => "Deleting this folder could affect another runner or a custom storage location. Check the runner and cache folders.",
        StorageBlockReason.Linked => "The executable or a folder in its path is a link. Check the runner folder before deleting files.",
        StorageBlockReason.Changed => "The files, path or protection changed. Refresh Storage & Cache and review the selection.",
        StorageBlockReason.Busy => "Wait for the current operation or game to finish before deleting files.",
        StorageBlockReason.InvalidPath => "The launcher cannot verify this path. Check that the drive and folder are accessible.",
        StorageBlockReason.ProtectedExecutable => "This path is the configured game or launcher executable. Check your folders first.",
        StorageBlockReason.DriveRoot => "The launcher cannot delete an entire drive. Check the selected folder.",
        StorageBlockReason.SharedSaves => "Deleting these files could affect shared saves. Check the shared folder under Save → Folders.",
        StorageBlockReason.LinkedDirectory => "This folder or a parent folder is a link. The launcher cannot safely delete files through it.",
        StorageBlockReason.RunnerData => "This location may contain runner data or saves. Check the data folders for MiniXS, Darner and Vodka.",
        StorageBlockReason.LaunchOptions => "Launch Options may direct runner data, mods or key bindings here. Check the paths in Launch Options.",
        StorageBlockReason.EnvironmentPath => "A runner may use this location for files set through an environment variable. Check your environment settings.",
        StorageBlockReason.SystemPath => "Deleting this folder could affect the game, launcher, system or personal files. Check the selected folder.",
        StorageBlockReason.CacheLocation => "Clearing this cache could delete launcher files, source code or runner data. Check the cache folder in Settings.",
        _ => throw new ArgumentOutOfRangeException(nameof(reason))
    };

    private static string? RemovalExplanation(StorageDecision decision)
    {
        var message = RemovalMessage(decision.Reason, decision.Plan?.Request.Target);
        if (message == null || decision.Plan is not { } plan
            || decision.Reason is StorageBlockReason.Busy or StorageBlockReason.Changed or StorageBlockReason.Missing)
            return message;
        var path = decision.Reason switch
        {
            StorageBlockReason.ProtectedExecutable or StorageBlockReason.Linked => Path.GetFullPath(plan.Executable),
            StorageBlockReason.PlayerCopy => plan.DisplayPaths,
            _ => plan.Location
        };
        return path.Length == 0 ? message : message + "\n\n" + path;
    }

    private static void ShowRemovalBlock(StorageDecision decision)
    {
        if (RemovalExplanation(decision) is { } message)
            LocBox.Show(message, "Delete", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private async Task<bool> ConfirmAndRemoveAsync(RemovalPlan plan, string name)
    {
        bool RunnerBusy() => plan.Request.RunnerId == RunnerIds.Coroq && (_coroqBusy || _coroqRunning);
        if (RunnerBusy() || !StorageIdle()) return false;
        var keep = plan.CanKeepPlayerFiles ? KeepPlayerFiles() : null;
        var confirmed = ConfirmRemoval(RemovalDetail(plan, name), plan.DisplayPaths, keep);
        var decision = RunnerStorageService.CheckConfirmation(confirmed,
            isBusy: () => !IsEnabled || LauncherBusy || RunnerBusy() || _cnfConfiguring && RunnerRegistry.CnfFromId(plan.Request.RunnerId) != null);
        if (decision == StorageBlockReason.Cancelled) return false;
        if (decision != StorageBlockReason.None) { ShowRemovalBlock(new(decision)); return false; }

        var mode = keep?.IsChecked == true ? RemovalMode.KeepPlayerFiles : RemovalMode.RemoveAll;
        _storageDeleting = true;
        IsEnabled = false;
        try
        {
            var result = await _storage.RemoveAsync(plan, mode);
            if (!result.Allowed) ShowRemovalBlock(result);
            return result.Allowed;
        }
        finally
        {
            _storageDeleting = false;
            IsEnabled = true;
        }
    }

    private async Task RemoveTargetAsync(StorageRequest request, string name, string? displayedPath = null)
    {
        try
        {
            var decision = _storage.PlanRemoval(request);
            if (!decision.Allowed || decision.Plan is not { } plan)
            {
                ShowRemovalBlock(decision);
                return;
            }
            if (displayedPath != null && !plan.Location.Equals(displayedPath, StringComparison.OrdinalIgnoreCase))
            {
                ShowRemovalBlock(new(StorageBlockReason.Changed));
                await RefreshStorageAsync();
                return;
            }
            if (!await ConfirmAndRemoveAsync(plan, name)) return;
            if (request.RunnerId == RunnerIds.Coroq)
            {
                _coroqStatus = "";
                SyncPageRunnerStates();
                RefreshLocationBars();
                await RefreshStorageAsync();
                await RefreshVersionAsync();
                await CheckAllRunnersHealthAsync();
                return;
            }
            if (request.Target is not (StorageTarget.Cache or StorageTarget.PipelineCache))
            {
                _configService.Save(_config);
                RefreshRemovedRunner(request);
            }
            await RefreshStorageAsync();
        }
        catch (Exception ex)
        {
            var detail = request.Target is StorageTarget.Cache or StorageTarget.PipelineCache
                ? $"Failed to delete the {name} cache: " : $"Failed to delete {name}: ";
            LocBox.Show(detail + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void RefreshRemovedRunner(StorageRequest request)
    {
        switch (request.RunnerId)
        {
            case RunnerIds.Darner:
                UpdateDarnerState();
                if (request.Target == StorageTarget.Installation) { RebuildAutoSaveList(); LoadDarnerSettings(); }
                break;
            case RunnerIds.ReVictory: UpdateReVIctoryState(); break;
            case RunnerIds.FoxHound: UpdateFoxHoundState(); break;
            default:
                if (RunnerRegistry.CnfFromId(request.RunnerId) is { } runner) RefreshRemovedCnf(runner);
                break;
        }
    }

    private RunnerStorageItem StorageItem(StorageEntry entry)
    {
        var (plans, blocked) = _storage.GetRowRemovalOptions(entry);
        if (plans.Length != 0) return new(entry, plans, null);

        // A missing second resource should not obscure the reason for the one that exists.
        var reasons = blocked.Where(d => d.Reason != StorageBlockReason.Missing)
            .Select(d => RemovalMessage(d.Reason)).Distinct().ToArray();
        var tip = reasons.Length == 0 ? RemovalMessage(StorageBlockReason.Missing) : string.Join("\n\n", reasons);
        return new(entry, plans, tip);
    }

    private sealed record RunnerStorageItem(StorageEntry Entry, RemovalPlan[] Plans, string? DeleteTip)
    {
        public string Name => Entry.Name;
        public string SizeText => Entry.Bytes is { } bytes ? RunnerService.FormatBytes(bytes) : "Not installed";
        public string Location => Plans.FirstOrDefault()?.Location ?? Entry.Location;
        public bool CanDelete => Plans.Length != 0;
    }

    private async void RefreshStorage_Click(object sender, RoutedEventArgs e) => await RefreshStorageAsync();

    private async Task RefreshStorageAsync()
    {
        PipelineCacheLoadingText.Visibility = Visibility.Visible;
        DarnerCacheLoadingText.Visibility = Visibility.Visible;
        CnfOriginalCacheLoadingText.Visibility = Visibility.Visible;
        CnfCacheLoadingText.Visibility = Visibility.Visible;
        CnfAmdCacheLoadingText.Visibility = Visibility.Visible;
        RunnerStorageLoadingText.Visibility = Visibility.Visible;

        var entries = await _storage.InventoryAsync();
        RunnerStorageList.ItemsSource = entries.Select(StorageItem).ToList();
        RunnerStorageLoadingText.Visibility = Visibility.Collapsed;

        await RefreshCacheRowAsync(new("", StorageTarget.PipelineCache), PipelineCachePathText, PipelineCacheSizeText, DeletePipelineCacheButton, PipelineCacheLoadingText);
        await RefreshCacheRowAsync(new(RunnerIds.Vodka, StorageTarget.Cache), VodkaCachePathText, VodkaCacheSizeText, DeleteVodkaCacheButton);
        await RefreshCacheRowAsync(new(RunnerIds.VodkaContinued, StorageTarget.Cache), VodkaContinuedCachePathText,
            VodkaContinuedCacheSizeText, DeleteVodkaContinuedCacheButton);
        await RefreshCacheRowAsync(new(RunnerIds.Darner, StorageTarget.Cache), DarnerCachePathText, DarnerCacheSizeText, DeleteDarnerCacheButton, DarnerCacheLoadingText);
        await RefreshCacheRowAsync(new(RunnerIds.CnfOriginal, StorageTarget.Cache), CnfOriginalCachePathText, CnfOriginalCacheSizeText, DeleteCnfOriginalCacheButton, CnfOriginalCacheLoadingText);
        await RefreshCacheRowAsync(new(RunnerIds.CnfCommunity, StorageTarget.Cache), CnfCachePathText, CnfCacheSizeText, DeleteCnfCacheButton, CnfCacheLoadingText);
        await RefreshCacheRowAsync(new(RunnerIds.CnfAmd, StorageTarget.Cache), CnfAmdCachePathText, CnfAmdCacheSizeText, DeleteCnfAmdCacheButton, CnfAmdCacheLoadingText);
    }

    private async Task RefreshCacheRowAsync(StorageRequest request, Controls.PathChip pathText, TextBlock sizeText,
        Button deleteButton, TextBlock? loadingText = null)
    {
        var cache = request.Target == StorageTarget.PipelineCache ? RunnerService.PipelineCacheDir : StoragePaths.Cache(request.RunnerId);
        var bytes = await Task.Run(() => RunnerService.GetDirectorySize(cache));
        pathText.Text = cache;
        sizeText.Text = Directory.Exists(cache) ? RunnerService.FormatBytes(bytes) : "0 B";
        var decision = _storage.PlanRemoval(request);
        var changed = decision.Allowed && decision.Plan?.Folder != cache;
        deleteButton.IsEnabled = decision.Allowed && !changed;
        ToolTipService.SetShowOnDisabled(deleteButton, true);
        deleteButton.ToolTip = RemovalMessage(changed ? StorageBlockReason.Changed : decision.Reason, request.Target);
        if (loadingText != null) loadingText.Visibility = Visibility.Collapsed;
    }

    private async void DeletePipelineCache_Click(object sender, RoutedEventArgs e) =>
        await RemoveTargetAsync(new("", StorageTarget.PipelineCache), "pipeline / shader", PipelineCachePathText.Text);

    private async void DeleteRunner_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: RunnerStorageItem item }) return;
        if (item.Plans.Length == 0) return;
        if (item.Plans is [{ Request.Target: StorageTarget.Installation } installation])
            await RemoveTargetAsync(installation.Request, item.Name, item.Location);
        else if (_runnerRegistry.FindProfile(item.Entry.RunnerId) is { } profile)
            await DeleteManagedBuildAsync(profile, item.Plans);
    }

    private async Task DeleteManagedBuildAsync(RunnerProfile profile, RemovalPlan[]? displayed = null)
    {
        try
        {
            // A protected source must not hide an independently removable release.
            var plans = _storage.GetProfileRemovalOptions(profile.Id).Available;
            if (displayed != null && !plans.SequenceEqual(displayed))
            {
                ShowRemovalBlock(new(StorageBlockReason.Changed));
                await RefreshStorageAsync();
                return;
            }
            var removed = false;
            foreach (var plan in plans)
            {
                if (!await ConfirmAndRemoveAsync(plan, profile.DisplayName)) continue;
                _configService.Save(_config);
                removed = true;
            }
            if (!removed) return;
            SyncCardInstallState(profile, installed: _runners.IsInstalled(profile));
            LoadLaunchOptionsEditor();
            await RefreshStorageAsync();
            await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();
        }
        catch (Exception ex)
        {
            LocBox.Show($"Failed to delete {profile.DisplayName}: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private Task RemoveRunnerFilesAsync(StorageRequest request)
    {
        if (request.RunnerId == RunnerIds.Darner) DarnerGearMenu.IsOpen = false;
        if (request.RunnerId == RunnerIds.ReVictory) ReVIctoryGearMenu.IsOpen = false;
        return RemoveTargetAsync(request, BuiltInRunners.TitleFor(request.RunnerId));
    }

    private async void Uninstall_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProfile is not { } profile || RunnerService.LinkedExe(profile) != null
            || RunnerOperationInProgress || !StorageIdle()) return;
        if (DedicatedActionsFor(profile) is not { } actions)
        {
            if (_runners.IsInstalled(profile)) await DeleteManagedBuildAsync(profile);
            return;
        }
        if (actions.IsBusy() || actions.IsRunning()) return;
        if (actions.Remove is { } remove) remove();
        else if (actions.Uninstall is { } request) await RemoveRunnerFilesAsync(request);
    }
}
