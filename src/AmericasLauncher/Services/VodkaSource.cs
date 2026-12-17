using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Vodka's source channels. Stable is the commit of the release GitHub marks as Latest; Experimental is main.
/// The channel and the commit that was built are kept in a small file next to the source (not tracked by git).
/// </summary>
public static class VodkaSource
{
    public const string Stable = "stable";
    public const string Experimental = "experimental";
    /// <summary>A release chosen by hand from the list, pre-releases included.</summary>
    public const string Version = "version";

    public sealed record ReleaseTag(string Tag, bool PreRelease);

    private const string StateFile = ".launcher-source";

    /// <summary>GitHub API answers (also used by <see cref="GitHubReleases"/>).</summary>
    internal static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        // The handler turns a rate-limit answer of the GitHub API into an error that says so.
        var client = new HttpClient(new GitHubRateLimitHandler()) { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    /// <summary>"owner/repo" from a GitHub URL, or null.</summary>
    public static string? RepoPath(string gitUrl)
    {
        var m = Regex.Match(gitUrl ?? "", @"github\.com[/:]([^/]+)/([^/\s]+?)(\.git)?/?$", RegexOptions.IgnoreCase);
        return m.Success ? $"{m.Groups[1].Value}/{m.Groups[2].Value}" : null;
    }

    /// <summary>Tag of the release GitHub marks as Latest. Null when there is none. Throws on network errors.</summary>
    public static async Task<string?> LatestReleaseTagAsync(string gitUrl, CancellationToken ct = default)
    {
        var repo = RepoPath(gitUrl);
        if (repo == null) return (await GitTagsAsync(gitUrl, ct)).FirstOrDefault();
        // Only the tag is needed, and the release page's own link gives it without spending one of the API's 60
        // requests an hour. The API is asked when that link gives no clear answer, and reports what is wrong.
        try
        {
            var (answered, latest) = await GitHubReleasePages.LatestTagAsync(Http.SendAsync, repo, ct);
            if (answered) return latest;
        }
        catch (Exception ex) when (ex is HttpRequestException || (ex is OperationCanceledException && !ct.IsCancellationRequested))
        {
        }
        var json = await Http.GetStringAsync($"https://api.github.com/repos/{repo}/releases/latest", ct);
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.TryGetProperty("tag_name", out var tag) ? tag.GetString() : null;
    }

    /// <summary>
    /// The tags of a repository that is not on GitHub (it has no release API), newest first by the date of each tag.
    /// A bare clone without file contents gives every tag and its date; the tag's commit is what a release installs.
    /// </summary>
    private static async Task<IReadOnlyList<string>> GitTagsAsync(string gitUrl, CancellationToken ct)
    {
        var folder = Path.Combine(Path.GetTempPath(), "AmericasLauncher-tags-" + Guid.NewGuid().ToString("N"));
        try
        {
            var clone = await ProcessRunner.RunAsync(
                "git", $"clone --bare --filter=blob:none --quiet -- \"{gitUrl}\" \"{folder}\"", null, _ => { }, ct);
            if (clone != 0) throw new IOException("Could not read the tags of " + gitUrl);
            var output = await ProcessRunner.RunAndCaptureAsync(
                "git", "for-each-ref --sort=-creatordate --format=%(refname:short) refs/tags", folder, ct);
            return output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }
        finally
        {
            try { Directory.Delete(folder, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    /// <summary>Every published release (pre-releases included), newest first. Drafts are left out.</summary>
    public static async Task<IReadOnlyList<ReleaseTag>> ReleaseTagsAsync(string gitUrl, CancellationToken ct = default)
    {
        var repo = RepoPath(gitUrl);
        if (repo == null) return (await GitTagsAsync(gitUrl, ct)).Select(t => new ReleaseTag(t, false)).ToList();
        var json = await Http.GetStringAsync($"https://api.github.com/repos/{repo}/releases?per_page=50", ct);
        using var doc = JsonDocument.Parse(json);
        var list = new List<ReleaseTag>();
        foreach (var r in doc.RootElement.EnumerateArray())
        {
            if (r.TryGetProperty("draft", out var draft) && draft.GetBoolean()) continue;
            var tag = r.TryGetProperty("tag_name", out var t) ? t.GetString() : null;
            if (string.IsNullOrEmpty(tag)) continue;
            var pre = r.TryGetProperty("prerelease", out var p) && p.GetBoolean();
            list.Add(new ReleaseTag(tag, pre));
        }
        return list;
    }

    /// <summary>
    /// Saves Vodka's scripts/get-runtimes.ps1 from its latest release into <paramref name="folder"/> and returns its
    /// path. MiniXS and the CNF runners use the same runtime files, so downloading them must not need Vodka installed.
    /// The script needs no other file of the repository.
    /// </summary>
    public static async Task<string> DownloadRuntimeScriptAsync(string gitUrl, string folder, CancellationToken ct = default)
    {
        var repo = RepoPath(gitUrl) ?? throw new IOException("Not a GitHub repository: " + gitUrl);
        var tag = await LatestReleaseTagAsync(gitUrl, ct) ?? throw new IOException("Vodka has no published release.");
        var bytes = await Http.GetByteArrayAsync(
            $"https://raw.githubusercontent.com/{repo}/{Uri.EscapeDataString(tag)}/scripts/get-runtimes.ps1", ct);
        Directory.CreateDirectory(folder);
        var script = Path.Combine(folder, "get-runtimes.ps1");
        await File.WriteAllBytesAsync(script, bytes, ct);
        return script;
    }

    public sealed record State(string Channel, string Tag, string StableSeen, string Head, string Built);

    public static State ReadState(string dir)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var file = Path.Combine(dir, StateFile);
        if (File.Exists(file))
        {
            foreach (var line in File.ReadAllLines(file))
            {
                var i = line.IndexOf('=');
                if (i > 0) values[line[..i].Trim()] = line[(i + 1)..].Trim();
            }
        }
        string Get(string key) => values.TryGetValue(key, out var v) ? v : "";
        return new State(Get("channel"), Get("tag"), Get("stableSeen"), Get("head"), Get("built"));
    }

    public static void WriteState(string dir, State state) =>
        File.WriteAllLines(Path.Combine(dir, StateFile), new[]
        {
            $"channel={state.Channel}",
            $"tag={state.Tag}",
            $"stableSeen={state.StableSeen}",
            $"head={state.Head}",
            $"built={state.Built}",
        });

    /// <summary>Marks the source at its current head as built.</summary>
    public static void MarkBuilt(string dir)
    {
        var state = ReadState(dir);
        WriteState(dir, state with { Built = state.Head });
    }
}
