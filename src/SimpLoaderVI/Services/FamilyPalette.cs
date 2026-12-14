// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text;
using System.Text.Json;

namespace SimpLoaderVI.Services;

/// <summary>The cross-app, accent-only palette interchange. Never loads references or other settings.</summary>
internal static class FamilyPalette
{
    public const int MaxBytes = 4096;

    internal static bool IsAccent(string? value) => value is { Length: 7 } && value[0] == '#' &&
        value.AsSpan(1).IndexOfAnyExcept("0123456789ABCDEFabcdef") < 0;

    internal static byte[] Encode(string accent)
    {
        if (!IsAccent(accent)) throw new ArgumentException("Expected #RRGGBB.", nameof(accent));
        return Encoding.UTF8.GetBytes("{\"format\":\"family-palette\",\"version\":1,\"accent\":\"" + accent.ToUpperInvariant() + "\"}");
    }

    internal static string Parse(ReadOnlyMemory<byte> data)
    {
        if (data.Length > MaxBytes) throw new InvalidDataException("The palette is larger than 4 KB.");
        try
        {
            if (data.Span.StartsWith("\uFEFF"u8)) data = data[3..];
            using var json = JsonDocument.Parse(data, new JsonDocumentOptions { MaxDepth = 2 });
            if (json.RootElement.ValueKind != JsonValueKind.Object) throw Invalid();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            string? accent = null;
            foreach (var field in json.RootElement.EnumerateObject())
            {
                if (!seen.Add(field.Name)) throw Invalid();
                switch (field.Name)
                {
                    case "format" when field.Value.ValueKind == JsonValueKind.String && field.Value.GetString() == "family-palette":
                    case "version" when field.Value.ValueKind == JsonValueKind.Number && field.Value.GetRawText() == "1":
                        break;
                    case "accent" when field.Value.ValueKind == JsonValueKind.String && IsAccent(field.Value.GetString()):
                        accent = field.Value.GetString();
                        break;
                    default: throw Invalid();
                }
            }
            return seen.Count == 3 && accent != null ? accent.ToUpperInvariant() : throw Invalid();
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or ArgumentException)
        {
            throw Invalid();
        }

        static InvalidDataException Invalid() => new("A palette must contain only a family-palette format, version 1, and an accent in #RRGGBB format.");
    }

    internal static async Task<string> ReadAsync(Stream input)
    {
        // Read at most one byte past the limit to detect oversize even if the reported length is wrong.
        var bytes = new byte[MaxBytes + 1];
        var read = await input.ReadAtLeastAsync(bytes, bytes.Length, false).ConfigureAwait(false);
        return Parse(bytes.AsMemory(0, read));
    }
}
