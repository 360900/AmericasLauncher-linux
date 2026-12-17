// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Models;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Save and Mods pages, including the action to clear one runner's mods.
public partial class MainWindow
{
    private const int MaxListedFiles = 500;

    /// <summary>The legacy mods location. Current Darner keeps mods under LocalAppData even when its data moves.</summary>
    private static string VictoryHome()
    {
        var overrideHome = Environment.GetEnvironmentVariable("VICTORY_HOME");
        if (!string.IsNullOrWhiteSpace(overrideHome)) return overrideHome;
        return Path.Combine(Paths.GameLocalAppData, "darner");
    }

    /// <summary>The Victory based runners' home: %LOCALAPPDATA%\victory (their saves and mods live here).</summary>
    private static string VictoryBasedHome() =>
        Path.Combine(Paths.GameLocalAppData, "victory");

    /// <summary>
    /// The saves folder: data\&lt;TITLE_ID&gt;\saves inside the given data folder. The title ID differs per computer and there is
    /// normally just one, so the launcher looks for it (the newest one that has a saves folder).
    /// </summary>
    private static string? FindSavesFolderIn(string? data)
    {
        try
        {
            if (!Directory.Exists(data)) return null;
            // A new empty saves folder (a new title ID, a second profile) must not hide an older
            // folder that still holds the saves: a folder with files wins over an empty one.
            return Directory.EnumerateDirectories(data)
                .Select(d => Path.Combine(d, "saves"))
                .Where(Directory.Exists)
                .OrderByDescending(HasFiles)
                .ThenByDescending(Directory.GetLastWriteTimeUtc)
                .FirstOrDefault();
        }
        catch { return null; }
    }

    /// <summary>True when the folder has something in it. A folder that cannot be read counts as empty.</summary>
    private static bool HasFiles(string folder)
    {
        try { return Directory.EnumerateFileSystemEntries(folder).Any(); }
        catch { return false; }
    }

    private string? DarnerDataHome() => DarnerFolders.Read(_config.NvidiaFolder).Data;
    private string? FindSavesFolder() => FindSavesFolderIn(DarnerDataHome());

    private static string FileListText(string root, out int count, bool filesOnly, bool topLevelOnly = false)
    {
        var names = new List<string>();
        count = 0;
        try
        {
            foreach (var entry in Directory.EnumerateFileSystemEntries(root, "*", topLevelOnly ? SearchOption.TopDirectoryOnly : SearchOption.AllDirectories))
            {
                if (filesOnly && Directory.Exists(entry)) continue;
                count++;
                if (names.Count < MaxListedFiles)
                    names.Add(Path.GetRelativePath(root, entry) + (Directory.Exists(entry) ? "\\" : ""));
            }
        }
        catch { /* a folder that cannot be read is shown as empty */ }
        names.Sort(StringComparer.OrdinalIgnoreCase);
        if (count > names.Count) names.Add($"... and {count - names.Count} more");
        return string.Join(Environment.NewLine, names);
    }

