// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Services;
using AmericasLauncher.Models;

namespace AmericasLauncher;

public partial class MainWindow
{
    private static readonly SharedSaves _sharedSaves = new(Path.Combine(Paths.Root, "shared-saves"));
    private readonly Dictionary<string, IDisposable> _sharedGames = new(StringComparer.OrdinalIgnoreCase);
    private bool _switchingSaves;

    // UI entry points. Return the full selection, including the path shown to the player, so a
    // configuration change or another title becoming newer cannot silently redirect the operation.
    private List<SharedSaves.Runner> SaveRunners()
    {
        var runners = RunnerSaveSources().Where(s => s.Saves != null)
            .Select(s => new SharedSaves.Runner(s.SaveSourceId!, s.Label, s.Saves!)).ToList();
        if (FindSavesFolderIn(Path.Combine(MiniXsService.Dir, "data")) is { } saves)
            runners.Add(new(RunnerIds.MiniXs, BuiltInRunners.MiniXs.Title, saves));
        return runners;
    }

    internal Task<SharedSaves.Status> GetSharedSavesAsync(bool scanPersonal = true)
    {
        Dispatcher.VerifyAccess();
        var runners = SaveRunners();
        return Task.Run(() => _sharedSaves.Describe(runners, scanPersonal));
    }

    internal Task SetSharedSavesEnabledAsync(bool enabled, IEnumerable<SharedSaves.Runner>? runners = null,
        SharedSaves.Runner? startFrom = null)
    {
        Dispatcher.VerifyAccess();
        var selected = runners?.ToList() ?? (enabled ? _sharedSaves.Read()?.Previous : null) ?? [];
        var redirected = IsRedirectedSaveTarget(RunnerIds.Vodka);
        void ConfirmSelection()
        {
            if (selected.Except(SaveRunners()).Any() || selected.Any(r => r.Id == RunnerIds.Vodka
                && !ConfirmSaveTarget(RunnerIds.Vodka, r.Folder, redirected)))
                throw new InvalidOperationException("A runner's saves folder changed. Refresh and choose the runners again.");
        }
        if (enabled) ConfirmSelection();
        return ChangeSharedSavesAsync(() =>
        {
            if (enabled) _sharedSaves.Enable(selected, startFrom, () => Dispatcher.Invoke(ConfirmSelection));
            else _sharedSaves.Disable();
        });
    }

