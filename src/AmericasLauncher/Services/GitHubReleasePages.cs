// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace AmericasLauncher.Services;

/// <summary>
/// Reads a repository's releases from github.com itself instead of api.github.com. The API allows a network without
/// a token 60 requests an hour, shared by everything in the launcher that asks it; the pages are not counted
/// against that. Used when the API refuses, and gives the same JSON shape the API does, with what the pages can tell:
/// the tag, the title, the files with their download address and SHA-256, and whether it is a pre-release.
/// </summary>
public static class GitHubReleasePages
{
    /// <summary>Sends one request. Redirects may be followed by the sender or left to this class: both are read.</summary>
    public delegate Task<HttpResponseMessage> Sender(HttpRequestMessage request, CancellationToken ct);

    public sealed record FeedEntry(string Tag, string Title, string Updated);

    public sealed record Asset(string Name, string Url, string? Digest, long? Size = null);

    /// <summary>A releases request of the API: the newest release, or the first page of the list.</summary>
    public sealed record ApiRequest(string Repo, bool Latest, int PerPage);

    private static readonly Regex ApiPath = new(
        @"^/repos/(?<repo>[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+)/releases(?<latest>/latest)?/?$", RegexOptions.CultureInvariant);

    /// <summary>The releases request behind an api.github.com address, or null for anything else (a later page included).</summary>
    public static ApiRequest? ParseApiRequest(Uri? url)
    {
        if (url is not { IsAbsoluteUri: true } || !string.Equals(url.Host, "api.github.com", StringComparison.OrdinalIgnoreCase)) return null;
        var m = ApiPath.Match(url.AbsolutePath);
        if (!m.Success) return null;
        var perPage = 30;   // the API's own default
        foreach (var pair in url.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var i = pair.IndexOf('=');
            var (key, value) = i < 0 ? (pair, "") : (pair[..i], pair[(i + 1)..]);
            if (key == "per_page" && int.TryParse(value, out var n) && n > 0) perPage = n;
            else if (key == "page" && value != "1") return null;
        }
        return new ApiRequest(m.Groups["repo"].Value, m.Groups["latest"].Success, perPage);
    }

    /// <summary>"v1.2.0" from https://github.com/owner/repo/releases/tag/v1.2.0, or null for any other address.</summary>
    public static string? TagFromReleaseUrl(Uri? url)
    {
        const string marker = "/releases/tag/";
        if (url is not { IsAbsoluteUri: true }) return null;
        var path = url.AbsolutePath;
        var at = path.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (at < 0) return null;
        var tag = Uri.UnescapeDataString(path[(at + marker.Length)..].TrimEnd('/'));
        return tag.Length == 0 ? null : tag;
    }

    /// <summary>
    /// The releases in GitHub's feed (releases.atom), newest first. The feed holds only the newest ones.
    /// Throws <see cref="System.Xml.XmlException"/> when the text is not a feed.
    /// </summary>
    public static IReadOnlyList<FeedEntry> FeedEntries(string atom)
    {
        var list = new List<FeedEntry>();
        var doc = XDocument.Parse(atom);
        // An error page can be well-formed too: read as a feed it would be a repository without releases.
        if (doc.Root?.Name.LocalName != "feed") throw new System.Xml.XmlException("Not a release feed.");
        foreach (var entry in doc.Descendants().Where(e => e.Name.LocalName == "entry"))
        {
            string Child(string name) => entry.Elements().FirstOrDefault(e => e.Name.LocalName == name)?.Value.Trim() ?? "";
            var tag = entry.Elements().Where(e => e.Name.LocalName == "link")
                .Select(e => Uri.TryCreate((string?)e.Attribute("href"), UriKind.Absolute, out var u) ? TagFromReleaseUrl(u) : null)
                .FirstOrDefault(t => t != null);
            if (tag != null && !list.Any(r => r.Tag == tag)) list.Add(new FeedEntry(tag, Child("title"), Child("updated")));
        }
        return list;
    }

