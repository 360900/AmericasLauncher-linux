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
        LocBox.Show("Wait for the current operation or game to finish before deleting files.", "Delete",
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

    // A pending F1 move can leave two valid homes. Windows overrides postpone the
    // move, so check the file as well as the location in use for this launch.
    private bool OverlapsDarnerFiles(string folder)
    {
        var original = DarnerFolders.DefaultHome;
        var live = DarnerFolders.Read(_config.NvidiaFolder);
        var picked = DarnerFolders.Read(original, _config.NvidiaFolder, _ => null);
        if (picked.ChosenHome == null || live.ChosenHome == null) return true;
        bool Overlaps(string path) => AtOrUnder(path, folder) || AtOrUnder(folder, path);
        foreach (var path in new[] { live.ChosenHome, live.PreviousHome, picked.ChosenHome, picked.PreviousHome })
            if (path != null && !path.Equals(original, StringComparison.OrdinalIgnoreCase) && Overlaps(path)) return true;
        // The default home already has its own uninstall confirmation and Keep saves option.
        return live.Data is { } data && !data.Equals(Path.Combine(original, "data"), StringComparison.OrdinalIgnoreCase)
            && Overlaps(data);
    }

    private bool ProtectedStoragePath(string folder)
    {
        if (IsPlayerRunnerPath(folder) || string.IsNullOrWhiteSpace(folder) || !Path.IsPathFullyQualified(folder)) return true;
        var dir = new DirectoryInfo(folder);
        if (dir.Parent == null || _sharedSaves.Protects(folder, SaveRunners)) return true;
        for (var part = dir; part != null; part = part.Parent)
            if ((part.Attributes & FileAttributes.ReparsePoint) != 0) return true;
        var root = Path.TrimEndingDirectorySeparator(dir.FullName);
        if (AtOrUnder(root, MiniXsService.Dir) || AtOrUnder(MiniXsService.Dir, root) || OverlapsDarnerFiles(root)) return true;
        if (VodkaDataHome() is { } data && (AtOrUnder(data, root) || AtOrUnder(root, data))) return true;
        // Launch Options are also supplied to the runner as environment variables.
        foreach (var profile in _profiles)
        {
            var options = _launchStore.Get(profile.Id);
            if (options == null) continue;
            foreach (var key in new[] { "LARP_DATA_DIR", "LARP_MODS_DIR", "LARP_MNK_BINDINGS", "DARNER_DATA_DIR", "VICTORY_DATA_DIR" })
                if (options.Env.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value)
                    && (AtOrUnder(value, root) || AtOrUnder(root, value))) return true;
        }
        // These paths can be outside the runner's standard data folder. A source or cache folder
        // must not silently take them with it, even if the user turned off "Keep saves".
        foreach (var key in new[] { "DARNER_HOME", "DARNER_MENU_FILE", "DARNER_DATA_DIR", "VICTORY_HOME", "VICTORY_DATA_DIR",
                     "LARP_DATA_DIR", "LARP_MODS_DIR", "LARP_MNK_BINDINGS" })
        {
            if (Environment.GetEnvironmentVariable(key) is not { Length: > 0 } path) continue;
            if (AtOrUnder(path, root)) return true;
            if ((key is "VICTORY_DATA_DIR" or "DARNER_DATA_DIR" or "LARP_DATA_DIR" or "LARP_MODS_DIR")
                && AtOrUnder(root, path)) return true;
        }
        foreach (var path in new[] { _config.GameFolder, _config.GameExe, AppContext.BaseDirectory, Paths.Root,
                     _config.NvidiaFolder, _config.ReVIctoryFolder, LocalSavesRoot,
                     Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                     Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                     Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                     Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Paths.GameLocalAppData, Paths.Prefix,
                     Environment.GetFolderPath(Environment.SpecialFolder.Windows) })
        {
            if (string.IsNullOrWhiteSpace(path)) continue;
            var full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
            if (full.Equals(root, StringComparison.OrdinalIgnoreCase)
                || full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) return true;
        }
        foreach (var path in new[] { _config.GameFolder, LocalSavesRoot, Environment.GetFolderPath(Environment.SpecialFolder.Windows) })
        {
            if (string.IsNullOrWhiteSpace(path)) continue;
            var full = Path.GetFullPath(path).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            if (root.StartsWith(full, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }

    private static bool AtOrUnder(string path, string parent)
    {
        if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(parent)) return false;
        var root = Path.GetFullPath(parent).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
        return (Path.GetFullPath(path).TrimEnd('\\', '/') + Path.DirectorySeparatorChar)
            .StartsWith(root, StringComparison.OrdinalIgnoreCase);
    }

    private bool IsPlayerRunnerPath(string path) => RunnerCleanup.OverlapsPlayerCopy(path, LinkedFolders());

    /// <summary>
    /// The Delete buttons are refused, with the reason, for a copy the player added. Settings from older versions do not
    /// record who downloaded darner.exe or victory.exe, so those are still deleted after the confirmation, as before.
    /// </summary>
    private bool RefusePlayerCopy(string exe, string title)
    {
        if (exe.Length == 0 || !IsPlayerRunnerPath(exe)) return false;
        LocBox.Show("The launcher did not download this copy, so it does not delete it.", title,
            MessageBoxButton.OK, MessageBoxImage.Information);
        return true;
    }

    private bool HasRemovableBuild(RunnerProfile profile) => RunnerService.LinkedExe(profile) == null
        && new[] { RunnerService.SourceDir(profile), RunnerService.ReleaseDir(profile) }
            .Any(path => Directory.Exists(path) && !IsPlayerRunnerPath(path));

    private bool OwnsRunnerExecutable(string exe, string recorded) =>
        !string.IsNullOrWhiteSpace(exe) && string.Equals(exe, recorded, StringComparison.OrdinalIgnoreCase)
        && !IsPlayerRunnerPath(exe);

    // A custom pipeline cache can be set to any directory. Never treat a runner's
    // entire installation, its user data or the launcher's settings as a cache.
    private bool ProtectedCachePath(string folder)
    {
        if (ProtectedStoragePath(folder) || AtOrUnder(folder, Paths.Root)
            || (AtOrUnder(folder, AppContext.BaseDirectory) && !(Paths.IsPortable && AtOrUnder(folder, Paths.DataHome)))
            || AtOrUnder(folder, Path.Combine(RunnerService.EffectiveRunnersRoot, "sources"))) return true;
        var local = Paths.GameLocalAppData;
        foreach (var path in new[] { CnfOriginalFolder, CnfCommunityFolder, CnfAmdFolder, CnfGimzzyFolder,
                     RunnerService.VodkaRootDirectory, FoxHoundRoot, ReVIctoryLocalFolder,
                     Path.Combine(local, "darner"), Path.Combine(local, "victory"), Path.Combine(local, "xcl"),
                     Path.Combine(Paths.DataHome, "victory") })
        {
            if (AtOrUnder(path, folder)) return true;
            if (AtOrUnder(folder, path) && !AtOrUnder(folder, Path.Combine(path, "cache"))) return true;
        }
        return false;
    }

    private bool SharedRunnerPath(string folder)
    {
        if (AtOrUnder(RunnerService.CustomCacheRoot, folder) || AtOrUnder(RunnerService.CustomRunnersRoot, folder)) return true;
        if (LinkedFolders().Any(copy => AtOrUnder(folder, copy) || AtOrUnder(copy, folder))) return true;
        var local = Paths.GameLocalAppData;
        var paths = new[] { CnfOriginalFolder, CnfCommunityFolder, CnfAmdFolder, CnfGimzzyFolder, FoxHoundRoot,
            ReVIctoryLocalFolder, RunnerService.VodkaRootDirectory, Path.Combine(local, "darner"),
            Path.Combine(local, "victory"), Path.Combine(local, "xcl") };
        var ownRoot = false;
        foreach (var path in paths.Concat(_profiles.Where(p => !p.IsPageRunner).Select(RunnerService.SourceDir)))
        {
            var inside = AtOrUnder(folder, path);
            var contains = AtOrUnder(path, folder);
            if (!inside && !contains) continue;
            // Only a single exact match can be the runner we're removing.
            if (ownRoot || !inside || !contains) return true;
            ownRoot = true;
        }
        return false;
    }

    private bool CanRemoveDirectory(string folder, bool cache = false)
    {
        if (!Directory.Exists(folder)) return false;
        if (!(cache ? ProtectedCachePath(folder) : ProtectedStoragePath(folder) || SharedRunnerPath(folder))) return true;
        LocBox.Show("This location cannot be removed by the launcher.\n\n" + folder, "Delete",
            MessageBoxButton.OK, MessageBoxImage.Warning);
        return false;
    }

    private CheckBox KeepPlayerFiles() => new() { Content = "Keep saves, data and mods", IsChecked = true,
        Foreground = Themed("Text.Heading"), Margin = new Thickness(0, 8, 0, 0) };

    private bool CanDeleteRunnerExe(string exe)
    {
        if (exe.Length == 0) return true;
        if (!Path.IsPathFullyQualified(exe) || IsPlayerRunnerPath(exe)) return false;
        var full = Path.GetFullPath(exe);
        foreach (var path in new[] { _config.GameExe, Environment.ProcessPath })
        {
            if (string.IsNullOrWhiteSpace(path)) continue;
            var other = Path.GetFullPath(path);
            if (other.Equals(full, StringComparison.OrdinalIgnoreCase))
            {
                LocBox.Show("This path is the configured game or launcher executable. Check your folders first.\n\n" + full,
                    "Delete", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
        }
        if (File.Exists(full) && (File.GetAttributes(full) & FileAttributes.ReparsePoint) != 0) return false;
        for (var parent = new FileInfo(full).Directory; parent != null; parent = parent.Parent)
        {
            if (!parent.Exists || (parent.Attributes & FileAttributes.ReparsePoint) == 0) continue;
            LocBox.Show("Cannot remove a runner through a linked folder.\n\n" + full, "Delete",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
        return true;
    }

    private bool ConfirmRunnerRemoval(string runner, string exe, string local, out bool preserve)
    {
        preserve = true;
        if (!StorageIdle() || !CanDeleteRunnerExe(exe) || (Directory.Exists(local) && !CanRemoveDirectory(local))) return false;
        var keep = Directory.Exists(local) ? KeepPlayerFiles() : null;
        var paths = string.Join("\n", new[] { exe, local }.Where(p => !string.IsNullOrWhiteSpace(p)));
        var detail = $"Remove {runner} and its local files? The game folder is kept.";
        if (keep != null) detail += "\nClear this box to also delete saves, data and mods.";
        if (!ConfirmRemoval(detail, paths, keep) || !StorageIdle() || !CanDeleteRunnerExe(exe)
            || Directory.Exists(local) != (keep != null) || (keep != null && !CanRemoveDirectory(local))) return false;
        preserve = keep?.IsChecked != false;
        return true;
    }

    private async Task<bool> RemoveStorageFolderAsync(string folder, string detail, bool offerKeep = false, bool cache = false,
        Func<bool>? stillOwned = null)
    {
        bool CanRemove() => StorageIdle() && stillOwned?.Invoke() != false && CanRemoveDirectory(folder, cache);
        if (!CanRemove()) return false;
        var keep = offerKeep ? KeepPlayerFiles() : null;
        if (!ConfirmRemoval(detail, folder, keep) || !CanRemove()) return false;
        var preserve = keep?.IsChecked == true;
        _storageDeleting = true;
        IsEnabled = false;
        try
        {
            await Task.Run(() =>
            {
                if (preserve) DeleteKeepingSavesAndMods(folder);
                else RunnerService.DeleteDirectorySafe(folder);
            });
            return true;
        }
        finally
        {
            _storageDeleting = false;
            IsEnabled = true;
        }
    }

    private async Task DeleteCacheAsync(string folder, string name)
    {
        try
        {
            var detail = AtOrUnder(folder, RunnerService.CustomCacheRoot)
                ? $"Delete the custom {name} cache? This deletes the entire selected folder, including unrelated files in it."
                : $"Delete the {name} cache? This removes the entire folder and all files in it.";
            if (await RemoveStorageFolderAsync(folder, detail, cache: true))
                await RefreshStorageAsync();
        }
        catch (Exception ex)
        {
            LocBox.Show($"Failed to delete the {name} cache: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