    private static void OpenFolder(string path)
    {
        try { Process.Start(OperatingSystem.IsWindows()
            ? new ProcessStartInfo("explorer.exe", $"\"{path}\"") { UseShellExecute = true }
            : new ProcessStartInfo(path) { UseShellExecute = true }); }
        catch (Exception ex) { LocBox.Show("Could not open the folder: " + ex.Message, "Open folder", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private string? _savesFolder;

    private void RefreshSavePage()
    {
        if (SavePathBox == null) return;
        var data = DarnerDataHome();
        _savesFolder = FindSavesFolderIn(data);
        SaveOpenButton.IsEnabled = _savesFolder != null;
        if (_savesFolder == null)
        {
            SavePathBox.Text = data == null ? Path.Combine(DarnerFolders.DefaultHome, "folders.txt")
                : Path.Combine(data, "<TITLE_ID>", "saves");
            SaveInfoText.Text = data == null
                ? Localizer.T("Check folders.txt and finish any pending folder move in Darner, then refresh.")
                : Localizer.T("No save folder yet. Install the Darner runner and run the game once; the folder is created automatically.");
            SaveInfoText.Visibility = Visibility.Visible;
            return;
        }
        SavePathBox.Text = _savesFolder;
        SaveInfoText.Visibility = Visibility.Collapsed;
    }

    private void SaveRefresh_Click(object sender, RoutedEventArgs e) => RefreshSavePage();

    private void SaveOpen_Click(object sender, RoutedEventArgs e)
    {
        RefreshSavePage();
        if (_savesFolder != null && Directory.Exists(_savesFolder)) OpenFolder(_savesFolder);
        else LocBox.Show("The save folder is gone. Start the runner once, then press Refresh.", "Open save folder", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private string? _modsFolder;

    private void RefreshModsPage()
    {
        if (ModsPathBox == null) return;
        RefreshWorldSmithPanel();
        RefreshLeonidaPanel();
        RefreshMenyooPanel();
        RefreshKerosenePanel();
        RefreshAchievementsPanel();
        RefreshRadioPanel();
        RefreshModmeeState();
        RefreshVarIableState();
        RefreshSixmState();
        RefreshTrueKeysPanel();
        // The mods folder is never created here: it appears only when the runner makes it (or on install).
        _modsFolder = Path.Combine(VictoryHome(), "mods");
        ModsPathBox.Text = _modsFolder;
        ModsOpenButton.IsEnabled = Directory.Exists(_modsFolder);
        RefreshVictoryModsPage();
        SetModsBox(ModsVodkaPathBox, ModsVodkaOpenButton, RunnerService.VodkaModsDirectory);
        RefreshCnfModsBoxes();
    }

    private static string CnfCommunityModsPath => Path.Combine(CnfCommunityFolder, "mods");
    private static string CnfAmdModsPath => Path.Combine(CnfAmdFolder, "mods");
    // Gimzzy has no mod loader yet: the row only shows where its mods folder would be.
    private static string CnfGimzzyModsPath => Path.Combine(CnfGimzzyFolder, "mods");

    /// <summary>Shows one mods folder in its box. It is not created here; Open is enabled only when the folder exists.</summary>
    private static void SetModsBox(Controls.PathChip? box, Button? open, string folder, bool onlyWhenInstalled = false)
    {
        if (box == null || open == null) return;
        box.Text = folder;
        // A CNF mods folder is made only once its runner is installed; before that the box just shows the path.
        if (onlyWhenInstalled && !CnfFilesPresentIn(Path.GetDirectoryName(folder) ?? ""))
        {
            open.IsEnabled = Directory.Exists(folder);
            return;
        }
        // Never created here: a mods folder that is not there yet stays missing until the runner makes it.
        open.IsEnabled = Directory.Exists(folder);
    }

    /// <summary>Refreshes the CNF mods boxes: Original, Community CNF-Larp, Larp-AMD and Gimzzy.</summary>
    private void RefreshCnfModsBoxes()
    {
        SetModsBox(CnfModsPathBox, CnfModsOpenButton, CnfModsPath, onlyWhenInstalled: true);
        SetModsBox(ModsCommunityPathBox, ModsCommunityOpenButton, CnfCommunityModsPath, onlyWhenInstalled: true);
        SetModsBox(ModsAmdPathBox, ModsAmdOpenButton, CnfAmdModsPath, onlyWhenInstalled: true);
        SetModsBox(ModsGimzzyPathBox, ModsGimzzyOpenButton, CnfGimzzyModsPath, onlyWhenInstalled: true);
    }

    private void CnfModsRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void CnfModsClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(CnfModsPath, "Original CNF", null);

    private void ModsCommunityOpen_Click(object sender, RoutedEventArgs e)
    {
        if (Directory.Exists(CnfCommunityModsPath)) OpenFolder(CnfCommunityModsPath);
    }

    private void ModsCommunityRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void ModsCommunityClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(CnfCommunityModsPath, "Larpcity (Community)", () => { _config.WorldSmithInstalled.Remove(WorldSmithKeyCommunity); _config.AchievementsInstalled.Remove("Community"); });

    private void ModsAmdOpen_Click(object sender, RoutedEventArgs e)
    {
        if (Directory.Exists(CnfAmdModsPath)) OpenFolder(CnfAmdModsPath);
    }

    private void ModsAmdRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void ModsAmdClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(CnfAmdModsPath, "Larp-AMD", () => { _config.WorldSmithInstalled.Remove(WorldSmithKeyAmd); _config.AchievementsInstalled.Remove("AMD"); });

    private void ModsGimzzyOpen_Click(object sender, RoutedEventArgs e)
    {
        if (Directory.Exists(CnfGimzzyModsPath)) OpenFolder(CnfGimzzyModsPath);
    }

    private void ModsGimzzyRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void ModsGimzzyClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(CnfGimzzyModsPath, "Gimzzy", null);

    private void ModsRefresh_Click(object sender, RoutedEventArgs e) => RefreshModsPage();

    private void ModsClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(_modsFolder, "Darner", () => { _config.WorldSmithInstalled.Remove(WorldSmithKeyDarner); });

    private void ModsVodkaOpen_Click(object sender, RoutedEventArgs e)
    {
        if (Directory.Exists(RunnerService.VodkaModsDirectory)) OpenFolder(RunnerService.VodkaModsDirectory);
    }

    private void ModsVodkaClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(RunnerService.VodkaModsDirectory, "Vodka", () => { _config.WorldSmithInstalled.Remove(WorldSmithKeyVodka); _config.AchievementsInstalled.Remove("Vodka"); });

    private void ModsVicClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(_vicModsFolder, "VIctory Based Runners", () => { _config.WorldSmithInstalled.Remove(WorldSmithKeyVictory); });

    // Check the live paths again after the dialog. A folder chosen for one runner can contain
    // another runner, a custom data location or even the game itself.
    private bool CanClearMods(string folder)
    {
        if (!IsEnabled || LauncherBusy)
        {
            LocBox.Show("Wait for the current operation or game to finish before deleting files.", "Mods",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return false;
        }
        if (!ProtectedStoragePath(folder) && DedicatedModsFolder(folder)) return true;
        LocBox.Show("This location cannot be removed by the launcher.\n\n" + folder, "Mods",
            MessageBoxButton.OK, MessageBoxImage.Warning);
        return false;
    }

    private bool DedicatedModsFolder(string folder)
    {
        var roots = new[] { VictoryHome(), VictoryBasedHome(), RunnerService.VodkaRootDirectory, CnfOriginalFolder,
            CnfCommunityFolder, CnfAmdFolder, CnfGimzzyFolder, MiniXsService.Dir };
        var installation = Paths.IsPortable && AtOrUnder(folder, Paths.DataHome) ? null : AppContext.BaseDirectory;
        var protectedPaths = new[] { _config.GameFolder, _config.GameExe, Paths.Root, installation, VodkaDataHome(),
            _config.NvidiaFolder, _config.ReVIctoryFolder, ReVIctoryLocalFolder, FoxHoundRoot,
            RunnerService.CustomCacheRoot, RunnerService.CustomRunnersRoot,
            Environment.GetEnvironmentVariable("VICTORY_DATA_DIR"), Environment.GetEnvironmentVariable("DARNER_DATA_DIR"),
            Environment.GetEnvironmentVariable("LARP_DATA_DIR"), Environment.GetEnvironmentVariable("LARP_MNK_BINDINGS") };
        return ModsFolder.IsDedicated(folder, roots, protectedPaths.Concat(
                _profiles.Where(p => !p.IsPageRunner).Select(RunnerService.SourceDir).Concat(LinkedFolders())));
    }

    private bool ConfirmClearMods(string folder, string runner)
    {
        var win = NewDialog("Mods", 520, 230);
        win.SizeToContent = SizeToContent.Height;
        var clear = new Button { Content = "Delete", Style = (Style)FindResource("QuietDangerButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), IsDefault = true, IsCancel = true };
        clear.Click += (_, _) => win.DialogResult = true;
        var path = Txt(folder, 12, "Text.Secondary");
        path.FlowDirection = FlowDirection.LeftToRight;
        win.Content = DialogLayout(new UIElement[] { Txt("Delete everything in the mods folder of " + runner + "?"),
            new ScrollViewer { Content = path, MaxHeight = 140, VerticalScrollBarVisibility = ScrollBarVisibility.Auto } }, clear, cancel);
        win.Loaded += (_, _) => cancel.Focus();
        return win.ShowDialog() == true;
    }

    /// <summary>Deletes everything inside one runner's mods folder (the folder itself stays).</summary>
    private void ClearModsFolder(string? folder, string runner, Action? alsoForget)
    {
        if (folder == null || !Directory.Exists(folder)) return;
        try
        {
            if (!CanClearMods(folder) || !ConfirmClearMods(folder, runner) || !CanClearMods(folder)) return;
            foreach (var entry in Directory.GetFileSystemEntries(folder))
            {
                if (Directory.Exists(entry)) Directory.Delete(entry, true);
                else File.Delete(entry);
            }
            alsoForget?.Invoke();
            _configService.Save(_config);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            LocBox.Show("Some files could not be deleted:\n" + ex.Message, "Mods", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        RefreshModsPage();
    }

    private void ModsOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_modsFolder != null && Directory.Exists(_modsFolder)) OpenFolder(_modsFolder);
    }

    // ---- Victory based runners: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves and %LOCALAPPDATA%\victory\mods ----

    private string? _vicSavesFolder;

    // Match LaunchService's precedence without evaluating unrelated options or reading file
    // placeholders just because the player opened Save. Null and an empty value are distinct.
    private string? VodkaOption(Models.RunnerProfile profile, string key)
    {
        if (_launchStore.Get(profile.Id)?.Env.TryGetValue(key, out var value) == true) return value;
        return _config.UseRecommended && SelectedGpu != "off"
            ? profile.PresetFor(SelectedGpu)?.Env.LastOrDefault(e =>
                key.Equals(e.Name, StringComparison.OrdinalIgnoreCase))?.Value
            : null;
    }

    private string? VodkaOptionPath(Models.RunnerProfile profile, string value, bool expand = true)
    {
        try
        {
            if (expand)
            {
                if (value.Contains("{file:", StringComparison.Ordinal)) return null;
                if (value.Contains("{gameFolder}", StringComparison.Ordinal) && string.IsNullOrEmpty(_config.GameFolder))
                    return null;
                value = LaunchOptionsService.ExpandValue(value, RunnerService.RunDir(profile),
                    _config.GameFolder, _config.GameExe, out var problem);
                if (problem != null) return null;
            }
            if (string.IsNullOrWhiteSpace(value) || LaunchOptionsService.CheckValue(value) != null) return null;
            var work = Path.GetDirectoryName(RunnerService.ExePath(profile))!;
            var folder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(value, work));
            return Path.GetDirectoryName(folder) == null ? null : folder;
        }
        catch (Exception e) when (e is IOException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    private string? VodkaDataHome(RunnerProfile? family = null)
    {
        // Match the data directory passed to this runner by LaunchService.
        var profile = family ?? _profiles.FirstOrDefault(IsVodkaOnly);
        var normal = Path.Combine(RunnerService.VodkaRootFor(profile), "data");
        if (profile == null) return normal;
        if (IsKovak(profile))
            return VodkaOption(profile, "KOVAK_DATA_DIR") is { Length: > 0 } kovakData ? VodkaOptionPath(profile, kovakData) : normal;
        var data = VodkaOption(profile, EnvPrefix(profile) + "DATA_DIR");
        if (data == null)
        {
            // RDNA always gets its own default, even in a non-portable installation.
            if (profile.Id == "vodka-rdna" || Paths.IsPortable || !string.IsNullOrWhiteSpace(RunnerService.VodkaRoot)) return normal;
            if (Environment.GetEnvironmentVariable("LARP_DATA_DIR") is { Length: > 0 } inherited)
                return VodkaOptionPath(profile, inherited, expand: false);
        }
        else if (data.Length > 0) return VodkaOptionPath(profile, data);

        // With LARP_DATA_DIR unset, Vodka prefers an existing data folder beside its exe
        // outside a source checkout (larp-core/src/config.rs) before using LocalAppData.
        var beside = VodkaOptionPath(profile, "data", expand: false);
        if (Directory.Exists(beside))
        {
            try
            {
                // Check each directory on the way up. A junction at data or any parent
                // can point into a checkout, or lead out of one.
                var dir = new DirectoryInfo(beside);
                while (dir != null)
                {
                    if ((dir.Attributes & FileAttributes.ReparsePoint) != 0
                        && dir.ResolveLinkTarget(true) is DirectoryInfo target)
                        dir = target;
                    if (File.Exists(Path.Combine(dir.FullName, ".larp-root"))) break;
                    dir = dir.Parent;
                }
                if (dir == null) return beside;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        var local = VodkaOption(profile, "LOCALAPPDATA");
        if (OperatingSystem.IsLinux() && local == null)
        {
            // Under Proton the game's %LOCALAPPDATA% is in the launcher's prefix. A portable launcher sets
            // LARP_DATA_DIR to the Vodka folder (LaunchService); saves already there are still found.
            var prefixData = Path.Combine(Paths.GameLocalAppData, "larp", "data");
            return Paths.IsPortable || (!Directory.Exists(prefixData) && Directory.Exists(normal)) ? normal : prefixData;
        }
        var home = local == null ? Environment.GetEnvironmentVariable("LOCALAPPDATA") : VodkaOptionPath(profile, local);
        return string.IsNullOrWhiteSpace(home) ? null : Path.Combine(home, "larp", "data");
    }

    private string? _vodkaSavesFolder;

    private void RefreshVodkaSavePage()
    {
        if (SaveVodkaPathBox == null) return;
        var data = VodkaDataHome();
        _vodkaSavesFolder = FindSavesFolderIn(data);
        SaveVodkaOpenButton.IsEnabled = _vodkaSavesFolder != null;
        if (data == null)
        {
            SaveVodkaPathBox.Text = "LARP_DATA_DIR";
            SaveVodkaInfoText.Text = "Check the Vodka data folder in Launch Options before managing saves.";
            SaveVodkaInfoText.Visibility = Visibility.Visible;
            return;
        }
        if (_vodkaSavesFolder == null)
        {
            SaveVodkaPathBox.Text = Path.Combine(data, "<TITLE_ID>", "saves");
            SaveVodkaInfoText.Text = "Not found yet. Start Vodka once so its data\\TITLE_ID\\saves folder is created, then press Refresh.";
            SaveVodkaInfoText.Visibility = Visibility.Visible;
            return;
        }
        SaveVodkaPathBox.Text = _vodkaSavesFolder;
        SaveVodkaInfoText.Visibility = Visibility.Collapsed;
    }

    private void SaveVodkaRefresh_Click(object sender, RoutedEventArgs e) => RefreshVodkaSavePage();

    private void SaveVodkaOpen_Click(object sender, RoutedEventArgs e)
    {
        RefreshVodkaSavePage();
        if (_vodkaSavesFolder != null && Directory.Exists(_vodkaSavesFolder)) OpenFolder(_vodkaSavesFolder);
        else LocBox.Show("The save folder is gone. Start Vodka once, then press Refresh.", "Open save folder", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void RefreshVictorySavePage()
    {
        if (SaveVicPathBox == null) return;
        var data = Path.Combine(VictoryBasedHome(), "data");
        _vicSavesFolder = FindSavesFolderIn(data);
        SaveVicOpenButton.IsEnabled = _vicSavesFolder != null;
        if (_vicSavesFolder == null)
        {
            SaveVicPathBox.Text = Path.Combine(data, "<TITLE_ID>", "saves");
            SaveVicInfoText.Text = "No save folder yet. Run a Victory-based runner once; the folder is created automatically.";
            SaveVicInfoText.Visibility = Visibility.Visible;
            return;
        }
        SaveVicPathBox.Text = _vicSavesFolder;
        SaveVicInfoText.Visibility = Visibility.Collapsed;
    }

    private void SaveVicRefresh_Click(object sender, RoutedEventArgs e) => RefreshVictorySavePage();

    private void SaveVicOpen_Click(object sender, RoutedEventArgs e)
    {
        RefreshVictorySavePage();
        if (_vicSavesFolder != null && Directory.Exists(_vicSavesFolder)) OpenFolder(_vicSavesFolder);
        else LocBox.Show("The save folder is gone. Start a Victory based runner once, then press Refresh.", "Open save folder", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private string? _vicModsFolder;

    private void RefreshVictoryModsPage()
    {
        if (ModsVicPathBox == null) return;
        _vicModsFolder = Path.Combine(VictoryBasedHome(), "mods");
        // Never created here: the folder appears only when the runner makes it (or on install).
        ModsVicPathBox.Text = _vicModsFolder;
        ModsVicOpenButton.IsEnabled = Directory.Exists(_vicModsFolder);
        RefreshBogdyModsPage();
    }

    /// <summary>VIctory - Bogdy's row: its mods folder, Add mod enabled once the package is installed.</summary>
    private void RefreshBogdyModsPage()
    {
        if (ModsBogdyPathBox == null) return;
        var folder = Path.Combine(BogdyPackage.Root, "mods");
        ModsBogdyPathBox.Text = folder;
        ModsBogdyOpenButton.IsEnabled = Directory.Exists(folder);
        ModsBogdyAddButton.IsEnabled = BogdyPackage.InstalledTag != null && File.Exists(BogdyPackage.ExePath);
    }

    private void ModsBogdyOpen_Click(object sender, RoutedEventArgs e)
    {
        var folder = Path.Combine(BogdyPackage.Root, "mods");
        if (Directory.Exists(folder)) OpenFolder(folder);
    }

    private void ModsVicRefresh_Click(object sender, RoutedEventArgs e) => RefreshVictoryModsPage();

    private void ModsVicOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_vicModsFolder != null && Directory.Exists(_vicModsFolder)) OpenFolder(_vicModsFolder);
    }
}