    private static readonly Regex DownloadLink = new(@"href=""(?<href>/[^""]+/releases/download/[^""]+)""", RegexOptions.CultureInvariant);
    private static readonly Regex Sha256 = new(@"sha256:[0-9a-fA-F]{64}(?![0-9a-fA-F])", RegexOptions.CultureInvariant);

    /// <summary>
    /// The uploaded files in the asset list of a release page (github.com/owner/repo/releases/expanded_assets/tag).
    /// The source archives GitHub adds are left out, as the API leaves them out.
    /// </summary>
    public static IReadOnlyList<Asset> Assets(string html, string repo)
    {
        var prefix = $"/{repo}/releases/download/";
        var list = new List<Asset>();
        foreach (var row in html.Split("<li", StringSplitOptions.RemoveEmptyEntries))
        {
            var link = DownloadLink.Match(row);
            if (!link.Success) continue;
            var href = WebUtility.HtmlDecode(link.Groups["href"].Value);
            if (!href.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
            var name = Uri.UnescapeDataString(href[(href.LastIndexOf('/') + 1)..]);
            if (name.Length == 0 || list.Any(a => a.Name == name)) continue;
            var digest = Sha256.Match(row);
            list.Add(new Asset(name, "https://github.com" + href, digest.Success ? digest.Value.ToLowerInvariant() : null));
        }
        return list;
    }

    /// <summary>
    /// Which feed entries are pre-releases: every release newer than the one GitHub marks as Latest (all of them when
    /// there is no Latest, or when it is too old for the feed). The pages do not say it for the releases before it.
    /// </summary>
    public static bool IsPreRelease(IReadOnlyList<FeedEntry> entries, int index, string? latestTag)
    {
        var latestAt = -1;
        for (var i = 0; i < entries.Count && latestAt < 0; i++)
            if (string.Equals(entries[i].Tag, latestTag, StringComparison.Ordinal)) latestAt = i;
        return latestAt < 0 || index < latestAt;
    }

    private static void WriteRelease(Utf8JsonWriter json, string repo, string tag, string title, string updated, bool preRelease, IReadOnlyList<Asset> assets)
    {
        json.WriteStartObject();
        json.WriteString("tag_name", tag);
        json.WriteString("name", title.Length == 0 ? tag : title);
        json.WriteBoolean("draft", false);
        json.WriteBoolean("prerelease", preRelease);
        json.WriteString("html_url", $"https://github.com/{repo}/releases/tag/{Uri.EscapeDataString(tag)}");
        if (updated.Length > 0) json.WriteString("published_at", updated);
        json.WriteString("body", "");
        json.WriteStartArray("assets");
        foreach (var asset in assets)
        {
            json.WriteStartObject();
            json.WriteString("name", asset.Name);
            json.WriteString("state", "uploaded");
            json.WriteString("browser_download_url", asset.Url);
            if (asset.Digest != null) json.WriteString("digest", asset.Digest);
            if (asset.Size is { } size) json.WriteNumber("size", size);
            json.WriteEndObject();
        }
        json.WriteEndArray();
        json.WriteEndObject();
    }

    private static string Json(Action<Utf8JsonWriter> write)
    {
        using var buffer = new MemoryStream();
        using (var json = new Utf8JsonWriter(buffer)) write(json);
        return Encoding.UTF8.GetString(buffer.ToArray());
    }

    private static HttpRequestMessage Page(HttpMethod method, Uri url)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.UserAgent.ParseAdd("AmericasLauncher");
        return request;
    }

    private static bool IsRedirect(HttpResponseMessage resp) => (int)resp.StatusCode is >= 300 and <= 399 && resp.Headers.Location != null;

    private static async Task<string> TextAsync(Sender send, string url, CancellationToken ct)
    {
        using var request = Page(HttpMethod.Get, new Uri(url));
        using var resp = await send(request, ct);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadAsStringAsync(ct);
    }

