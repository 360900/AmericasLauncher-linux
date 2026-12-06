// SPDX-License-Identifier: GPL-2.0-only
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;

namespace AmericasLauncher.Services;

// The screen half of Localizer: walks the open windows and swaps their text.
public static partial class Localizer
{
    // ---------------------------------------------------------------- the screen

    private sealed class Slot { public string? Original; public string? Shown; }
    private sealed class Entry { public readonly Slot[] Slots = { new(), new(), new(), new(), new() }; }

    private static readonly ConditionalWeakTable<object, Entry> Entries = new();
    private static DispatcherTimer? _timer;

    /// <summary>Sets the language and updates every open window. Translations use a timer for text set later.</summary>
    public static void SetLanguage(string language)
    {
        Language = language switch
        {
            Russian => Russian,
            Spanish => Spanish,
            Thai => Thai,
            Italian => Italian,
            French => French,
            Turkish => Turkish,
            Polish => Polish,
            Portuguese => Portuguese,
            Persian => Persian,
            SimplifiedChinese or SimplifiedChineseRegion => SimplifiedChinese,
            _ => English
        };
        Cache.Clear();
        ApplyAll();
        if (Translating)
        {
            _timer ??= new DispatcherTimer(DispatcherPriority.Background, Application.Current.Dispatcher) { Interval = TimeSpan.FromMilliseconds(300) };
            _timer.Tick -= OnTick;
            _timer.Tick += OnTick;
            _timer.Start();
        }
        else
        {
            _timer?.Stop();
        }
    }

    private static void OnTick(object? sender, EventArgs e) => ApplyAll();

    public static void ApplyAll()
    {
        if (Application.Current == null) return;
        foreach (Window window in Application.Current.Windows)
            Apply(window);
    }

    /// <summary>Translates (or, in English, restores) the text under <paramref name="root"/>.</summary>
    public static void Apply(DependencyObject root)
    {
        if (root is Window window)
        {
            var direction = RightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            if (window.FlowDirection != direction) window.SetCurrentValue(FrameworkElement.FlowDirectionProperty, direction);
            if (RightToLeft)
                window.SetCurrentValue(FrameworkElement.LanguageProperty, System.Windows.Markup.XmlLanguage.GetLanguage("fa-IR"));
            else if (window.Language.IetfLanguageTag == "fa-IR")
                window.ClearValue(FrameworkElement.LanguageProperty);
        }
        try { Walk(root, new HashSet<DependencyObject>()); }
        catch { /* the interface must never break over a translation */ }
    }

    private static void Walk(DependencyObject d, HashSet<DependencyObject> seen)
    {
        if (!seen.Add(d)) return;
        // These are third-party output and the original release notes, not launcher UI.
        if (d is AmericasLauncher.Controls.AnsiLogBox || d is FrameworkElement { Name: "ReleaseNotesPanel" }) return;
        // One control that can't be translated must not stop the walk: the controls after it would keep the old language.
        try { Handle(d); }
        catch { /* the interface must never break over a translation */ }
        // The children are copied first: setting a Run's text changes the inline collection being enumerated, which
        // threw and ended the walk there. Switching back to English runs one pass only, so later pages kept the old language.
        foreach (var child in LogicalTreeHelper.GetChildren(d).Cast<object>().ToArray())
            if (child is DependencyObject c) Walk(c, seen);
        if (d is Visual or System.Windows.Media.Media3D.Visual3D)
        {
            var n = VisualTreeHelper.GetChildrenCount(d);
            for (var i = 0; i < n; i++) Walk(VisualTreeHelper.GetChild(d, i), seen);
        }
    }

