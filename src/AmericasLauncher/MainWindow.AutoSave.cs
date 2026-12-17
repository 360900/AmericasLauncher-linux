// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
#if !AVALONIA
using System.Windows.Media;
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Auto Save: the save zips of the saves folder in the GitHub repository. Install puts a chosen save into the saves
/// folder of Darner and/or the Victory based runners (data\TITLE_ID\saves). The first Install keeps the current saves
/// folder as saves.old. Re-Save moves the current saves to saves.replaced and restores saves.old.
/// </summary>
public partial class MainWindow
{
    // Read a committed manifest from raw.githubusercontent.com instead of listing the directory through
    // api.github.com. The Contents API has a low unauthenticated rate limit shared by launcher users.
    // Keep saves/index.json in sync whenever a ZIP is added or removed from saves/.
    private const string AutoSaveIndexUrl = "https://raw.githubusercontent.com/isaac-btw/AmericasLauncher/main/saves/index.json";
    private const string AutoSaveRawBaseUrl = "https://raw.githubusercontent.com/isaac-btw/AmericasLauncher/main/saves/";
    private const string AutoSaveDarner = "Darner";
    private const string AutoSaveVictory = "VIctory";
    private const string AutoSaveCnf = "CNF";
    private const string AutoSaveVodka = "Vodka";
    private const string AutoSaveCommunity = "Community CNF-Larp";
    private const string AutoSaveAmd = "Larp-AMD";
    private const string AutoSaveGimzzy = "Gimzzy";
    private static readonly string[] AutoSaveAllLabels = { AutoSaveDarner, AutoSaveVictory, AutoSaveVodka, AutoSaveCnf, AutoSaveCommunity, AutoSaveAmd, AutoSaveGimzzy };
    private const string AutoSaveBackupName = "saves.old";
    /// <summary>Install and Re-Save move the saves folder they replace to saves.replaced, so nothing is deleted at once.</summary>
    private const string AutoSaveReplacedSuffix = ".replaced";

    /// <summary>One row of the list: the save, and the runners it is installed in.</summary>
    public sealed record AutoSaveItem(string Name, string Url, string InstalledOn)
    {
        internal LocalSaveArchive? Archive { get; } = LocalSaveArchive.Inspect(LocalSavesRoot, Url);
    }

    private bool _autoSaveBusy;
    private List<(string Name, string Url)> _autoSaveSaves = new();

    /// <summary>The saves folder of a runner (its newest data\TITLE_ID\saves), or null when the game has not made one yet.</summary>
    private string? AutoSaveSavesFolder(string label)
    {
        if (label == AutoSaveDarner) return FindSavesFolder();
        if (label == AutoSaveVodka) return FindSavesFolderIn(VodkaDataHome());
        if (label == AutoSaveCnf) return FindSavesFolderIn(Path.Combine(CnfOriginalFolder, "data"));
        if (label == AutoSaveCommunity) return FindSavesFolderIn(Path.Combine(CnfCommunityFolder, "data"));
        if (label == AutoSaveGimzzy) return FindSavesFolderIn(Path.Combine(GimzzyDataRoot, "data"));
        if (label == AutoSaveAmd) return FindSavesFolderIn(Path.Combine(CnfAmdFolder, "data"));
        return FindSavesFolderIn(Path.Combine(VictoryBasedHome(), "data"));
    }

    private static string AutoSaveBackupPath(string saves) =>
        Path.Combine(Path.GetDirectoryName(saves)!, AutoSaveBackupName);

    /// <summary>True when a runner's saves.old backup exists, so Re-Save has something to bring back.</summary>
    private bool AutoSaveHasBackup()
    {
        var isShared = _sharedSaves.Protection();
        foreach (var label in AutoSaveAllLabels)
        {
            var saves = AutoSaveSavesFolder(label);
            if (saves != null && Directory.Exists(AutoSaveBackupPath(saves)) && !isShared(saves)) return true;
        }
        return false;
    }

