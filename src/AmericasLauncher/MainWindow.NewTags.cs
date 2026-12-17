#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using Primitives;
using System.Windows.Media;
using ;
#endif
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// "New" tags: each one shows until the player opens what it marks, then stays away. The tag on a section (Launch,
/// Larp Based) stays while anything under it is still new. A badge in XAML is marked with Tag="new:key". To tag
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
            if (key is "launch" or "larp") continue;
            DependencyObject? owner = badge;
            while (owner is not null and not ButtonBase) owner = LogicalTreeHelper.GetParent(owner);
            if (owner is RadioButton page)
            {
                page.Click += (_, _) => Opened(key);
                WhenChecked(page, () => Opened(key));    // a page opened from code
            }
        }
        RunnerBox.SelectionChanged += (_, _) => RunnerOpened();
        WhenChecked(LaunchNavButton, () => Dispatcher.BeginInvoke(RunnerOpened, DispatcherPriority.Background));
        WhenChecked(CnfNavButton, VersionOpened);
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
        "launch" => IsStillNew("larp") || _launchProfiles.Any(p => p.IsNew && !IsVodka(p)),   // Vodka is counted under Larp Based
        "larp" => IsStillNew("vodka") || IsStillNew("vodkardna") || IsStillNew("gimzzy"),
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

    /// <summary>A Larp Based version counts as opened once its details are on the screen.</summary>
    private void VersionOpened() => Dispatcher.BeginInvoke(() =>
    {
        if (CnfNavButton.IsChecked != true) return;
        if (_vodkaOnCnf) Opened(_vodkaFamilyId == "vodka-rdna" ? "vodkardna" : "vodka");
        else if (_cnfExpanded && CnfActive == CnfRunner.Gimzzy) Opened("gimzzy");
    }, DispatcherPriority.Background);

    /// <summary>A runner tagged "New" in the Launch list loses the tag once it is the one shown there.</summary>
    private void RunnerOpened()
    {
        if (LaunchNavButton.IsChecked != true) return;
        if (RunnerBox.SelectedItem is not RunnerProfile { IsNew: true } runner || IsVodka(runner)) return;
        runner.IsNew = false;
#if AVALONIA
        if (RunnerBox.ContainerFromItem(runner) is { } row && FindRunnerBadge(row) is { } badge)
            badge.Visibility = Visibility.Collapsed;
#else
        if (RunnerBox.ItemContainerGenerator.ContainerFromItem(runner) is { } row && FindRunnerBadge(row) is { } badge)
            badge.Visibility = Visibility.Collapsed;
#endif
        Opened("runner:" + runner.Id);
    }

    private static FrameworkElement? FindRunnerBadge(DependencyObject node)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
        {
            var child = VisualTreeHelper.GetChild(node, i);
            if (child is Border { Tag: "runnerNew" } badge) return badge;
            if (FindRunnerBadge(child) is { } found) return found;
        }
        return null;
    }

    /// <summary>Takes the tag off runners the player has already opened, before the list is filled.</summary>
    private void ForgetSeenRunnerTags(IEnumerable<RunnerProfile> runners)
    {
        foreach (var runner in runners)
            if (_config.SeenNewTags.Contains("runner:" + runner.Id)) runner.IsNew = false;
    }
}