    internal async Task<bool> RestoreSharedSavesAsync(SaveBackupStore.Entry backup, string folder)
    {
        Dispatcher.VerifyAccess();
        var message = string.Format(Localizer.T("Restore the shared backup from {0}?"), backup.CreatedUtc.ToLocalTime().ToString("g"))
            + "\n\n" + Localizer.T("This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged.")
            + "\n\n" + folder;
        if (LocBox.Show(message, "Restore", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return false;
        string? retained = null;
        await ChangeSharedSavesAsync(() => retained = _sharedSaves.RestoreBackup(backup, folder));
        if (retained != null)
            LocBox.Show("The previous shared saves were kept at " + retained, "Restore", MessageBoxButton.OK, MessageBoxImage.Information);
        return true;
    }

    // The picker supplies the parent. A null parent moves the saves back to the launcher.
    internal async Task MoveSharedSavesAsync(string expectedFolder, string? parent)
    {
        Dispatcher.VerifyAccess();
        var runners = SaveRunners();
        try { await ChangeSharedSavesAsync(() => _sharedSaves.Move(expectedFolder, parent, runners)); }
        catch (SharedSaves.RecoveryNeeded ex)
        {
            var text = "These saves changed after an interruption. Use this copy for shared progress?\n\n" + ex.Choice.Folder
                + "\n\nCheck that the drive is connected and the folder is complete before continuing.";
            if (ex.Choice.Other != null) text += "\n\nThe launcher will also keep any files at " + ex.Choice.Other;
            if (LocBox.Show(text, "Shared saves", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                await ChangeSharedSavesAsync(() => _sharedSaves.Recover(ex.Choice));
        }
    }

#if !AVALONIA
    private void SaveFoldersPanel_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (SaveFoldersPanel.IsVisible || SharedSavesToggle.IsVisible) RefreshSharedSaveFolder();
    }
#endif

    private void SharedSavesRefresh_Click(object sender, RoutedEventArgs e) => RefreshSharedSaveFolder();

    // Opening Folders only needs the small sharing record. Scan the saves on demand.
    private void RefreshSharedSaveFolder()
    {
        bool ready = !_switchingSaves && !_choosingSharedSaves;
        SharedSavesToggle.IsEnabled = SharedFolderRow.IsEnabled = SharedSavesNotice.IsEnabled = ready;
        if (!ready)
        {
            if (_switchingSaves) SharedSavesToggle.ToolTip = Localizer.T("Working...");
            return;
        }

        SharedSaves.State? group;
        try { group = _sharedSaves.Read(); }
        catch (Exception ex)
        {
            ShowSharedSwitch(null);
            SharedSavesToggle.IsEnabled = false;
            SharedSavesToggle.ToolTip = null;
            SharedFolderRow.Visibility = SharedSavesFinish.Visibility = Visibility.Collapsed;
            var detail = ex is System.Text.Json.JsonException ? Path.Combine(Paths.Root, "shared-saves", "sharing.json") : ex.Message;
            SharedSavesMessage.Text = Localizer.T("Could not read shared saves. Check the folder and refresh.") + " " + detail;
            SharedSavesNotice.Visibility = Visibility.Visible;
            return;
        }

        bool pending = group?.Moving != null || group?.Restoring != null;
        ShowSharedSwitch(group?.Enabled == true);
        bool missing = group != null && !Directory.Exists(_sharedSaves.DataFolder(group));
        SharedSavesToggle.IsEnabled = !pending && (!missing || group?.Enabled == true);
        SharedSavesToggle.ToolTip = group == null ? "Share progress across runners and keep each runner’s original saves."
            : group.Enabled ? "Sharing with " + string.Join(", ", group.Runners.Select(r => r.Name))
            : "Shared progress is kept. Turn on to resume or change runners.";
        if (Localizer.Translating) Localizer.Apply(SharedSavesToggle);
        SharedSavesFinish.Visibility = pending ? Visibility.Visible : Visibility.Collapsed;
        SharedSavesMessage.Text = pending ? Localizer.T("Finish the interrupted move or restore before playing.")
            : group?.Switching == true ? Localizer.T("Turn off sharing to finish restoring the original saves.")
            : missing ? Localizer.T("Could not read shared saves. Check the folder and refresh.") + " " + _sharedSaves.DataFolder(group) : "";
        SharedSavesNotice.Visibility = SharedSavesMessage.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        SharedFolderRow.Visibility = group == null ? Visibility.Collapsed : Visibility.Visible;
        if (group == null) return;
        SharedFolderPath.Text = _sharedSaves.DataFolder(group);
        SharedFolderView.IsEnabled = SharedFolderOpen.IsEnabled = !group.Busy && !missing;
        SharedFolderMove.IsEnabled = !group.Switching;
        SharedFolderMove.ToolTip = group.Restoring != null ? "Finish the interrupted restore"
            : group.Moving != null ? "Finish the interrupted move" : Localizer.T("Move folder");
        SharedFolderReset.Visibility = group.Location != null && !group.Busy ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SharedFolderOpen_Click(object sender, RoutedEventArgs e) => OpenFolder(SharedFolderPath.Text);

    private async void SharedFolderMove_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (SaveRestoreBlockedByGameOrBusy())
            {
                LocBox.Show("Wait for the current operation or game to finish before changing the folder.", "Folders",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (_sharedSaves.Read() is not { } state) return;
            var current = SharedFolderPath.Text;
            string? parent = null;
            if (state.Moving == null && state.Restoring == null)
            {
                if (sender == SharedSavesFinish) return; // Another window already finished the operation.
                if (sender != SharedFolderReset)
                {
                    parent = PickFolder("Choose the new folder", Path.GetDirectoryName(current)!);
                    if (parent == null) return;
                }
                var target = _sharedSaves.Destination(parent);
                if (string.Equals(current, target, StringComparison.OrdinalIgnoreCase)) return;
                if (LocBox.Show(Localizer.T("Move shared saves to this folder?") + "\n\n" + target
                    + "\n\n" + Localizer.T("Private saves and backup history will stay where they are."), "Folders",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            }
            await MoveSharedSavesAsync(current, parent);
        }
        catch (Exception ex) { LocBox.Show(ex.Message, "Folders", MessageBoxButton.OK, MessageBoxImage.Warning); }
        finally { RefreshSharedSaveFolder(); }
    }

    private async Task ChangeSharedSavesAsync(Action change)
    {
        Dispatcher.VerifyAccess();
        if (SaveRestoreBlockedByGameOrBusy() || !_saveBackupGate.Wait(0))
            throw new InvalidOperationException("Close the game and wait for save or folder operations to finish first.");

        _switchingSaves = _saveBackupBusy = true;
        try
        {
            RefreshSharedSaveFolder();
            await Task.Run(change);
        }
        finally
        {
            _saveBackupSeen.Clear();
            _switchingSaves = _saveBackupBusy = false;
            _saveBackupGate.Release();
            RefreshSharedSaveFolder();
        }
    }

    private bool BeginSharedPlay(BuiltInRunner runner) => BeginSharedPlay(runner.Id, runner.Title);

    private bool BeginSharedPlay(string runnerId, string name, string? defaultRoot = null, string? gameExe = null)
    {
        var addedSession = false;
        try
        {
            if (_switchingSaves) throw new IOException("Wait for the shared saves switch to finish.");
            var session = defaultRoot == null
                ? _sharedSaves.BeginPlay(runnerId, name, sourceId => SaveRunners().FirstOrDefault(r => r.Id == sourceId)?.Folder,
                    requireLease: runnerId == RunnerIds.Vodka)
                : _sharedSaves.BeginVerifiedPlay(runnerId, name,
                    VodkaDefaultSaves.TitleFolder(defaultRoot, gameExe!) is { } title ? Path.Combine(title, "saves") : null);
            if (session != null && !_sharedGames.TryAdd(runnerId, session))
            {
                session.Dispose();
                throw new IOException("A game is already running with this runner.");
            }
            addedSession = session != null;
            if (runnerId == RunnerIds.Vodka)
            {
                if (VodkaReleaseSwap.IsPending(RunnerService.VodkaReleaseDir))
                    throw new IOException("Finish the interrupted Vodka update from Install / Update before playing.");
                if (defaultRoot != null && !string.Equals(defaultRoot, RunnerService.VodkaDataRootFor(null), StringComparison.OrdinalIgnoreCase))
                    throw new IOException("The Vodka data folder changed. Start Play again.");
            }
            // Counts a start for the first-launch notices (hidden after three starts, MainWindow.FirstLaunchNotice.cs).
            _config.GameStarts[runnerId] = _config.GameStarts.GetValueOrDefault(runnerId) + 1;
            _configService.Save(_config);
            return true;
        }
        catch (Exception ex)
        {
            if (addedSession) EndSharedPlay(runnerId);
            var message = "Could not start with shared saves. " + ex.Message;
            _runnerLogs.Get(runnerId).Write(message);
            if (runnerId == RunnerIds.ReVictory)
            {
                _reviNote = message;
                UpdateReVIctoryState();
            }
            return false;
        }
    }

    private void EndSharedPlay(string key)
    {
        if (!_sharedGames.Remove(key, out var session)) return;
        try { session.Dispose(); }
        catch (Exception ex) { _runnerLogs.Get(key).Write("Could not record the shared save's runner. " + ex.Message); }
        // A slot can change without changing the folder's aggregate size or newest timestamp.
        _saveBackupSeen.TryRemove(_sharedSaves.DataFolder(_sharedSaves.ReadAvailable()), out _);
        if (SaveFoldersPanel.IsVisible || SharedSavesToggle.IsVisible) RefreshSharedSaveFolder();
    }
}