    /// <summary>Install is off while busy; Re-Save is off while busy or until a saves.old backup exists.</summary>
    private void UpdateAutoSaveButtons()
    {
        if (AutoSaveInstallButton == null) return;
        AutoSaveInstallButton.IsEnabled = !_autoSaveBusy;
        AutoSaveReSaveButton.IsEnabled = !_autoSaveBusy && AutoSaveHasBackup();
        AutoSaveDeleteButton.IsEnabled = !_autoSaveBusy
            && AutoSaveListBox.SelectedItem is AutoSaveItem selected && IsLocalSave(selected);
    }

    private void AutoSaveListBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateAutoSaveButtons();

    /// <summary>
    /// Builds the raw download URL with the file name percent-encoded, including literal '%' characters
    /// in names such as "%100 Story.zip".
    /// </summary>
    internal static string BuildAutoSaveDownloadUrl(string fileName, string downloadUrl)
    {
        var queryIndex = downloadUrl.IndexOf('?');
        var pathPart = queryIndex >= 0 ? downloadUrl[..queryIndex] : downloadUrl;
        var queryPart = queryIndex >= 0 ? downloadUrl[queryIndex..] : "";
        var slashIndex = pathPart.LastIndexOf('/');
        if (slashIndex < 0) return downloadUrl;
        return pathPart[..(slashIndex + 1)] + Uri.EscapeDataString(fileName) + queryPart;
    }

    private int _saveListRequest;

