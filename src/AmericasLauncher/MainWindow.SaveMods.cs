// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Windows;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Save and Mods pages: they only show a folder of the Darner runner (darner.exe) and open it. Nothing is changed.
public partial class MainWindow
{
    private const int MaxListedFiles = 500;

    /// <summary>The runner's home folder: VICTORY_HOME if set, else %LOCALAPPDATA%\victory.</summary>
    private static string VictoryHome()
    {
        var overrideHome = Environment.GetEnvironmentVariable("VICTORY_HOME");
        if (!string.IsNullOrWhiteSpace(overrideHome)) return overrideHome;
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "darner");
    }

    /// <summary>
    /// The saves folder: data\&lt;TITLE_ID&gt;\saves. The title ID differs per computer and there is normally just one,
    /// so the launcher looks for it (the newest one that has a saves folder).
    /// </summary>
    private static string? FindSavesFolder()
    {
        try
        {
            var dataOverride = Environment.GetEnvironmentVariable("VICTORY_DATA_DIR");
            var data = string.IsNullOrWhiteSpace(dataOverride) ? Path.Combine(VictoryHome(), "data") : dataOverride;
            if (!Directory.Exists(data)) return null;
            return Directory.EnumerateDirectories(data)
                .Select(d => Path.Combine(d, "saves"))
                .Where(Directory.Exists)
                .OrderByDescending(Directory.GetLastWriteTimeUtc)
                .FirstOrDefault();
        }
        catch { return null; }
    }

    private static string FileListText(string root, out int count, bool filesOnly)
    {
        var names = new List<string>();
        count = 0;
        try
        {
            foreach (var entry in Directory.EnumerateFileSystemEntries(root, "*", SearchOption.AllDirectories))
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
        try { Process.Start(new ProcessStartInfo("explorer.exe", $"\"{path}\"") { UseShellExecute = true }); }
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
        _modsFolder = Path.Combine(VictoryHome(), "mods");
        try { Directory.CreateDirectory(_modsFolder); }
        catch (Exception ex)
        {
            ModsOpenButton.IsEnabled = false;
            ModsPathBox.Text = _modsFolder;
            ModsInfoText.Text = "The mods folder could not be created: " + ex.Message;
            ModsListBox.Text = "";
            return;
        }
        ModsOpenButton.IsEnabled = true;
        ModsPathBox.Text = _modsFolder;
        var text = FileListText(_modsFolder, out var count, filesOnly: false);
        ModsInfoText.Text = count == 0 ? "No mods are installed." : $"Installed in the mods folder: {count}";
        ModsListBox.Text = count == 0 ? "No mods are installed." : text;
    }

    private void ModsRefresh_Click(object sender, RoutedEventArgs e) => RefreshModsPage();

    private void ModsOpen_Click(object sender, RoutedEventArgs e)
    {
        if (_modsFolder != null && Directory.Exists(_modsFolder)) OpenFolder(_modsFolder);
    }
}
