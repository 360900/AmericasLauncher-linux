#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
#endif
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// "New" tags: each one shows until the player opens what it marks, then stays away. A section keeps its tag while
/// any runner in it is still new. A badge in XAML is marked with Tag="new:key". To tag
/// something as new again in a later release, give it a new key (for example "new:mods2").
/// </summary>
public partial class MainWindow
{
    private const string NewTag = "new:";
    private readonly Dictionary<string, FrameworkElement> _newBadges = new();

    private void InitNewTags()
    {
        Collect(this);
        foreach (var (key, badge) in _newBadges)
        {
            // A page without anything under it is opened by its own menu entry.
            if (key is "otherRunners" or "launchGame") continue;
            DependencyObject? owner = badge;
            while (owner is not null and not ButtonBase) owner = LogicalTreeHelper.GetParent(owner);
            if (owner is RadioButton page)
            {
                page.Click += (_, _) => Opened(key);
                WhenChecked(page, () => Opened(key));   // a page opened from code
            }
        }
        _selection.CurrentChanged += () => Dispatcher.BeginInvoke(RunnerOpened, DispatcherPriority.Background);
        UpdateNewTags();

        void Collect(DependencyObject node)
        {
            foreach (var child in LogicalTreeHelper.GetChildren(node).OfType<DependencyObject>())
            {
                if (child is FrameworkElement { Tag: string tag } element && tag.StartsWith(NewTag))
                    _newBadges[tag[NewTag.Length..]] = element;
                Collect(child);
            }
        }
    }

    /// <summary>WPF's Checked (Avalonia has one event for checked and unchecked).</summary>
    private static void WhenChecked(RadioButton button, Action action)
    {
#if AVALONIA
        button.IsCheckedChanged += (_, _) => { if (button.IsChecked == true) action(); };
#else
        button.Checked += (_, _) => action();
#endif
    }

    private bool IsStillNew(string key) => key switch
    {
        "otherRunners" => _otherRunners.Any(card => card.IsNew),
        "launchGame" => _runnerRegistry.LaunchGameCards.Any(card => card.IsNew),
        _ => !_config.SeenNewTags.Contains(key),
    };

    private void UpdateNewTags()
    {
        foreach (var (key, badge) in _newBadges.ToArray())
        {
            if (IsStillNew(key)) continue;
            // Removed, not hidden: the sidebar shows every child of an item again when it is expanded.
            (badge.Parent as Panel)?.Children.Remove(badge);
            _newBadges.Remove(key);
        }
    }

    private void Opened(string key)
    {
        if (_config.SeenNewTags.Contains(key)) return;
        _config.SeenNewTags.Add(key);
        _configService.Save(_config);
        UpdateNewTags();
    }

    /// <summary>
    /// Mark only the card the user can see. Restoring a saved selection while Home is open
    /// must leave its New badge intact until the user actually visits the runner page.
    /// </summary>
    private void RunnerOpened()
    {
        if (_selection.Current is not { IsNew: true } card) return;
        card.MarkSeen();
        Opened(card.NewTagKey);
    }
}
