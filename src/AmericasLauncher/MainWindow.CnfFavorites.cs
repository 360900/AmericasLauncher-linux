// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Automation;
using Avalonia.Styling;

namespace AmericasLauncher;

/// <summary>
/// Favourites on the Larp Based page: a star on each version card, and starred cards go to the top, as on the Launch
/// list. The ids are the Launch list's (AppConfig.FavoriteRunnerIds), so Vodka and Vodka-RDNA are starred on both pages.
/// </summary>
public partial class MainWindow
{
    private readonly Dictionary<string, Button> _cnfStars = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The version cards in their page order, with the id each one is starred under.</summary>
    private (Button Card, string Id)[] CnfFavoriteCards() =>
    [
        (CnfCardVodka, "vodka"),
        (CnfCardVodkaRdna, "vodka-rdna"),
        (CnfCardCommunity, "cnf:community"),
        (CnfCardAmd, "cnf:amd"),
        (CnfCardBogdy, "victory-bogdy"),
        (CnfCardGimzzy, "cnf:gimzzy"),
        (CnfCardOriginal, "cnf:original"),
        (CnfCardLmb, "cnf:lmb"),
    ];

    private bool IsCnfFavorite(string id) => _config.FavoriteRunnerIds.Contains(id, StringComparer.OrdinalIgnoreCase);

    /// <summary>Adds the stars once, then shows each star's state and puts the starred cards first.</summary>
    private void ApplyCnfFavorites()
    {
        if (_config == null || CnfCardRow == null) return;
        var cards = CnfFavoriteCards().Where(c => c.Card != null).ToArray();
        if (_cnfStars.Count == 0)
        {
            foreach (var (card, id) in cards)
            {
                if (card.Content is not Grid grid) continue;
                var glyph = new TextBlock { FontSize = 14 };
                glyph.Bind(TextBlock.FontFamilyProperty, glyph.GetResourceObservable("Font.Icon"));
                var star = new Button
                {
                    Tag = id, Width = 24, Height = 24, Opacity = 0,
                    HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 6, 0), Content = glyph,
                };
                if (ResourceNodeExtensions.FindResource(this, "CardStarButton") is ControlTheme theme) star.Theme = theme;
                AutomationProperties.SetName(star, "Favourite");
                star.Click += CnfStar_Click;
                card.PointerEntered += (_, _) => star.Opacity = 1;
                card.PointerExited += (_, _) => { if (!IsCnfFavorite(id)) star.Opacity = 0; };
                Grid.SetColumnSpan(star, Math.Max(1, grid.ColumnDefinitions.Count));
                grid.Children.Add(star);
                _cnfStars[id] = star;
            }
        }
        foreach (var (_, id) in cards)
        {
            if (!_cnfStars.TryGetValue(id, out var star)) continue;
            var fav = IsCnfFavorite(id);
            if (star.Content is TextBlock glyph) glyph.Text = fav ? "\uE735" : "\uE734";
            star.Opacity = fav ? 1 : 0;
            star.Bind(Button.ForegroundProperty, star.GetResourceObservable(fav ? "Accent.Gold" : "Text.Muted"));
            star.ToolTip = fav ? "Remove from favourites" : "Add to favourites";
        }
        ReorderCnfCards(cards);
    }

    /// <summary>Starred cards first, each group in its page order. Only when the row holds just these cards.</summary>
    private void ReorderCnfCards((Button Card, string Id)[] cards)
    {
        if (CnfCardRow.Children.Count != cards.Length) return;
        var order = cards.Where(c => IsCnfFavorite(c.Id)).Concat(cards.Where(c => !IsCnfFavorite(c.Id)))
            .Select(c => c.Card).ToList();
        for (var i = 0; i < order.Count; i++)
        {
            if (ReferenceEquals(CnfCardRow.Children[i], order[i])) continue;
            CnfCardRow.Children.Remove(order[i]);
            CnfCardRow.Children.Insert(i, order[i]);
        }
    }

    private void CnfStar_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;   // not a click on the card
        if (sender is not Button { Tag: string id }) return;

        var now = !IsCnfFavorite(id);
        _config.FavoriteRunnerIds.RemoveAll(x => SameId(x, id));
        if (now) _config.FavoriteRunnerIds.Add(id);
        _configService.Save(_config);

        // Vodka and Vodka-RDNA are Launch runners too: their star and place follow there as well.
        if (_profiles?.FirstOrDefault(p => SameId(p.Id, id)) is { } profile) profile.IsFavorite = now;
        RebuildLaunchList();
        ApplyCnfFavorites();
    }
}
