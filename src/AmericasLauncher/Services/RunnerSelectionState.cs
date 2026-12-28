// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// Tracks the card shown on each page. Other Runners restores its last selection.
/// Launch Game reopens a pending CNF prompt or LMB before choosing its default.
/// A build or game captures its runner ID when it starts so later card clicks cannot redirect its output.
/// </summary>
internal sealed class RunnerSelectionState
{
    private RunnerPage? _visiblePage;
    private RunnerCard? _launchGameCard;

    public RunnerCard? OtherRunnersCard { get; private set; }
    // Install and configure still need the same CNF folder if the user switches to Home or Settings.
    public CnfRunner LastCnf { get; private set; } = CnfRunner.Original;

    // Home, Settings and an empty Other Runners list have no visible card.
    public RunnerCard? Current => _visiblePage switch
    {
        RunnerPage.LaunchGame => _launchGameCard,
        RunnerPage.OtherRunners => OtherRunnersCard,
        _ => null
    };

    /// <summary>
    /// Refresh the shared panel only when its card changes. Reordering favourites or restoring
    /// a selection in the hidden list must leave the visible console and its input alone.
    /// </summary>
    public event Action? CurrentChanged;

    // Profiles have independent controls. Restoring a different CNF version
    // or LMB would replace the panel that is waiting for input.
    public bool CanRestoreCard(RunnerCard card, bool cnfHoldsPage) =>
        !cnfHoldsPage || card.Profile != null || card.Cnf == LastCnf;

    // Only list restoration can fall back to the first card, e.g. after removing a custom runner.
    public void RestoreOtherRunner(IReadOnlyList<RunnerCard> cards, string? preferredId)
    {
        var card = cards.FirstOrDefault(candidate => string.Equals(candidate.RunnerId, preferredId, StringComparison.OrdinalIgnoreCase))
            ?? cards.FirstOrDefault();
        SelectOtherRunner(card);
    }

    // Updating the list selection from Home or Settings must leave the visible page alone.
    public void SelectOtherRunner(RunnerCard? card)
    {
        if (card != null && card.Page != RunnerPage.OtherRunners)
            throw new ArgumentException("Expected a card from Other Runners.", nameof(card));
        if (OtherRunnersCard == card) return;

        OtherRunnersCard = card;
        if (_visiblePage == RunnerPage.OtherRunners) NotifyCardChanged();
    }

    public void ShowOtherRunners() => ShowPage(RunnerPage.OtherRunners);
    public void LeaveRunnerPages() => ShowPage(null);

    public void ShowLaunchGameCard(RunnerCard card)
    {
        if (card.Page != RunnerPage.LaunchGame)
            throw new ArgumentException("Expected a card from Launch Game.", nameof(card));
        if (Current == card) return;

        _launchGameCard = card;
        _visiblePage = RunnerPage.LaunchGame;
        NotifyCardChanged();
    }

    /// <summary>
    /// Return to a CNF operation that may be waiting for input, or to the LMB panel left open
    /// when the user switched pages. Return false to let the caller open the default card.
    /// </summary>
    public bool TryResumeLaunchGame(bool cnfHoldsPage)
    {
        if (_launchGameCard == null || !CanRestoreCard(_launchGameCard, cnfHoldsPage)) return false;
        if (!_launchGameCard.IsLmb && !(cnfHoldsPage && _launchGameCard.Cnf == LastCnf)) return false;
        ShowLaunchGameCard(_launchGameCard);
        return true;
    }

    private void ShowPage(RunnerPage? page)
    {
        var previous = Current;
        _visiblePage = page;
        if (Current != previous) NotifyCardChanged();
    }

    private void NotifyCardChanged()
    {
        // Restoring a favourite in a hidden list must not redirect a CNF operation.
        if (Current?.Cnf is { } runner) LastCnf = runner;
        CurrentChanged?.Invoke();
    }
}
