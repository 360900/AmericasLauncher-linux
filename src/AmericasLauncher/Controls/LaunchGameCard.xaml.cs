// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
#endif
using AmericasLauncher.Models;

namespace AmericasLauncher.Controls;

public partial class LaunchGameCard : Button
{
    internal RunnerCard Runner { get; }
    internal event Action<RunnerCard>? FavoriteClicked;
    private readonly string _portraitKey;
    private bool _hasPortrait;

    // A card can abbreviate a title or reuse another runner's portrait. Neither
    // changes the name announced by screen readers or the ID used for selection.
    private sealed record CardAppearance(string Description, string? PortraitKey = null,
        string? ShortTitle = null);

    private static readonly Dictionary<string, CardAppearance> Appearances = new(StringComparer.OrdinalIgnoreCase)
    {
        [RunnerIds.PengVIn] = new("Native Linux - AMD Radeon"),
        [RunnerIds.Vodka] = new("Vodka - Nvidia Only"),
        [RunnerIds.VodkaRdna] = new("Vodka - AMD Radeon"),
        [RunnerIds.Tequila] = new("Only for Nvidia"),
        [RunnerIds.VodkaContinued] = new("Vodka Continued - Nvidia and AMD"),
        [RunnerIds.Bogdy] = new("AMD | NVIDIA", PortraitKey: RunnerIds.FoxHound),
        [RunnerIds.Coroq] = new("Direct launch (InternalEXE)", PortraitKey: RunnerIds.ReVictory),
        [RunnerIds.Lmb] = new(BuiltInRunners.Lmb.Title, PortraitKey: RunnerIds.ReVictory, ShortTitle: "LMB")
    };

    internal LaunchGameCard(RunnerCard runner)
    {
        InitializeComponent();
        Runner = runner;
        var appearance = AppearanceFor(runner);
        TitleText.Text = appearance.ShortTitle ?? runner.Title;
        DescriptionText.Text = appearance.Description;
        AutomationProperties.SetName(this, runner.Title);
#if AVALONIA
        NewBadge.Bind(IsVisibleProperty, new Avalonia.Data.Binding(nameof(RunnerCard.IsNew)) { Source = runner });
#else
        NewBadge.SetBinding(VisibilityProperty, new System.Windows.Data.Binding(nameof(RunnerCard.IsNew))
        {
            Source = runner,
            Converter = new BooleanToVisibilityConverter()
        });
#endif
        _portraitKey = appearance.PortraitKey ?? runner.Definition.Id;
        runner.PropertyChanged += (_, change) =>
        {
            if (change.PropertyName == nameof(RunnerCard.HealthState)) UpdateStatusIcon();
            if (change.PropertyName == nameof(RunnerCard.Logo) && _hasPortrait) TileBackground.Background = CoverPortraits.Brush(runner, _portraitKey);
        };
    }

    // Without cover art the status icon fills the tile. With a portrait the same
    // icon and tint form a small badge in the bottom corner.
    internal void ApplyCoverArt()
    {
        if (CoverPortraits.Brush(Runner, _portraitKey) is not { } portrait) return;
        _hasPortrait = true;
        Tile.Width = Tile.Height = 44;
        TileBackground.Background = portrait;
        StatusBadge.Width = StatusBadge.Height = 18;
        StatusBadge.HorizontalAlignment = HorizontalAlignment.Right;
        StatusBadge.VerticalAlignment = VerticalAlignment.Bottom;
        StatusBadge.Margin = new Thickness(0, 0, -4, -4);
        BadgeBackground.Visibility = Visibility.Visible;
        Tint.Margin = new Thickness(2);
        Tint.CornerRadius = new CornerRadius(7);
        Tint.Opacity = 0.55;
        Icon.FontSize = 9;
    }

    internal void RefreshStatus(bool selected)
    {
        // CnfVariantCard and the star style both use this tag to highlight the current card.
        Tag = selected ? "Selected" : null;
        UpdateStatusIcon();
    }

    private void UpdateStatusIcon()
    {
        var installed = Runner.HealthState is RunnerHealthState.Installed or RunnerHealthState.UpToDate or RunnerHealthState.UpdateAvailable;
        var hasUpdate = Runner.HealthState == RunnerHealthState.UpdateAvailable;
        if (installed) Tint.SetResourceReference(Border.BackgroundProperty, hasUpdate ? "Status.Warning" : "Status.Success");
        else Tint.Background = Brushes.Transparent;
        TileBackground.Opacity = !installed && _hasPortrait ? 0.6 : 1;

        Icon.Text = !installed ? "\uE896" : hasUpdate ? "\uE895" : "\uE73E";
        Icon.SetResourceReference(TextBlock.ForegroundProperty, installed ? "Text.Heading" : "Text.Muted");
    }

    private void Star_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true; // Keep the click from opening the runner as well.
        FavoriteClicked?.Invoke(Runner);
    }

    internal void SetFavorite(bool favorite)
    {
        Star.DataContext = favorite;
        StarGlyph.Text = favorite ? "\uE735" : "\uE734";
        Star.ToolTip = favorite ? "Remove from favourites" : "Add to favourites";
    }

    private static CardAppearance AppearanceFor(RunnerCard runner)
    {
        if (Appearances.TryGetValue(runner.Definition.Id, out var appearance)) return appearance;
        if (runner.Cnf is { } cnf)
            return new(RunnerRegistry.CnfCardDescription(cnf));

        var profile = runner.Profile ?? throw new ArgumentException("Missing runner card text.", nameof(runner));
        return new(profile.Author);
    }
}
