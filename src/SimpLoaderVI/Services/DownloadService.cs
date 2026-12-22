// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;

namespace SimpLoaderVI.Services;

/// <summary>
/// Retained API boundary for legacy third-party requests. All acquisition requests fail before any I/O.
/// Shared bounded-response and hash helpers remain available for app-owned updates.
/// </summary>
public static class DownloadService
{
    public static readonly TimeSpan StallTimeout = TimeSpan.FromSeconds(60);
    public const string ImportOnlyMessage = "This edition imports local files only. Runner, mod and other third-party downloads are not supported.";

    public static Task DownloadToFileAsync(string url, string target, long maxBytes,
        Action<long, long?>? progress = null, string? sha256 = null, CancellationToken ct = default) =>
        Task.FromException(new InvalidOperationException(ImportOnlyMessage));

    /// <summary>
    /// The error for an unsuccessful answer from <paramref name="address"/>. A missing page says the project may have moved
    /// (the usual cause when a release page suddenly disappears); other answers keep their status code.
    /// </summary>
    public static HttpRequestException Failure(Uri address, System.Net.HttpStatusCode status)
    {
        var code = (int)status;
        var message = code switch
        {
            404 or 410 => $"{Place(address)} was not found on {address.Host}. The project may have been renamed, moved or removed: open its project page to see where it is now.",
            401 => $"{address.Host} asked for a login ({code}). The project may be private now; SimpLoaderVI never signs in.",
            >= 500 and < 600 => $"{address.Host} has a problem on its side ({code}). Try again later.",
            _ => $"{address.Host} refused the request ({code}).",
        };
        return new HttpRequestException(message, null, status);
    }

    /// <summary>The error for a request that never got an answer (no connection, blocked or down).</summary>
    public static HttpRequestException Unreachable(Uri address, Exception inner) =>
        new($"Could not connect to {address.Host}. The site may be blocked on your network or temporarily down. Check your internet connection (or try another network), then try again.", inner);

    /// <summary>What was asked for, in words: "The repository owner/name" for a GitHub or Gitea API address, else "That page".</summary>
    public static string Place(Uri address)
    {
        var parts = address.AbsolutePath.Trim('/').Split('/');
        var at = Array.IndexOf(parts, "repos");
        return at >= 0 && parts.Length > at + 2
            ? $"The repository {Uri.UnescapeDataString(parts[at + 1])}/{Uri.UnescapeDataString(parts[at + 2])}"
            : "That page";
    }

    /// <summary>The most an API answer (a release list, a status reply) may be: far above any real one.</summary>
    public const long MaxApiAnswer = 4L << 20;

    public static void RequestMetadataRefresh() { }
    public static Task<string> GetApiTextAsync(string url, CancellationToken ct = default, bool refresh = false) =>
        Task.FromException<string>(new InvalidOperationException(ImportOnlyMessage));

    /// <summary>Reads a response body, refusing one larger than <paramref name="maximum"/> bytes instead of filling memory.</summary>
    public static async Task<byte[]> ReadBoundedAsync(HttpContent content, long maximum, CancellationToken ct = default)
    {
        if (content.Headers.ContentLength is long declared && declared > maximum)
            throw new IOException("The server's answer is larger than expected.");
        await using var input = await content.ReadAsStreamAsync(ct);
        using var bytes = new MemoryStream();
        var buffer = new byte[16384];
        int count;
        while ((count = await input.ReadAsync(buffer, ct)) > 0)
        {
            if (bytes.Length + count > maximum) throw new IOException("The server's answer is larger than expected.");
            bytes.Write(buffer, 0, count);
        }
        return bytes.ToArray();
    }

    /// <summary>An API answer as UTF-8 text, at most <see cref="MaxApiAnswer"/> bytes.</summary>
    public static async Task<string> ReadApiTextAsync(HttpContent content, CancellationToken ct = default) =>
        System.Text.Encoding.UTF8.GetString(await ReadBoundedAsync(content, MaxApiAnswer, ct));

    /// <summary>The SHA-256 of a file as 64 upper-case hex characters.</summary>
    public static async Task<string> Sha256FileAsync(string path, CancellationToken ct = default)
    {
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, ct));
    }

    /// <summary>True for 64 hex characters.</summary>
    public static bool IsSha256(string? value) => value is { Length: 64 } && value.All(char.IsAsciiHexDigit);

    /// <summary>"12 MB of 40 MB (30%)" or "12 MB" for a progress line.</summary>
    public static string Describe(long done, long? total) =>
        total is > 0 ? $"{done / 1048576} MB of {total.Value / 1048576} MB ({done * 100 / total.Value}%)" : $"{done / 1048576} MB";

}
