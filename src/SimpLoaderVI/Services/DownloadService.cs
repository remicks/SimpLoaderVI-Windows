// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;

namespace SimpLoaderVI.Services;

/// <summary>
/// Downloads for the runner, FoxHound, Leila, Darner and save pages: one place for the size limit, the stall
/// timeout, cancellation and the "never leave half a file under the real name" rule.
/// </summary>
public static class DownloadService
{
    /// <summary>For small API answers (release lists, link files): a dead server fails in seconds, not minutes.</summary>
    public static readonly HttpClient Api = Create(TimeSpan.FromSeconds(30));

    /// <summary>For files. No overall time limit (a slow line may take a while); a download that stops moving is stopped.</summary>
    public static readonly HttpClient Files = Create(Timeout.InfiniteTimeSpan);

    /// <summary>How long a download may receive nothing before it is given up.</summary>
    public static readonly TimeSpan StallTimeout = TimeSpan.FromSeconds(60);

    private static HttpClient Create(TimeSpan timeout)
    {
        var client = new HttpClient(new HttpsRedirectHandler()) { Timeout = timeout, MaxResponseContentBufferSize = MaxApiAnswer };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"{ProductInfo.Name}/{LauncherUpdateService.CurrentVersionString}");
        return client;
    }

    /// <summary>
    /// Downloads <paramref name="url"/> (https only) to <paramref name="target"/>. The file is written under a unique
    /// temporary name beside the target and moved into place only when it is complete, within
    /// <paramref name="maxBytes"/>, and (when <paramref name="sha256"/> is given) matches that hash. On any failure or
    /// cancellation the temporary file is removed and the target is left as it was.
    /// <paramref name="progress"/> gets the bytes so far and the total when the server says it, at most a few times a second.
    /// </summary>
    public static async Task DownloadToFileAsync(
        string url, string target, long maxBytes, Action<long, long?>? progress = null,
        string? sha256 = null, CancellationToken ct = default)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new InvalidOperationException("Only https downloads are allowed: " + url);

        var part = target + "." + Guid.NewGuid().ToString("N")[..8] + ".part";
        using var stall = CancellationTokenSource.CreateLinkedTokenSource(ct);
        stall.CancelAfter(StallTimeout);
        try
        {
            HttpResponseMessage answer;
            try { answer = await Files.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, stall.Token); }
            catch (HttpRequestException ex) when (ex.StatusCode == null) { throw Unreachable(uri, ex); }
            using (var resp = answer)
            {
                if (!resp.IsSuccessStatusCode) throw Failure(uri, resp.StatusCode);
                var total = resp.Content.Headers.ContentLength;
                if (total > maxBytes) throw new InvalidDataException($"The download is larger than expected ({total / 1048576} MB).");
                await using var input = await resp.Content.ReadAsStreamAsync(stall.Token);
                await using var output = new FileStream(part, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                var buffer = new byte[81920];
                long done = 0;
                var lastShown = DateTime.MinValue;
                int n;
                while ((n = await input.ReadAsync(buffer, stall.Token)) > 0)
                {
                    stall.CancelAfter(StallTimeout);   // data arrived: the stall timer starts again
                    done += n;
                    if (done > maxBytes) throw new InvalidDataException("The download is larger than expected.");
                    await output.WriteAsync(buffer.AsMemory(0, n), stall.Token);
                    if (progress != null && DateTime.UtcNow - lastShown > TimeSpan.FromMilliseconds(300))
                    {
                        lastShown = DateTime.UtcNow;
                        progress(done, total);
                    }
                }
                if (total is { } expected && done != expected)
                    throw new InvalidDataException("The download is incomplete.");
            }

            if (sha256 != null)
            {
                if (!string.Equals(await Sha256FileAsync(part, ct), sha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("The download does not match its expected SHA-256.");
            }

            File.Move(part, target, overwrite: true);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            TryDelete(part);
            throw new TimeoutException("The download stopped receiving data.");
        }
        catch
        {
            TryDelete(part);
            throw;
        }
    }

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

    private static readonly ReleaseCache Metadata = new(Api);
    public static void RequestMetadataRefresh() => Metadata.RequestRefresh();
    public static async Task<string> GetApiTextAsync(string url, CancellationToken ct = default, bool refresh = false)
    {
        var queued = OperationCoordinator.AmbientToken;
        if (!queued.CanBeCanceled) return await Metadata.GetAsync(url, ct, refresh);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, queued);
        return await Metadata.GetAsync(url, linked.Token, refresh);
    }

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

    private static void TryDelete(string path)
    {
        try { File.Delete(path); } catch { /* removed later with the temp folder */ }
    }
}
