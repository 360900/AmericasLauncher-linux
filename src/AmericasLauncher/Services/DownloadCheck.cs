using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;

namespace AmericasLauncher.Services;

/// <summary>
/// Checks a release download against the SHA-256 its publisher lists before anything is unpacked or run: GitHub
/// states one for every release file, other sites may write it in the release notes. A file that does not match is
/// refused. A file with no published hash is installed only if the player says so.
/// A match shows that the file is the one the publisher released, not that the program is harmless.
/// </summary>
internal static class DownloadCheck
{
    /// <summary>Asks the player about a file that cannot be checked. Replaced in tests.</summary>
    internal static Func<string, string, bool> Confirm = AskPlayer;

    /// <summary>Returns when <paramref name="content"/> may be installed; throws when it may not. Addresses that are not
    /// a release download (save files, source archives) are left alone.</summary>
    public static async Task EnsureAsync(HttpClient http, string url, Stream content, CancellationToken ct = default)
    {
        if (!TryReleaseApi(url, out var api, out var file)) return;
        content.Position = 0;
        var actual = Convert.ToHexString(await SHA256.HashDataAsync(content, ct)).ToLowerInvariant();
        content.Position = 0;

        var published = await PublishedAsync(http, api, file, ct);
        if (published.Length > 0)
        {
            if (!published.Contains(actual))
                throw new InvalidDataException($"{file} does not match the SHA-256 its publisher lists, so it was not installed.");
            return;
        }
        if (!Confirm(file, actual))
            throw new InvalidDataException($"{file} was not installed: it could not be checked.");
    }

    /// <summary>As <see cref="EnsureAsync"/> for a downloaded file, which is deleted when it is refused.</summary>
    public static async Task EnsureFileAsync(HttpClient http, string url, string path, CancellationToken ct = default)
    {
        try
        {
            await using var content = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            await EnsureAsync(http, url, content, ct);
        }
        catch (InvalidDataException)
        {
            try { File.Delete(path); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            throw;
        }
    }

    /// <summary>Downloads <paramref name="url"/> into memory, checks its SHA-256 via <see cref="EnsureAsync"/>, and returns the rewound stream.</summary>
    public static async Task<MemoryStream> DownloadAsync(HttpClient http, string url, CancellationToken ct = default)
    {
        var ms = new MemoryStream();
        try
        {
            using var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
            resp.EnsureSuccessStatusCode();
            await using var body = await resp.Content.ReadAsStreamAsync(ct);
            await body.CopyToAsync(ms, ct);
            ms.Position = 0;
            await EnsureAsync(http, url, ms, ct);
            ms.Position = 0;
            return ms;
        }
        catch
        {
            ms.Dispose();
            throw;
        }
    }

    /// <summary>The release behind a ".../owner/repo/releases/download/tag/file" address on GitHub or a Gitea site.</summary>
    internal static bool TryReleaseApi(string url, out string api, out string file)
    {
        api = file = "";
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return false;
        var parts = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var at = Array.IndexOf(parts, "releases");
        if (at < 2 || parts.Length != at + 4 || parts[at + 1] != "download") return false;
        var repo = string.Join('/', parts[..at]);
        var root = uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase)
            ? "https://api.github.com/repos/" : $"{uri.Scheme}://{uri.Authority}/api/v1/repos/";
        api = $"{root}{repo}/releases/tags/{parts[at + 2]}";
        file = Uri.UnescapeDataString(parts[at + 3]);
        return true;
    }

    /// <summary>The asset's own digest, else the hashes the release notes give for this file (more than one when it was
    /// uploaded again); empty when there is neither.</summary>
    internal static string[] PublishedHashes(string releaseJson, string file)
    {
        using var doc = JsonDocument.Parse(releaseJson);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("assets", out var assets)) return [];
        foreach (var asset in assets.EnumerateArray())
        {
            if (!asset.TryGetProperty("name", out var name) || name.GetString() != file) continue;
            if (asset.TryGetProperty("digest", out var digest) && digest.ValueKind == JsonValueKind.String
                && digest.GetString() is { } d && d.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
                return [d[7..].ToLowerInvariant()];
        }
        var notes = root.TryGetProperty("body", out var body) && body.ValueKind == JsonValueKind.String ? body.GetString()! : "";
        const string Hex = "(?<![0-9a-fA-F])([0-9a-fA-F]{64})(?![0-9a-fA-F])";
        var n = Regex.Escape(file);
        // Only wording that ties the hash to this file: "name: hash", "| name | hash |", "name inside it <new line> hash",
        // or a sha256sum line "hash  name". A hash that merely shares a sentence with the name is not used.
        var named = Regex.Matches(notes, $@"(?<![\w.\-]){n}[`*\s|:=]*(?:\([^)\r\n]*\)|inside it)?[`*\s|:=]*{Hex}", RegexOptions.IgnoreCase)
            .Concat(Regex.Matches(notes, $@"^[ \t`]*{Hex}[` \t]+\*?{n}[` \t\r]*$", RegexOptions.IgnoreCase | RegexOptions.Multiline))
            .Select(m => m.Groups[1].Value.ToLowerInvariant()).Distinct().ToArray();
        if (named.Length > 0) return named;
        var all = Regex.Matches(notes, Hex);
        return all.Count == 1 && assets.GetArrayLength() == 1 ? [all[0].Value.ToLowerInvariant()] : [];
    }

    private static async Task<string[]> PublishedAsync(HttpClient http, string api, string file, CancellationToken ct)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, api);
            request.Headers.UserAgent.ParseAdd("AmericasLauncher");
            using var response = await http.SendAsync(request, ct);
            return response.IsSuccessStatusCode ? PublishedHashes(await response.Content.ReadAsStringAsync(ct), file) : [];
        }
        // Offline, rate limited or an unreadable answer: the file counts as unchecked, never as passed.
        catch (Exception ex) when (ex is HttpRequestException or JsonException or IOException) { return []; }
    }

    private static bool AskPlayer(string file, string sha256)
    {
        if (Application.Current is not { } app) return false;
        return app.Dispatcher.Invoke(() => LocBox.Show(
            $"{file}\n\n{Localizer.T("This download cannot be checked: its publisher lists no SHA-256, or the list could not be read.")}"
            + $"\n\nSHA-256: {sha256}\n\n{Localizer.T("You can look this value up on virustotal.com. Install the file?")}",
            "Unverified download", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes);
    }
}
