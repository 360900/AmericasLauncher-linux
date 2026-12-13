// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using static AmericasLauncher.Services.PortwatchCatalog;

namespace AmericasLauncher.Services;

internal sealed record PortwatchAsset(string Repo, string Tag, string Name, long Size, string Sha256)
{
    public string Label => Name + "  ·  " + (Size < 1024 ? $"{Size} B"
        : Size < 1048576 ? $"{Size / 1024d:0.#} KB" : $"{Size / 1048576d:0.##} MB");
    public override string ToString() => Label;
}

internal sealed class PortwatchClient
{
    private const int MaxBytes = 128 * 1024 * 1024;
    // The outer handler answers a release check from GitHub's release pages when the API's request limit is used up.
    private static readonly HttpClient Shared = new(new GitHubRateLimitHandler(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }));
    private readonly HttpClient _http;
    internal PortwatchClient(HttpClient? http = null) => _http = http ?? Shared;

    internal async Task<PortwatchCatalog> FetchAsync(CancellationToken token)
    {
        var file = CatalogFeedAsync("https://portwatch-vi.xyz/data/mods.json", token);
        var live = CatalogFeedAsync("https://portwatch-vi.xyz/api/lab/mods", token);
        await Task.WhenAll(file, live).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        return Parse(await file, await live);
    }

    private async Task<JsonElement> CatalogFeedAsync(string url, CancellationToken token)
    {
        try { return await JsonAsync(url, token).ConfigureAwait(false); }
        catch (Exception ex) when (!token.IsCancellationRequested &&
            ex is HttpRequestException or IOException or InvalidDataException or JsonException or OperationCanceledException)
        {
            return default; // Either feed can stand on its own during an outage.
        }
    }

    private async Task<JsonElement> JsonAsync(string url, CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        using var response = await GetAsync(new Uri(url), timeout.Token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var bytes = new MemoryStream();
        await CopyAsync(response, bytes, 5 * 1024 * 1024, null, timeout.Token).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(bytes.GetBuffer().AsMemory(0, (int)bytes.Length));
        return doc.RootElement.Clone();
    }

    private async Task<HttpResponseMessage> GetAsync(Uri url, CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd("AmericasLauncher");
        return await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
    }

    // Only the creator's stable GitHub release can supply a package. Never follow a URL from a mod description.
    internal async Task<IReadOnlyList<PortwatchAsset>> ReleasesAsync(PortwatchMod mod, CancellationToken token)
    {
        if (!mod.CanCheckRelease || !Repository.IsMatch(mod.Repo)) return [];
        var release = await JsonAsync($"https://api.github.com/repos/{mod.Repo}/releases/latest", token).ConfigureAwait(false);
        var tag = Text(release, "tag_name", 128);
        if (Flag(release, "draft") || Flag(release, "prerelease") || !SafeSegment(tag)) return [];
        var result = new List<PortwatchAsset>();
        foreach (var asset in ArrayField(release, "assets"))
        {
            string name = Text(asset, "name", 180), digest = Text(asset, "digest");
            if (Text(asset, "state") != "uploaded" || !SupportedName(name) || !ValidDigest(digest) ||
                Field(asset, "size") is not { ValueKind: JsonValueKind.Number } size ||
                !size.TryGetInt64(out long length) || length is <= 0 or > MaxBytes) continue;
            result.Add(new(mod.Repo, tag, name, length, digest[7..]));
        }
        return result;
    }

    private static bool ValidDigest(string text) => text.Length == 71 && text.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)
        && text[7..].All(Uri.IsHexDigit);
    private static bool SafeSegment(string s) => s.Length > 0 && s is not ("." or "..") &&
        s.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.' or '+');
    private static bool SupportedName(string name) => SafeSegment(name)
        && Path.GetExtension(name).ToLowerInvariant() is ".zip" or ".dll" or ".asi" or ".luau"
        && !Regex.IsMatch(name, @"(?:^|[-_.])(sdk|linux|macos|android|ps5|arm64|win32|x86|source|sources|src|symbols|debug|developer|installer)(?:[-_.]|$)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    internal async Task<FileStream> DownloadAsync(PortwatchAsset asset, IProgress<long>? progress, CancellationToken token)
    {
        if (!Repository.IsMatch(asset.Repo) || !SafeSegment(asset.Tag) || !SupportedName(asset.Name) ||
            asset.Size is <= 0 or > MaxBytes || !ValidDigest("sha256:" + asset.Sha256))
            throw new InvalidDataException("Invalid release file.");
        var url = new Uri($"https://github.com/{asset.Repo}/releases/download/{Uri.EscapeDataString(asset.Tag)}/{Uri.EscapeDataString(asset.Name)}");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromMinutes(3));
        using var response = await AssetResponseAsync(url, timeout.Token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength is long length && length != asset.Size)
            throw new InvalidDataException("The download size does not match the release.");
        var file = new FileStream(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()), FileMode.CreateNew,
            FileAccess.ReadWrite, FileShare.None, 81920, FileOptions.Asynchronous | FileOptions.DeleteOnClose);
        try
        {
            await CopyAsync(response, file, asset.Size, progress, timeout.Token).ConfigureAwait(false);
            file.Position = 0;
            var hash = await SHA256.HashDataAsync(file, timeout.Token).ConfigureAwait(false);
            if (file.Length != asset.Size || !Convert.ToHexString(hash).Equals(asset.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The download does not match GitHub’s SHA-256. No files were installed.");
            file.Position = 0;
            return file;
        }
        catch { file.Dispose(); throw; }
    }

    private async Task<HttpResponseMessage> AssetResponseAsync(Uri url, CancellationToken token)
    {
        var first = await GetAsync(url, token).ConfigureAwait(false);
        if (first.IsSuccessStatusCode) return first;
        using var response = first;
        var location = response.Headers.Location;
        if (response.StatusCode is not (HttpStatusCode.Redirect or HttpStatusCode.TemporaryRedirect) ||
            location == null || !location.IsAbsoluteUri || location.Scheme != "https" || !location.IsDefaultPort ||
            location.UserInfo.Length != 0 || location.Host is not ("release-assets.githubusercontent.com" or "objects.githubusercontent.com"))
        {
            if ((int)response.StatusCode >= 400) response.EnsureSuccessStatusCode();
            throw new InvalidDataException("Expected a GitHub release download.");
        }
        return await GetAsync(location, token).ConfigureAwait(false);
    }

    private static async Task CopyAsync(HttpResponseMessage response, Stream output, long limit, IProgress<long>? progress, CancellationToken token)
    {
        if (response.Content.Headers.ContentLength > limit) throw new InvalidDataException("The download is too large.");
        using var input = await response.Content.ReadAsStreamAsync(token).ConfigureAwait(false);
        var buffer = new byte[81920];
        int n;
        while ((n = await input.ReadAsync(buffer, token).ConfigureAwait(false)) > 0)
        {
            if (n > limit - output.Position) throw new InvalidDataException("The download is too large.");
            await output.WriteAsync(buffer.AsMemory(0, n), token).ConfigureAwait(false);
            progress?.Report(output.Position);
        }
        if (response.Content.Headers.ContentLength is long length && output.Position != length)
            throw new InvalidDataException("The download was incomplete.");
    }
}
