// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Save and Mods pages (Darner, and the Victory based runners): they only show a folder and open it. Nothing is changed.
public partial class MainWindow
{
    private const int MaxListedFiles = 500;

    /// <summary>The runner's home folder: VICTORY_HOME if set, else %LOCALAPPDATA%\victory.</summary>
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
    private static string? FindSavesFolderIn(string data)
    {
        try
        {
            if (!Directory.Exists(data)) return null;
            return Directory.EnumerateDirectories(data)
                .Select(d => Path.Combine(d, "saves"))
                .Where(Directory.Exists)
                .OrderByDescending(Directory.GetLastWriteTimeUtc)
                .FirstOrDefault();
        }
        catch { return null; }
    }

    private static string? FindSavesFolder()
    {
        var dataOverride = Environment.GetEnvironmentVariable("VICTORY_DATA_DIR");
        return FindSavesFolderIn(string.IsNullOrWhiteSpace(dataOverride) ? Path.Combine(VictoryHome(), "data") : dataOverride);
    }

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
        _savesFolder = FindSavesFolder();
        SaveOpenButton.IsEnabled = _savesFolder != null;
        if (_savesFolder == null)
        {
            SavePathBox.Text = Path.Combine(VictoryHome(), "data", "<TITLE_ID>", "saves");
            SaveInfoText.Text = "No save folder yet. Install the Darner runner and run the game once; the folder is created automatically.";
            SaveInfoText.Visibility = Visibility.Visible;
            return;
        }
        SavePathBox.Text = _savesFolder;
        SaveInfoText.Visibility = Visibility.Collapsed;
    }

    private void SaveRefresh_Click(object sender, RoutedEventArgs e) => RefreshSavePage();

    private void SaveOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_savesFolder != null && Directory.Exists(_savesFolder)) OpenFolder(_savesFolder);
    }

    private string? _modsFolder;

    private void RefreshModsPage()
    {
        if (ModsPathBox == null) return;
        RefreshWorldSmithPanel();
        _modsFolder = Path.Combine(VictoryHome(), "mods");
        try { Directory.CreateDirectory(_modsFolder); }
        catch (Exception)
        {
            ModsOpenButton.IsEnabled = false;
            ModsPathBox.Text = _modsFolder;
        }
        if (Directory.Exists(_modsFolder))
        {
            ModsOpenButton.IsEnabled = true;
            ModsPathBox.Text = _modsFolder;
        }
        RefreshVictoryModsPage();
        RefreshCnfModsBoxes();
    }

    private static string CnfCommunityModsPath => Path.Combine(CnfCommunityFolder, "mods");
    private static string CnfAmdModsPath => Path.Combine(CnfAmdFolder, "mods");

    /// <summary>Shows one mods folder in its box and creates it when missing. Open is disabled if that fails.</summary>
    private static void SetModsBox(TextBox? box, Button? open, string folder)
    {
        if (box == null || open == null) return;
        box.Text = folder;
        try
        {
            Directory.CreateDirectory(folder);
            open.IsEnabled = true;
        }
        catch (Exception)
        {
            open.IsEnabled = false;
        }
    }

    /// <summary>Refreshes the CNF mods boxes: Original, Community CNF-Larp and Larp-AMD.</summary>
    private void RefreshCnfModsBoxes()
    {
        SetModsBox(CnfModsPathBox, CnfModsOpenButton, CnfModsPath);
        SetModsBox(ModsCommunityPathBox, ModsCommunityOpenButton, CnfCommunityModsPath);
        SetModsBox(ModsAmdPathBox, ModsAmdOpenButton, CnfAmdModsPath);
    }

    private void CnfModsRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void CnfModsClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(CnfModsPath, "Original CNF", null);

    private void ModsCommunityOpen_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(CnfCommunityModsPath);
        OpenFolder(CnfCommunityModsPath);
    }

    private void ModsCommunityRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void ModsCommunityClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(CnfCommunityModsPath, "Larpcity (Community)", () => _config.WorldSmithInstalled.Remove(WorldSmithKeyCommunity));

    private void ModsAmdOpen_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(CnfAmdModsPath);
        OpenFolder(CnfAmdModsPath);
    }

    private void ModsAmdRefresh_Click(object sender, RoutedEventArgs e) => RefreshCnfModsBoxes();

    private void ModsAmdClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(CnfAmdModsPath, "Larp-AMD", () => _config.WorldSmithInstalled.Remove(WorldSmithKeyAmd));

    private void ModsRefresh_Click(object sender, RoutedEventArgs e) => RefreshModsPage();

    private void ModsClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(_modsFolder, "Darner", () => _config.WorldSmithInstalled.Remove(WorldSmithKeyDarner));

    private void ModsVicClear_Click(object sender, RoutedEventArgs e) =>
        ClearModsFolder(_vicModsFolder, "VIctory Based Runners", () => _config.WorldSmithInstalled.Remove(WorldSmithKeyVictory));

    /// <summary>Deletes everything inside one runner's mods folder (the folder itself stays).</summary>
    private void ClearModsFolder(string? folder, string runner, Action? alsoForget)
    {
        if (folder == null || !Directory.Exists(folder)) return;
        if (LocBox.Show("Delete everything in the mods folder of " + runner + "?\n\n" + folder,
                "Mods", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var entry in Directory.EnumerateFileSystemEntries(folder))
        {
            try
            {
                if (Directory.Exists(entry)) Directory.Delete(entry, true);
                else File.Delete(entry);
            }
            catch (Exception ex) { errors.Add(Path.GetFileName(entry) + ": " + ex.Message); }
        }
        alsoForget?.Invoke();
        _configService.Save(_config);
        RefreshModsPage();
        if (errors.Count > 0)
            LocBox.Show("Some files could not be deleted:\n" + string.Join("\n", errors), "Mods", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private void ModsOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_modsFolder != null && Directory.Exists(_modsFolder)) OpenFolder(_modsFolder);
    }

    // ---- Victory based runners: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves and %LOCALAPPDATA%\victory\mods ----

    private string? _vicSavesFolder;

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
        if (_vicSavesFolder != null && Directory.Exists(_vicSavesFolder)) OpenFolder(_vicSavesFolder);
    }

    private string? _vicModsFolder;

    private void RefreshVictoryModsPage()
    {
        if (ModsVicPathBox == null) return;
        _vicModsFolder = Path.Combine(VictoryBasedHome(), "mods");
        try { Directory.CreateDirectory(_vicModsFolder); }
        catch (Exception ex)
        {
            ModsVicOpenButton.IsEnabled = false;
            ModsVicPathBox.Text = _vicModsFolder;
            return;
        }
        ModsVicOpenButton.IsEnabled = true;
        ModsVicPathBox.Text = _vicModsFolder;
    }

    private void ModsVicRefresh_Click(object sender, RoutedEventArgs e) => RefreshVictoryModsPage();

    private void ModsVicOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_vicModsFolder != null && Directory.Exists(_vicModsFolder)) OpenFolder(_vicModsFolder);
    }
}
