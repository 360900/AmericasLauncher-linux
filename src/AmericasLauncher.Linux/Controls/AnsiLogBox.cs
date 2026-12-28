// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using AmericasLauncher.Services;

namespace AmericasLauncher.Controls;

/// <summary>Read-only, selectable log with ANSI colors (the WPF build's RichTextBox log).</summary>
public sealed class AnsiLogBox : ScrollViewer
{
    private const int MaxChars = 30_000;
    private const int MaxLines = 300;
    private readonly Queue<LineInfo> _lines = new();
    private sealed class LineInfo(int length, int inlines) { public int Length = length; public int Inlines = inlines; }
    private readonly Dictionary<Color, IBrush> _brushes = new();
    private readonly SelectableTextBlock _text = new() { TextWrapping = TextWrapping.Wrap };
    private int _charCount;
    private RunnerLog? _source;
    private long _first;
    private long _next;

    protected override Type StyleKeyOverride => typeof(ScrollViewer);

    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<AnsiLogBox, bool>(nameof(IsReadOnly), true);
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

    public AnsiLogBox()
    {
        HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        _text.Inlines = new InlineCollection();
        Content = _text;
        PropertyChanged += (_, e) => { if (e.Property == IsVisibleProperty && IsVisible) RefreshLog(); };
    }

    /// <summary>The text on screen, for Copy or save log.</summary>
    internal string PlainText => string.Concat(_text.Inlines!.Select(i => i is Run run ? run.Text : i is LineBreak ? "\n" : ""));

    internal string? RunnerKey => _source?.Key;

    internal bool BindLog(RunnerLog? source, int? tailLines = null)
    {
        if (ReferenceEquals(_source, source) && tailLines == null) return false;
        _source = source;
        _first = _next = source != null ? source.TailStart(tailLines ?? MaxLines) : 0;
        _lines.Clear();
        _text.Inlines!.Clear();
        _charCount = 0;
        RefreshLog();
        return true;
    }

    internal string Snapshot()
    {
        if (_source == null) return PlainText;
        var lines = _source.Read(_first).Lines;
        return string.Join(Environment.NewLine, lines.Select(TerminalText.StripControlSequences));
    }

    internal bool RefreshLog() => IsVisible && RenderNextBatch();

    internal bool RenderNextBatch()
    {
        if (_source == null) return false;
        var (first, start, lines) = _source.Read(_next, 80);
        if (lines.Length == 0) return false;

        var inlines = _text.Inlines!;
        while (_first < first && _first < _next && _lines.Count > 0)
        {
            var gone = _lines.Dequeue();
            _charCount -= gone.Length;
            var drop = gone.Inlines;
            if (_lines.TryPeek(out var next) && next.Inlines > 0 && drop < inlines.Count && inlines[drop] is LineBreak)
            {
                drop++;
                next.Inlines--;
            }
            if (drop > 0) inlines.RemoveRange(0, Math.Min(drop, inlines.Count));
            _first++;
        }
        _first = Math.Max(first, _first);
        AppendLines(lines);
        _next = start + lines.Length;
        return true;
    }

    internal void AppendLines(IReadOnlyList<string> lines)
    {
        if (lines.Count == 0) return;
        var atEnd = Offset.Y >= Extent.Height - Viewport.Height - 4;
        var inlines = _text.Inlines!;
        var batch = new List<Inline>(lines.Count * 2);
        var dropTotal = 0;
        var hadLines = _lines.Count > 0;
        foreach (var line in lines)
        {
            var segments = TerminalText.Segments(line).ToArray();
            var total = segments.Sum(segment => segment.Text.Length);
            var clipped = Math.Max(0, total - MaxChars / 2 + 1);
            var skip = clipped;
            var added = 0;
            if (hadLines || batch.Count > 0) { batch.Add(new LineBreak()); added++; }
            foreach (var segment in segments)
            {
                if (skip >= segment.Text.Length)
                {
                    skip -= segment.Text.Length;
                    continue;
                }
                batch.Add(CreateRun(segment.Text[skip..], segment.Style));
                added++;
                skip = 0;
            }

            var length = total - clipped + 1;
            _lines.Enqueue(new LineInfo(length, added));
            _charCount += length;
            if (_charCount > MaxChars || _lines.Count > MaxLines)
            {
                while (_charCount > MaxChars / 2 || _lines.Count > MaxLines * 4 / 5)
                {
                    var gone = _lines.Dequeue();
                    _charCount -= gone.Length;
                    dropTotal += gone.Inlines;
                }
            }
        }
        if (dropTotal > 0)
        {
            var existingDrop = Math.Min(dropTotal, inlines.Count);
            if (existingDrop > 0)
            {
                if (existingDrop < inlines.Count && inlines[existingDrop] is LineBreak && _lines.TryPeek(out var first) && first.Inlines > 0)
                {
                    existingDrop++;
                    first.Inlines--;
                }
                inlines.RemoveRange(0, existingDrop);
            }
            var batchDrop = dropTotal - Math.Min(dropTotal, existingDrop);
            if (batchDrop > 0 && batchDrop < batch.Count)
            {
                if (batch[batchDrop] is LineBreak && _lines.TryPeek(out var first) && first.Inlines > 0)
                {
                    batchDrop++;
                    first.Inlines--;
                }
                batch.RemoveRange(0, batchDrop);
            }
        }
        if (batch.Count > 0) inlines.AddRange(batch);
        if (atEnd && _text.SelectionStart == _text.SelectionEnd) ScrollToEnd();
    }

    private Run CreateRun(string text, TerminalText.Style style)
    {
        var run = new Run(text);
        var foreground = style.Foreground;
        if (style.Dim)
        {
            var color = foreground ?? (Foreground as ISolidColorBrush)?.Color ?? Colors.LightGray;
            foreground = Color.FromArgb(160, color.R, color.G, color.B);
        }
        if (foreground is { } fg) run.Foreground = GetBrush(fg);
        if (style.Background is { } bg) run.Background = GetBrush(bg);
        if (style.Bold) run.FontWeight = FontWeight.Bold;
        if (style.Italic) run.FontStyle = FontStyle.Italic;
        if (style.Underline) run.TextDecorations = TextDecorations.Underline;
        return run;
    }

    private IBrush GetBrush(Color color)
    {
        if (_brushes.TryGetValue(color, out var existing)) return existing;
        var brush = new ImmutableSolidColorBrush(color);
        if (_brushes.Count < 512) _brushes[color] = brush;
        return brush;
    }
}