    private static void Handle(DependencyObject d)
    {
        // Text set by code or binding is set with SetCurrentValue, so a binding stays in place.
        if (d is TextBlock tb && (tb.ReadLocalValue(TextBlock.TextProperty) != DependencyProperty.UnsetValue || Language == Thai || Entries.TryGetValue(tb, out _)))
        {
            var t = Next(tb, 0, tb.Text);
            if (t != null) tb.SetCurrentValue(TextBlock.TextProperty, t);
        }
        else if (d is Run run)
        {
            var t = Next(run, 0, run.Text);
            if (t != null) run.SetCurrentValue(Run.TextProperty, t);
        }

        // Drop-down entries are translated too. The closed box keeps a copy of the selected entry, so it is
        // refreshed after a change; otherwise it would keep showing the item's old English text.
        if (d is ComboBox combo)
        {
            var changed = false;
            foreach (var item in combo.Items)
            {
                if (item is not ComboBoxItem ci || ci.Content is not string itemText) continue;
                var itemTranslation = Next(ci, 1, itemText);
                if (itemTranslation == null) continue;
                ci.SetCurrentValue(ContentControl.ContentProperty, itemTranslation);
                changed = true;
            }
            if (changed) RefreshSelectionBox(combo);
        }
        else if (d is ContentControl cc && cc.Content is string content)
        {
            var t = Next(cc, 1, content);
            if (t != null) cc.SetCurrentValue(ContentControl.ContentProperty, t);
        }
        if (d is HeaderedContentControl hc && hc.Header is string header)
        {
            var t = Next(hc, 3, header);
            if (t != null) hc.SetCurrentValue(HeaderedContentControl.HeaderProperty, t);
        }
        if (d is Window w && !string.IsNullOrEmpty(w.Title))
        {
            var t = Next(w, 4, w.Title);
            if (t != null) w.SetCurrentValue(Window.TitleProperty, t);
        }
        if (d is FrameworkElement fe && fe.ToolTip is string tip)
        {
            var t = Next(fe, 2, tip);
            if (t != null) fe.SetCurrentValue(FrameworkElement.ToolTipProperty, t);
        }
    }

    private static readonly MethodInfo? UpdateSelectionBoxItem =
        typeof(ComboBox).GetMethod("UpdateSelectionBoxItem", BindingFlags.Instance | BindingFlags.NonPublic);

    /// <summary>Makes the closed box show the translated copy of the selected entry.</summary>
    private static void RefreshSelectionBox(ComboBox combo)
    {
        try
        {
            if (UpdateSelectionBoxItem != null) UpdateSelectionBoxItem.Invoke(combo, null);
            else combo.Items.Refresh();
        }
        catch { /* the interface must never break over a translation */ }
    }

    /// <summary>
    /// The text to show for one property, or null when it already shows it. A property is remembered by its English original;
    /// text that code changed since the last pass is a new original.
    /// </summary>
    private static string? Next(object owner, int slot, string? current)
    {
        if (string.IsNullOrEmpty(current)) return null;
        // Back in English: any text still in another language's translation goes back to its English original.
        // This does not depend on what was remembered for the control, so nothing is left in the old language.
        if (!Translating)
        {
            // The remembered English original also restores text with placeholders, which the exact map cannot reverse.
            if (Entries.TryGetValue(owner, out var back) && back.Slots[slot].Original is { } original)
                return original == current ? null : original;
            var english = ToEnglish(current);
            return english == current ? null : english;
        }
        if (!Entries.TryGetValue(owner, out var entry))
        {
            if (!Translating) return null;
            if (T(current) == current) return null;
            entry = Entries.GetOrCreateValue(owner);
        }
        var s = entry.Slots[slot];
        if (s.Shown == null || current != s.Shown) s.Original = current;
        var target = Translating ? T(s.Original!) : s.Original!;
        s.Shown = target;
        return target == current ? null : target;
    }
}

/// <summary>MessageBox with the text and title in the launcher language.</summary>
public static class LocBox
{
    public static MessageBoxResult Show(string text, string caption, MessageBoxButton button, MessageBoxImage icon) =>
        Localizer.RightToLeft
            ? PersianMessageBox.Show(null, Localizer.T(text), Localizer.T(caption), button, icon)
            : MessageBox.Show(Localizer.T(text), Localizer.T(caption), button, icon);

    public static MessageBoxResult Show(Window owner, string text, string caption, MessageBoxButton button, MessageBoxImage icon) =>
        Localizer.RightToLeft
            ? PersianMessageBox.Show(owner, Localizer.T(text), Localizer.T(caption), button, icon)
            : MessageBox.Show(owner, Localizer.T(text), Localizer.T(caption), button, icon);
}
