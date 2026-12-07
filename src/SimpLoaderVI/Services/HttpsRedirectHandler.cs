// SPDX-License-Identifier: GPL-3.0-only
using System.Net;
using System.Net.Http;

namespace SimpLoaderVI.Services;

/// <summary>Bounded GET redirects: HTTPS is enforced on every hop, not just on the first URL.</summary>
public sealed class HttpsRedirectHandler : DelegatingHandler
{
    public HttpsRedirectHandler() : this(new HttpClientHandler { AllowAutoRedirect = false }) { }
    public HttpsRedirectHandler(HttpMessageHandler transport) : base(transport) { }
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var current = request;
        var owned = new List<HttpRequestMessage>();
        try
        {
            for (var hop = 0; hop < 8; hop++)
            {
                var uri = current.RequestUri;
                if (current.Method != HttpMethod.Get || uri?.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length != 0)
                    throw new HttpRequestException("Only credential-free HTTPS GET requests are supported.");
                var response = await base.SendAsync(current, cancellationToken);
                if (response.StatusCode is not (HttpStatusCode.MovedPermanently or HttpStatusCode.Redirect or HttpStatusCode.SeeOther or HttpStatusCode.TemporaryRedirect or HttpStatusCode.PermanentRedirect) || response.Headers.Location == null) return response;
                Uri next;
                try { next = new Uri(uri, response.Headers.Location); }
                finally { response.Dispose(); }
                var redirected = new HttpRequestMessage(HttpMethod.Get, next);
                if (current.Headers.UserAgent.Count > 0) redirected.Headers.UserAgent.ParseAdd(current.Headers.UserAgent.ToString());
                // Cache validators describe a particular endpoint, and are not forwarded to another host.
                if (uri.Authority.Equals(next.Authority, StringComparison.OrdinalIgnoreCase))
                    foreach (var header in current.Headers.Where(x => x.Key is "If-None-Match" or "If-Modified-Since" or "Accept")) redirected.Headers.TryAddWithoutValidation(header.Key, header.Value);
                owned.Add(redirected); current = redirected;
            }
            throw new HttpRequestException("The download redirected too many times.");
        }
        finally { foreach (var message in owned) message.Dispose(); }
    }
}
