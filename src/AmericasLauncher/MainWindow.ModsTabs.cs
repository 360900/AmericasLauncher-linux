// SPDX-License-Identifier: GPL-2.0-only
using System.Windows;

namespace AmericasLauncher;

// The Mods page: its two tabs, and the list of mods beside the one that is shown.
public partial class MainWindow
{
    private void ModsTab_Checked(object sender, RoutedEventArgs e)
    {
        if (ModsInstallerPanel == null || ModsFoldersPanel == null) return;   // still loading
        ModsInstallerPanel.Visibility = ModsInstallerTab.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ModsFoldersPanel.Visibility = ModsFoldersTab.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (Services.Localizer.Translating) Services.Localizer.ApplyAll();
    }

    private void ModPick_Checked(object sender, RoutedEventArgs e)
    {
        if (ModDetailKerosene == null) return;   // still loading
        (FrameworkElement Pick, FrameworkElement Detail)[] mods =
        [
            (ModPickWorldSmith, ModDetailWorldSmith), (ModPickTrueKeys, ModDetailTrueKeys), (ModPickMenyoo, ModDetailMenyoo),
            (ModPickRadio, ModDetailRadio), (ModPickModmee, ModDetailModmee), (ModPickAchievements, ModDetailAchievements), (ModPickKerosene, ModDetailKerosene),
            (ModPickVarIable, ModDetailVarIable), (ModPickSixm, ModDetailSixm), (ModPickLeonida, ModDetailLeonida),
        ];
        foreach (var (pick, detail) in mods)
            detail.Visibility = ReferenceEquals(pick, sender) ? Visibility.Visible : Visibility.Collapsed;
        if (Services.Localizer.Translating) Services.Localizer.ApplyAll();
    }
}
