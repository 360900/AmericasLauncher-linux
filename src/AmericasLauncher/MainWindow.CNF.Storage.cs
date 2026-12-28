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
    private string CnfFolderPath => CnfFolderFor(CnfActive);
    private static string CnfFolderFor(CnfRunner runner) => StoragePaths.CnfFolder(runner);
    private static string CnfDefaultFolderOf(CnfRunner runner) => StoragePaths.CnfDefault(runner);
    private static string CnfCommunityFolder => CnfFolderFor(CnfRunner.Community);
    private static string CnfAmdFolder => CnfFolderFor(CnfRunner.Amd);
    internal static string CnfGimzzyFolder => CnfFolderFor(CnfRunner.Gimzzy);

    /// <summary>The Original CNF folder: the custom folder when one is set, else the default CNF-Larp folder.</summary>
    private static string CnfOriginalFolder =>
        CnfFolderFor(CnfRunner.Original);

    private bool CnfFilesPresent => CnfFilesPresentIn(CnfFolderPath);
    private static bool CnfFilesPresentIn(string folder) => RunnerStorageResolver.CnfFilesPresentIn(folder);

    // Installed means the game files are there. A saved tag or an existing (mods) folder alone does not count: both stay
    // behind after the files are deleted.
    private bool CnfInstalled => CnfFilesPresent;

    private Spot CnfSpot(CnfRunner runner)
    {
        var folder = CnfFolderFor(runner);
        var installed = CnfFilesPresentIn(folder);
        var state = installed ? SpotState.Installed : SpotState.NotInstalled;
        var id = RunnerRegistry.CnfId(runner);
        // Gimzzy reads its files from one fixed folder. There is nothing to choose.
        if (RunnerRegistry.GetCnfDefinition(runner).ExistingInstallation.Kind == ExistingInstallationKind.None)
            return new Spot(id, CnfDisplayName(runner), folder, state, null, null, []);

        var more = new List<(string, Action)>();
        var moveLabel = runner == CnfRunner.Community ? "Move Runner folder to another location" : "Move folder…";
        if (installed) more.Add((moveLabel, () =>
        {
            if (TryOpenCnfCard(runner)) CnfMoveFolder_Click(this, new RoutedEventArgs());
        }));
        if (!folder.Equals(CnfDefaultFolderOf(runner), StringComparison.OrdinalIgnoreCase))
            more.Add(("Use the launcher's own folder", () => ResetCnfFolder(runner)));
        var name = CnfDisplayName(runner);
        return new Spot(id, name, folder, state, () => Pick(id, name, folder), null, more);
    }

    /// <summary>
    /// Settings can reset the folder of a runner whose card is hidden. Update the requested version
    /// without changing the selection. Store an empty override for the default folder so it follows
    /// the launcher data directory if that directory moves.
    /// </summary>
    private void CnfSetFolder(CnfRunner runner, string folder, bool adopted = false)
    {
        _storage.UseCnfFolder(runner, folder, adopted);
        SaveCnfFolderChange(runner);
    }

    private void SaveCnfFolderChange(CnfRunner runner)
    {
        _cnfReleases.Invalidate(runner);
        _configService.Save(_config);
        RefreshCnfPaths();
        UpdateCnfState();
        LoadCnfSettings();
        _ = RefreshStorageAsync();
        RefreshLocationBars();
    }

    // Discovery and manual folder selection both pass through InstallationMatcher.
    // Only the active CNF panel can confirm a rename and run configure.cmd.
    private async Task<bool> AdoptCnfFolder(string folder)
    {
        if (!CanChangeCnfFolder()) return false;
        // The original CNF folder is always used as CNF-Larp: rename it when it has another name.
        // Larpcity and Larp-AMD keep the chosen folder as it is.
        if (CnfActive == CnfRunner.Original)
        {
            CnfRenamePlan? rename;
            try { rename = _storage.PlanOriginalCnfRename(folder); }
            catch (IOException ex)
            {
                LocBox.Show(ex.Message, "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (rename != null)
            {
                if (LocBox.Show($"Rename this folder and everything in it?\n\n{folder}\n\nNew name:\n{rename.Destination}",
                        "CNF", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes || !CanChangeCnfFolder()) return false;
                try { folder = _storage.RenameOriginalCnf(rename).Destination; }
                catch (Exception ex)
                {
                    LocBox.Show("Could not rename the folder to CNF-Larp: " + ex.Message, "CNF", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
        }
        if (!folder.Equals(CnfFolderPath, StringComparison.OrdinalIgnoreCase)) CnfActiveTag = "";
        CnfSetFolder(CnfActive, folder, adopted: true);
        // Treat a manually added folder as a first install. Play needs a tag and setup may prompt for input.
        if (string.IsNullOrEmpty(CnfActiveTag))
        {
            // Larpcity folders have a BUILD.txt whose first line names the version, e.g. "LarpCity v1.2.4 - Windows NVIDIA (UPDATE)".
            // That release counts as the installed build, so it shows as installed in Select Build(All).
            // The tag lookup can wait for GitHub. Pin the selected runner until it completes.
            string buildTag;
            _cnfBusy = true;
            UpdateCnfState();
            try { buildTag = CnfActive == CnfRunner.Community ? await CnfCommunityTagFromBuildFileAsync(folder) : ""; }
            finally { _cnfBusy = false; }
            CnfActiveTag = buildTag.Length > 0 ? buildTag : "manual";
            _configService.Save(_config);
            UpdateCnfState();
        }
        await CnfConfigureAsync();
        return true;
    }

    /// <summary>Release tag matching the version on the first line of a folder's BUILD.txt, or "" when there is none.</summary>
    private static async Task<string> CnfCommunityTagFromBuildFileAsync(string folder)
    {
        string first;
        try { first = File.ReadLines(Path.Combine(folder, "BUILD.txt")).FirstOrDefault() ?? ""; }
        catch { return ""; }
        var m = System.Text.RegularExpressions.Regex.Match(first, @"v?\d+(?:\.\d+)+");
        if (!m.Success) return "";
        var version = m.Value.TrimStart('v', 'V');
        try
        {
            var releases = await GetCommunityApiAsync(CnfRunner.Community, "releases?per_page=30");
            if (releases.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var release in releases.EnumerateArray())
                {
                    var tag = JsonText(release, "tag_name");
                    if (string.Equals(tag.TrimStart('v', 'V'), version, StringComparison.OrdinalIgnoreCase)) return tag;
                }
        }
        catch { }
        return m.Value;
    }

    private async void CnfMoveFolder_Click(object sender, RoutedEventArgs e)
    {
        if (RunnerRegistry.GetCnfDefinition(CnfActive).ExistingInstallation.Kind != ExistingInstallationKind.Folder ||
            !CanChangeCnfFolder()) return;
        var runner = CnfActive;
        var id = RunnerRegistry.CnfId(runner);
        var source = _storage.MoveSource(id);
        if (!source.Exists)
        {
            LocBox.Show("CNF is not installed here, so there is nothing to move.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (LocBox.Show("The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully?",
                "CNF", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

        var dlg = new OpenFolderDialog { Title = "Choose where to move CNF-Larp" };
        if (dlg.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dlg.FolderName) || !CanChangeCnfFolder()) return;

        MovePlan plan;
        try { plan = _storage.PlanMove(id, source.Path, dlg.FolderName); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            LocBox.Show(ex.Message, "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var (win, progress) = CreateMoveProgressDialog("Move CNF folder", "Moving CNF-Larp: {0}% ({1} of {2})");

        _cnfBusy = true;
        string? error = null;
        MoveResult? result = null;
        try
        {
            win.Show();
            result = await _storage.MoveAsync(plan, progress, commit: runner != CnfRunner.Community ? null : () => Dispatcher.Invoke(() =>
            {
                // Saved before the original is deleted; a failed save leaves the original in use.
                var previous = _config.CnfCommunityFolder;
                _config.CnfCommunityFolder = plan.Destination;
                try { _configService.SaveOrThrow(_config); }
                catch
                {
                    _config.CnfCommunityFolder = previous;
                    throw;
                }
            }));
        }
        catch (Exception ex)
        {
            // Close the progress window before displaying the error.
            error = ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            win.Close();
        }

        if (result == null)
        {
            LocBox.Show("Could not move CNF-Larp. Nothing was changed; your files are still in " + source.Path + ".\n\n" + error, "CNF", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        if (runner == CnfRunner.Community) RelocateLaunchOptions(id, source.Path, result.Destination, null);
        SaveCnfFolderChange(runner);
        if (result.Warnings.Count > 0)
        {
            LocBox.Show("CNF-Larp was copied to " + result.Destination + ", and CNF now uses that folder. " + string.Join(" ", result.Warnings), "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        LocBox.Show($"CNF-Larp was moved to: {result.Destination}", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private bool CanChangeCnfFolder()
    {
        if (!_cnfBusy && !_cnfRunning && !_autoSaveBusy && !_saveBackupBusy && !_wsBusy) return true;
        LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    private void ResetCnfFolder(CnfRunner runner)
    {
        if (RunnerRegistry.GetCnfDefinition(runner).ExistingInstallation.Kind != ExistingInstallationKind.Folder ||
            !CanChangeCnfFolder()) return;
        var target = CnfDefaultFolderOf(runner);
        if (LocBox.Show($"Use the default folder for {CnfDisplayName(runner)}?\n\n{target}\n\n" +
                $"All files, including saves and mods, will stay in the old folder.\n\n{CnfFolderFor(runner)}",
                "Folders", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes || !CanChangeCnfFolder()) return;
        SetCnfTag(runner, "");
        CnfSetFolder(runner, target);
    }

    private static StorageRequest CnfRemoval(CnfRunner runner) => new(RunnerRegistry.CnfId(runner), StorageTarget.Installation);

    private async void DeleteCnfCache_Click(object sender, RoutedEventArgs e) =>
        await RemoveTargetAsync(new(RunnerIds.CnfCommunity, StorageTarget.Cache), CnfDisplayName(CnfRunner.Community), CnfCachePathText.Text);
    private async void DeleteCnfOriginalCache_Click(object sender, RoutedEventArgs e) =>
        await RemoveTargetAsync(new(RunnerIds.CnfOriginal, StorageTarget.Cache), CnfDisplayName(CnfRunner.Original), CnfOriginalCachePathText.Text);
    private async void DeleteCnfAmdCache_Click(object sender, RoutedEventArgs e) =>
        await RemoveTargetAsync(new(RunnerIds.CnfAmd, StorageTarget.Cache), CnfDisplayName(CnfRunner.Amd), CnfAmdCachePathText.Text);

    private async void CnfUninstall_Click(object sender, RoutedEventArgs e)
    {
        if (_cnfConfiguring) return;
        var runner = CnfActive;
        await RemoveTargetAsync(CnfRemoval(runner), CnfDisplayName(runner));
    }

    private void RefreshRemovedCnf(CnfRunner runner)
    {
        if (runner == CnfActive) _cnfNote = null;
        if (runner is CnfRunner.Community or CnfRunner.Amd) RefreshWorldSmithPanel();
        RebuildAutoSaveList();
        RefreshCnfPaths();
        UpdateCnfState();
    }
}
