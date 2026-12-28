// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif

namespace AmericasLauncher;

/// <summary>Settings: the rail on the left picks the one category shown on the right.</summary>
public partial class MainWindow
{
    private void SettingsRail_Checked(object sender, RoutedEventArgs e)
    {
#if AVALONIA
        if (sender is not RadioButton { IsChecked: true } b) return;
        Dispatcher.UIThread.Post(() =>
        {
            if (b.IsChecked != true) return;
            ApplySettingsRail(b);
        }, DispatcherPriority.Send);
    }

    private void ApplySettingsRail(object sender)
    {
#endif
        if (SettingsScroller == null || SettingsGeneralPanel == null) return;   // still loading
        foreach (var (rail, panel) in SettingsCategories())
            panel.Visibility = ReferenceEquals(rail, sender) ? Visibility.Visible : Visibility.Collapsed;
        SettingsScroller.ScrollToTop();
        if (Services.Localizer.Translating) Services.Localizer.ApplyAll();
    }

    private (RadioButton Rail, FrameworkElement Panel)[] SettingsCategories() =>
    [
        (SettingsUpdatesRail, SettingsUpdatesPanel),
        (SettingsStorageRail, SettingsStoragePanel), (SettingsSteamRail, SettingsSteamPanel), (SettingsGeneralRail, SettingsGeneralPanel),
    ];

    /// <summary>For links into Settings: shows the category that holds <paramref name="element"/>.</summary>
    private void ShowSettingsCategory(DependencyObject element)
    {
        for (var at = element; at != null; at = LogicalTreeHelper.GetParent(at))
            foreach (var (rail, panel) in SettingsCategories())
                if (ReferenceEquals(at, panel)) { rail.IsChecked = true; return; }
    }
}
