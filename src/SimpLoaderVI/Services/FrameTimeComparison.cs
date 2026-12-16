// SPDX-License-Identifier: GPL-3.0-only
using System.Globalization;
using System.IO;
using System.Text;

namespace SimpLoaderVI.Services;

internal static class FrameTimeComparison
{
    internal const int MaxBytes = 16 * 1024 * 1024;
    internal const int MaxRows = 250_000;
    internal const double SpikeMs = 1000.0 / 30;
    internal sealed record Capture(string Application, int Samples, int Invalid, double MedianFps, double? LowFps,
        double MedianMs, double LongestMs, int Spikes);
    internal static bool Comparable(Capture a, Capture b) =>
        a.Samples >= 100 && b.Samples >= 100 && a.Invalid == 0 && b.Invalid == 0 &&
        string.Equals(a.Application, b.Application, StringComparison.OrdinalIgnoreCase);

    internal static Capture ReadLocal(string path, CancellationToken token)
    {
        var full = Path.GetFullPath(path);
        var root = Path.GetPathRoot(full);
        if (root is not { Length: 3 } || root[1] != ':' ||
            new DriveInfo(root).DriveType is not (DriveType.Fixed or DriveType.Removable) ||
            !Path.GetExtension(full).Equals(".csv", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Select a CSV on a local drive.");
        for (string? item = full; item != null; item = Path.GetDirectoryName(item))
            if ((File.GetAttributes(item) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("Linked captures and folders are not supported.");
        using var stream = File.OpenRead(full);
        if (stream.Length == 0 || stream.Length > MaxBytes) throw new InvalidDataException("Capture must be nonempty and at most 16 MiB.");
        using var reader = new StreamReader(stream, new UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: false);
        return Read(reader, token);
    }

    internal static Capture Read(TextReader reader, CancellationToken token = default)
    {
        if (!Fields(reader.ReadLine()?.TrimStart('\uFEFF'), out var headers))
            throw new InvalidDataException("The capture header is missing or malformed.");
        int Column(string name)
        {
            var matches = headers.Select((value, index) => (value, index)).Where(row => row.value.Equals(name, StringComparison.OrdinalIgnoreCase)).ToArray();
            return matches.Length == 1 ? matches[0].index : -1;
        }
        int time = Column("MsBetweenPresents"), app = Column("Application"), process = Column("ProcessID"), swap = Column("SwapChainAddress");
        if (new[] { time, app, process, swap }.Any(i => i < 0))
            throw new InvalidDataException("Expected the PresentMon console columns Application, ProcessID, SwapChainAddress and MsBetweenPresents.");
        List<double> times = [];
        (string Application, string Process, string Swap)? identity = null;
        int count = 0, invalid = 0;
        while (reader.ReadLine() is { } line)
        {
            token.ThrowIfCancellationRequested();
            if (++count > MaxRows) throw new InvalidDataException("Capture exceeds 250,000 rows.");
            if (!Fields(line, out var fields) || fields.Count != headers.Count || fields[app].Length == 0 ||
                fields[process].Length == 0 || fields[swap].Length == 0) { invalid++; continue; }
            var row = (fields[app], fields[process], fields[swap]);
            if (identity is { } seen && seen != row)
                throw new InvalidDataException("Capture contains multiple applications, processes or swap chains. Compare single-stream captures.");
            identity = row;
            if (!double.TryParse(fields[time], NumberStyles.Float, CultureInfo.InvariantCulture, out var ms) ||
                !double.IsFinite(ms) || ms < 0.001 || ms > 60_000)
                { invalid++; continue; }
            times.Add(ms);
        }
        if (times.Count == 0 || identity is null) throw new InvalidDataException("No valid positive present intervals were found.");
        times.Sort();
        var n = times.Count;
        double median = (times[(n - 1) / 2] + times[n / 2]) / 2;
        int tail = (n + 99) / 100;
        return new(identity.Value.Application, n, invalid, 1000 / median, n < 100 ? null :
            1000 / times.Skip(n - tail).Average(), median, times[^1], times.Count(ms => ms > SpikeMs));
    }

    private static bool Fields(string? value, out List<string> fields)
    {
        fields = [];
        if (value is null || value.Length == 0 || value.Length > 8192) return false;
        int i = 0;
        while (true)
        {
            if (fields.Count >= 128) return false;
            var field = new StringBuilder();
            if (i < value.Length && value[i] == '"')
            {
                i++;
                bool closed = false;
                while (i < value.Length)
                {
                    char c = value[i++];
                    if (c != '"') { field.Append(c); continue; }
                    if (i < value.Length && value[i] == '"') { field.Append('"'); i++; continue; }
                    closed = true; break;
                }
                if (!closed || (i < value.Length && value[i] != ',')) return false;
            }
            else
            {
                while (i < value.Length && value[i] != ',')
                {
                    if (value[i] == '"') return false;
                    field.Append(value[i++]);
                }
            }
            fields.Add(field.ToString().Trim());
            if (i == value.Length) return true;
            i++;
        }
    }
}
