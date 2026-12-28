// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    /// <summary>The red warning across the top of the window, for a launcher far behind the newest release.</summary>
    private void ShowOutdatedWarning(string? latest)
    {
        var current = LauncherUpdateService.CurrentVersionString;
        var old = LauncherAge.IsVeryOld(current, latest);
        OutdatedBanner.Visibility = old ? Visibility.Visible : Visibility.Collapsed;
        if (old)
            OutdatedTitleText.Text = Localizer.T("Your launcher is very out of date") + $"  (v{current} → {latest})";
    }

    /// <summary>Installs the newest release. Without one at hand (a reused startup check), Settings looks it up.</summary>
    private void OutdatedUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (_latestUpdate != null)
        {
            OpenRelease_Click(sender, e);
            return;
        }
        SettingsNavButton.IsChecked = true;
        SettingsUpdatesRail.IsChecked = true;
        CheckLauncherUpdate_Click(sender, e);
    }
}
