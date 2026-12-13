// SPDX-License-Identifier: GPL-2.0-only
using System.Reflection;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Documents;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AmericasLauncher.Services;

// The screen half of Localizer (Avalonia): walks the open windows and swaps their text.
public static partial class Localizer
{
    private sealed class Slot { public string? Original; public string? Shown; }
    private sealed class Entry { public readonly Slot[] Slots = { new(), new(), new(), new(), new() }; }

    private static readonly ConditionalWeakTable<object, Entry> Entries = new();
    private static DispatcherTimer? _timer;

    /// <summary>Sets the language and updates every open window. A timer keeps translating text that code sets later.</summary>
    public static void SetLanguage(string language)
    {
        Language = language switch
        {
            Russian => Russian,
            Ukrainian or "uk-UA" => Ukrainian,
            Romanian or "ro-RO" => Romanian,
            Spanish => Spanish,
            Thai => Thai,
            Italian => Italian,
            French => French,
            Turkish => Turkish,
            Polish => Polish,
            Portuguese => Portuguese,
            Persian => Persian,
            Arabic => Arabic,
            SimplifiedChinese or SimplifiedChineseRegion => SimplifiedChinese,
            TraditionalChinese or "zh-TW" or "zh-HK" or "zh-MO" => TraditionalChinese,
            Catalan => Catalan,
            Galician => Galician,
            German => German,
            Dutch => Dutch,
            _ => English
        };
        Cache.Clear();
        ApplyAll();
        if (Translating)
        {
            _timer ??= new DispatcherTimer(TimeSpan.FromMilliseconds(300), DispatcherPriority.Background, OnTick);
            _timer.Start();
        }
        else
        {
            _timer?.Stop();
        }
    }

    /// <summary>One pass in this many while no launcher window is in front (about 2 s at 300 ms).</summary>
    private const int IdleEvery = 7;
    private static int _idleTicks;
    private static readonly HashSet<Avalonia.Controls.Window> Watched = new();

    // As on Windows: with no launcher window in front, one pass in IdleEvery is enough (a game may be running), and a
    // hidden or minimized launcher shows no text, so it is skipped. Activating a window translates it at once.
    private static void OnTick(object? sender, EventArgs e)
    {
        if (!AnyWindowShown(out var active)) return;
        if (!active && ++_idleTicks % IdleEvery != 0) return;
        ApplyAll();
    }

    private static bool AnyWindowShown(out bool active)
    {
        active = false;
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime life) return false;
        var shown = false;
        foreach (var window in life.Windows.ToArray())
        {
            if (Watched.Add(window))
            {
                window.Activated += (_, _) => { if (Translating) ApplyAll(); };
                window.Closed += (_, _) => Watched.Remove(window);
            }
            if (!window.IsVisible || window.WindowState == WindowState.Minimized) continue;
            shown = true;
            active |= window.IsActive;
        }
        return shown;
    }

    public static void ApplyAll()
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime life) return;
        foreach (var window in life.Windows.ToArray())
            Apply(window);
    }

    /// <summary>Translates (or, in English, restores) the text under <paramref name="root"/>.</summary>
    public static void Apply(AvaloniaObject root)
    {
        if (root is Window window)
        {
            var direction = RightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            if (window.FlowDirection != direction) window.SetCurrentValue(Visual.FlowDirectionProperty, direction);
        }
        try { Walk(root, new HashSet<AvaloniaObject>()); }
        catch { /* the interface must never break over a translation */ }
    }

    private static void Walk(AvaloniaObject d, HashSet<AvaloniaObject> seen)
    {
        if (!seen.Add(d)) return;
        // Third-party output and the original release notes, not launcher UI.
        if (d is AmericasLauncher.Controls.AnsiLogBox || d is Control { Name: "ReleaseNotesPanel" }) return;
        // One control that can't be translated must not stop the walk: the controls after it would keep the old language.
        try { Handle(d); }
        catch { /* the interface must never break over a translation */ }
        // The children are copied first: setting a Run's text changes the collection being enumerated.
        if (d is TextBlock { Inlines: { } inlines })
            foreach (var inline in inlines.ToArray()) Walk(inline, seen);
        if (d is ILogical logical)
            foreach (var child in logical.GetLogicalChildren().ToArray())
                if (child is AvaloniaObject c) Walk(c, seen);
        if (d is Visual visual)
            foreach (var child in visual.GetVisualChildren().ToArray())
                Walk(child, seen);
    }

    private static void Handle(AvaloniaObject d)
    {
        if (d is TextBlock tb && (tb.IsSet(TextBlock.TextProperty) || Language == Thai || Entries.TryGetValue(tb, out _)))
        {
            var t = Next(tb, 0, tb.Text);
            if (t != null) tb.SetCurrentValue(TextBlock.TextProperty, t);
        }
        else if (d is Run run)
        {
            var t = Next(run, 0, run.Text);
            if (t != null) run.SetCurrentValue(Run.TextProperty, t);
        }

        // Drop-down entries are translated too; the closed box is refreshed so it shows the new text.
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
        if (d is Avalonia.Controls.Window w && !string.IsNullOrEmpty(w.Title))
        {
            var t = Next(w, 4, w.Title);
            if (t != null) w.SetCurrentValue(Avalonia.Controls.Window.TitleProperty, t);
        }
        if (d is Control fe && ToolTip.GetTip(fe) is string tip)
        {
            var t = Next(fe, 2, tip);
            if (t != null) fe.SetCurrentValue(ToolTip.TipProperty, t);
        }
    }

    private static readonly MethodInfo? UpdateSelectionBoxItem =
        typeof(ComboBox).GetMethod("UpdateSelectionBoxItem", BindingFlags.Instance | BindingFlags.NonPublic);

    /// <summary>Makes the closed box show the translated copy of the selected entry.</summary>
    private static void RefreshSelectionBox(ComboBox combo)
    {
        try
        {
            if (UpdateSelectionBoxItem?.GetParameters().Length == 1)
                UpdateSelectionBoxItem.Invoke(combo, [combo.SelectedItem]);
            else
            {
                var i = combo.SelectedIndex;
                combo.SelectedIndex = -1;
                combo.SelectedIndex = i;
            }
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
        if (!Translating)
        {
            if (Entries.TryGetValue(owner, out var back) && back.Slots[slot].Original is { } original)
                return original == current ? null : original;
            var english = ToEnglish(current);
            return english == current ? null : english;
        }
        if (!Entries.TryGetValue(owner, out var entry))
        {
            if (T(current) == current) return null;
            entry = Entries.GetOrCreateValue(owner);
        }
        var s = entry.Slots[slot];
        if (s.Shown == null || current != s.Shown) s.Original = current;
        var target = T(s.Original!);
        s.Shown = target;
        return target == current ? null : target;
    }
}

/// <summary>MessageBox with the text and title in the launcher language.</summary>
public static class LocBox
{
    public static MessageBoxResult Show(string text, string caption, MessageBoxButton button, MessageBoxImage icon) =>
        MessageBox.Show(Localizer.T(text), Localizer.T(caption), button, icon);

    public static MessageBoxResult Show(Window owner, string text, string caption, MessageBoxButton button, MessageBoxImage icon) =>
        MessageBox.Show(owner, Localizer.T(text), Localizer.T(caption), button, icon);
}
