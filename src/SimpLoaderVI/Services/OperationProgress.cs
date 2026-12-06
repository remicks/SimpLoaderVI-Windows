// SPDX-License-Identifier: GPL-3.0-only
using System.Text.RegularExpressions;

namespace SimpLoaderVI.Services;

public sealed record OperationProgress(string Phase, int? Percent, string Detail)
{
    // Bounded inputs and regex timeout keep arbitrary runner output cheap to inspect.
    public static OperationProgress? Parse(string line)
    {
        try { return ParseCore(line); }
        catch (RegexMatchTimeoutException) { return null; }
    }
    private static OperationProgress? ParseCore(string line)
    {
        if (line.Length > 8192) return null;
        line = TerminalText.StripControlSequences(line).Trim();
        var match = Regex.Match(line, @"(?i)(Receiving objects|Resolving deltas|Compressing objects|Counting objects):\s*(\d{1,3})%", RegexOptions.None, TimeSpan.FromMilliseconds(30));
        if (match.Success && int.TryParse(match.Groups[2].Value, out var percent) && percent <= 100)
            return new("Git: " + match.Groups[1].Value, percent, $"{percent}%");
        match = Regex.Match(line, @"(?i)\b(Building|shaders?|pipelines?)\b.{0,100}?\b(\d{1,9})\s*/\s*(\d{1,9})\b", RegexOptions.None, TimeSpan.FromMilliseconds(30));
        if (match.Success && int.TryParse(match.Groups[2].Value, out var done) && int.TryParse(match.Groups[3].Value, out var total) && total > 0 && done <= total)
            return new(match.Groups[1].Value, (int)(done * 100L / total), $"{done} / {total}");
        if (line.StartsWith("Compiling ", StringComparison.Ordinal) || line.StartsWith("Checking ", StringComparison.Ordinal))
            return new("Build", null, line[..Math.Min(line.Length, 140)]);
        return null;
    }
}
