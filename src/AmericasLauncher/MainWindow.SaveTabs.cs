// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif

namespace AmericasLauncher;

// The Save page: its three tabs and the search box of the library.
public partial class MainWindow
{
    private void SaveTab_Checked(object sender, RoutedEventArgs e)
    {
        if (SaveLibraryPanel == null || SaveBackupView == null || SaveFoldersPanel == null) return;   // still loading
        SaveLibraryPanel.Visibility = SaveLibraryTab.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        SaveBackupView.Visibility = SaveBackupsTab.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        SaveFoldersPanel.Visibility = SaveFoldersTab.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (SaveBackupsTab.IsChecked == true) _ = RefreshSaveBackupPageAsync();
        if (SaveBackupsTab.IsChecked == true) RefreshSharedSaveFolder();   // the shared saves switch lives on this tab too
        if (Services.Localizer.Translating) Services.Localizer.ApplyAll();
    }

    private void SaveSearch_Changed(object sender, TextChangedEventArgs e) => FilterSaves();

    private List<AutoSaveItem> _autoSaveItems = new();

    /// <summary>Shows only the saves whose name holds what was typed.</summary>
    private void FilterSaves()
    {
        if (SaveSearchBox == null || AutoSaveListBox == null) return;
        var text = SaveSearchBox.Text.Trim();
#if AVALONIA
        AutoSaveListBox.ItemsSource = text.Length == 0
            ? _autoSaveItems
            : _autoSaveItems.Where(save => save.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase)).ToList();
#else
        AutoSaveListBox.Items.Filter = text.Length == 0
            ? null
            : item => item is AutoSaveItem save && save.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase);
#endif
    }
}
