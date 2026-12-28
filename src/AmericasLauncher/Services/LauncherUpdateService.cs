// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Formats.Tar;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

public sealed record LauncherUpdateResult(
    bool HasRelease,
    bool IsUpdateAvailable,
    string? LatestVersion,
    string? ReleaseUrl,
    string? DownloadUrl,
    string? ReleaseNotes,
    string Message,
    long AssetSize = 0,
    string? Sha256 = null);

/// <summary>
/// Self-update from the GitHub releases (the win-x64 zip release.yml publishes: AmericasLauncher.exe plus Data\).
/// A running exe can't be overwritten but it can be renamed, so the files are swapped in place: each old file
/// becomes *.update-old and the new one is copied next to it (rolled back if a copy fails half way). The new
/// version is then started with "--wait-pid &lt;pid&gt;"; once this process has exited it deletes the *.update-old files.
/// The player's settings live in %LocalAppData%\AmericasLauncher, so the install folder only holds release files.
/// Linux: the linux-x64 tar.gz is swapped in the same way; an AppImage is replaced by the new AppImage.
/// Portable installs also keep their settings next to the launcher. Updates leave that folder and its marker alone.
/// </summary>
public sealed class LauncherUpdateService
{
    /// <summary>
    /// Version of the running launcher. It is read from the assembly, which gets it from
    /// &lt;Version&gt; in the .csproj (the release workflow sets it from the git tag),
    /// so it can never get out of sync with the release.
    /// </summary>
    public static readonly string CurrentVersionString = GetCurrentVersion();

    private static string GetCurrentVersion()
    {
        var v = typeof(LauncherUpdateService).Assembly.GetName().Version;
        return v == null ? "0.0.0" : $"{v.Major}.{v.Minor}.{Math.Max(v.Build, 0)}";
    }

    // Linux builds are released from their own repository.
    private static readonly string Repo = OperatingSystem.IsLinux() ? "isaac-btw/AmericasLauncher-linux" : "isaac-btw/AmericasLauncher";
    private static readonly string LatestReleaseApi = $"https://api.github.com/repos/{Repo}/releases/latest";

    /// <summary>
    /// The web page redirects to /releases/tag/&lt;tag&gt; of the newest release. github.com pages are not counted
    /// against the API's rate limit (60 requests an hour per IP without a token), so this is the fallback when the
    /// API answers 403/429.
    /// </summary>
    private static readonly string LatestReleasePage = $"https://github.com/{Repo}/releases/latest";

    /// <summary>Mirror of the same repository, used when GitHub cannot be reached or the repository is unavailable (451).</summary>
    private static readonly string MirrorLatestReleaseApi = OperatingSystem.IsLinux()
        ? "https://git.gtahub.st/api/v1/repos/github/isaac-btw--AmericasLauncher-linux/releases/latest"
        : "https://git.gtahub.st/api/v1/repos/github/isaac-btw--AmericasLauncher/releases/latest";

    private static readonly string ExeName = OperatingSystem.IsWindows() ? "AmericasLauncher.exe" : "AmericasLauncher";

    /// <summary>The AppImage this launcher runs from (Linux), or null.</summary>
    private static string? AppImage =>
        OperatingSystem.IsLinux() && Environment.GetEnvironmentVariable("APPIMAGE") is { Length: > 0 } a && File.Exists(a) ? a : null;

    /// <summary>The program that starts this launcher again: the AppImage, whose mounted files vanish on exit, else the exe.</summary>
    public static string? LauncherPath => AppImage ?? Environment.ProcessPath;

    public static bool IsAppImage => AppImage != null;

    /// <summary>Where portable.txt and LauncherData go: next to the AppImage file (its contents are read-only), else next to the launcher.</summary>
    public static string PortableDir => AppImage is { } image ? Path.GetDirectoryName(image)! : InstallDir;

