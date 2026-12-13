#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Release Notes and a newer launcher: the release the update check found is listed with the others, and its notes
// (like any newer than the running version) start with a banner that updates to it.
public partial class MainWindow
{
    private bool _fetchingReleaseNotes;

    private static Version RunningVersion =>
        Version.TryParse(LauncherUpdateService.CurrentVersionString.TrimStart('v', 'V'), out var v) ? v : new Version(0, 0);

    // Not above the release that was found: the Linux launcher also lists Windows releases with higher numbers.
    private bool CanUpdateTo(ReleaseNote note) =>
        _latestUpdate?.LatestVersion is { } tag && Version.TryParse(tag.TrimStart('v', 'V'), out var latest)
        && note.Version > RunningVersion && note.Version <= latest;

    /// <summary>Called when the update check has an answer.</summary>
    private void ShowAvailableRelease()
    {
        if (_latestUpdate is not { LatestVersion: { } tag } update
            || !Version.TryParse(tag.TrimStart('v', 'V'), out var version)) return;
        LoadReleaseNotes();
        // The notes that came with this launcher stop at its own version: newer ones are what GitHub returned.
        if (_releaseNotes.All(n => n.Version != version))
        {
            _releaseNotes.Add(ParseReleaseNote("v" + tag.TrimStart('v', 'V'), version, update.ReleaseNotes ?? ""));
            _releaseNotes = NewestFirst(_releaseNotes);
        }
        FillReleaseList();
    }

    /// <summary>A recent check is reused at startup without its details: they are read when the notes are opened.</summary>
    private async Task FetchAvailableReleaseAsync()
    {
        if (_fetchingReleaseNotes || _latestUpdate != null || TitleUpdateText.Visibility != Visibility.Visible) return;
        _fetchingReleaseNotes = true;
        try
        {
            var res = await _launcherUpdates.CheckForUpdateAsync();
            if (!res.IsUpdateAvailable) return;
            _latestReleaseUrl = res.ReleaseUrl;
            _latestUpdate = res;
            OpenReleaseButton.Content = CanInstall(res) ? "Update Now" : "Open Release";
            OpenReleaseButton.Visibility = Visibility.Visible;
            ShowAvailableRelease();
        }
        catch (Exception ex) { LauncherUpdateService.LogProblem("release notes: could not read the newer release: " + ex.Message); }
        finally { _fetchingReleaseNotes = false; }
    }

    private FrameworkElement UpdateBanner()
    {
        var update = _latestUpdate!;
        var latest = "v" + update.LatestVersion?.TrimStart('v', 'V');
        var installs = CanInstall(update);

        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        text.Children.Add(new TextBlock
        {
            Text = $"{latest} {Localizer.T("is ready to install")}",
            FontSize = (double)FindResource("Type.BodyStrong"),
            FontWeight = FontWeights.SemiBold,
            Foreground = ThemeBrushes.Get("Text.Heading"),
            TextWrapping = TextWrapping.Wrap
        });
        text.Children.Add(new TextBlock
        {
            Text = $"{Localizer.T("You have")} v{LauncherUpdateService.CurrentVersionString.TrimStart('v', 'V')}. {Localizer.T("Update to get the changes below.")}",
            FontSize = (double)FindResource("Type.Small"),
            Foreground = ThemeBrushes.Get("Text.Secondary"),
            Margin = new Thickness(0, 2, 0, 0),
            TextWrapping = TextWrapping.Wrap
        });
        // What the update is doing, as in Settings (shown once it was started).
        var status = new TextBlock
        {
            FontSize = (double)FindResource("Type.Small"),
            Foreground = ThemeBrushes.Get("Accent.Light"),
            Margin = new Thickness(0, 6, 0, 0),
            TextWrapping = TextWrapping.Wrap,
            Visibility = _launcherUpdating ? Visibility.Visible : Visibility.Collapsed
        };
#if AVALONIA
        status.Bind(TextBlock.TextProperty, LauncherUpdateStatusText.GetObservable(TextBlock.TextProperty));
#else
        status.SetBinding(TextBlock.TextProperty, new Binding(nameof(TextBlock.Text)) { Source = LauncherUpdateStatusText });
#endif
        text.Children.Add(status);

        var button = new Button
        {
            Style = (Style)FindResource("CompactPrimaryButton"),
            Content = Localizer.T(installs ? "Update now" : "Open release page"),
            Height = 40,
            MinWidth = 140,
            Padding = new Thickness(20, 0, 20, 0),
            Margin = new Thickness(20, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        };
#if AVALONIA
        button.Bind(IsEnabledProperty, OpenReleaseButton.GetObservable(IsEnabledProperty));
#else
        button.SetBinding(IsEnabledProperty, new Binding(nameof(IsEnabled)) { Source = OpenReleaseButton });
#endif
        button.Click += (_, e) =>
        {
            if (installs) status.Visibility = Visibility.Visible;
            OpenRelease_Click(button, e);
        };

        var icon = new Border
        {
            Width = 40, Height = 40, CornerRadius = new CornerRadius(20),
            Background = ThemeBrushes.Get("Tag.New.Surface"),
            Margin = new Thickness(0, 0, 16, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock
            {
                Text = "\uE896",   // download
                FontFamily = (FontFamily)FindResource("Font.Icon"),
                FontSize = 17,
                Foreground = ThemeBrushes.Get("Tag.New.Text"),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };

        var row = new DockPanel();
        DockPanel.SetDock(icon, Dock.Left);
        DockPanel.SetDock(button, Dock.Right);
        row.Children.Add(icon);
        row.Children.Add(button);
        row.Children.Add(text);
        return new Border
        {
            Child = row,
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(18, 16, 18, 16),
            Margin = new Thickness(0, 0, 0, 28),
            BorderThickness = new Thickness(1),
            BorderBrush = ThemeBrushes.Get("Accent.Light"),
            Background = ThemeBrushes.Get("Surface.Elevated")
        };
    }
}
