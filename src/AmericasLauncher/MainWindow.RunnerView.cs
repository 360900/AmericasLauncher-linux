// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Launch Game and Other Runners have separate card lists but share the detail area on the right.
// Sidebar clicks, Home shortcuts and Quick Play all update the same selection. Its CurrentChanged
// event calls UpdateRunnerView so the banner, actions and console follow the same card.
public partial class MainWindow
{
    private readonly RunnerSelectionState _selection = new();
    private string? _revealedRunnerId;

    // CNF and LMB have cards without profiles. Use _selection.Current when an action also applies to them.
    private RunnerProfile? SelectedProfile => _selection.Current?.Profile;

    private void SyncRunnerNavigation()
    {
        if (OtherRunnersNavButton.IsChecked == true)
        {
            // The previously selected row can be another CNF version while a
            // Launch Game installation still owns the shared panel.
            if (_selection.OtherRunnersCard is { } row && !CanRestoreCard(row))
            {
                RestoreOtherRunner(null);
                OtherRunnersBox.SelectedItem = _selection.OtherRunnersCard;
            }
            _selection.ShowOtherRunners();
            SyncPageRunnerStates();
        }
        else if (LaunchGameNavButton.IsChecked == true) OpenLaunchGamePage();
        else _selection.LeaveRunnerPages();
    }

    private void OpenLaunchGamePage()
    {
        // Opening a specific card also checks the sidebar button. Its synchronous
        // navigation event must not replace the card requested by a shortcut.
        if (_selection.Current?.Page == RunnerPage.LaunchGame) return;
        if (_selection.TryResumeLaunchGame(CnfHoldsPage)) return;
        if (_runnerRegistry.DefaultLaunchGameCard is not { } first) return;

        // A missing profile can leave a CNF variant first in the list. Opening
        // it must not redirect an unfinished configuration to another folder.
        if (CanRestoreCard(first)) _selection.ShowLaunchGameCard(first);
        else OpenCnfCard(CnfActive);
    }

    private bool CanRestoreCard(RunnerCard card) => _selection.CanRestoreCard(card, CnfHoldsPage);

    // A hidden runner can still be using the shared controls. Quick Play and
    // command-line launches check for active operations before switching panels.
    private bool RunnerPanelsBusy => _cnfBusy || _cnfRunning || _vodkaMoving || _lmbPanel?.IsBusy == true;

    private bool TryShowRunnerProfile(RunnerProfile profile) =>
        !RunnerPanelsBusy && _runnerRegistry.FindCard(profile.Id) is { } card && TryShowCard(card);

    // Page affects only which list to select and which sidebar button to activate.
    // The caller can start an operation only if its exact card became current.
    private bool TryShowCard(RunnerCard card)
    {
        if (card.Page == RunnerPage.OtherRunners && !_otherRunners.Contains(card)) return false;
        if (card.Cnf is { } variant && CnfHoldsPage && variant != CnfActive) return false;
        if (!card.IsLmb && !HideLmbPanel()) return false;
        if (card.Page == RunnerPage.LaunchGame)
        {
            _selection.ShowLaunchGameCard(card);
            LaunchGameNavButton.IsChecked = true;
        }
        else
        {
            SelectOtherRunner(card);
            OtherRunnersNavButton.IsChecked = true;
        }
        return _selection.Current == card;
    }

