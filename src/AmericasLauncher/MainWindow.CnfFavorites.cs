// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Controls;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// Each card on Launch Game has a star. Clicking it moves the card into or out of the favourites
/// at the top of the list without opening the card or switching the console.
/// Both runner pages save stars in AppConfig.FavoriteRunnerIds. Their lists are independent,
/// so starring Vodka here leaves the order and selection on Other Runners untouched.
/// </summary>
public partial class MainWindow
{
    private readonly Dictionary<string, LaunchGameCard> _launchGameCards = new(StringComparer.OrdinalIgnoreCase);

    private void InitializeLaunchGameCards()
    {
        foreach (var runner in _runnerRegistry.LaunchGameCards)
        {
            var card = new LaunchGameCard(runner);
            card.Click += (_, _) => OpenRunnerCard(runner);
            card.FavoriteClicked += ToggleLaunchGameFavorite;
            _launchGameCards.Add(runner.Definition.Id, card);
            LaunchGameCardList.Children.Add(card);
        }
        ApplyLaunchGameFavorites();
    }

    // The same order picks the card selected when Launch Game opens.
    private IEnumerable<RunnerCard> LaunchGameCardsInDisplayOrder() => _runnerRegistry.LaunchGameCardsInDisplayOrder;

    private void ApplyLaunchGameFavorites()
    {
        var index = 0;
        foreach (var runner in LaunchGameCardsInDisplayOrder())
        {
            var card = _launchGameCards[runner.Definition.Id];
            card.SetFavorite(runner.IsFavorite);

            // Move existing buttons so their click handlers and star controls stay attached.
            if (LaunchGameCardList.Children[index] != card)
            {
                LaunchGameCardList.Children.Remove(card);
                LaunchGameCardList.Children.Insert(index, card);
            }
            index++;
        }
    }

    private void ToggleLaunchGameFavorite(RunnerCard runner)
    {
        ToggleRunnerFavorite(runner);
        ApplyLaunchGameFavorites();
    }

    // Both pages store favourites together, but each page restores its own selection and order.
    private bool ToggleRunnerFavorite(RunnerCard card)
    {
        card.IsFavorite = !card.IsFavorite;
        _config.FavoriteRunnerIds.RemoveAll(saved => SameId(saved, card.RunnerId));
        if (card.IsFavorite) _config.FavoriteRunnerIds.Add(card.RunnerId);
        _configService.Save(_config);
        return card.IsFavorite;
    }
}
