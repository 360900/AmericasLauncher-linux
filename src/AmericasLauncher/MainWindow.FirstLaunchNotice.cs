// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// The "First launch only" notices (Vodka, Vodka-RDNA, MiniXS and the CNF runners). The X hides one for good; so does
/// the third start of that runner, so a player who has seen it three times is not shown it again.
/// </summary>
public partial class MainWindow
{
    private const int FirstLaunchNoticeStarts = 3;

    /// <summary>True while the notice for this play key is still to be shown.</summary>
    private bool FirstLaunchNoticeShown(string key) =>
        !_config.DismissedFirstLaunchNotices.Contains(key)
        && _config.GameStarts.GetValueOrDefault(key) < FirstLaunchNoticeStarts;

    private void DismissFirstLaunchNotice(string key)
    {
        if (!_config.DismissedFirstLaunchNotices.Contains(key)) _config.DismissedFirstLaunchNotices.Add(key);
        _configService.Save(_config);
    }

    /// <summary>The Vodka notice follows the Vodka family card on screen: Vodka or Vodka-RDNA.</summary>
    private void VodkaNoticeClose_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProfile is not { } profile || !profile.Supports(RunnerCapability.FirstLaunchNotice)) return;
        DismissFirstLaunchNotice(profile.Id);
        VodkaFirstLaunchCard.Visibility = Visibility.Collapsed;
    }

    private void MiniXsNoticeClose_Click(object sender, RoutedEventArgs e)
    {
        DismissFirstLaunchNotice(RunnerIds.MiniXs);
        MiniXsNotesCard.Visibility = Visibility.Collapsed;
    }

    private void CnfNoticeClose_Click(object sender, RoutedEventArgs e)
    {
        DismissFirstLaunchNotice(RunnerRegistry.CnfId(CnfActive));
        CnfFirstLaunchCard.Visibility = Visibility.Collapsed;
    }
}
