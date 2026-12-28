// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows.Controls;
#endif
using System.Diagnostics;
using System.IO;
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Models;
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
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "darner");
    }

    /// <summary>The Victory based runners' home: %LOCALAPPDATA%\victory (their saves and mods live here).</summary>
    private static string VictoryBasedHome() =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "victory");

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

    private string? DarnerDataHome() => DarnerFolders.Read(_config.DarnerFolder).Data;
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
        try
        {
#if AVALONIA
            var psi = new ProcessStartInfo("xdg-open") { UseShellExecute = false };
            psi.ArgumentList.Add(path);
            Process.Start(psi);
#else
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{path}\"") { UseShellExecute = true });
#endif
        }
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
        RefreshViceXPanel();
        RefreshX3GpsPanel();
        RefreshExitGamePanel();
        RefreshAchievementsPanel();
        RefreshRadioPanel();
        RefreshModmeeState();
        RefreshVarIableState();
        RefreshVimpState();
        RefreshTrueKeysPanel();
        RefreshPandaMartPanel();
        RefreshJfPanel();
        RefreshSkipInputsPanel();
        RefreshVisePanel();
        RefreshOberDriverPanel();
        RefreshAuxViPanel();
        RefreshNewModPanels();
        RefreshHeroPanel();
        RefreshZbgcPanels();
        RefreshViseFilePanels();
        RefreshLivingPanel();
        RefreshCarswapPanels();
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
        SetModsBox(ModsLmbPathBox, ModsLmbOpenButton, LmbModsPath, onlyWhenInstalled: true);
        SetModsBox(ModsAmdPathBox, ModsAmdOpenButton, CnfAmdModsPath, onlyWhenInstalled: true);
        SetModsBox(ModsGimzzyPathBox, ModsGimzzyOpenButton, CnfGimzzyModsPath, onlyWhenInstalled: true);
    }

    private void CnfModsRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void CnfModsClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(CnfModsPath, BuiltInRunners.CnfOriginal.Title, null);

    private void ModsCommunityOpen_Click(object sender, RoutedEventArgs e)
    {
        if (Directory.Exists(CnfCommunityModsPath)) OpenFolder(CnfCommunityModsPath);
    }

    private void ModsCommunityRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void ModsCommunityClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(CnfCommunityModsPath, BuiltInRunners.CnfCommunity.Title, () => { _config.WorldSmithInstalled.Remove(RunnerIds.CnfCommunity); _config.AchievementsInstalled.Remove(RunnerIds.CnfCommunity); });

    private void ModsLmbOpen_Click(object sender, RoutedEventArgs e)
    {
        if (Directory.Exists(LmbModsPath)) OpenFolder(LmbModsPath);
    }

    private void ModsLmbRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void ModsLmbClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(LmbModsPath, BuiltInRunners.Lmb.Title, () => { _config.WorldSmithInstalled.Remove(RunnerIds.Lmb); _config.AchievementsInstalled.Remove(RunnerIds.Lmb); });

    private void ModsAmdOpen_Click(object sender, RoutedEventArgs e)
    {
        if (Directory.Exists(CnfAmdModsPath)) OpenFolder(CnfAmdModsPath);
    }

    private void ModsAmdRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void ModsAmdClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(CnfAmdModsPath, BuiltInRunners.CnfAmd.Title, () => { _config.WorldSmithInstalled.Remove(RunnerIds.CnfAmd); _config.AchievementsInstalled.Remove(RunnerIds.CnfAmd); });

    private void ModsGimzzyOpen_Click(object sender, RoutedEventArgs e)
    {
        if (Directory.Exists(CnfGimzzyModsPath)) OpenFolder(CnfGimzzyModsPath);
    }

    private void ModsGimzzyRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void ModsGimzzyClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(CnfGimzzyModsPath, BuiltInRunners.CnfGimzzy.Title, null);

    private void ModsRefresh_Click(object sender, RoutedEventArgs e) => RefreshModsPage();

    private void ModsClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(_modsFolder, BuiltInRunners.Darner.Title, () => { _config.WorldSmithInstalled.Remove(RunnerIds.Darner); });

    private void ModsVodkaOpen_Click(object sender, RoutedEventArgs e)
    {
        if (Directory.Exists(RunnerService.VodkaModsDirectory)) OpenFolder(RunnerService.VodkaModsDirectory);
    }

    private void ModsVodkaClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(RunnerService.VodkaModsDirectory, BuiltInRunners.Vodka.Title, () => { _config.WorldSmithInstalled.Remove(RunnerIds.Vodka); _config.AchievementsInstalled.Remove(RunnerIds.Vodka); });

    private void ModsVicClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(_vicModsFolder, "VIctory Based Runners", () => { _config.WorldSmithInstalled.Remove("victory"); });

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
        if (!_storage.Protects(folder) && DedicatedModsFolder(folder)) return true;
        LocBox.Show("This location cannot be removed by the launcher.\n\n" + folder, "Mods",
            MessageBoxButton.OK, MessageBoxImage.Warning);
        return false;
    }

    private bool DedicatedModsFolder(string folder)
    {
        var roots = new[] { VictoryHome(), VictoryBasedHome(), RunnerService.VodkaRootDirectory, CnfOriginalFolder,
            CnfCommunityFolder, LmbService.Root, CnfAmdFolder, CnfGimzzyFolder, MiniXsService.Dir };
        var installation = Paths.IsPortable && AtOrUnder(folder, Paths.DataHome) ? null : AppContext.BaseDirectory;
        var protectedPaths = new[] { _config.GameFolder, _config.GameExe, Paths.Root, installation, VodkaDataHome(), RedirectedVodkaRoot(RuntimeVodkaProfile()),
            _config.DarnerFolder, _config.ReVIctoryFolder, ReVIctoryLocalFolder, FoxHoundRoot,
            RunnerService.CustomCacheRoot, RunnerService.CustomRunnersRoot,
            Environment.GetEnvironmentVariable("VICTORY_DATA_DIR"), Environment.GetEnvironmentVariable("DARNER_DATA_DIR"),
            Environment.GetEnvironmentVariable("LARP_DATA_DIR"), Environment.GetEnvironmentVariable("LARP_MNK_BINDINGS") };
        return ModsFolder.IsDedicated(folder, roots, protectedPaths.Concat(
                _runnerRegistry.ProfilesWithSourceFolders.Select(RunnerService.SourceDir).Concat(StoragePaths.ProtectedFolders())));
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
        var profile = family ?? RuntimeVodkaProfile();
        var normal = RunnerService.VodkaDataRootFor(profile);
        if (profile == null) return normal;
        if (IsKovak(profile))
            return VodkaOption(profile, "KOVAK_DATA_DIR") is { Length: > 0 } kovakData ? VodkaOptionPath(profile, kovakData) : normal;
        var data = VodkaOption(profile, EnvPrefix(profile) + "DATA_DIR");
        if (data == null)
        {
            // RDNA always gets its own default, even in a non-portable installation.
            if (profile.Id is RunnerIds.VodkaRdna or RunnerIds.VodkaContinued || Paths.IsPortable || !string.IsNullOrWhiteSpace(RunnerService.VodkaRoot)) return normal;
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
        var home = local == null ? Environment.GetEnvironmentVariable("LOCALAPPDATA") : VodkaOptionPath(profile, local);
        return string.IsNullOrWhiteSpace(home) ? null : Path.Combine(home, "larp", "data");
    }

    private string? GuardedVodkaRoot(RunnerProfile profile) =>
        profile?.Definition.Id == RunnerIds.Vodka && !Paths.IsPortable && string.IsNullOrWhiteSpace(RunnerService.VodkaRoot)
            && VodkaOption(profile, "LARP_DATA_DIR") == null
            ? RunnerService.VodkaDataRootFor(profile) : null;

    private string? RedirectedVodkaRoot(RunnerProfile? profile)
    {
        if (profile?.Definition.Id != RunnerIds.Vodka) return null;
        return VodkaDefaultSaves.RedirectedRoot(Paths.IsPortable, RunnerService.VodkaRoot,
            VodkaOption(profile!, "LARP_DATA_DIR"), RunnerService.VodkaDataRootFor(profile),
            () => VodkaDataHome(profile));
    }

    private string? VodkaSavesFolder(bool forWrite = false)
    {
        if (VodkaReleaseSwap.IsPending(RunnerService.VodkaReleaseDir)) return null;
        if (RedirectedVodkaRoot(RuntimeVodkaProfile()) is not { } root)
            return FindSavesFolderIn(VodkaDataHome());
        if (VodkaDefaultSaves.TitleFolder(root, _config.GameExe) is not { } title) return null;
        var saves = Path.Combine(title, "saves");
        return Directory.Exists(saves) && (!forWrite || VodkaDefaultSaves.CanWrite(saves, directory: true)) ? saves : null;
    }

    private string? VodkaSettingsFile(RunnerProfile? profile, bool pending = false)
    {
        if ((profile == null || profile.Definition.Id == RunnerIds.Vodka) && VodkaReleaseSwap.IsPending(RunnerService.VodkaReleaseDir)) return null;
        profile ??= RuntimeVodkaProfile();
        if (RedirectedVodkaRoot(profile) is not { } root)
            return VodkaDataHome(profile) is { } data ? Path.Combine(data, "7952987A", "settings.ini") : null;
        if (VodkaDefaultSaves.TitleFolder(root, _config.GameExe) is not { } title) return null;
        var path = Path.Combine(title, "settings.ini");
        return (pending ? VodkaDefaultSaves.CanWaitForSettings(path) : VodkaDefaultSaves.CanWrite(path, directory: false)) ? path : null;
    }

    private string? _vodkaSavesFolder;

    private void RefreshVodkaSavePage()
    {
        if (SaveVodkaPathBox == null) return;
        var data = RedirectedVodkaRoot(RuntimeVodkaProfile()) ?? VodkaDataHome();
        _vodkaSavesFolder = VodkaSavesFolder();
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

    private string? _lmbSavesFolder;

    /// <summary>LMB keeps its data in %LOCALAPPDATA%\larp-more-better\data\7952987A\saves (the title folder is found as for the others).</summary>
    private static string LmbDataHome() => Path.Combine(LmbService.Root, "data");

    private void RefreshLmbSavePage()
    {
        if (SaveLmbPathBox == null) return;
        var data = LmbDataHome();
        _lmbSavesFolder = FindSavesFolderIn(data);
        SaveLmbOpenButton.IsEnabled = _lmbSavesFolder != null;
        if (_lmbSavesFolder == null)
        {
            SaveLmbPathBox.Text = Path.Combine(data, "<TITLE_ID>", "saves");
            SaveLmbInfoText.Text = "Not found yet. Run Configure and start the game once so its data\\TITLE_ID\\saves folder is created, then press Refresh.";
            SaveLmbInfoText.Visibility = Visibility.Visible;
            return;
        }
        SaveLmbPathBox.Text = _lmbSavesFolder;
        SaveLmbInfoText.Visibility = Visibility.Collapsed;
    }

    private void SaveLmbRefresh_Click(object sender, RoutedEventArgs e) => RefreshLmbSavePage();

    private void SaveLmbOpen_Click(object sender, RoutedEventArgs e)
    {
        RefreshLmbSavePage();
        if (_lmbSavesFolder != null && Directory.Exists(_lmbSavesFolder)) OpenFolder(_lmbSavesFolder);
        else LocBox.Show("The save folder is gone. Start the game once, then press Refresh.", "Open save folder", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private string? _bogdySavesFolder;
    private string? _rdnaSavesFolder;

    private void RefreshBogdySavePage()
    {
        if (SaveBogdyPathBox == null) return;
        var data = RunnerSaveSources().FirstOrDefault(s => s.SaveSourceId == RunnerIds.Bogdy)?.Hint ?? Path.Combine(BogdyPackage.Root, "data");
        _bogdySavesFolder = FindSavesFolderIn(data);
        SaveBogdyOpenButton.IsEnabled = _bogdySavesFolder != null;
        if (_bogdySavesFolder == null)
        {
            SaveBogdyPathBox.Text = Path.Combine(data, "<TITLE_ID>", "saves");
            SaveBogdyInfoText.Text = "No save folder yet. Start VIctory - Bogdy once; the folder is created automatically.";
            SaveBogdyInfoText.Visibility = Visibility.Visible;
            return;
        }
        SaveBogdyPathBox.Text = _bogdySavesFolder;
        SaveBogdyInfoText.Visibility = Visibility.Collapsed;
    }

    private void SaveBogdyRefresh_Click(object sender, RoutedEventArgs e) => RefreshBogdySavePage();

    private void SaveBogdyOpen_Click(object sender, RoutedEventArgs e)
    {
        RefreshBogdySavePage();
        if (_bogdySavesFolder != null && Directory.Exists(_bogdySavesFolder)) OpenFolder(_bogdySavesFolder);
        else LocBox.Show("The save folder is gone. Start VIctory - Bogdy once, then press Refresh.", "Open save folder", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void RefreshRdnaSavePage()
    {
        if (SaveRdnaPathBox == null) return;
        var data = RunnerSaveSources().FirstOrDefault(s => s.SaveSourceId == RunnerIds.VodkaRdna)?.Hint ?? FamilyDataFolder(RunnerIds.VodkaRdna);
        _rdnaSavesFolder = FindSavesFolderIn(data);
        SaveRdnaOpenButton.IsEnabled = _rdnaSavesFolder != null;
        if (_rdnaSavesFolder == null)
        {
            SaveRdnaPathBox.Text = Path.Combine(data, "<TITLE_ID>", "saves");
            SaveRdnaInfoText.Text = "No save folder yet. Start Vodka-RDNA once; the folder is created automatically.";
            SaveRdnaInfoText.Visibility = Visibility.Visible;
            return;
        }
        SaveRdnaPathBox.Text = _rdnaSavesFolder;
        SaveRdnaInfoText.Visibility = Visibility.Collapsed;
    }

    private void SaveRdnaRefresh_Click(object sender, RoutedEventArgs e) => RefreshRdnaSavePage();

    private void SaveRdnaOpen_Click(object sender, RoutedEventArgs e)
    {
        RefreshRdnaSavePage();
        if (_rdnaSavesFolder != null && Directory.Exists(_rdnaSavesFolder)) OpenFolder(_rdnaSavesFolder);
        else LocBox.Show("The save folder is gone. Start Vodka-RDNA once, then press Refresh.", "Open save folder", MessageBoxButton.OK, MessageBoxImage.Information);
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
