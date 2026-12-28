// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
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

    /// <summary>Shows one group of mods, or all of them. The mod shown on the right is always one in the list.</summary>
    private void ModGroup_Checked(object sender, RoutedEventArgs e)
    {
#if AVALONIA
        if (sender is not RadioButton { IsChecked: true }) return;   // Avalonia also reports the tab being left
#endif
        if (ModGroupMultiplayer == null) return;   // still loading
        (RadioButton Tab, StackPanel Group)[] groups =
        [
            (ModGroupTrainersTab, ModGroupTrainers), (ModGroupPcFixesTab, ModGroupPcFixes),
            (ModGroupPhoneTab, ModGroupPhone), (ModGroupFunTab, ModGroupFun),
            (ModGroupMultiplayerTab, ModGroupMultiplayer),
        ];
        var all = ReferenceEquals(sender, ModGroupAllTab);
        foreach (var (tab, group) in groups)
            group.Visibility = all || ReferenceEquals(sender, tab) ? Visibility.Visible : Visibility.Collapsed;
#if AVALONIA
        ModGroupFun.Visibility = Visibility.Collapsed;   // its mods install with Windows scripts and programs
#endif
        ModsListScroll.ScrollToTop();
        foreach (var (tab, group) in groups)
        {
            if (!ReferenceEquals(sender, tab)) continue;
            var picks = group.Children.OfType<WrapPanel>().SelectMany(panel => panel.Children.OfType<RadioButton>()).ToList();
            if (picks.Count > 0 && !picks.Any(pick => pick.IsChecked == true)) picks[0].IsChecked = true;
        }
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
            (ModPickVarIable, ModDetailVarIable), (ModPickVimp, ModDetailVimp), (ModPickLeonida, ModDetailLeonida),
            (ModPickPandaMart, ModDetailPandaMart), (ModPickJfPcNativeControls, ModDetailJfPcNativeControls), (ModPickSkipInputs, ModDetailSkipInputs), (ModPickViceX, ModDetailViceX), (ModPickX3Gps, ModDetailX3Gps),
            (ModPickAuxVi, ModDetailAuxVi),
            (ModPickMk, ModDetailMk), (ModPickHero, ModDetailHero), (ModPickLogos, ModDetailLogos), (ModPickMiami, ModDetailMiami), (ModPickBrands, ModDetailBrands), (ModPickGlare, ModDetailGlare), (ModPickSnow, ModDetailSnow), (ModPickInferno, ModDetailInferno), (ModPickGarages, ModDetailGarages), (ModPickHelpMe, ModDetailHelpMe), (ModPickIPhone, ModDetailIPhone), (ModPickLiving, ModDetailLiving), (ModPickVr, ModDetailVr), (ModPickSawgrass, ModDetailSawgrass),
        ];
        foreach (var (pick, detail) in mods)
            detail.Visibility = ReferenceEquals(pick, sender) ? Visibility.Visible : Visibility.Collapsed;
        if (Services.Localizer.Translating) Services.Localizer.ApplyAll();
    }
}
