// SPDX-License-Identifier: GPL-2.0-only
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;
#if !AVALONIA
using Microsoft.Win32;
#endif

namespace AmericasLauncher;

// Export and Import of saves on this PC. A local save is a zip in the launcher's saves folder named
// saves.<name>.zip. It shows in the Auto Save list next to the GitHub saves, and Install takes it from there.
public partial class MainWindow
{
    private const string LocalSavePrefix = "saves.";
    private const string LocalSaveUrlPrefix = "file:";

    private static string LocalSavesRoot => Path.Combine(Paths.Root, "saves");

    /// <summary>The local saves as Auto Save list items. The name is the zip name without "saves." and ".zip".</summary>
    private List<(string Name, string Url)> LocalSaveItems()
    {
        var list = new List<(string Name, string Url)>();
        try
        {
            LocalSaveArchive.CheckLibrary(LocalSavesRoot);
            if (!Directory.Exists(LocalSavesRoot)) return list;
            foreach (var file in new DirectoryInfo(LocalSavesRoot).EnumerateFiles(LocalSavePrefix + "*.zip"))
            {
                if ((file.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                var stem = Path.GetFileNameWithoutExtension(file.Name);
                if (stem.Length <= LocalSavePrefix.Length) continue;
                list.Add((stem[LocalSavePrefix.Length..], new Uri(file.FullName).AbsoluteUri));
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AutoSaveInfoText.Text = "Could not read local saves: " + ex.Message;
        }
        return list;
    }

    private static string LocalSavePath(AutoSaveItem save) =>
        LocalSaveArchive.CheckedPath(LocalSavesRoot, save.Url, save.Archive);

    private void AutoSaveExportImport_Click(object sender, RoutedEventArgs e) => AutoSaveExportImportMenu.IsOpen = true;

    /// <summary>Only saves made on this PC (Export or Import) can be deleted. Saves from GitHub are never touched.</summary>
    private static bool IsLocalSave(AutoSaveItem save) => save.Url.StartsWith(LocalSaveUrlPrefix, StringComparison.OrdinalIgnoreCase);

    private bool ConfirmLocalSaveRemoval(string path)
    {
        var win = NewDialog("Auto Save", 520, 230);
        win.SizeToContent = SizeToContent.Height;
        var delete = new Button { Content = "Delete", Style = (Style)FindResource("QuietDangerButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), IsDefault = true, IsCancel = true };
        delete.Click += (_, _) => win.DialogResult = true;
        var location = Txt(path, 12, "Text.Secondary");
        location.FlowDirection = FlowDirection.LeftToRight;
        win.Content = DialogLayout(new UIElement[] { Txt("Delete this local save? This cannot be undone."),
            new ScrollViewer { Content = location, MaxHeight = 140, VerticalScrollBarVisibility = ScrollBarVisibility.Auto } },
            delete, cancel);
        win.Loaded += (_, _) => cancel.Focus();
        return win.ShowDialog() == true;
    }

    private void AutoSaveDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_autoSaveBusy) return;
        if (AutoSaveListBox.SelectedItem is not AutoSaveItem save || !IsLocalSave(save))
        {
            LocBox.Show("Only local saves can be deleted. Saves from GitHub are not affected.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            var path = LocalSavePath(save);
            if (!ConfirmLocalSaveRemoval(path) || _autoSaveBusy) return;
            LocalSaveArchive.Delete(LocalSavesRoot, save.Url, save.Archive);
        }
        catch (Exception ex)
        {
            RebuildAutoSaveList();
            AutoSaveInfoText.Text = string.Format(Localizer.T("Could not delete the save: {0}"), ex.Message);
            return;
        }

        AutoSaveInfoText.Text = string.Format(Localizer.T("Deleted {0}."), save.Name);
        RebuildAutoSaveList();
    }

    /// <summary>Export: pick a runner that is installed and has a saves folder, then zip that folder into the local saves.</summary>
    private async void AutoSaveExport_Click(object sender, RoutedEventArgs e)
    {
        AutoSaveExportImportMenu.IsOpen = false;
        if (!CanModifyAutoSaves("Export Save")) return;
        var sourceIds = AutoSaveSourceIds.Where(id => AutoSaveSavesFolder(id) is { } s && Directory.Exists(s)).ToList();
        if (sourceIds.Count == 0)
        {
            LocBox.Show("No installed runner has a saves folder yet.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        string? chosen = null;
        // Height follows the number of runners: every button is listed, nothing is cut off.
        var win = NewDialog("Export Save", 420, double.NaN);
        win.SizeToContent = SizeToContent.Height;
        var stack = new StackPanel();
        stack.Children.Add(Txt("Choose the runner whose save you want to export."));
        foreach (var id in sourceIds)
        {
            var button = new Button
            {
                Content = SaveSourceLabel(id),
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6)
            };
            button.Click += (_, _) => { chosen = id; win.Close(); };
            stack.Children.Add(button);
        }
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new UIElement[] { stack }, cancel);
        win.ShowDialog();
        if (chosen == null || !CanModifyAutoSaves("Export Save")) return;

        var saves = AutoSaveSavesFolder(chosen);
        if (saves == null || !Directory.Exists(saves))
        {
            LocBox.Show("That runner no longer has a saves folder.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var origin = SaveJunction.PointsTo(saves, _sharedSaves.Folder) ? "Shared saves" : SaveSourceLabel(chosen);
        var stem = origin + "." + DateTime.Now.ToString("dd.MM.yyyy-HH.mm");
        var zipPath = Path.Combine(LocalSavesRoot, LocalSavePrefix + stem + ".zip");
        for (var n = 2; File.Exists(zipPath); n++)
            zipPath = Path.Combine(LocalSavesRoot, LocalSavePrefix + stem + "-" + n + ".zip");

        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        try
        {
            await Task.Run(() =>
            {
                LocalSaveArchive.CheckLibrary(LocalSavesRoot);
                Directory.CreateDirectory(LocalSavesRoot);
                WriteSaveZip(saves, zipPath);
            });
            AutoSaveInfoText.Text = string.Format(Localizer.T("Exported {0}."), Path.GetFileNameWithoutExtension(zipPath)[LocalSavePrefix.Length..]);
        }
        catch (Exception ex)
        {
            LocBox.Show(string.Format(Localizer.T("Export failed: {0}"), ex.Message), "Auto Save", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            RebuildAutoSaveList();
        }
    }

    /// <summary>Import: warns, asks for the saves folder itself, asks for a name, then stores it as a local save.</summary>
    private async void AutoSaveImport_Click(object sender, RoutedEventArgs e)
    {
        AutoSaveExportImportMenu.IsOpen = false;
        if (!CanModifyAutoSaves("Import Save")) return;

        var proceed = false;
        var choose = new Button { Content = "Choose folder", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog("Import Save", 460, 190);
        choose.Click += (_, _) => { proceed = true; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself.", 13, "Status.Attention")
        }, choose, cancel);
        win.ShowDialog();
        if (!proceed) return;

        var dlg = new OpenFolderDialog { Title = "Choose the saves folder" };
        if (dlg.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dlg.FolderName)) return;
        var folder = dlg.FolderName.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        if (!string.Equals(Path.GetFileName(folder), "saves", StringComparison.OrdinalIgnoreCase))
        {
            LocBox.Show("The folder must be named \"saves\". Choose the saves folder itself.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var name = AskText("Name this save", "Give the save a name:", "")?.Trim();
        if (string.IsNullOrEmpty(name)) return;
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            LocBox.Show("The name contains characters that are not allowed in a file name.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var zipPath = Path.Combine(LocalSavesRoot, LocalSavePrefix + name + ".zip");
        if (File.Exists(zipPath))
        {
            LocBox.Show("A save with this name already exists.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!CanModifyAutoSaves("Import Save")) return;

        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        try
        {
            await Task.Run(() =>
            {
                LocalSaveArchive.CheckLibrary(LocalSavesRoot);
                Directory.CreateDirectory(LocalSavesRoot);
                WriteSaveZip(folder, zipPath);
            });
            AutoSaveInfoText.Text = string.Format(Localizer.T("Imported {0}."), name);
        }
        catch (Exception ex)
        {
            LocBox.Show(string.Format(Localizer.T("Import failed: {0}"), ex.Message), "Auto Save", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            RebuildAutoSaveList();
        }
    }

    /// <summary>Writes the files of a saves folder into a zip with a "saves/" top folder, the layout the GitHub saves use.</summary>
    private static void WriteSaveZip(string saves, string zipPath)
    {
        var files = Directory.EnumerateFiles(saves, "*", SearchOption.AllDirectories).ToList();
        if (files.Count == 0) throw new InvalidDataException("The saves folder is empty.");
        var temp = zipPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var zip = ZipFile.Open(temp, ZipArchiveMode.Create))
            {
                foreach (var file in files)
                {
                    var relative = Path.GetRelativePath(saves, file).Replace(Path.DirectorySeparatorChar, '/');
                    zip.CreateEntryFromFile(file, "saves/" + relative, CompressionLevel.Optimal);
                }
            }
            LocalSaveArchive.CheckLibrary(LocalSavesRoot);
            File.Move(temp, zipPath);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
