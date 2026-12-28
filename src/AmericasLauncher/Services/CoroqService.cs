// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// Coroq (git.gtahub.st/InternalEXE/coroq): downloads Coroq-windows-x64.zip from the Gitea releases API
/// and unpacks it into %LOCALAPPDATA%\coroq. Launch Game starts native\coroq-engine.exe directly,
/// without opening Coroq's own launcher.
/// </summary>
public static class CoroqService
{
    public const string ReleasesApi = "https://git.gtahub.st/api/v1/repos/InternalEXE/coroq/releases?limit=50";
    public const string ReleasesPage = "https://git.gtahub.st/InternalEXE/coroq/releases";
    public const string GitUrl = "https://git.gtahub.st/InternalEXE/coroq";
    private const string AssetName = "Coroq-windows-x64.zip";

    private static readonly HttpClient Http = CreateHttpClient();

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(20) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        return client;
    }

    public static string Dir =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "coroq");

    public static string EngineExe => Path.Combine(Dir, "native", "coroq-engine.exe");

    private static string StatePath => Path.Combine(Dir, "coroq.json");

    public static bool IsInstalled => File.Exists(EngineExe);

    public sealed record Release(string Tag, bool PreRelease, string AssetUrl);

    public sealed class State
    {
        public string? Tag { get; set; }
        /// <summary>"stable": Install Stable, checks stable releases only. "select": a version picked in Select Version.</summary>
        public string Channel { get; set; } = "stable";
    }

    public static State LoadState()
    {
        try
        {
            if (File.Exists(StatePath))
                return JsonSerializer.Deserialize<State>(File.ReadAllText(StatePath)) ?? new State();
        }
        catch (JsonException) { }
        catch (IOException) { }
        return new State();
    }

    public static void SaveState(State state)
    {
        Directory.CreateDirectory(Dir);
        File.WriteAllText(StatePath, JsonSerializer.Serialize(state));
    }

    /// <summary>Lists non-draft releases that ship Coroq-windows-x64.zip.</summary>
    public static async Task<List<Release>> GetReleasesAsync()
    {
        using var response = await Http.GetAsync(ReleasesApi);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var list = new List<Release>();
        foreach (var r in doc.RootElement.EnumerateArray())
        {
            if (r.TryGetProperty("draft", out var draft) && draft.GetBoolean()) continue;
            var tag = r.TryGetProperty("tag_name", out var t) ? t.GetString() ?? "" : "";
            var pre = r.TryGetProperty("prerelease", out var p) && p.GetBoolean();
            string? url = null;
            if (r.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
            {
                foreach (var asset in assets.EnumerateArray())
                {
                    var name = asset.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
                    if (!string.Equals(name, AssetName, StringComparison.OrdinalIgnoreCase)) continue;
                    url = asset.TryGetProperty("browser_download_url", out var u) ? u.GetString() : null;
                    break;
                }
            }
            if (!string.IsNullOrEmpty(tag) && !string.IsNullOrEmpty(url))
                list.Add(new Release(tag, pre, url));
        }
        return list;
    }

    public static Release? LatestStable(List<Release> releases) =>
        releases.FirstOrDefault(r => !r.PreRelease);

    public static Release? FindUpdate(List<Release> releases, string installedTag, string channel)
    {
        var candidate = channel == "select" ? releases.FirstOrDefault() : LatestStable(releases);
        if (candidate == null) return null;
        if (string.IsNullOrWhiteSpace(installedTag)) return candidate;
        return string.Equals(candidate.Tag, installedTag, StringComparison.OrdinalIgnoreCase) ? null : candidate;
    }

    /// <summary>Downloads Coroq-windows-x64.zip and unpacks it into %LOCALAPPDATA%\coroq.</summary>
    public static async Task InstallAsync(Release release, Action<string> status)
    {
        if (string.IsNullOrEmpty(release.AssetUrl))
            throw new IOException($"Coroq {release.Tag} has no {AssetName}.");

        Directory.CreateDirectory(Dir);
        var zipPath = Path.Combine(Path.GetTempPath(), $"coroq-{Guid.NewGuid():N}.zip");
        var staging = Path.Combine(Path.GetTempPath(), $"coroq-extract-{Guid.NewGuid():N}");
        try
        {
            status($"Downloading Coroq {release.Tag} ({AssetName})...");
            using (var response = await Http.GetAsync(release.AssetUrl, HttpCompletionOption.ResponseHeadersRead))
            {
                response.EnsureSuccessStatusCode();
                var total = response.Content.Headers.ContentLength ?? -1;
                await using var input = await response.Content.ReadAsStreamAsync();
                await using var output = File.Create(zipPath);
                var buffer = new byte[1024 * 64];
                long readTotal = 0;
                int lastPercent = -1;
                int read;
                while ((read = await input.ReadAsync(buffer)) > 0)
                {
                    await output.WriteAsync(buffer.AsMemory(0, read));
                    readTotal += read;
                    if (total > 0)
                    {
                        var percent = (int)(readTotal * 100 / total);
                        if (percent >= lastPercent + 10 || percent == 100)
                        {
                            lastPercent = percent;
                            status($"Downloading Coroq {release.Tag}... {percent}%");
                        }
                    }
                }
            }

            status($"Extracting Coroq {release.Tag}...");
            Directory.CreateDirectory(staging);
            using (var archive = ZipFile.OpenRead(zipPath))
            {
                var fullStaging = Path.GetFullPath(staging) + Path.DirectorySeparatorChar;
                foreach (var entry in archive.Entries)
                {
                    var dest = Path.GetFullPath(Path.Combine(staging, entry.FullName));
                    if (!dest.StartsWith(fullStaging, StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Coroq archive contains an unsafe path: " + entry.FullName);
                    if (string.IsNullOrEmpty(entry.Name))
                    {
                        Directory.CreateDirectory(dest);
                        continue;
                    }
                    Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
                    entry.ExtractToFile(dest, overwrite: true);
                }
            }

            // If the zip wrapped everything inside one top-level folder, use that folder as the root.
            var sourceRoot = staging;
            if (!File.Exists(Path.Combine(sourceRoot, "native", "coroq-engine.exe")))
            {
                var dirs = Directory.GetDirectories(staging);
                if (dirs.Length == 1 && File.Exists(Path.Combine(dirs[0], "native", "coroq-engine.exe")))
                    sourceRoot = dirs[0];
            }

            if (!File.Exists(Path.Combine(sourceRoot, "native", "coroq-engine.exe")))
                throw new IOException($"{AssetName} did not contain native\\coroq-engine.exe.");

            CopyDirectory(sourceRoot, Dir);

            var state = LoadState();
            state.Tag = release.Tag;
            SaveState(state);
        }
        finally
        {
            try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch { }
            try { if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true); } catch { }
        }
    }

    private static void CopyDirectory(string source, string target)
    {
        Directory.CreateDirectory(target);
        foreach (var file in Directory.GetFiles(source))
        {
            var dest = Path.Combine(target, Path.GetFileName(file));
            File.Copy(file, dest, overwrite: true);
        }
        foreach (var sub in Directory.GetDirectories(source))
        {
            var dest = Path.Combine(target, Path.GetFileName(sub));
            CopyDirectory(sub, dest);
        }
    }
}
