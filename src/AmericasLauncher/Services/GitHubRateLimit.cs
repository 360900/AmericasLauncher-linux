// SPDX-License-Identifier: GPL-2.0-only
using System.Net;
using System.Net.Http;
using System.Text;
using System.Xml;

namespace AmericasLauncher.Services;

/// <summary>The GitHub API refused a request because the request limit of this network is used up.</summary>
public sealed class GitHubRateLimitException(string message) : HttpRequestException(message);

/// <summary>
/// Handles a rate-limit answer of api.github.com. Without a token GitHub allows 60 API requests an hour per IP
/// address, and answers 403 or 429 after that. A request for a repository's releases is then answered from
/// github.com's own release pages (<see cref="GitHubReleasePages"/>), which that limit does not cover. Anything else,
/// or pages that cannot be read, becomes a <see cref="GitHubRateLimitException"/> that says so and when the limit
/// resets; passed on as it is, the answer reads like a broken link or a network fault.
/// </summary>
public sealed class GitHubRateLimitHandler : DelegatingHandler
{
    public GitHubRateLimitHandler() : base(new HttpClientHandler()) { }

    /// <summary>For a client that needs its own connection settings (no redirects, no cookies).</summary>
    public GitHubRateLimitHandler(HttpMessageHandler inner) : base(inner) { }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var resp = await base.SendAsync(request, ct);
        if (!IsRateLimited(request, resp)) return resp;
        var message = $"GitHub's request limit for this network was reached{ResetNote(resp)}. Please try again later.";
        resp.Dispose();
        if (request.Method == HttpMethod.Get && GitHubReleasePages.ParseApiRequest(request.RequestUri) is { } api)
        {
            try
            {
                var (json, noRelease) = await GitHubReleasePages.ApiAnswerAsync(base.SendAsync, api, ct);
                if (noRelease) return Answer(request, HttpStatusCode.NotFound, "{\"message\":\"Not Found\"}");
                if (json != null) return Answer(request, HttpStatusCode.OK, json);
            }
            catch (Exception ex) when (ex is HttpRequestException or XmlException
                                       || (ex is OperationCanceledException && !ct.IsCancellationRequested))
            {
                // The pages did not help either: the limit and its reset time is what the user needs to read.
            }
        }
        throw new GitHubRateLimitException(message);
    }

    private static HttpResponseMessage Answer(HttpRequestMessage request, HttpStatusCode status, string json) =>
        new(status) { RequestMessage = request, Content = new StringContent(json, Encoding.UTF8, "application/json") };

    /// <summary>429, or 403 with no requests left or a Retry-After. Any other 403 (a private repository) is passed on.</summary>
    private static bool IsRateLimited(HttpRequestMessage request, HttpResponseMessage resp)
    {
        if (!string.Equals(request.RequestUri?.Host, "api.github.com", StringComparison.OrdinalIgnoreCase)) return false;
        if (resp.StatusCode == HttpStatusCode.TooManyRequests) return true;
        if (resp.StatusCode != HttpStatusCode.Forbidden) return false;
        return resp.Headers.RetryAfter != null
            || (resp.Headers.TryGetValues("X-RateLimit-Remaining", out var left) && left.FirstOrDefault() == "0");
    }

    /// <summary>" (resets at 14:05)" from the X-RateLimit-Reset header (Unix seconds), or "" when it is missing.</summary>
    private static string ResetNote(HttpResponseMessage resp)
    {
        if (resp.Headers.TryGetValues("X-RateLimit-Reset", out var values) &&
            long.TryParse(values.FirstOrDefault(), out var unix))
            return $" (resets at {DateTimeOffset.FromUnixTimeSeconds(unix).ToLocalTime():HH:mm})";
        return "";
    }
}
