// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
#endif

namespace AmericasLauncher;

// The Mods page: its tabs (Mods, Folders, and Servers once VI:MP is installed), and the list of mods beside the one that is shown.
public partial class MainWindow
{
    private void ModsTab_Checked(object sender, RoutedEventArgs e)
    {
#if AVALONIA
        if (sender is not RadioButton { IsChecked: true } b) return;
        Dispatcher.UIThread.Post(() =>
        {
            if (b.IsChecked != true) return;
            ApplyModsTab(b);
        }, DispatcherPriority.Send);
    }

    private void ApplyModsTab(object sender)
    {
#endif
        if (ModsInstallerPanel == null || ModsFoldersPanel == null || ModsServersPanel == null) return;   // still loading
        ModsInstallerPanel.Visibility = ModsInstallerTab.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ModsFoldersPanel.Visibility = ModsFoldersTab.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ModsServersPanel.Visibility = ModsServersTab.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        if (ModsServersTab.IsChecked == true && ReferenceEquals(sender, ModsServersTab)) _ = OpenServersPageAsync();
        if (Services.Localizer.Translating) Services.Localizer.ApplyAll();
    }

    private void ModPick_Checked(object sender, RoutedEventArgs e)
    {
#if AVALONIA
        if (sender is not RadioButton { IsChecked: true } b) return;
        Dispatcher.UIThread.Post(() =>
        {
            if (b.IsChecked != true) return;
            ApplyModPick(b);
        }, DispatcherPriority.Send);
    }

    private void ApplyModPick(object sender)
    {
#endif
        if (ModDetailKerosene == null) return;   // still loading
        (FrameworkElement Pick, FrameworkElement Detail)[] mods =
        [
            (ModPickWorldSmith, ModDetailWorldSmith), (ModPickExitGame, ModDetailExitGame), (ModPickTrueKeys, ModDetailTrueKeys), (ModPickMenyoo, ModDetailMenyoo),
            (ModPickRadio, ModDetailRadio), (ModPickModmee, ModDetailModmee), (ModPickAchievements, ModDetailAchievements), (ModPickKerosene, ModDetailKerosene), (ModPickVise, ModDetailVise), (ModPickOberDriver, ModDetailOberDriver),
            (ModPickVarIable, ModDetailVarIable), (ModPickSixm, ModDetailSixm), (ModPickVimp, ModDetailVimp), (ModPickLeonida, ModDetailLeonida),
            (ModPickPandaMart, ModDetailPandaMart), (ModPickJfPcNativeControls, ModDetailJfPcNativeControls), (ModPickSkipInputs, ModDetailSkipInputs), (ModPickViceX, ModDetailViceX), (ModPickX3Gps, ModDetailX3Gps),
        ];
        foreach (var (pick, detail) in mods)
            detail.Visibility = ReferenceEquals(pick, sender) ? Visibility.Visible : Visibility.Collapsed;
        if (Services.Localizer.Translating) Services.Localizer.ApplyAll();
    }
}
