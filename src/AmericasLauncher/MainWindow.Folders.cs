// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;
#if !AVALONIA
using Microsoft.Win32;
#endif

namespace AmericasLauncher;

// Moving a runner's folders, and Vodka's separate folder for saves, cache and mods.
public partial class MainWindow
{
    private static string? PickFolder(string title, string current)
    {
        var dlg = new OpenFolderDialog
        {
            Title = Localizer.T(title),
            InitialDirectory = Directory.Exists(current) ? current : ""
        };
        if (dlg.ShowDialog() != true || string.IsNullOrWhiteSpace(dlg.FolderName)) return null;
        return dlg.FolderName;
    }

    /// <summary>Moves one runner exe (darner.exe, victory.exe) to a folder the user picks. Other game files stay where they are.</summary>
    private void MoveRunnerExe(string source, string exeName, Action<string, bool> setFolder)
    {
        if (string.IsNullOrWhiteSpace(source) || !Directory.Exists(source)) return;
        var target = PickFolder("Choose the new folder", source);
        if (target == null || string.Equals(target.TrimEnd('\\'), source.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) return;
        var from = Path.Combine(source, exeName);
        var to = Path.Combine(target, exeName);
        var moved = false;
        try
        {
            if (File.Exists(from))
            {
                if (File.Exists(to))
                {
                    LocBox.Show($"{exeName} already exists in that folder. Remove it or pick another folder.", "Folders", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                File.Move(from, to);
                moved = true;
            }
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not move the file: " + ex.Message, "Folders", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        setFolder(target, moved);
        _configService.Save(_config);
        UpdateDarnerState();
        UpdateReVIctoryState();
        RefreshLocationBars();
    }

    /// <summary>Vodka's pipeline / shader cache: the cache folder inside the Vodka folder.</summary>
    private static string VodkaCacheDir() => Path.Combine(RunnerService.VodkaRootDirectory, "cache");

    /// <summary>What the Vodka folder holds: the pipeline / shader cache, the data (saves) and the mods.</summary>
    private static readonly string[] VodkaFolderParts = { "cache", "data", "mods" };

    private bool _vodkaMoving;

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
        var path = Path.TrimEndingDirectorySeparator(folder);
        _config.VodkaRoot = RunnerService.VodkaRoot = path.Equals(RunnerService.DefaultVodkaRoot, StringComparison.OrdinalIgnoreCase)
            ? "" : path;
        _configService.Save(_config);
        RefreshVodkaSavePage();
        RefreshLmbSavePage();
        RefreshModsPage();
        UpdateAutoSaveButtons();
        RefreshLocationBars();
    }

    /// <summary>
    /// Moves the Vodka folder's cache, data (saves) and mods to a folder the user picks and makes that folder the
    /// Vodka folder; Vodka then starts from there (LARP_CACHE_DIR / LARP_DATA_DIR). The new folder may be on another
    /// drive. The Vodka folder changes only when every part has arrived: after a failure the parts that had already
    /// moved are put back. Installed Vodka stays where it is.
    /// </summary>
    private async void MoveVodkaFolder()
    {
        if (!CanChangeVodkaFolder()) return;
        // Full paths without a closing backslash, except a drive root: "D:\" stays, since "D:" would mean the
        // current folder of drive D.
        static string Clean(string path) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        string root, picked;
        List<string> parts;
        try
        {
            root = Clean(RunnerService.VodkaReleaseDir);
            if (!Directory.Exists(root))
            {
                LocBox.Show("Vodka is not installed in " + root + ".", "Folders", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var chosen = PickFolder("Choose the new folder for the Vodka runner", root);
            if (chosen == null || !CanChangeVodkaFolder()) return;
            picked = Clean(chosen);
            if (string.Equals(picked, root, StringComparison.OrdinalIgnoreCase)) return;
            if (picked.StartsWith(root.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase))
            {
                LocBox.Show("Pick a place outside the Vodka folder.", "Folders", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // The whole runner folder: its exe, dll files, release state, saves, cache and mods
            parts = Directory.EnumerateFileSystemEntries(root).Select(Path.GetFileName).Where(n => n != null).Select(n => n!).ToList();
            if (Directory.Exists(picked) && Directory.EnumerateFileSystemEntries(picked).Any())
            {
                LocBox.Show("Pick an empty folder for the Vodka runner.", "Folders", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Nothing moves into a folder that already has files: a cache or saves of another install stay untouched.
            var taken = parts.FirstOrDefault(name =>
            {
                var target = Path.Combine(picked, name);
                return File.Exists(target) || (Directory.Exists(target) && Directory.EnumerateFileSystemEntries(target).Any());
            });
            if (taken != null)
            {
                LocBox.Show($"The {taken} folder in that location is not empty. Pick another folder.", "Folders", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            LocBox.Show("Could not move the Vodka folder: " + ex.Message, "Folders", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        // Progress window: a percentage line and a bar that fills while the folders move (as for the CNF folder).
        // It is modal and stays until the move has ended, so nothing else (a launch, closing the launcher) can
        // start while the saves are half way.
        var label = Txt(Localizer.T("Preparing the move..."), 13, "Text.Heading");
        var bar = new ProgressBar { Minimum = 0, Maximum = 100, Height = 18, Margin = new Thickness(0, 4, 0, 0) };
        var win = NewDialog(Localizer.T("Move Vodka folder"), 460, 150);
        win.ResizeMode = ResizeMode.NoResize;
        win.Content = DialogLayout(new UIElement[] { label, bar });
        var template = Localizer.T("Moving Vodka: {0}% ({1} of {2})");
        IProgress<(long Done, long Total)> progress = new Progress<(long Done, long Total)>(p =>
        {
            var pct = p.Total <= 0 ? 100 : (int)Math.Min(100, p.Done * 100 / p.Total);
            bar.Value = pct;
            label.Text = string.Format(template, pct, RunnerService.FormatBytes(p.Done), RunnerService.FormatBytes(p.Total));
        });

        string? error = null;
        var leftovers = new List<string>();   // what the transfer reported about old folders it copied but could not fully remove
        var inNewPlace = new List<string>();  // parts whose copy in the new place is complete
        var keepThere = new HashSet<string>();   // of those, the ones whose old folder is still partly there

        SharedSaves.PrivateMutation? mutation = null;
        async Task MoveAllAsync()
        {
            await Task.Yield();   // the window is on screen before the work starts
            string? current = null;
            try
            {
                mutation = _sharedSaves.BeginPrivateMutation();
                if (VodkaReleaseSwap.IsPending(root) || VodkaReleaseSwap.IsPending(picked))
                    throw new IOException("Finish the interrupted Vodka update before moving its folder.");
                mutation.VerifyTarget(root);
                mutation.VerifyTarget(picked);
                var sizes = await Task.Run(() => parts.ToDictionary(name => name, name => EntrySize(Path.Combine(root, name))));
                var total = sizes.Values.Sum();
                long before = 0;
                Directory.CreateDirectory(picked);
                foreach (var name in parts)
                {
                    current = name;
                    var from = Path.Combine(root, name);
                    var to = Path.Combine(picked, name);
                    var offset = before;
                    var partProgress = new Progress<(long Done, long Total)>(p => progress.Report((offset + p.Done, total)));
                    try { await MoveEntryAsync(from, to, partProgress, sizes[name]); }
                    catch (FolderTransfer.LeftoverException ex)
                    {
                        leftovers.Add(ex.Message);
                        keepThere.Add(name);
                    }
                    inNewPlace.Add(name);
                    current = null;
                    before += sizes[name];
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                // Half a move would leave the saves in one place and the cache in another: put back what had moved.
                // A part whose old folder is still partly there is not put back: copying over that folder could
                // fail on the same file and take the old folder with it. It stays in the new place and is named.
                var stuck = inNewPlace.Where(keepThere.Contains).Select(name => Path.Combine(picked, name)).ToList();
                foreach (var name in inNewPlace.Where(name => !keepThere.Contains(name)).Reverse())
                {
                    try
                    {
                        var from = Path.Combine(picked, name);
                        var to = Path.Combine(root, name);
                        await MoveEntryAsync(from, to, new Progress<(long Done, long Total)>(), 0);
                    }
                    catch (Exception) { stuck.Add(Path.Combine(picked, name)); }
                }
                if (stuck.Count > 0)
                    error += "\n\n" + "These folders are complete in the new place and were not put back. Vodka still uses " + root + ": move them back by hand. " + string.Join(", ", stuck);
                if (leftovers.Count > 0) error += "\n\n" + string.Join(" ", leftovers);
                if (current != null && Directory.Exists(Path.Combine(picked, current)))
                    error += "\n\n" + "A copy of the " + current + " folder may be left in " + Path.Combine(picked, current) + ".";
            }
        }

        _vodkaMoving = true;
        var finished = false;
        win.Closing += (_, e) => { if (!finished) e.Cancel = true; };
        try
        {
            var work = MoveAllAsync().ContinueWith(_ =>
            {
                finished = true;
                win.Close();
            }, TaskScheduler.FromCurrentSynchronizationContext());
            win.ShowDialog();
            await work;
            if (error == null) SetVodkaRunnerFolder(root, picked);
        }
        finally
        {
            mutation?.Dispose();
            _vodkaMoving = false;
        }

        if (error != null)
        {
            LocBox.Show("Could not move the Vodka folder: " + error, "Folders", MessageBoxButton.OK, MessageBoxImage.Error);
            RefreshLocationBars();
            return;
        }
        if (leftovers.Count > 0)
            LocBox.Show("Vodka now uses " + picked + ". " + string.Join(" ", leftovers), "Folders", MessageBoxButton.OK, MessageBoxImage.Warning);
        else
            LocBox.Show("The Vodka runner was moved to: " + picked, "Folders", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private static long EntrySize(string path) => File.Exists(path) ? new FileInfo(path).Length : FolderTransfer.Measure(path);

    /// <summary>A file moves as a file; a folder moves with its contents (FolderTransfer).</summary>
    private static async Task MoveEntryAsync(string from, string to, IProgress<(long Done, long Total)> progress, long size)
    {
        if (File.Exists(from))
        {
            await Task.Run(() => File.Move(from, to));
            progress.Report((size, size));
            return;
        }
        await Task.Run(() => FolderTransfer.Move(from, to, progress, size, allowEmpty: true));
    }

    /// <summary>
    /// Makes the moved folder the Vodka runner folder: the exe, saves, cache and mods follow it, and the launch-option
    /// paths that pointed into the old folder (LARP_DLSS_DIR and the others) point into the new one.
    /// </summary>
    private void SetVodkaRunnerFolder(string oldRoot, string newRoot)
    {
        RunnerService.VodkaInstallDir = newRoot;
        _config.VodkaInstallDir = newRoot;
        _configService.Save(_config);
        RepointVodkaPaths(oldRoot, newRoot);
        RefreshVodkaSavePage();
        RefreshLmbSavePage();
        RefreshModsPage();
        UpdateAutoSaveButtons();
        RefreshLocationBars();
    }

    /// <summary>Points every Vodka launch-option value that was inside the old runner folder into the new one.</summary>
    private void RepointVodkaPaths(string oldRoot, string newRoot)
    {
        var options = _launchStore.Get(RunnerIds.Vodka);
        if (options == null || options.Env.Count == 0) return;
        var env = new Dictionary<string, string>(options.Env, StringComparer.OrdinalIgnoreCase);
        var changed = false;
        foreach (var key in env.Keys.ToList())
        {
            var value = env[key];
            if (value.Equals(oldRoot, StringComparison.OrdinalIgnoreCase) || value.StartsWith(oldRoot + "\\", StringComparison.OrdinalIgnoreCase))
            {
                env[key] = newRoot + value[oldRoot.Length..];
                changed = true;
            }
        }
        if (!changed) return;
        _launchStore.Set(RunnerIds.Vodka, new RunnerLaunchOptions { Env = env, ExtraArgs = options.ExtraArgs });
        _launchStore.Save();
    }

    /// <summary>Moves everything in FoxHound's folder (its exe and files) to a folder the user picks.</summary>
    private void MoveFoxHoundFolder()
    {
        if (_foxBusy) return;
        var source = FoxHoundRoot;
        if (!Directory.Exists(source)) return;
        var target = PickFolder("Choose the new folder for FoxHound", source);
        if (target == null || string.Equals(target.TrimEnd('\\'), source.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) return;
        try
        {
            foreach (var file in Directory.GetFiles(source))
                File.Move(file, Path.Combine(target, Path.GetFileName(file)));
            foreach (var dir in Directory.GetDirectories(source))
                Directory.Move(dir, Path.Combine(target, Path.GetFileName(dir)));
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not move everything: " + ex.Message, "Folders", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        FoxHoundFolderOverride = target;
        _config.FoxHoundFolder = target;
        _configService.Save(_config);
        UpdateFoxHoundState();
        RefreshLocationBars();
    }
}