    /// <summary>
    /// github.com/owner/repo/releases/latest redirects to the page of the release marked Latest, or to the release
    /// list when there is none. Answered is false when neither was seen: a changed page, a repository that is gone,
    /// or one that was renamed (its pages are under the new name, which only the API follows).
    /// </summary>
    public static async Task<(bool Answered, string? Tag)> LatestTagAsync(Sender send, string repo, CancellationToken ct)
    {
        var url = new Uri($"https://github.com/{repo}/releases/latest");
        for (var hop = 0; hop < 3; hop++)
        {
            using var request = Page(HttpMethod.Head, url);
            using var resp = await send(request, ct);
            Uri? next;
            var followed = false;
            if (IsRedirect(resp)) next = resp.Headers.Location!.IsAbsoluteUri ? resp.Headers.Location : new Uri(url, resp.Headers.Location);
            else if (resp.IsSuccessStatusCode) (next, followed) = (resp.RequestMessage?.RequestUri, true);
            else return (false, null);

            if (next == null || !string.Equals(next.Host, "github.com", StringComparison.OrdinalIgnoreCase)
                || !next.AbsolutePath.StartsWith($"/{repo}/", StringComparison.OrdinalIgnoreCase)) return (false, null);
            if (TagFromReleaseUrl(next) is { } tag) return (true, tag);
            if (next.AbsolutePath.TrimEnd('/').EndsWith("/releases", StringComparison.OrdinalIgnoreCase)) return (true, null);
            if (followed) return (false, null);
            url = next;
        }
        return (false, null);
    }

    private static async Task<IReadOnlyList<Asset>> AssetsAsync(Sender send, string repo, string tag, CancellationToken ct) =>
        Assets(await TextAsync(send, $"https://github.com/{repo}/releases/expanded_assets/{Uri.EscapeDataString(tag)}", ct), repo);

    /// <summary>The size a download reports, or null when it does not say. Only GitHub's own download hosts are asked.</summary>
    private static async Task<long?> SizeAsync(Sender send, string downloadUrl, CancellationToken ct)
    {
        try
        {
            var url = new Uri(downloadUrl);
            for (var hop = 0; hop < 4; hop++)
            {
                if (url.Scheme != Uri.UriSchemeHttps || url.Host is not ("github.com" or "release-assets.githubusercontent.com" or "objects.githubusercontent.com"))
                    return null;
                using var request = Page(HttpMethod.Head, url);
                using var resp = await send(request, ct);
                if (!IsRedirect(resp)) return resp.IsSuccessStatusCode ? resp.Content.Headers.ContentLength : null;
                url = resp.Headers.Location!.IsAbsoluteUri ? resp.Headers.Location : new Uri(url, resp.Headers.Location);
            }
        }
        catch (HttpRequestException) { }
        return null;
    }

    /// <summary>
    /// The API's answer for <paramref name="api"/>, built from the pages: one release object, or the list. Null when
    /// the pages give no clear answer. NoRelease is true for "newest release" of a repository that has none (the
    /// API's 404). Throws HttpRequestException or XmlException when a page cannot be read.
    /// </summary>
    public static async Task<(string? Json, bool NoRelease)> ApiAnswerAsync(Sender send, ApiRequest api, CancellationToken ct)
    {
        var (answered, latest) = await LatestTagAsync(send, api.Repo, ct);
        if (!answered) return (null, false);

        if (api.Latest)
        {
            if (latest == null) return (null, true);
            var assets = await AssetsAsync(send, api.Repo, latest, ct);
            // A caller that checks a download against the release needs its exact size, which the page rounds.
            if (assets.Count <= 30)
                assets = await Task.WhenAll(assets.Select(async a => a with { Size = await SizeAsync(send, a.Url, ct) }));
            return (Json(json => WriteRelease(json, api.Repo, latest, "", "", false, assets)), false);
        }

        var entries = FeedEntries(await TextAsync(send, $"https://github.com/{api.Repo}/releases.atom", ct))
            .Take(api.PerPage).ToList();
        var files = await Task.WhenAll(entries.Select(e => AssetsAsync(send, api.Repo, e.Tag, ct)));
        return (Json(json =>
        {
            json.WriteStartArray();
            for (var i = 0; i < entries.Count; i++)
                WriteRelease(json, api.Repo, entries[i].Tag, entries[i].Title, entries[i].Updated, IsPreRelease(entries, i, latest), files[i]);
            json.WriteEndArray();
        }), false);
    }
}