    // Home links open the runner's card and trigger its usual checks. Quick Play starts a game.
    private void HomeRunnerChip_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string runnerId }) return;
        // CNF can block a card change while waiting for input in its console.
        // The pending prompt can belong to a card on either runner page.
        if (CnfHoldsPage) OpenCnfCard(CnfActive);
        if (_runnerRegistry.FindCard(runnerId) is { } card) OpenRunnerCard(card);
    }

    private void OpenRunnerCard(RunnerCard card)
    {
        if (card.IsLmb) { SelectLmbRunner(); return; }
        if (CnfHoldsPage && card.Cnf != CnfActive)
        {
            LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var alreadySelected = _selection.Current == card;
        if (TryShowCard(card)) CheckClickedCard(card, alreadySelected);
    }

    // Selecting a profile already refreshes its version. Dedicated releases
    // and CNF need an explicit check on the first click as well as later ones.
    private void CheckClickedCard(RunnerCard card, bool alreadySelected)
    {
        if (_selection.Current != card || card.IsLmb) return;
        if (card.Cnf is { } variant)
        {
            var now = Environment.TickCount64;
            var repeated = _cnfLastClick.Runner == variant && now - _cnfLastClick.At < DoubleClickMs;
            _cnfLastClick = (variant, now);
            if (alreadySelected && repeated) return;
        }
        else if (!alreadySelected && DedicatedActionsFor(card.Profile) == null) return;

        _ = CheckSelectedRunnerAsync(card);
    }

    private void UpdateRunnerView()
    {
        ++_refreshCounter; // Ignore results still in flight for the previous card.
        if (_selection.Current is not { } card)
        {
            RunnerView.Visibility = Visibility.Collapsed;
            RunnerConsole.BindLog(null);
            return;
        }

        var isLaunchGame = card.Page == RunnerPage.LaunchGame;
        OtherRunnersLibrary.Visibility = isLaunchGame ? Visibility.Collapsed : Visibility.Visible;
        LaunchGameLibrary.Visibility = isLaunchGame ? Visibility.Visible : Visibility.Collapsed;
        // The Actions panels share a grid cell. Only the visible list may receive a click.
        OtherRunnersUpdates.Visibility = OtherRunnersLibrary.Visibility;
        LaunchGameUpdates.Visibility = LaunchGameLibrary.Visibility;
        LaunchBannerText.DataContext = card.Profile;

        ShowRunnerActions(card);
        BindRunnerConsole(card);
        RunnerView.Visibility = Visibility.Visible;

        if (card.IsLmb) EnsureLmbPanel();
        if (card.Cnf is { } runner) ShowCnfDetails(runner);
        else
        {
            RefreshRunnerCards();
            if (card.Profile is { } profile) ShowProfileDetails(profile);
        }
    }

    private void ShowProfileDetails(RunnerProfile profile)
    {
        if (_revealedRunnerId != profile.Id)
        {
            _revealedRunnerId = profile.Id;
            RevealBannerText(LaunchBannerText);
        }

        LaunchSummary.ScrollToTop();
        if (profile.Supports(RunnerCapability.FirstLaunchNotice)) UpdateVodkaFirstLaunchText(profile);
        UpdateRunnerLegendAndButtons(profile);
        _ = RefreshVersionAsync();
    }

    // The card determines which actions are available. A profile still uses the
    // standard action bar when its process owns a separate window for output.
    private void ShowRunnerActions(RunnerCard card)
    {
        LaunchSummary.Visibility = card.Profile != null ? Visibility.Visible : Visibility.Collapsed;
        Progress.Visibility = LaunchSummary.Visibility;
        CnfSummary.Visibility = card.Cnf != null ? Visibility.Visible : Visibility.Collapsed;
        CnfLmbHost.Visibility = card.IsLmb ? Visibility.Visible : Visibility.Collapsed;
    }

    private static void RevealBannerText(FrameworkElement text)
    {
#if !AVALONIA
        if (!SystemParameters.ClientAreaAnimation) return;
        var shift = new TranslateTransform(0, 10);
        text.RenderTransform = shift;
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        var time = TimeSpan.FromMilliseconds(220);
        text.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, time) { EasingFunction = ease });
        shift.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(10, 0, time) { EasingFunction = ease });
#endif
    }

    private void RunnerDetails_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        // Reserve room for the input and two log lines even with the first-launch notice.
        var maxHeight = Math.Max(0, e.NewSize.Height - 116);
        LaunchSummary.MaxHeight = maxHeight;
        CnfSummary.MaxHeight = maxHeight;
        CnfLmbHost.MaxHeight = maxHeight;
    }
}