    /// <summary>The end of this platform's release file name, as release.yml uploads it.</summary>
    private static string AssetSuffix => OperatingSystem.IsWindows() ? "-win-x64.zip"
        : AppImage != null ? "-linux-x64.AppImage" : "-linux-x64.tar.gz";
    private const string OldSuffix = ".update-old";
    private const string StageSuffix = ".new";

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    /// <summary>"--wait-pid &lt;pid&gt;": the updated launcher waits for the old one to exit, then cleans up.</summary>
    public const string WaitPidArg = "--wait-pid";

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"AmericasLauncher/{CurrentVersionString}");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    private static string DataDir => Paths.Root;

    /// <summary>The *.update-old files the last update left behind, deleted on the next start.</summary>
    private static string CleanupListPath => Path.Combine(Paths.Root, "update-cleanup.txt");

    /// <summary>
    /// The folder of the real exe on disk. Environment.ProcessPath is correct for single-file publish too,
    /// where AppContext.BaseDirectory can point to a temp extraction folder.
    /// </summary>
    public static string InstallDir
    {
        get
        {
            var exe = Environment.ProcessPath;
            if (string.IsNullOrEmpty(exe) || !File.Exists(exe)) exe = Path.Combine(AppContext.BaseDirectory, ExeName);
            return Path.GetDirectoryName(exe)!;
        }
    }

    /// <summary>
    /// False when running from the source tree (dotnet run / bin\Debug): installing there would overwrite the build
    /// output, so the update opens the release page instead.
    /// </summary>
    public static bool CanSelfUpdate
    {
        get
        {
            if (AppImage != null) return true;
            for (var dir = new DirectoryInfo(InstallDir); dir != null; dir = dir.Parent)
                if (File.Exists(Path.Combine(dir.FullName, "AmericasLauncher.csproj")) ||
                    File.Exists(Path.Combine(dir.FullName, "AmericasLauncher.Linux.csproj"))) return false;
            // Linux: a package manager's install (read-only for the user) is updated by the package manager.
            return OperatingSystem.IsWindows() || Writable(InstallDir);
        }
    }

    private static bool Writable(string dir)
    {
        try
        {
            using (File.Create(Path.Combine(dir, $".write-test-{Environment.ProcessId}"), 1, FileOptions.DeleteOnClose)) { }
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; }
    }

    public async Task<LauncherUpdateResult> CheckForUpdateAsync(CancellationToken ct = default)
    {
        try
        {
            return await CheckGitHubApiAsync(ct);
        }
        catch (Exception ex) when (UsesMirror(ex) && !ct.IsCancellationRequested)
        {
            // GitHub cannot be reached, or the repository is unavailable for legal reasons (HTTP 451).
            LogProblem("update check: GitHub is not available (" + ex.Message + "), using the mirror");
            return await CheckMirrorAsync(ct);
        }
    }

    /// <summary>
    /// The mirror is used only when GitHub gives no answer or answers 451. A 403/429 (request limit) and other errors
    /// keep their own handling.
    /// </summary>
    private static bool UsesMirror(Exception ex) => ex switch
    {
        TaskCanceledException => true,
        HttpRequestException h => h.StatusCode is null or HttpStatusCode.UnavailableForLegalReasons,
        _ => false,
    };

    private static async Task<LauncherUpdateResult> CheckGitHubApiAsync(CancellationToken ct)
    {
        using var resp = await Http.GetAsync(LatestReleaseApi, ct);
        if (resp.StatusCode == HttpStatusCode.NotFound) return NoRelease();

        if (resp.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
        {
            var reset = RateLimitResetNote(resp);
            LogProblem($"update check: the GitHub API answered {(int)resp.StatusCode}{reset}, using the release page instead");
            try
            {
                return await CheckViaReleasePageAsync(ct);
            }
            catch (Exception ex) when ((ex is HttpRequestException or TaskCanceledException) && !ct.IsCancellationRequested)
            {
                LogProblem("update check: the release page fallback failed: " + ex.Message);
                throw new HttpRequestException(
                    $"GitHub's request limit for this network was reached{reset}. Please try again later.", ex, resp.StatusCode);
            }
        }

        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
        return ParseLatestRelease(doc.RootElement);
    }

    /// <summary>
    /// The latest release from the mirror (Gitea's API, same JSON shape). Gitea sends no "digest", so the download is
    /// not checked against a SHA-256; the size check still applies.
    /// </summary>
    private static async Task<LauncherUpdateResult> CheckMirrorAsync(CancellationToken ct)
    {
        using var resp = await Http.GetAsync(MirrorLatestReleaseApi, ct);
        if (resp.StatusCode == HttpStatusCode.NotFound) return NoRelease();
        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
        return ParseLatestRelease(doc.RootElement);
    }

    private static LauncherUpdateResult ParseLatestRelease(JsonElement root)
    {

        var tag = Str(root, "tag_name")?.Trim() ?? "";
        var url = Str(root, "html_url");
        var notes = Str(root, "body");
        var asset = FindAsset(root);
        var downloadUrl = asset is { } a ? Str(a, "browser_download_url") : null;
        long size = asset is { } s && s.TryGetProperty("size", out var sizeEl) && sizeEl.TryGetInt64(out var n) ? n : 0;
        // GitHub adds "digest": "sha256:<hex>" to every asset; the download is checked against it.
        var digest = asset is { } d ? Str(d, "digest") : null;
        var sha256 = digest != null && digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)
            ? digest[7..].ToLowerInvariant()
            : null;

        return Compare(tag, url, downloadUrl, notes, size, sha256);
    }

    /// <summary>
    /// The same check without the API: the tag comes from where the release page redirects to, and the zip is the
    /// one release.yml uploads (AmericasLauncher-&lt;tag&gt;-win-x64.zip, or the linux-x64 AppImage / tar.gz). A HEAD request tells whether it is there
    /// yet and its size, which the download is checked against. The API's SHA-256 digest is not available here.
    /// </summary>
    private static async Task<LauncherUpdateResult> CheckViaReleasePageAsync(CancellationToken ct)
    {
        Uri? page;
        using (var req = HeadRequest(LatestReleasePage, "text/html"))
        using (var resp = await Http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            if (resp.StatusCode == HttpStatusCode.NotFound) return NoRelease();
            resp.EnsureSuccessStatusCode();
            page = resp.RequestMessage?.RequestUri;
        }

        // Without any release, GitHub redirects to /releases instead of /releases/tag/<tag>.
        const string marker = "/releases/tag/";
        var path = page?.AbsolutePath ?? "";
        var at = path.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (page == null || at < 0) return NoRelease();
        var tag = Uri.UnescapeDataString(path[(at + marker.Length)..].Trim('/'));
        if (tag.Length == 0) return NoRelease();

        var escapedTag = Uri.EscapeDataString(tag);
        var zipUrl = $"https://github.com/{Repo}/releases/download/{escapedTag}/AmericasLauncher-{escapedTag}{AssetSuffix}";
        string? downloadUrl = null;
        long size = 0;
        using (var req = HeadRequest(zipUrl, "*/*"))
        using (var resp = await Http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            // Not there yet (the release workflow is still uploading it): reported like a release without its zip.
            if (resp.IsSuccessStatusCode)
            {
                downloadUrl = zipUrl;
                size = resp.Content.Headers.ContentLength ?? 0;
            }
        }

        return Compare(tag, page.GetLeftPart(UriPartial.Path), downloadUrl, null, size, null);
    }

    /// <summary>
    /// A HEAD request to github.com. It sets its own Accept header: the client's default (the API's JSON type)
    /// makes some github.com pages answer 406.
    /// </summary>
    private static HttpRequestMessage HeadRequest(string url, string accept)
    {
        var req = new HttpRequestMessage(HttpMethod.Head, url);
        req.Headers.Accept.ParseAdd(accept);
        return req;
    }

    private static LauncherUpdateResult NoRelease() => new(
        HasRelease: false,
        IsUpdateAvailable: false,
        LatestVersion: null,
        ReleaseUrl: null,
        DownloadUrl: null,
        ReleaseNotes: null,
        Message: $"No releases published yet (current: v{CurrentVersionString}).");

    private static LauncherUpdateResult Compare(string tag, string? url, string? downloadUrl, string? notes, long size, string? sha256)
    {
        LauncherUpdateResult Result(bool available, string message) =>
            new(true, available, tag, url, downloadUrl, notes, message, size, sha256);

        if (Version.TryParse(tag.TrimStart('v', 'V'), out var remoteVer) &&
            Version.TryParse(CurrentVersionString, out var currentVer))
        {
            return Norm(remoteVer) > Norm(currentVer)
                ? Result(true, $"Update available: {tag} (current: v{CurrentVersionString}).")
                : Result(false, $"You are up to date (v{CurrentVersionString}).");
        }

        return Result(false, $"Latest release: {tag} (current: v{CurrentVersionString}).");
    }

    /// <summary>" (resets at 14:05)" from the X-RateLimit-Reset header (Unix seconds), or "" when it is missing.</summary>
    private static string RateLimitResetNote(HttpResponseMessage resp)
    {
        if (resp.Headers.TryGetValues("X-RateLimit-Reset", out var values) &&
            long.TryParse(values.FirstOrDefault(), out var unix))
            return $" (resets at {DateTimeOffset.FromUnixTimeSeconds(unix).ToLocalTime():HH:mm})";
        return "";
    }

    /// <summary>
    /// Windows: the win-x64 zip, or any zip (pre-v1.7.0 single-asset releases).
    /// Linux: the linux-x64 AppImage when running as one, else the linux-x64 tar.gz.
    /// </summary>
    private static JsonElement? FindAsset(JsonElement release)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        var linuxSuffix = AppImage != null ? "-linux-x64.AppImage" : "-linux-x64.tar.gz";
        JsonElement? anyZip = null;
        foreach (var asset in assets.EnumerateArray())
        {
            var name = Str(asset, "name") ?? "";
            if (!OperatingSystem.IsWindows())
            {
                if (name.EndsWith(linuxSuffix, StringComparison.OrdinalIgnoreCase) && Str(asset, "browser_download_url") != null) return asset;
                continue;
            }
            if (!name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) || Str(asset, "browser_download_url") == null) continue;
            if (name.Contains("win-x64", StringComparison.OrdinalIgnoreCase)) return asset;
            anyZip ??= asset;
        }
        return anyZip;
    }

    private static string? Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    /// <summary>Compares major.minor.build only (assembly versions carry a 4th part, tags don't).</summary>
    private static Version Norm(Version v) => new(v.Major, Math.Max(0, v.Minor), Math.Max(0, v.Build));

    /// <summary>
    /// Creates an isolated staging directory under <c>%TEMP%\AmericasLauncherUpdate</c> so concurrent
    /// or retried downloads never collide on a shared <c>update.download</c>, and sweeps older unlocked runs.
    /// </summary>
    internal static string CreateWorkDir(string? tempRoot = null)
    {
        var baseDir = Path.Combine(tempRoot ?? Path.GetTempPath(), "AmericasLauncherUpdate");
        Directory.CreateDirectory(baseDir);

        foreach (var file in Directory.EnumerateFiles(baseDir))
        {
            try { File.Delete(file); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
        foreach (var dir in Directory.EnumerateDirectories(baseDir))
        {
            try { Directory.Delete(dir, recursive: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }

        var work = Path.Combine(baseDir, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        return work;
    }

    /// <summary>Writes an update problem to %LocalAppData%\AmericasLauncher\update.log. Never throws.</summary>
    public static void LogProblem(string text)
    {
        try
        {
            Directory.CreateDirectory(Paths.Root);
            File.AppendAllText(Path.Combine(Paths.Root, "update.log"), $"[{DateTime.Now}] v{CurrentVersionString}: {text}{Environment.NewLine}");
        }
        catch { /* logging must never break the launcher */ }
    }

    /// <summary>
    /// Downloads the release zip, checks it (size, SHA-256), swaps the files in place and starts the new version.
    /// The caller shuts the launcher down when this returns. On any failure the old version stays as it was.
    /// </summary>
    /// <param name="beforeInstall">
    /// Awaited once the download is checked and unpacked, before any file of the install is touched. The caller waits
    /// in it until the launcher can be closed, because the launcher restarts right after the files are swapped.
    /// </param>
    public async Task DownloadAndApplyUpdateAsync(LauncherUpdateResult release, Action<string> onStatus,
        CancellationToken ct = default, Func<Task>? beforeInstall = null)
    {
        if (string.IsNullOrWhiteSpace(release.DownloadUrl))
            throw new InvalidOperationException("This release has no download yet.");

        var work = CreateWorkDir();
        var zip = Path.Combine(work, "update.download");

        onStatus("Downloading update...");
        using (var resp = await Http.GetAsync(release.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            resp.EnsureSuccessStatusCode();
            var total = resp.Content.Headers.ContentLength ?? release.AssetSize;
            await using var source = await resp.Content.ReadAsStreamAsync(ct);
            await using var file = File.Create(zip);
            var buffer = new byte[81920];
            long done = 0;
            var lastPercent = -1;
            int read;
            while ((read = await source.ReadAsync(buffer, ct)) > 0)
            {
                await file.WriteAsync(buffer.AsMemory(0, read), ct);
                done += read;
                var percent = total > 0 ? (int)(done * 100 / total) : -1;
                if (percent >= 0 && percent != lastPercent)
                {
                    lastPercent = percent;
                    onStatus($"Downloading update... {percent}%");
                }
            }
        }

        onStatus("Checking the download...");
        if (release.AssetSize > 0 && new FileInfo(zip).Length != release.AssetSize)
            throw new InvalidDataException("The download is incomplete.");
        if (release.Sha256 != null)
        {
            await using var file = File.OpenRead(zip);
            var hash = Convert.ToHexString(await SHA256.HashDataAsync(file, ct)).ToLowerInvariant();
            if (hash != release.Sha256) throw new InvalidDataException("The download does not match the release checksum.");
        }

        string restart;
        if (OperatingSystem.IsLinux() && AppImage is { } appImage)
        {
            onStatus("Installing update...");
            var next = appImage + ".new";
            File.Copy(zip, next, overwrite: true);
            File.SetUnixFileMode(next, (UnixFileMode)0b111_101_101);
            File.Move(next, appImage, overwrite: true);   // a rename: the running AppImage keeps its old file
            restart = appImage;
        }
        else
        {
            onStatus("Extracting update...");
            var staging = Path.Combine(work, "files");
            await Task.Run(async () =>
            {
                if (OperatingSystem.IsWindows()) ZipFile.ExtractToDirectory(zip, staging);
                else
                {
                    Directory.CreateDirectory(staging);
                    await using var gz = new GZipStream(File.OpenRead(zip), CompressionMode.Decompress);
                    await TarFile.ExtractToDirectoryAsync(gz, staging, overwriteFiles: true, ct);
                }
            }, ct);
            var newRoot = FindAppRoot(staging) ?? throw new InvalidDataException(
                $"{ExeName} was not found in the download. The wrong platform file may have been downloaded. Please update manually.");

            if (beforeInstall != null) await beforeInstall();

            onStatus("Installing update...");
            var installDir = InstallDir;
            await Task.Run(() => Apply(newRoot, installDir), ct);
            restart = Path.Combine(installDir, ExeName);
        }

        onStatus("Restarting launcher...");
        Process.Start(new ProcessStartInfo(restart, $"{WaitPidArg} {Environment.ProcessId}")
        {
            UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(restart)!,
        });

        try { Directory.Delete(work, recursive: true); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* %TEMP%, harmless */ }
    }

    /// <summary>The zip has the files at its root; tolerate one wrapping folder.</summary>
    private static string? FindAppRoot(string staging)
    {
        if (File.Exists(Path.Combine(staging, ExeName))) return staging;
        var dirs = Directory.GetDirectories(staging);
        return dirs.Length == 1 && File.Exists(Path.Combine(dirs[0], ExeName)) ? dirs[0] : null;
    }

    /// <summary>
    /// Copies the new files over the install folder. A file that exists (the running exe too) is renamed to
    /// *.update-old first; if any step fails, everything done so far is put back and the error is rethrown.
    /// </summary>
    private static void Apply(string newRoot, string installDir)
    {
        var sources = Directory.EnumerateFiles(newRoot, "*", SearchOption.AllDirectories).Where(source =>
        {
            var relative = Path.GetRelativePath(newRoot, source);
            return !relative.Equals(Paths.PortableMarker, StringComparison.OrdinalIgnoreCase)
                && !relative.StartsWith(Paths.PortableFolder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        }).ToList();

        var incomingList = Path.Combine(newRoot, "Data", "runners.json");
        if (File.Exists(incomingList))
        {
            if (ConfigService.ParseRunners(File.ReadAllText(incomingList)) == null)
                throw new InvalidDataException("The update contains an invalid runner list.");
            // The new exe compares its own embedded copy with .shipped at startup and backs up edits only
            // if the list changed. Swapping this file now would discard edits even on an unrelated update.
            if (File.Exists(Path.Combine(installDir, "Data", "runners.json")))
                sources.RemoveAll(p => p.Equals(incomingList, StringComparison.OrdinalIgnoreCase));
        }

        // Phase 1: copy every new file to "<target>.new" next to its target. The installed files are not touched here,
        // so a crash in this phase leaves a working install (only stray .new files, removed below on the next run).
        var staged = new List<string>();
        try
        {
            foreach (var source in sources)
            {
                var target = Path.Combine(installDir, Path.GetRelativePath(newRoot, source));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                var stage = target + StageSuffix;
                File.Copy(source, stage, overwrite: true);
                staged.Add(stage);
                if (new FileInfo(source).Length != new FileInfo(stage).Length)
                    throw new IOException($"The copy of {Path.GetFileName(source)} is incomplete.");
            }
        }
        catch
        {
            foreach (var stage in staged) TryDelete(stage);
            throw;
        }

        // Phase 2: swap them in. Each old file becomes *.update-old, so it can be put back if something fails.
        var done = new List<(string Target, string? Old)>();
        try
        {
            foreach (var source in sources)
            {
                var target = Path.Combine(installDir, Path.GetRelativePath(newRoot, source));
                string? old = null;
                if (File.Exists(target))
                {
                    old = target + OldSuffix;
                    if (File.Exists(old)) File.Delete(old);
                    File.Move(target, old);   // works for the running exe too
                }
                done.Add((target, old));
                File.Move(target + StageSuffix, target);
            }

        }
        catch
        {
            foreach (var stage in staged) TryDelete(stage);
            for (var i = done.Count - 1; i >= 0; i--)
            {
                var (target, old) = done[i];
                try
                {
                    if (File.Exists(target)) File.Delete(target);
                    if (old != null) File.Move(old, target);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            }
            throw;
        }

        // remembered so the next start deletes them (only these: the install folder may be a shared one)
        try
        {
            Directory.CreateDirectory(Paths.Root);
            File.AppendAllLines(CleanupListPath, done.Where(d => d.Old != null).Select(d => d.Old!));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* only leaves *.update-old files */ }
    }

    /// <summary>
    /// After a self-update: waits for the old process ("--wait-pid &lt;pid&gt;") to exit, so the settings it saves
    /// while closing are the ones this one loads, then deletes the *.update-old files it left (in the background).
    /// Never throws; a file still in use is tried again on the next start.
    /// </summary>
    public static void FinishUpdate(string[] args)
    {
        var i = Array.IndexOf(args, WaitPidArg);
        if (i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out var pid))
        {
            try
            {
                using var old = Process.GetProcessById(pid);
                old.WaitForExit(10000);
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException) { /* already gone */ }
        }
        if (!File.Exists(CleanupListPath)) return;

        _ = Task.Run(() =>
        {
            try
            {

                var left = new List<string>();
                foreach (var file in File.ReadAllLines(CleanupListPath).Where(l => l.EndsWith(OldSuffix, StringComparison.OrdinalIgnoreCase)).Distinct())
                {
                    // A portable launcher may now be on a different drive or next to a different installation.
                    if (!Path.IsPathFullyQualified(file) || !Path.GetFullPath(file).StartsWith(
                            Path.TrimEndingDirectorySeparator(InstallDir) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) continue;
                    try { if (File.Exists(file)) File.Delete(file); }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException) { left.Add(file); }
                }
                if (left.Count == 0) File.Delete(CleanupListPath);
                else File.WriteAllLines(CleanupListPath, left);
            }
            catch (Exception e) { LogProblem("update cleanup failed: " + e.Message); }
        });
    }
}
