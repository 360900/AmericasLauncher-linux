// SPDX-License-Identifier: GPL-2.0-only
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using AmericasLauncher.Services;

namespace AmericasLauncher.Controls;

public sealed partial class AnsiLogBox : RichTextBox
{
    private const int MaxChars = 200_000;
    private const int MaxLines = 2_500;
    private readonly Queue<int> _lineLengths = new();
    private readonly Dictionary<Color, Brush> _brushes = new();
    private int _charCount;

    public AnsiLogBox()
    {
        // RichTextBox records every document change for undo, with no limit by default
        // (UndoLimit -1). Each AppendLines batch became an undo unit holding its new
        // paragraphs, and each trim kept the removed paragraphs alive too, so the
        // MaxChars/MaxLines bounds never released memory and a long session grew to GBs.
        // A read-only log needs no undo.
        IsUndoEnabled = false;
        Document.PagePadding = new Thickness(0);
        Document.Blocks.Clear();
        IsDocumentEnabled = true;   // links in the log open on click
    }

    /// <summary>Follow new lines only while the view is already at the bottom; otherwise keep the reader's position.</summary>
    private bool IsAtBottom()
    {
        var viewer = FindScrollViewer(this);
        return viewer == null || viewer.ScrollableHeight <= 0 || viewer.VerticalOffset >= viewer.ScrollableHeight - 2;
    }

    private static ScrollViewer? FindScrollViewer(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is ScrollViewer viewer) return viewer;
            if (FindScrollViewer(child) is { } found) return found;
        }
        return null;
    }

    internal void AppendLines(IReadOnlyList<string> lines)
    {
        if (lines.Count == 0) return;

        var followTail = Selection.IsEmpty && IsAtBottom();
        BeginChange();
        try
        {
            foreach (var line in lines)
            {
                var segments = TerminalText.Segments(line).ToArray();
                var total = segments.Sum(segment => segment.Text.Length);
                var clipped = Math.Max(0, total - MaxChars / 2 + 1);
                var skip = clipped;
                var paragraph = new Paragraph { Margin = new Thickness(0), LineHeight = Math.Round(FontSize * 1.6) };
                // Plain lines (no colours of their own) get a light reading aid: echoed commands, labels, links and
                // problem lines are tinted. The text itself is unchanged.
                if (clipped == 0 && segments.All(sg => sg.Style == default) && Decorate(paragraph, string.Concat(segments.Select(sg => sg.Text))))
                    segments = [];
                foreach (var segment in segments)
                {
                    if (skip >= segment.Text.Length)
                    {
                        skip -= segment.Text.Length;
                        continue;
                    }
                    paragraph.Inlines.Add(CreateRun(segment.Text[skip..], segment.Style));
                    skip = 0;
                }

                Document.Blocks.Add(paragraph);
                var length = total - clipped + 1;
                _lineLengths.Enqueue(length);
                _charCount += length;
                if (_charCount > MaxChars || _lineLengths.Count > MaxLines)
                {
                    while (_charCount > MaxChars / 2 || _lineLengths.Count > MaxLines * 4 / 5)
                    {
                        Document.Blocks.Remove(Document.Blocks.FirstBlock);
                        _charCount -= _lineLengths.Dequeue();
                    }
                }
            }
        }
        finally
        {
            EndChange();
        }
        if (followTail) ScrollToEnd();
    }

    [GeneratedRegex(@"https?://[^\s""'<>]+")]
    private static partial Regex Url();
    [GeneratedRegex(@"\b(error|failed|failure|fatal|exception|not found|cannot|could not)\b", RegexOptions.IgnoreCase)]
    private static partial Regex Problem();
    [GeneratedRegex(@"\b(warning|newer|update available|deprecated)\b", RegexOptions.IgnoreCase)]
    private static partial Regex Notice();
    [GeneratedRegex(@"^(?<label>[A-Z][A-Za-z ]{1,24}):\s(?=\S)")]
    private static partial Regex Label();

    private Brush Res(string key, Color fallback) => TryFindResource(key) as Brush ?? GetBrush(fallback);

    /// <summary>Tints a plain line by what it is. Returns false to leave it as it is.</summary>
    private bool Decorate(Paragraph paragraph, string text)
    {
        if (text.Length == 0) return false;
        var inlines = paragraph.Inlines;
        var rest = text;
        Brush? tone = null;
        if (text.StartsWith("> "))
        {
            // A command the launcher ran or you typed: a prompt mark, the command brighter, a little air above it.
            paragraph.Margin = new Thickness(0, 6, 0, 0);
            inlines.Add(new Run("> ") { Foreground = Res("Accent.Light", Colors.DeepSkyBlue) });
            tone = Res("Text.Heading", Colors.White);
            rest = text[2..];
        }
        else if (Problem().IsMatch(text)) tone = Res("Status.DangerText", Colors.IndianRed);
        else if (Notice().IsMatch(text)) tone = Res("Status.Attention", Colors.Goldenrod);
        else if (Label().Match(text) is { Success: true } label)
        {
            inlines.Add(new Run(label.Value) { Foreground = Res("Text.Tertiary", Colors.Gray) });
            rest = text[label.Length..];
            tone = Res("Text.Secondary", Colors.Silver);
        }
        var at = 0;
        foreach (Match m in Url().Matches(rest))
        {
            if (m.Index > at) inlines.Add(Tinted(rest[at..m.Index], tone));
            var url = m.Value.TrimEnd('.', ',', ')', ';');
            var link = new Hyperlink(new Run(url)) { Foreground = Res("Text.LinkSoft", Colors.SkyBlue), Cursor = Cursors.Hand };
            link.Click += (_, _) => { try { AmericasLauncher.Services.ExternalLink.Open(url); } catch { } };
            inlines.Add(link);
            at = m.Index + url.Length;
        }
        if (at < rest.Length) inlines.Add(Tinted(rest[at..], tone));
        return true;
    }

    private static Run Tinted(string text, Brush? tone) => tone == null ? new Run(text) : new Run(text) { Foreground = tone };

    private Run CreateRun(string text, TerminalText.Style style)
    {
        var run = new Run(text);
        var foreground = style.Foreground;
        if (style.Dim)
        {
            var color = foreground ?? (Foreground as SolidColorBrush)?.Color ?? Colors.LightGray;
            foreground = Color.FromArgb(160, color.R, color.G, color.B);
        }
        if (foreground is { } fg) run.Foreground = GetBrush(fg);
        if (style.Background is { } bg) run.Background = GetBrush(bg);
        if (style.Bold) run.FontWeight = FontWeights.Bold;
        if (style.Italic) run.FontStyle = FontStyles.Italic;
        if (style.Underline) run.TextDecorations = TextDecorations.Underline;
        return run;
    }

    private Brush GetBrush(Color color)
    {
        if (_brushes.TryGetValue(color, out var existing)) return existing;

        var brush = new SolidColorBrush(color);
        brush.Freeze();
        if (_brushes.Count < 512) _brushes[color] = brush;
        return brush;
    }
}
