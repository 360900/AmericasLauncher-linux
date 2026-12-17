// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Linq;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using Microsoft.Win32;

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
        UpdateNvidiaState();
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
        if (!_vodkaMoving && _launchCts == null && !Progress.IsIndeterminate && !_autoSaveBusy && !_saveBackupBusy && !_wsBusy) return true;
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
                "Vodka", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes && CanChangeVodkaFolder())
            SetVodkaFolder(folder);
    }

    private void SetVodkaFolder(string folder)
    {
        var path = Path.TrimEndingDirectorySeparator(folder);
        _config.VodkaRoot = RunnerService.VodkaRoot = path.Equals(RunnerService.DefaultVodkaRoot, StringComparison.OrdinalIgnoreCase)
            ? "" : path;
        _configService.Save(_config);
        RefreshVodkaSavePage();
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
            root = Clean(RunnerService.VodkaRootDirectory);
            var chosen = PickFolder("Choose the new folder for Vodka's cache, saves and mods", root);
            if (chosen == null || !CanChangeVodkaFolder()) return;
            picked = Clean(chosen);
            if (string.Equals(picked, root, StringComparison.OrdinalIgnoreCase)) return;
            if (picked.StartsWith(root.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase))
            {
                LocBox.Show("Pick a place outside the Vodka folder.", "Folders", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            parts = VodkaFolderParts.Where(name => Directory.Exists(Path.Combine(root, name))).ToList();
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

        async Task MoveAllAsync()
        {
            await Task.Yield();   // the window is on screen before the work starts
            string? current = null;
            try
            {
                var sizes = await Task.Run(() => parts.ToDictionary(name => name, name => FolderTransfer.Measure(Path.Combine(root, name))));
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
                    try { await Task.Run(() => FolderTransfer.Move(from, to, partProgress, sizes[name], allowEmpty: true)); }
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
                        await Task.Run(() => FolderTransfer.Move(from, to, new Progress<(long Done, long Total)>(), 0));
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
        }
        finally
        {
            _vodkaMoving = false;
        }

        if (error != null)
        {
            LocBox.Show("Could not move the Vodka folder: " + error, "Folders", MessageBoxButton.OK, MessageBoxImage.Error);
            RefreshLocationBars();
            return;
        }
        SetVodkaFolder(picked);
        if (leftovers.Count > 0)
            LocBox.Show("Vodka now uses " + picked + ". " + string.Join(" ", leftovers), "Folders", MessageBoxButton.OK, MessageBoxImage.Warning);
        else
            LocBox.Show("The Vodka folder was moved to: " + picked, "Folders", MessageBoxButton.OK, MessageBoxImage.Information);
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