    /// <summary>Local exports are available even while GitHub is slow or unreachable.</summary>
    private async Task RefreshAutoSaveListAsync()
    {
        if (AutoSaveListBox == null || _autoSaveBusy) return;
        var request = ++_saveListRequest;
        var loading = Localizer.T("Loading saves...");
        AutoSaveInfoText.Text = loading;
        RebuildAutoSaveList();
        try
        {
            using var resp = await ApiHttp.GetAsync(AutoSaveIndexUrl);
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            if (request != _saveListRequest) return;
            var list = new List<(string Name, string Url)>();
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in doc.RootElement.EnumerateArray())
            {
                if (entry.ValueKind != System.Text.Json.JsonValueKind.String) continue;
                var file = entry.GetString() ?? "";
                if (file.Length <= 4 || file.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
                    || !file.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) || !names.Add(file)) continue;
                list.Add((Path.GetFileNameWithoutExtension(file), BuildAutoSaveDownloadUrl(file, AutoSaveRawBaseUrl)));
            }
            _autoSaveSaves = list.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();
            // A transfer rebuilds the list itself. Don't overwrite its selection or result.
            if (_autoSaveBusy) return;
            RebuildAutoSaveList();
            if (AutoSaveInfoText.Text == loading)
                AutoSaveInfoText.Text = AutoSaveListBox.Items.Count == 0 ? "No saves in the list yet." : "";
        }
        catch (Exception ex)
        {
            if (request != _saveListRequest || _autoSaveBusy || AutoSaveInfoText.Text != loading) return;
            AutoSaveInfoText.Text = "Could not load the saves list: " + ex.Message
                + (_autoSaveSaves.Count > 0 ? " The last loaded list is still shown." : "");
        }
    }

    private void RebuildAutoSaveList()
    {
        if (AutoSaveListBox == null) return;
        var selected = AutoSaveListBox.SelectedItem as AutoSaveItem;
        var installed = _config.AutoSaveInstalled;
        _autoSaveItems = _autoSaveSaves.Concat(LocalSaveItems()).OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).Select(save =>
        {
            var runners = new List<string>();
            if (installed.TryGetValue(AutoSaveDarner, out var d) && d == save.Name) runners.Add(AutoSaveDarner);
            if (installed.TryGetValue(AutoSaveVictory, out var v) && v == save.Name) runners.Add(AutoSaveVictory);
            if (installed.TryGetValue(AutoSaveVodka, out var vk) && vk == save.Name) runners.Add(AutoSaveVodka);
            if (installed.TryGetValue(AutoSaveCnf, out var c) && c == save.Name) runners.Add(AutoSaveCnf);
            if (installed.TryGetValue(AutoSaveCommunity, out var cc) && cc == save.Name) runners.Add(AutoSaveCommunity);
            if (installed.TryGetValue(AutoSaveGimzzy, out var g) && g == save.Name) runners.Add(AutoSaveGimzzy);
            if (installed.TryGetValue(AutoSaveAmd, out var ca) && ca == save.Name) runners.Add(AutoSaveAmd);
            return new AutoSaveItem(save.Name, save.Url, runners.Count == 0 ? "" : "   Installed: " + string.Join(", ", runners));
        }).ToList();
        AutoSaveListBox.ItemsSource = _autoSaveItems;
        FilterSaves();
        if (selected != null)
            AutoSaveListBox.SelectedItem = AutoSaveListBox.Items.Cast<AutoSaveItem>()
                .FirstOrDefault(item => item.Url == selected.Url);
        UpdateAutoSaveButtons();
    }

    private bool CanModifyAutoSaves(string title)
    {
        if (!SaveRestoreBlockedByGameOrBusy()) return true;
        LocBox.Show("Close any running game and wait for save or folder operations to finish first.", title,
            MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    private async void AutoSaveInstall_Click(object sender, RoutedEventArgs e)
    {
        if (!CanModifyAutoSaves("Auto Save")) return;
        if (AutoSaveListBox.SelectedItem is not AutoSaveItem save)
        {
            LocBox.Show("Choose a save in the list first.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        // 1) The first Install keeps the current saves folder of each runner as saves.old. Made only when there is none yet.
        var made = new List<string>();
        var isShared = _sharedSaves.Protection();
        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        try
        {
            foreach (var label in AutoSaveAllLabels)
            {
                var saves = AutoSaveSavesFolder(label);
                if (saves == null || isShared(saves)) continue;
                var backup = AutoSaveBackupPath(saves);
                if (Directory.Exists(backup)) continue;
                await Task.Run(() => CopyAutoSaveBackup(saves, backup));
                made.Add(label);
            }
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not make the saves.old backup: " + ex.Message, "Auto Save", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        finally
        {
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
        }
        if (made.Count > 0)
        {
            LocBox.Show(
                "Your current save was kept in a backup folder called saves.old, next to the saves folder, for: " +
                string.Join(", ", made) + ".\n\n" +
                "This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save.",
                "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // 2) Which runner(s) to install the save into.
        var darnerBox = new CheckBox { Content = "Darner", IsChecked = true, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = ThemeBrushes.Get("Text.Primary") };
        var victoryBox = new CheckBox { Content = "VIctory Based Runners", IsChecked = false, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = ThemeBrushes.Get("Text.Primary") };
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var cnfBox = new CheckBox { Content = "CNF", IsChecked = false, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = ThemeBrushes.Get("Text.Primary") };
        var communityBox = new CheckBox { Content = "Community CNF-Larp", IsChecked = false, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = ThemeBrushes.Get("Text.Primary") };
        var gimzzyBox = new CheckBox { Content = AutoSaveGimzzy, IsChecked = false, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = ThemeBrushes.Get("Text.Primary") };
        var amdBox = new CheckBox { Content = "Larp-AMD", IsChecked = false, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = ThemeBrushes.Get("Text.Primary") };
        var vodkaBox = new CheckBox { Content = "Vodka", IsChecked = false, Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = ThemeBrushes.Get("Text.Primary") };
        var win = NewDialog("Install save", 460, 470);
        var picked = false;
        ok.Click += (_, _) =>
        {
            if (darnerBox.IsChecked != true && victoryBox.IsChecked != true && cnfBox.IsChecked != true
                && communityBox.IsChecked != true && amdBox.IsChecked != true && vodkaBox.IsChecked != true && gimzzyBox.IsChecked != true)
            {
                LocBox.Show(win, "Choose at least one runner.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Install \"" + save.Name + "\" into:", 14, "Text.Heading"),
            darnerBox,
            victoryBox,
            cnfBox,
            vodkaBox,
            communityBox,
            amdBox,
            gimzzyBox
        }, ok, cancel);
        win.ShowDialog();
        if (!picked) return;

        var targets = new List<string>();
        if (darnerBox.IsChecked == true) targets.Add(AutoSaveDarner);
        if (victoryBox.IsChecked == true) targets.Add(AutoSaveVictory);
        if (vodkaBox.IsChecked == true) targets.Add(AutoSaveVodka);
        if (cnfBox.IsChecked == true) targets.Add(AutoSaveCnf);
        if (communityBox.IsChecked == true) targets.Add(AutoSaveCommunity);
        if (amdBox.IsChecked == true) targets.Add(AutoSaveAmd);
        if (gimzzyBox.IsChecked == true) targets.Add(AutoSaveGimzzy);
        isShared = _sharedSaves.Protection();
        if (targets.Any(label => AutoSaveSavesFolder(label) is { } path && isShared(path)))
        {
            LocBox.Show("Auto Save cannot replace a shared saves folder.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var missing = targets.Where(t => AutoSaveSavesFolder(t) == null).ToList();
        if (missing.Count > 0)
        {
            LocBox.Show("Start " + string.Join(" and ", missing) + " once first, so its saves folder (data\\<TITLE_ID>\\saves) is created. Nothing was installed there.",
                "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            targets = targets.Except(missing).ToList();
            if (targets.Count == 0) return;
        }

        // 3) Download the zip and put its saves folder in place of the current one.
        if (!CanModifyAutoSaves("Auto Save")) return;
        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        var zipPath = Path.Combine(Path.GetTempPath(), $"AmericasLauncher-save-{Guid.NewGuid():N}.zip");
        var done = new List<string>();
        try
        {
            AutoSaveInfoText.Text = "Installing " + save.Name + "...";
            if (save.Url.StartsWith(LocalSaveUrlPrefix, StringComparison.OrdinalIgnoreCase))
            {
                await LocalSaveArchive.CopyToAsync(LocalSavesRoot, save.Url, save.Archive, zipPath);
            }
            else
            {
                using var resp = await NvidiaHttp.GetAsync(save.Url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead);
                resp.EnsureSuccessStatusCode();
                await using var file = File.Create(zipPath);
                await resp.Content.CopyToAsync(file);
            }
            if (_playRuns.Count > 0 || LauncherBusyExcludingSaveOps || _saveBackupBusy || Progress.IsIndeterminate)
            {
                LocBox.Show("Install cancelled because a game, backup, or folder operation started while downloading.",
                    "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
                AutoSaveInfoText.Text = "Install cancelled.";
                return;
            }
            var disappeared = new List<string>();
            foreach (var label in targets)
            {
                var saves = AutoSaveSavesFolder(label);
                if (saves == null || !Directory.Exists(saves))
                {
                    disappeared.Add(label);
                    continue;
                }
                await Task.Run(() => ReplaceSavesFolder(zipPath, saves));
                _saveBackupSeen.TryRemove(saves, out _);
                _config.AutoSaveInstalled[label] = save.Name;
                done.Add(label);
            }
            if (disappeared.Count > 0)
                LocBox.Show("Skipped " + string.Join(", ", disappeared) + " because its saves folder is no longer available.",
                    "Auto Save", MessageBoxButton.OK, MessageBoxImage.Warning);
            AutoSaveInfoText.Text = done.Count > 0
                ? "Installed " + save.Name + " into " + string.Join(", ", done) + "."
                : "No saves were installed.";
        }
        catch (Exception ex)
        {
            LocBox.Show("Install failed: " + ex.Message, "Auto Save", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            try { File.Delete(zipPath); } catch { /* the temp file is removed by Windows later */ }
            if (done.Count > 0) _configService.Save(_config);
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            RebuildAutoSaveList();
        }
    }

    /// <summary>Asks which runner's saves to bring back. Returns the chosen labels, or null when cancelled.</summary>
    private List<string>? PickReSaveTargets(List<string> labels)
    {
        List<string>? result = null;
        var win = NewDialog("Re-Save", 420, 340);
        win.SizeToContent = SizeToContent.Height;
        var stack = new StackPanel();
        void Add(string text, List<string> chosen)
        {
            var button = new Button
            {
                Content = text,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6)
            };
            button.Click += (_, _) => { result = chosen; win.Close(); };
            stack.Children.Add(button);
        }
        foreach (var label in labels) Add(label, new List<string> { label });
        if (labels.Count > 1) Add("All (" + string.Join(", ", labels) + ")", new List<string>(labels));
        var close = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { Txt("Which runner's saves do you want to bring back?", 14, "Text.Heading"), stack }, close);
        win.ShowDialog();
        return result;
    }

    private async void AutoSaveReSave_Click(object sender, RoutedEventArgs e)
    {
        if (!CanModifyAutoSaves("Re-Save")) return;
        if (!AutoSaveHasBackup()) { UpdateAutoSaveButtons(); return; }
        var backups = new List<(string Label, string Saves, string Backup)>();
        var isShared = _sharedSaves.Protection();
        foreach (var label in AutoSaveAllLabels)
        {
            var saves = AutoSaveSavesFolder(label);
            if (saves == null || isShared(saves)) continue;
            var backup = AutoSaveBackupPath(saves);
            if (Directory.Exists(backup)) backups.Add((label, saves, backup));
        }
        if (backups.Count == 0)
        {
            LocBox.Show("There is no saves.old backup to bring back yet. A backup is made the first time you press Install.",
                "Re-Save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (backups.Count > 1)
        {
            var picked = PickReSaveTargets(backups.Select(b => b.Label).ToList());
            if (picked == null) return;
            backups = backups.Where(b => picked.Contains(b.Label)).ToList();
        }
        var names = string.Join(", ", backups.Select(b => b.Label));
        // The backup is made once, at the first Install: say how old it is, so newer saves are not replaced by surprise.
        var oldest = backups.Min(b => Directory.GetLastWriteTime(b.Backup));
        if (LocBox.Show(Localizer.T($"Restore the original saves for {names}?")
                + "\n" + Localizer.T($"The oldest backup is from {oldest:g}.")
                + "\n\n" + Localizer.T("Your current saves will move to saves.replaced and replace any previous copy there."),
                "Re-Save", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes
            || !CanModifyAutoSaves("Re-Save"))
            return;

        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        var done = new List<string>();
        try
        {
            foreach (var b in backups)
            {
                await Task.Run(() => _sharedSaves.Replace(b.Backup, b.Saves, AutoSaveReplacedSuffix));
                _saveBackupSeen.TryRemove(b.Saves, out _);
                _config.AutoSaveInstalled.Remove(b.Label);
                done.Add(b.Label);
            }
            AutoSaveInfoText.Text = "Re-Saved: " + string.Join(", ", done) + ".";
        }
        catch (Exception ex)
        {
            LocBox.Show("Re-Save failed: " + ex.Message, "Re-Save", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            if (done.Count > 0) _configService.Save(_config);
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            RebuildAutoSaveList();
        }
    }

    /// <summary>Copies the saves folder to saves.old. Written under a temporary name first, so a half copy is never taken for a backup.</summary>
    private static void CopyAutoSaveBackup(string saves, string backup)
    {
        var temp = backup + "." + Guid.NewGuid().ToString("N") + ".tmp";
        Directory.CreateDirectory(temp);
        try
        {
            foreach (var dir in Directory.EnumerateDirectories(saves, "*", SearchOption.AllDirectories))
                Directory.CreateDirectory(Path.Combine(temp, Path.GetRelativePath(saves, dir)));
            foreach (var file in Directory.EnumerateFiles(saves, "*", SearchOption.AllDirectories))
                File.Copy(file, Path.Combine(temp, Path.GetRelativePath(saves, file)), true);
            Directory.Move(temp, backup);
        }
        catch
        {
            try { if (Directory.Exists(temp)) Directory.Delete(temp, true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            throw;
        }
    }

    /// <summary>
    /// Extracts the "saves" folder of the zip and puts it in place of the given saves folder. The zip is unpacked
    /// beside it first, so a broken zip leaves the current saves folder as it was.
    /// </summary>
    private static void ReplaceSavesFolder(string zipPath, string saves) =>
        VerifiedZip.WithSaves(zipPath, saves, staging => _sharedSaves.Replace(staging, saves, AutoSaveReplacedSuffix));
}
