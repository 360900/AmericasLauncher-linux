using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
#if !AVALONIA
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Release Notes page. The notes are still the embedded release-notes/*.md files, unchanged; this only
// reads them more carefully and draws them as a version timeline plus a reading pane:
//  - "Area: text" lines (and the ### headings of older notes) are grouped under their area,
//  - "Area: Kind: text" gives the line a coloured tag (New, Improved, Fixed, Security, ...) and each release can be
//    filtered by it,
//  - [text](url) links, **bold** and `code` render as links, bold and code instead of raw markdown,
//  - "Contributions" (older notes: "Pull requests" or "Contributors") is its own list at the end: who did what.
public partial class MainWindow
{
    private sealed record ReleaseChange(string Text, List<string> Subs, string? Kind);
    private sealed record ReleaseGroup(string? Area, List<ReleaseChange> Changes);
    private sealed record ReleaseNote(string Tag, Version Version, List<ReleaseGroup> Groups, List<string> Contributions);

    private bool _releaseNotesLoaded;
    private List<ReleaseNote> _releaseNotes = new();

    private static readonly Regex AreaPrefix = new(@"^(?<area>[^:\[\]()`*]{1,34}):\s+(?<text>.+)$", RegexOptions.Compiled);
    private static readonly Regex InlineToken = new(@"\[(?<ltext>[^\]]+)\]\((?<url>https?://[^)\s]+)\)|\*\*(?<bold>.+?)\*\*|`(?<code>[^`]+)`", RegexOptions.Compiled);

    private void LoadReleaseNotes()
    {
        if (_releaseNotesLoaded) return;
        _releaseNotesLoaded = true;
        try
        {
            var asm = typeof(MainWindow).Assembly;
            _releaseNotes = asm.GetManifestResourceNames()
                .Where(n => n.StartsWith("relnotes/", StringComparison.Ordinal) && n.EndsWith(".md", StringComparison.OrdinalIgnoreCase))
                .Select(n =>
                {
                    var tag = System.IO.Path.GetFileNameWithoutExtension(n["relnotes/".Length..]);
                    Version.TryParse(tag.TrimStart('v', 'V'), out var v);
                    using var stream = asm.GetManifestResourceStream(n);
                    var text = stream == null ? "" : new StreamReader(stream).ReadToEnd();
                    return ParseReleaseNote(tag, v ?? new Version(0, 0), text);
                })
                .ToList();
            _releaseNotes = NewestFirst(_releaseNotes);

            FillReleaseList();
        }
        catch { /* release notes are optional */ }
    }

    /// <summary>Newest first. The Linux launcher has its own releases (0.x) and also carries the Windows ones it was
    /// ported from, which have higher numbers: its own lead.</summary>
    private static List<ReleaseNote> NewestFirst(IEnumerable<ReleaseNote> notes) =>
        notes.OrderByDescending(n => OperatingSystem.IsLinux() && n.Version.Major == 0).ThenByDescending(n => n.Version).ToList();

    private void RefreshReleaseNotesTheme()
    {
        if (!_releaseNotesLoaded) return;
        var selectedTag = (ReleaseVersionList.SelectedItem as ListBoxItem)?.Tag as ReleaseNote;
        FillReleaseList();
        if (selectedTag != null)
        {
            foreach (var item in ReleaseVersionList.Items)
            {
                if (item is ListBoxItem lbi && lbi.Tag is ReleaseNote note && note.Tag == selectedTag.Tag)
                {
                    ReleaseVersionList.SelectedItem = lbi;
                    break;
                }
            }
        }
    }

    // Version lines newest first; the first real entry is selected.
    private void FillReleaseList()
    {
        ReleaseVersionList.Items.Clear();
        var current = LauncherUpdateService.CurrentVersionString.TrimStart('v', 'V');
        for (int i = 0; i < _releaseNotes.Count; i++)
        {
            var note = _releaseNotes[i];
            var line = $"{note.Version.Major}.{note.Version.Minor}";
            if (i == 0 || line != $"{_releaseNotes[i - 1].Version.Major}.{_releaseNotes[i - 1].Version.Minor}")
                ReleaseVersionList.Items.Add(TimelineHeader(line, _releaseNotes.Count(n => n.Version.Major == note.Version.Major && n.Version.Minor == note.Version.Minor), first: i == 0));
            // Version (and its tag) on the left, the number of changes, quiet, on the right.
            var row = new DockPanel { LastChildFill = true };
            int count = note.Groups.Sum(g => g.Changes.Count);
            var countText = new TextBlock
            {
                Text = count.ToString(),
                FontSize = (double)FindResource("Type.Caption"),
                Foreground = ThemeBrushes.Get("Text.Tertiary"),
                VerticalAlignment = VerticalAlignment.Center,
                ToolTip = $"{count} {Localizer.T(count == 1 ? "change" : "changes")}"
            };
            DockPanel.SetDock(countText, Dock.Right);
            row.Children.Add(countText);
            var left = new StackPanel { Orientation = Orientation.Horizontal };
            left.Children.Add(new TextBlock { Text = note.Tag, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center });
            if (CanUpdateTo(note)) left.Children.Add(ReleaseTag(Localizer.T("Available"), "Accent"));
            else if (i == 0) left.Children.Add(ReleaseTag(Localizer.T("Latest"), "Accent"));
            else if (note.Tag.TrimStart('v', 'V') == current) left.Children.Add(ReleaseTag(Localizer.T("Installed"), "Neutral"));
            row.Children.Add(left);
            var item = new ListBoxItem { Content = row, Tag = note };
            AutomationProperties.SetName(item, note.Tag);
            ReleaseVersionList.Items.Add(item);
        }
        if (ReleaseVersionList.Items.Count > 1) ReleaseVersionList.SelectedIndex = 1;
    }

    private void ReleaseVersionList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ReleaseVersionList.SelectedItem is ListBoxItem { Tag: ReleaseNote note })
        {
            RenderRelease(note, ReferenceEquals(note, _releaseNotes.FirstOrDefault()));
            ReleaseReader.ScrollToTop();
            if (SystemParameters.ClientAreaAnimation)
            {
                // A short rise-and-fade so switching versions reads as a page turn, not a flicker.
                var shift = new TranslateTransform(0, 8);
                ReleaseReaderContent.RenderTransform = shift;
#if AVALONIA
        Anim.Run(ReleaseReaderContent, OpacityProperty, 0, 1, 200);
        Anim.Run(shift, TranslateTransform.YProperty, 8, 0, 200);
#else
                var ease = new Animation.CubicEase { EasingMode = Animation.EasingMode.EaseOut };
                var time = TimeSpan.FromMilliseconds(200);
                ReleaseReaderContent.BeginAnimation(OpacityProperty, new Animation.DoubleAnimation(0, 1, time) { EasingFunction = ease });
                shift.BeginAnimation(TranslateTransform.YProperty, new Animation.DoubleAnimation(8, 0, time) { EasingFunction = ease });
#endif
            }
        }
    }

    private static ReleaseNote ParseReleaseNote(string tag, Version version, string text)
    {
        var groups = new List<ReleaseGroup>();
        var contributions = new List<string>();
        string? headingArea = null, headingKind = null;
        bool inContributions = false;
        ReleaseChange? last = null;

        ReleaseGroup GroupFor(string? area)
        {
            var g = groups.FirstOrDefault(x => string.Equals(x.Area, area, StringComparison.OrdinalIgnoreCase));
            if (g == null) { g = new ReleaseGroup(area, new List<ReleaseChange>()); groups.Add(g); }
            return g;
        }

        foreach (var raw in text.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            var trimmed = line.Trim();
            if (trimmed.Length == 0) continue;
            // The credits are the last part of a note. A list of names after the list of contributions repeats it.
            var key = trimmed.TrimStart('#', ' ', '*').TrimEnd(':', ' ', '*');
            if (IsNamesHeading(key) && contributions.Count > 0) break;
            if (IsNamesHeading(key) || IsContributionsHeading(key)) { inContributions = true; continue; }
            if (trimmed.StartsWith("Installation:", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Disclaimer:", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("What's new", StringComparison.OrdinalIgnoreCase)) continue;

            if (trimmed.StartsWith('#'))
            {
                var heading = CleanHeading(trimmed.TrimStart('#'));
                inContributions = false;
                if (heading.Contains("What's New", StringComparison.OrdinalIgnoreCase)) { headingArea = headingKind = null; continue; }
                headingKind = KindOf(heading);   // "### Fixes": a tag for its lines, not an area
                headingArea = heading.Length == 0 || headingKind != null ? null : heading;
                last = null;
                continue;
            }

            int indent = line.Length - line.TrimStart().Length;
            bool bullet = trimmed.StartsWith("- ") || trimmed.StartsWith("* ");
            var body = bullet ? trimmed[2..].Trim() : trimmed;

            if (inContributions) { if (bullet) contributions.Add(body); continue; }

            if (bullet && indent >= 2 && last != null) { last.Subs.Add(body); continue; }

            // "Area: Kind: text", with either part left out.
            string? area = headingArea, kind = headingKind;
            bool areaRead = false;
            for (var m = AreaPrefix.Match(body); m.Success && !m.Groups["area"].Value.Contains("http", StringComparison.OrdinalIgnoreCase); m = AreaPrefix.Match(body))
            {
                var word = m.Groups["area"].Value.Trim();
                if (KindOf(word) is { } tagged) kind = tagged;
                else if (!areaRead) { area = word; areaRead = true; }
                else break;
                body = m.Groups["text"].Value.Trim();
            }
            if (body.Length > 0 && (areaRead || kind != null)) body = char.ToUpperInvariant(body[0]) + body[1..];
            last = new ReleaseChange(body, new List<string>(), kind);
            GroupFor(area).Changes.Add(last);
        }

        // Areas in the order the note mentions them, loose lines last; inside an area, what is new comes before fixes.
        var ordered = groups.OrderBy(g => g.Area == null ? 1 : 0)
            .Select(g => g with { Changes = g.Changes.OrderBy(c => KindRank(c.Kind)).ToList() }).ToList();
        return new ReleaseNote(tag, version, ordered, contributions);
    }

    private static bool IsContributionsHeading(string key) =>
        key.Equals("Contributions", StringComparison.OrdinalIgnoreCase) || key.Equals("Pull requests", StringComparison.OrdinalIgnoreCase);

    private static bool IsNamesHeading(string key) =>
        key.Equals("Contributors", StringComparison.OrdinalIgnoreCase) || key.Equals("Contributor", StringComparison.OrdinalIgnoreCase);

    // The tags, in the order they are listed. Colours are the Tag.* brushes of the theme.
    private static readonly (string Kind, string Words)[] ReleaseKinds =
    {
        ("New", "new|new features?|features?|added"), ("Security", "security"), ("Improved", "improved|improvements?|enhanced"),
        ("Updated", "updates?|updated"), ("Changed", "changed|changes"), ("Refactored", "refactor|refactored"),
        ("Fixed", "fix|fixed|fixes|bug ?fix(es)?"), ("Removed", "removed"),
    };

    private static string? KindOf(string word) =>
        ReleaseKinds.FirstOrDefault(k => Regex.IsMatch(word.Trim(), $"^({k.Words})$", RegexOptions.IgnoreCase)).Kind;

    private static int KindRank(string? kind)
    {
        var at = Array.FindIndex(ReleaseKinds, k => k.Kind == kind);
        return at < 0 ? ReleaseKinds.Length : at;
    }

    // "### 🏠 Home (Coming Soon)" -> "Home (Coming Soon)": emoji and symbols at the start are dropped.
    private static string CleanHeading(string heading)
    {
        var h = heading.Replace("**", "").Trim();
        int i = 0;
        while (i < h.Length && !char.IsLetterOrDigit(h[i])) i++;
        return h[i..].Trim();
    }

    private void RenderRelease(ReleaseNote note, bool latest)
    {
        ReleaseReaderContent.Children.Clear();
        if (CanUpdateTo(note)) ReleaseReaderContent.Children.Add(UpdateBanner());

        // Header: the version, big, with its tags; then a one-line map of what the release touches.
        var header = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
        header.Children.Add(new TextBlock
        {
            Text = note.Tag,
            FontFamily = (FontFamily)FindResource("Font.Display"),
            FontSize = (double)FindResource("Type.Display"),
            FontWeight = FontWeights.Bold,
            Foreground = ThemeBrushes.Get("Text.Heading"),
            VerticalAlignment = VerticalAlignment.Center
        });
        if (latest) header.Children.Add(ReleaseTag(Localizer.T("Latest"), "Accent", 12));
        if (note.Tag.TrimStart('v', 'V') == LauncherUpdateService.CurrentVersionString.TrimStart('v', 'V'))
            header.Children.Add(ReleaseTag(Localizer.T("Installed"), "Neutral", 12));
        ReleaseReaderContent.Children.Add(header);

        int total = note.Groups.Sum(g => g.Changes.Count);
        int areas = note.Groups.Count(g => g.Area != null);
        var summary = $"{total} {Localizer.T(total == 1 ? "change" : "changes")}";
        if (areas > 1) summary += $"  ·  {areas} {Localizer.T("areas")}";
        ReleaseReaderContent.Children.Add(new TextBlock
        {
            Text = summary,
            FontSize = (double)FindResource("Type.Small"),
            Foreground = ThemeBrushes.Get("Text.Tertiary"),
            Margin = new Thickness(0, 6, 0, 16)
        });

        // The changes are their own panel, so a filter redraws them without moving the chips (or the keyboard focus).
        var body = new StackPanel();
        Grid.SetIsSharedSizeScope(body, true);   // every area's tags get one width, so the texts line up in any language
        if (ReleaseFilters(note, body) is { } filters) ReleaseReaderContent.Children.Add(filters);

        // A hairline closes the header; the body starts below it.
        ReleaseReaderContent.Children.Add(new Border { Height = 1, Background = ThemeBrushes.Get("Border.Divider"), Margin = new Thickness(0, 8, 0, 8) });
        FillReleaseBody(body, note, null);
        if (total == 0 && _latestReleaseUrl is { Length: > 0 } releasePage)
            body.Children.Add(ReleaseText($"[{Localizer.T("The change list is on the release page")}]({releasePage})", 14, "Text.Body"));
        ReleaseReaderContent.Children.Add(body);

        // Contributions: one line each (what, and thanks to whom), apart from the changes.
        if (note.Contributions.Count > 0)
        {
            var foot = new StackPanel { Margin = new Thickness(0, 12, 0, 0) };
            foot.Children.Add(new Border { Height = 1, Background = ThemeBrushes.Get("Border.Subtle"), Margin = new Thickness(0, 0, 0, 18) });
            foot.Children.Add(new TextBlock
            {
                Text = Localizer.T("Contributions"),
                FontSize = (double)FindResource("Type.BodyStrong"),
                FontWeight = FontWeights.SemiBold,
                Foreground = ThemeBrushes.Get("Text.Heading"),
                Margin = new Thickness(0, 0, 0, 12)
            });
            foreach (var c in note.Contributions)
            {
                var row = new Grid { Margin = new Thickness(0, 0, 0, 10) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.Children.Add(new Ellipse
                {
                    Width = 4, Height = 4, Fill = ThemeBrushes.Get("Text.Tertiary"),
                    HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(1, 9, 0, 0)
                });
                var line = ReleaseText(c, 13, "Text.Secondary");
                Grid.SetColumn(line, 1);
                row.Children.Add(line);
                foot.Children.Add(row);
            }
            ReleaseReaderContent.Children.Add(foot);
        }

        // Step to the neighbouring releases without going back to the timeline.
        int index = _releaseNotes.IndexOf(note);
        var nav = new Grid { Margin = new Thickness(0, 28, 0, 0) };
        nav.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        nav.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        if (index > 0) nav.Children.Add(ReleaseStep(_releaseNotes[index - 1], newer: true));
        if (index >= 0 && index < _releaseNotes.Count - 1)
        {
            var older = ReleaseStep(_releaseNotes[index + 1], newer: false);
            Grid.SetColumn(older, 1);
            nav.Children.Add(older);
        }
        ReleaseReaderContent.Children.Add(nav);
    }

    /// <summary>One chip per tag in the release, with its count: a click shows only those changes. Null when there is nothing to tell apart.</summary>
    private FrameworkElement? ReleaseFilters(ReleaseNote note, StackPanel body)
    {
        var all = note.Groups.SelectMany(g => g.Changes).ToList();
        var kinds = all.Where(c => c.Kind != null).GroupBy(c => c.Kind!).OrderBy(g => KindRank(g.Key)).ToList();
        if (kinds.Count < 2) return null;

        var row = new WrapPanel();
        void Add(string? kind, string label, int count)
        {
            var content = new StackPanel { Orientation = Orientation.Horizontal };
            if (kind != null)
                content.Children.Add(new Ellipse { Width = 7, Height = 7, Fill = ThemeBrushes.Get($"Tag.{kind}.Text"), Margin = new Thickness(0, 0, 7, 0), VerticalAlignment = VerticalAlignment.Center });
            content.Children.Add(new TextBlock { Text = Localizer.T(label), VerticalAlignment = VerticalAlignment.Center });
            content.Children.Add(new TextBlock { Text = count.ToString(), Foreground = ThemeBrushes.Get("Text.Tertiary"), Margin = new Thickness(7, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
            var chip = new RadioButton
            {
                Style = (Style)FindResource("ReleaseFilterChip"),
                GroupName = "ReleaseFilter",
                Content = content,
                IsChecked = kind == null
            };
            AutomationProperties.SetName(chip, $"{Localizer.T(label)} {count}");
            WhenChecked(chip, () => FillReleaseBody(body, note, kind));
            row.Children.Add(chip);
        }
        Add(null, "All", all.Count);
        foreach (var g in kinds) Add(g.Key, g.Key, g.Count());
        return row;
    }

    // One block per area. The area sits in a fixed left column; beside it each change has its tag in a column of one
    // width (a small bullet when it has none).
    private void FillReleaseBody(StackPanel body, ReleaseNote note, string? filter)
    {
        body.Children.Clear();
        bool tagged = note.Groups.Any(g => g.Changes.Any(c => c.Kind != null));
        foreach (var g in note.Groups)
        {
            var changes = g.Changes.Where(c => filter == null || c.Kind == filter).ToList();
            if (changes.Count == 0) continue;
            var block = new Grid();
            block.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            block.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var frame = new Border
            {
                BorderBrush = ThemeBrushes.Get("Border.Subtle"),
                BorderThickness = new Thickness(0, body.Children.Count == 0 ? 0 : 1, 0, 0),
                Padding = new Thickness(0, 18, 0, 6),
                Child = block
            };
            block.Children.Add(new TextBlock
            {
                Text = g.Area ?? Localizer.T("General"),
                FontSize = 13,
                LineHeight = 22,
                FontWeight = FontWeights.SemiBold,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 20, 0),
                VerticalAlignment = VerticalAlignment.Top,
                Foreground = ThemeBrushes.Get(g.Area == null ? "Text.Tertiary" : "Text.Heading")
            });

            var lines = new StackPanel();
            Grid.SetColumn(lines, 1);
            foreach (var c in changes)
            {
                var item = new Grid { Margin = new Thickness(0, 0, 0, 14) };
                item.ColumnDefinitions.Add(tagged
                    ? new ColumnDefinition { Width = GridLength.Auto, SharedSizeGroup = "ReleaseKind" }
                    : new ColumnDefinition { Width = new GridLength(18) });
                item.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                if (c.Kind != null)
                    item.Children.Add(ReleaseKindMark(c.Kind));
                else
                    item.Children.Add(new Ellipse
                    {
                        Width = 4, Height = 4, Fill = ThemeBrushes.Get("Text.Tertiary"),
                        HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(1, 10, 0, 0)
                    });
                var col = new StackPanel();
                Grid.SetColumn(col, 1);
                col.Children.Add(ReleaseText(c.Text, 14, "Text.Body"));
                foreach (var sub in c.Subs)
                {
                    var subRow = new Grid { Margin = new Thickness(0, 8, 0, 0) };
                    subRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
                    subRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    subRow.Children.Add(new Border
                    {
                        Width = 7, Height = 1, Background = ThemeBrushes.Get("Text.Tertiary"),
                        HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 10, 0, 0)
                    });
                    var st = ReleaseText(sub, 13, "Text.Secondary");
                    Grid.SetColumn(st, 1);
                    subRow.Children.Add(st);
                    col.Children.Add(subRow);
                }
                item.Children.Add(col);
                lines.Children.Add(item);
            }
            block.Children.Add(lines);
            body.Children.Add(frame);
        }
    }

    // The tag of one change: a dot and the word in the tag's colour, no box, on the first line of the text.
    private FrameworkElement ReleaseKindMark(string kind)
    {
        var colour = ThemeBrushes.Get($"Tag.{kind}.Text");
        var mark = new StackPanel { Orientation = Orientation.Horizontal, Height = 22, Margin = new Thickness(0, -1, 22, 0), VerticalAlignment = VerticalAlignment.Top };
        mark.Children.Add(new Ellipse { Width = 6, Height = 6, Fill = colour, Margin = new Thickness(0, 1, 9, 0), VerticalAlignment = VerticalAlignment.Center });
        mark.Children.Add(new TextBlock
        {
            Text = Localizer.T(kind),
            FontSize = (double)FindResource("Type.Small"),
            FontWeight = FontWeights.SemiBold,
            Foreground = colour,
            VerticalAlignment = VerticalAlignment.Center
        });
        return mark;
    }

    private Button ReleaseStep(ReleaseNote target, bool newer)
    {
        var caption = new TextBlock
        {
            Text = Localizer.T(newer ? "Newer" : "Older"),
            FontSize = (double)FindResource("Type.Caption"),
            Foreground = ThemeBrushes.Get("Text.Tertiary"),
            HorizontalAlignment = newer ? HorizontalAlignment.Left : HorizontalAlignment.Right
        };
        var title = new TextBlock
        {
            Text = newer ? "\u2190  " + target.Tag : target.Tag + "  \u2192",
            FontSize = 14,
            FontWeight = FontWeights.SemiBold,
            Foreground = ThemeBrushes.Get("Text.Primary"),
            HorizontalAlignment = newer ? HorizontalAlignment.Left : HorizontalAlignment.Right,
            Margin = new Thickness(0, 2, 0, 0)
        };
        var content = new StackPanel();
        content.Children.Add(caption);
        content.Children.Add(title);
        var button = new Button
        {
            Style = (Style)FindResource("SecondaryButton"),
            Content = content,
            Height = double.NaN,
            Padding = new Thickness(16, 10, 16, 10),
            MinWidth = 150,
            HorizontalAlignment = newer ? HorizontalAlignment.Left : HorizontalAlignment.Right,
            HorizontalContentAlignment = newer ? HorizontalAlignment.Left : HorizontalAlignment.Right
        };
        AutomationProperties.SetName(button, Localizer.T(newer ? "Newer" : "Older") + " " + target.Tag);
        button.Click += (_, _) =>
        {
            var item = ReleaseVersionList.Items.OfType<ListBoxItem>().FirstOrDefault(i => ReferenceEquals(i.Tag, target));
            if (item == null) return;
            ReleaseVersionList.SelectedItem = item;
            ReleaseVersionList.ScrollIntoView(item);
        };
        return button;
    }

    // Group heading between version lines, styled like the sidebar's category labels so it never reads as a
    // clickable version: small grey caption, a hairline running out to the right, and only a faint tick on the thread.
    private static ListBoxItem TimelineHeader(string line, int releases, bool first)
    {
#if AVALONIA
        var tick = new Border
        {
            Width = 5, Height = 1, Background = ThemeBrushes.Get("Border.Strong"), Margin = new Thickness(13, 0, 0, 10),
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom
        };
        var label = new TextBlock
        {
            Text = $"{line}  ·  {releases} {Localizer.T(releases == 1 ? "release" : "releases")}",
            FontSize = 11, Foreground = ThemeBrushes.Get("Text.Tertiary"), VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(label, Dock.Left);
        var rule = new Border
        {
            Height = 1, Background = ThemeBrushes.Get("Border.Divider"), Margin = new Thickness(10, 1, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        };
        var row = new DockPanel { VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(38, 0, 8, 4), Children = { label, rule } };
        var root = new Grid { Children = { tick, row } };
        return new ListBoxItem
        {
            Template = new Avalonia.Controls.Templates.FuncControlTemplate<ListBoxItem>((_, _) => root),
            Height = first ? 24 : 42,
            MinHeight = 0,
            Focusable = false,
            IsHitTestVisible = false
        };
#else
        var tick = new FrameworkElementFactory(typeof(Border));
        tick.SetValue(FrameworkElement.WidthProperty, 5.0);
        tick.SetValue(FrameworkElement.HeightProperty, 1.0);
        tick.SetValue(Border.BackgroundProperty, ThemeBrushes.Get("Border.Strong"));
        tick.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);
        tick.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Bottom);
        tick.SetValue(FrameworkElement.MarginProperty, new Thickness(13, 0, 0, 10));

        var label = new FrameworkElementFactory(typeof(TextBlock));
        label.SetValue(TextBlock.TextProperty, $"{line}  ·  {releases} {Localizer.T(releases == 1 ? "release" : "releases")}");
        label.SetValue(TextBlock.FontSizeProperty, 11.0);
        label.SetValue(TextBlock.ForegroundProperty, ThemeBrushes.Get("Text.Tertiary"));
        label.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
        label.SetValue(DockPanel.DockProperty, Dock.Left);

        var rule = new FrameworkElementFactory(typeof(Border));
        rule.SetValue(FrameworkElement.HeightProperty, 1.0);
        rule.SetValue(Border.BackgroundProperty, ThemeBrushes.Get("Border.Divider"));
        rule.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        rule.SetValue(FrameworkElement.MarginProperty, new Thickness(10, 1, 0, 0));

        var row = new FrameworkElementFactory(typeof(DockPanel));
        row.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Bottom);
        row.SetValue(FrameworkElement.MarginProperty, new Thickness(38, 0, 8, 4));
        row.AppendChild(label);
        row.AppendChild(rule);

        var root = new FrameworkElementFactory(typeof(Grid));
        root.AppendChild(tick);
        root.AppendChild(row);
        return new ListBoxItem
        {
            Template = new ControlTemplate(typeof(ListBoxItem)) { VisualTree = root },
            Height = first ? 24 : 42,
            Focusable = false,
            IsHitTestVisible = false
        };
#endif
    }

    private Border ReleaseTag(string text, string kind, double left = 8) => new()
    {
        Background = ThemeBrushes.Get(kind == "Accent" ? "Badge.InfoSurface" : "Surface.Elevated"),
        CornerRadius = new CornerRadius(5),
        Padding = new Thickness(6, 1, 6, 2),
        Margin = new Thickness(left, 0, 0, 0),
        VerticalAlignment = VerticalAlignment.Center,
        Child = new TextBlock
        {
            Text = text,
            FontSize = (double)FindResource("Type.Caption"),
            FontWeight = FontWeights.SemiBold,
            Foreground = ThemeBrushes.Get(kind == "Accent" ? "Accent.Light" : "Text.Secondary")
        }
    };

    // One line of note text with its markdown turned into real inlines.
    private TextBlock ReleaseText(string text, double size, string brush)
    {
        var tb = new TextBlock
        {
            FontSize = size,
            LineHeight = size + 8,
            TextWrapping = TextWrapping.Wrap,
            Foreground = ThemeBrushes.Get(brush)
        };
#if AVALONIA
        var inlines = tb.Inlines ??= new Avalonia.Controls.Documents.InlineCollection();
        int at = 0;
        foreach (Match m in InlineToken.Matches(text))
        {
            if (m.Index > at) inlines.Add(new Avalonia.Controls.Documents.Run(text[at..m.Index]));
            if (m.Groups["url"].Success)
            {
                var link = new AmericasLauncher.Controls.LinkText
                {
                    Text = m.Groups["ltext"].Value,
                    NavigateUri = m.Groups["url"].Value,
                    Underline = false,
                    FontSize = size,
                    Foreground = ThemeBrushes.Get("Text.LinkSoft")
                };
                ToolTip.SetTip(link, m.Groups["url"].Value);
                link.RequestNavigate += (_, e) =>
                {
                    ExternalLink.Open(e.Uri.AbsoluteUri);
                };
                inlines.Add(new Avalonia.Controls.Documents.InlineUIContainer(link) { BaselineAlignment = BaselineAlignment.TextBottom });
            }
            else if (m.Groups["bold"].Success)
                inlines.Add(new Avalonia.Controls.Documents.Run(m.Groups["bold"].Value)
                {
                    FontWeight = FontWeight.Bold,
                    Foreground = ThemeBrushes.Get("Text.Primary")
                });
            else
                inlines.Add(new Avalonia.Controls.Documents.Run(" " + m.Groups["code"].Value + " ")
                {
                    FontFamily = new FontFamily("Cascadia Mono, Consolas, DejaVu Sans Mono, monospace"),
                    FontSize = size - 1,
                    Background = ThemeBrushes.Get("Surface.Elevated"),
                    Foreground = ThemeBrushes.Get("Text.Primary")
                });
            at = m.Index + m.Length;
        }
        if (at < text.Length) inlines.Add(new Avalonia.Controls.Documents.Run(text[at..]));
        // A fixed line height cuts off the lower half of a line that holds a link control.
        if (inlines.Any(i => i is Avalonia.Controls.Documents.InlineUIContainer)) tb.LineHeight = double.NaN;
#else
        int at = 0;
        foreach (Match m in InlineToken.Matches(text))
        {
            if (m.Index > at) tb.Inlines.Add(new Run(text[at..m.Index]));
            if (m.Groups["url"].Success)
            {
                var link = new Hyperlink(new Run(m.Groups["ltext"].Value))
                {
                    NavigateUri = new Uri(m.Groups["url"].Value),
                    Foreground = ThemeBrushes.Get("Text.LinkSoft"),
                    TextDecorations = null,
                    ToolTip = m.Groups["url"].Value
                };
                link.RequestNavigate += (_, e) =>
                {
                    try { AmericasLauncher.Services.ExternalLink.Open(e.Uri.AbsoluteUri); } catch { }
                };
                link.MouseEnter += (_, _) => link.TextDecorations = TextDecorations.Underline;
                link.MouseLeave += (_, _) => link.TextDecorations = null;
                tb.Inlines.Add(link);
            }
            else if (m.Groups["bold"].Success)
                tb.Inlines.Add(new Bold(new Run(m.Groups["bold"].Value)) { Foreground = ThemeBrushes.Get("Text.Primary") });
            else
                tb.Inlines.Add(new Run(" " + m.Groups["code"].Value + " ")
                {
                    FontFamily = new FontFamily("Cascadia Mono, Consolas"),
                    FontSize = size - 1,
                    Background = ThemeBrushes.Get("Surface.Elevated"),
                    Foreground = ThemeBrushes.Get("Text.Primary")
                });
            at = m.Index + m.Length;
        }
        if (at < text.Length) tb.Inlines.Add(new Run(text[at..]));
#endif
        return tb;
    }
}
