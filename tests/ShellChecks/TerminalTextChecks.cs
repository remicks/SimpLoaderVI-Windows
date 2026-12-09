// SPDX-License-Identifier: GPL-3.0-only
using SimpLoaderVI.Services;

// ANSI colour and style codes in runner output become styled segments; other control codes are dropped.
internal static class TerminalTextChecks
{
    public static void Run(Action<bool, string> check)
    {
        check(TerminalText.StripControlSequences("\u001b[1;31mError\u001b[0m [ok] \u001b[2K") == "Error [ok] ",
            "Colour and cursor codes are removed; ordinary brackets stay.");

        var plain = TerminalText.Segments("no codes [here]").ToList();
        check(plain.Count == 1 && plain[0].Text == "no codes [here]" && plain[0].Style == default, "Plain text is one unstyled segment.");

        var parts = TerminalText.Segments("a\u001b[1;4;32mb\u001b[22mc\u001b[0md").ToList();
        check(parts.Select(p => p.Text).SequenceEqual(["a", "b", "c", "d"]), "Each style change starts a new segment.");
        check(parts[1].Style is { Bold: true, Underline: true, Foreground: not null }, "Bold, underline and a colour are combined.");
        check(parts[2].Style is { Bold: false, Underline: true } && parts[2].Style.Foreground == parts[1].Style.Foreground,
            "22 ends bold only.");
        check(parts[3].Style == default, "0 resets every style.");

        var rgb = TerminalText.Segments("\u001b[38;2;1;2;3;48;5;196mx").Single();
        check(rgb.Style.Foreground is { R: 1, G: 2, B: 3 } && rgb.Style.Background != null, "24-bit and 256-colour codes are read.");
        var broken = TerminalText.Segments("\u001b[38;2;1mx\u001b[99;mz").ToList();
        check(broken.Count == 2 && broken[0].Text == "x" && broken[1].Text == "z", "Incomplete or unknown codes never throw or lose text.");
        check(!TerminalText.Segments("").Any(), "Empty output has no segments.");
    }
}
