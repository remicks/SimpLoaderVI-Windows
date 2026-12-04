// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;

namespace AmericasLauncher.Services;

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
        var client = new HttpClient { Timeout = timeout };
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
            using (var resp = await Files.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, stall.Token))
            {
                resp.EnsureSuccessStatusCode();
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
                string hash;
                await using (var check = File.OpenRead(part))
                    hash = Convert.ToHexString(await SHA256.HashDataAsync(check, ct));
                if (!string.Equals(hash, sha256, StringComparison.OrdinalIgnoreCase))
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

    /// <summary>"12 MB of 40 MB (30%)" or "12 MB" for a progress line.</summary>
    public static string Describe(long done, long? total) =>
        total is > 0 ? $"{done / 1048576} MB of {total.Value / 1048576} MB ({done * 100 / total.Value}%)" : $"{done / 1048576} MB";

    private static void TryDelete(string path)
    {
        try { File.Delete(path); } catch { /* removed later with the temp folder */ }
    }
}
