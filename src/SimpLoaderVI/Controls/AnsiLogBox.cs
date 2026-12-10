// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using SimpLoaderVI.Services;

namespace SimpLoaderVI.Controls;

public sealed class AnsiLogBox : RichTextBox
{
    private const int MaxChars = 200_000;
    private const int MaxLines = 2_500;
    private readonly Queue<int> _lineLengths = new();
    private readonly Dictionary<Color, Brush> _brushes = new();
    private int _charCount;

    public AnsiLogBox()
    {
        // RichTextBox keeps unlimited undo history by default: every appended batch and every trim stayed in memory, so
        // the MaxChars/MaxLines bounds released nothing and a long session grew to gigabytes. A read-only log needs no undo.
        IsUndoEnabled = false;
        Document.PagePadding = new Thickness(0);
        Document.Blocks.Clear();
    }

    /// <summary>True when the view shows the last line (or there is nothing to scroll), so new lines should follow.</summary>
    private bool AtBottom => ExtentHeight <= ViewportHeight + 1 || VerticalOffset + ViewportHeight >= ExtentHeight - 4;

    internal void AppendLines(IReadOnlyList<string> lines)
    {
        if (lines.Count == 0) return;
        var follow = AtBottom;   // read before adding: someone who scrolled up to read keeps their place

        BeginChange();
        try
        {
            foreach (var line in lines)
            {
                var segments = TerminalText.Segments(line).ToArray();
                var total = segments.Sum(segment => segment.Text.Length);
                var clipped = Math.Max(0, total - MaxChars / 2 + 1);
                var skip = clipped;
                var paragraph = new Paragraph { Margin = new Thickness(0) };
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
        if (follow && Selection.IsEmpty) ScrollToEnd();
    }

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
