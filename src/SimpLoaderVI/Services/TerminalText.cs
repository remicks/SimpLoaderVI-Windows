// SPDX-License-Identifier: GPL-3.0-only
using System.Text.RegularExpressions;
using System.Windows.Media;

namespace SimpLoaderVI.Services;

internal static partial class TerminalText
{
    // Chosen per theme when a line is shown: the dark palette's white, grey and yellow wash out on a light background.
    private static Color[] Palette => ThemeService.IsDark ? DarkPalette : LightPalette;

    private static readonly Color[] LightPalette =
    [
        Color.FromRgb(30, 33, 40), Color.FromRgb(180, 35, 58), Color.FromRgb(20, 108, 67), Color.FromRgb(134, 80, 0),
        Color.FromRgb(23, 101, 165), Color.FromRgb(140, 40, 140), Color.FromRgb(11, 113, 135), Color.FromRgb(74, 79, 90),
        Color.FromRgb(94, 101, 115), Color.FromRgb(196, 43, 43), Color.FromRgb(30, 138, 90), Color.FromRgb(154, 106, 0),
        Color.FromRgb(31, 95, 192), Color.FromRgb(163, 58, 163), Color.FromRgb(14, 124, 148), Color.FromRgb(30, 33, 40)
    ];

    private static readonly Color[] DarkPalette =
    [
        Color.FromRgb(25, 27, 33), Color.FromRgb(241, 76, 76), Color.FromRgb(35, 209, 139), Color.FromRgb(229, 206, 81),
        Color.FromRgb(86, 156, 255), Color.FromRgb(188, 63, 188), Color.FromRgb(41, 184, 219), Color.FromRgb(204, 204, 204),
        Color.FromRgb(116, 124, 142), Color.FromRgb(255, 113, 113), Color.FromRgb(79, 232, 164), Color.FromRgb(255, 226, 117),
        Color.FromRgb(132, 181, 255), Color.FromRgb(221, 121, 221), Color.FromRgb(92, 225, 255), Colors.White
    ];

    internal readonly record struct Style(
        Color? Foreground = null, Color? Background = null,
        bool Bold = false, bool Dim = false, bool Italic = false, bool Underline = false);

    internal readonly record struct Segment(string Text, Style Style);

    // CSI includes color, style, and cursor commands. Require a control prefix so ordinary brackets survive.
    [GeneratedRegex(@"(?:\x1B\[|\x9B)([0-?]*)([ -/]*)([@-~])")]
    private static partial Regex ControlSequence();

    internal static string StripControlSequences(string text) => ControlSequence().Replace(text, "");

    internal static IEnumerable<Segment> Segments(string text)
    {
        var style = new Style();
        var offset = 0;
        foreach (Match match in ControlSequence().Matches(text))
        {
            if (match.Index > offset)
                yield return new Segment(text[offset..match.Index], style);

            if (match.Groups[3].Value == "m" && match.Groups[2].Length == 0)
                style = ApplyStyle(style, match.Groups[1].Value);

            offset = match.Index + match.Length;
        }
        if (offset < text.Length)
            yield return new Segment(text[offset..], style);
    }

    private static Style ApplyStyle(Style style, string parameters)
    {
        var values = parameters.Split(';');
        for (var i = 0; i < values.Length; i++)
        {
            var code = ParseParameter(values[i]);
            if (code is 38 or 48)
            {
                if (ReadExtendedColor(values, ref i) is { } color)
                    style = code == 38 ? style with { Foreground = color } : style with { Background = color };
                continue;
            }

            style = code switch
            {
                0 => default,
                1 => style with { Bold = true },
                2 => style with { Dim = true },
                3 => style with { Italic = true },
                4 => style with { Underline = true },
                22 => style with { Bold = false, Dim = false },
                23 => style with { Italic = false },
                24 => style with { Underline = false },
                >= 30 and <= 37 => style with { Foreground = Palette[code - 30] },
                39 => style with { Foreground = null },
                >= 40 and <= 47 => style with { Background = Palette[code - 40] },
                49 => style with { Background = null },
                >= 90 and <= 97 => style with { Foreground = Palette[code - 90 + 8] },
                >= 100 and <= 107 => style with { Background = Palette[code - 100 + 8] },
                _ => style
            };
        }
        return style;
    }

    private static int ParseParameter(string value) => value.Length == 0 ? 0
        : int.TryParse(value, out var result) ? result : -1;

    private static Color? ReadExtendedColor(string[] values, ref int i)
    {
        if (++i >= values.Length) return null;

        var mode = ParseParameter(values[i]);
        if (mode == 5 && ++i < values.Length && byte.TryParse(values[i], out var index))
            return IndexedColor(index);

        if (mode == 2)
        {
            var start = i + 1;
            i = Math.Min(i + 3, values.Length - 1);
            if (i - start == 2 &&
                byte.TryParse(values[start], out var r) &&
                byte.TryParse(values[start + 1], out var g) &&
                byte.TryParse(values[start + 2], out var b))
                return Color.FromRgb(r, g, b);
        }
        return null;
    }

    private static Color IndexedColor(byte index)
    {
        if (index < 16) return Palette[index];
        if (index >= 232)
        {
            var level = (byte)(8 + (index - 232) * 10);
            return Color.FromRgb(level, level, level);
        }

        var cube = index - 16;
        static byte Level(int n) => (byte)(n == 0 ? 0 : 55 + 40 * n);
        return Color.FromRgb(Level(cube / 36), Level(cube / 6 % 6), Level(cube % 6));
    }
}
