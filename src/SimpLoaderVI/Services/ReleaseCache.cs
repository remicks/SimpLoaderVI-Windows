// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Net;
using System.Net.Http;

namespace SimpLoaderVI.Services;

/// <summary>Memory-only metadata cache, bounded to 32 entries / 8 MiB. Never caches packages or credentials.</summary>
public sealed class ReleaseCache(HttpClient client, Func<DateTimeOffset>? clock = null)
{
    private sealed record Entry(string Text, string? ETag, DateTimeOffset Checked, int Bytes, int Revision);
    private readonly Dictionary<string, Entry> _entries = new(StringComparer.Ordinal);
    private readonly Dictionary<string, DateTimeOffset> _cooldowns = new(StringComparer.OrdinalIgnoreCase);
    private readonly SemaphoreSlim _gate = new(1);
    private int _revision;
    public void RequestRefresh() => Interlocked.Increment(ref _revision);
    private DateTimeOffset Now => clock?.Invoke() ?? DateTimeOffset.UtcNow;
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(2);

    public async Task<string> GetAsync(string url, CancellationToken ct = default, bool refresh = false)
    {
        if (url.Length > 8192 || !Uri.TryCreate(url, UriKind.Absolute, out var address) || address.Scheme != "https" || address.UserInfo.Length != 0)
            throw new InvalidOperationException("Only credential-free https metadata addresses are allowed.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(30));
        await _gate.WaitAsync(timeout.Token);
        try
        {
            ct.ThrowIfCancellationRequested();
            var now = Now;
            var revision = Volatile.Read(ref _revision);
            _entries.TryGetValue(url, out var hit);
            if (!refresh && hit != null && hit.Revision == revision && now - hit.Checked < Lifetime) return hit.Text;
            foreach (var host in _cooldowns.Where(x => x.Value <= now).Select(x => x.Key).ToArray()) _cooldowns.Remove(host);
            if (_cooldowns.TryGetValue(address.Host, out var until))
                throw new IOException($"{address.Host} is limiting requests. Try again after {until.ToLocalTime():t}. No stale release information was used.");
            using var request = new HttpRequestMessage(HttpMethod.Get, address);
            if (hit?.ETag is { } etag) request.Headers.TryAddWithoutValidation("If-None-Match", etag);
            HttpResponseMessage answer;
            try { answer = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token); }
            catch (HttpRequestException ex) when (ex.StatusCode == null) { throw DownloadService.Unreachable(address, ex); }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested) { throw new HttpRequestException($"{address.Host} did not answer in time. The site may be slow, blocked or down; try again later."); }
            using var response = answer;
            if (response.StatusCode == HttpStatusCode.NotModified && hit != null)
            {
                _entries[url] = hit with { Checked = now, Revision = revision };
                return hit.Text;
            }
            if (response.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
            {
                var delay = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromMinutes(1);
                if (delay > TimeSpan.FromHours(1)) delay = TimeSpan.FromHours(1);
                if (delay < TimeSpan.Zero) delay = TimeSpan.Zero;
                var retry = response.Headers.RetryAfter?.Date ?? now + delay;
                if (response.Headers.TryGetValues("X-RateLimit-Reset", out var values) && long.TryParse(values.FirstOrDefault(), out var seconds) && seconds is >= 0 and <= 253402300799)
                    retry = DateTimeOffset.FromUnixTimeSeconds(seconds) > retry ? DateTimeOffset.FromUnixTimeSeconds(seconds) : retry;
                retry = retry < now + TimeSpan.FromSeconds(1) ? now + TimeSpan.FromSeconds(1) : retry;
                retry = retry > now + TimeSpan.FromHours(1) ? now + TimeSpan.FromHours(1) : retry;
                if (_cooldowns.Count >= 32) _cooldowns.Remove(_cooldowns.Keys.First());
                _cooldowns[address.Host] = retry;
                throw new IOException($"{address.Host} refused this metadata request ({(int)response.StatusCode}). Retry after {retry.ToLocalTime():t}; no stale release information was used.");
            }
            if (!response.IsSuccessStatusCode) throw DownloadService.Failure(address, response.StatusCode);
            var text = await DownloadService.ReadApiTextAsync(response.Content, timeout.Token);
            var size = checked(text.Length * sizeof(char)); // budget the retained UTF-16 text, including invalid UTF-8 replacements
            _entries.Remove(url);
            while (_entries.Count >= 32 || _entries.Values.Sum(x => (long)x.Bytes) + size > 8L * 1024 * 1024)
                _entries.Remove(_entries.MinBy(x => x.Value.Checked).Key);
            _entries[url] = new(text, response.Headers.ETag?.ToString() is { Length: <= 1024 } tag ? tag : null, now, size, revision);
            return text;
        }
        finally { _gate.Release(); }
    }
}
