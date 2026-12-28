// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// PandaMart (github.com/Leering/PandaMart): a shop mod for VODKA's story mode. It goes into the mods folder beside
/// vodka.exe: phonemod-vX.Y.Z.dll, and from the full zip also a catalog folder and pandamart.ini. The first install takes
/// the full zip. Later updates only replace the DLL, because the catalog is the same. Only one phonemod DLL may be
/// enabled, so older copies are renamed to .off, which is how VODKA disables a native mod.
/// </summary>
public static class PandaMartService
{
    public const string RepoUrl = "https://github.com/Leering/PandaMart";
    private const string ApiList = "https://api.github.com/repos/Leering/PandaMart/releases?per_page=10";

    private static readonly Regex FullZipAsset = new(@"^PandaMart-v.+\.zip$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex DllAsset = new(@"^phonemod-v.+\.dll$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex HashLine = new(@"^\s*([0-9a-fA-F]{64})\s+\*?(.+?)\s*$", RegexOptions.CultureInvariant);

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient(new GitHubRateLimitHandler()) { Timeout = TimeSpan.FromMinutes(20) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        return client;
    }

    private static string LocalApp => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    /// <summary>Where the downloads are kept while they are checked and copied.</summary>
    public static string Root => Path.Combine(LocalApp, "AmericasLauncher", "pandamart");

    /// <summary>One asset of a release. <see cref="Sha256"/> is GitHub's digest for it, null when GitHub gave none.</summary>
    public sealed record Asset(string Name, string Url, string? Sha256);

    /// <summary>The newest stable release: its full zip and its DLL, each when the release has it.</summary>
    public sealed record Release(string Tag, Asset? FullZip, Asset? Dll);

    /// <summary>The asset has no SHA-256 digest from GitHub, so the download cannot be checked. The caller asks first.</summary>
    public sealed class UnverifiedReleaseException : Exception
    {
        public UnverifiedReleaseException() : base("This download has no SHA-256 digest, so it cannot be checked.") { }
    }

    /// <summary>The newest non-draft, non-prerelease release that has a PandaMart zip or DLL.</summary>
    public static async Task<Release> FetchLatestAsync(CancellationToken ct = default)
    {
        var json = await Http.GetStringAsync(ApiList, ct);
        using var doc = JsonDocument.Parse(json);
        foreach (var rel in doc.RootElement.EnumerateArray())
        {
            if (rel.GetProperty("draft").GetBoolean() || rel.GetProperty("prerelease").GetBoolean()) continue;
            var tag = rel.GetProperty("tag_name").GetString() ?? "";
            Asset? zip = null, dll = null;
            foreach (var asset in rel.GetProperty("assets").EnumerateArray())
            {
                var name = asset.GetProperty("name").GetString() ?? "";
                var url = asset.GetProperty("browser_download_url").GetString() ?? "";
                if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) continue;
                string? sha = null;
                if (asset.TryGetProperty("digest", out var digest) && digest.ValueKind == JsonValueKind.String)
                {
                    var d = digest.GetString() ?? "";
                    if (d.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)) sha = d["sha256:".Length..];
                }
                if (FullZipAsset.IsMatch(name)) zip = new Asset(name, url, sha);
                else if (DllAsset.IsMatch(name)) dll = new Asset(name, url, sha);
            }
            if (zip != null || dll != null) return new Release(tag, zip, dll);
        }
        throw new InvalidOperationException("No PandaMart release was found.");
    }

    /// <summary>The enabled phonemod DLL in a mods folder (a copy renamed to .off is disabled), or null.</summary>
    public static string? InstalledDll(string modsFolder)
    {
        if (!Directory.Exists(modsFolder)) return null;
        foreach (var file in Directory.EnumerateFiles(modsFolder, "phonemod-*.dll"))
        {
            var name = Path.GetFileName(file);
            if (!name.EndsWith(".off", StringComparison.OrdinalIgnoreCase)) return name;
        }
        return null;
    }

    /// <summary>True when the catalog folder (the photos) is in the mods folder.</summary>
    public static bool CatalogPresent(string modsFolder) => Directory.Exists(Path.Combine(modsFolder, "catalog"));

    /// <summary>
    /// The full install: the zip is downloaded and checked, then its mods folder is copied beside vodka.exe. An existing
    /// pandamart.ini is kept, so the player's settings stay. Older phonemod DLLs and .asi files are disabled.
    /// </summary>
    public static async Task InstallFullAsync(Release release, string vodkaFolder, bool allowUnverified, Action<string> log, CancellationToken ct = default)
    {
        var asset = release.FullZip ?? throw new InvalidOperationException("This release has no full zip.");
        RequireDigest(asset, allowUnverified);
        var stage = StageFolder(release.Tag, "full");
        try
        {
            log($"downloading {asset.Name}...");
            var zip = await DownloadAsync(asset, stage, ct);
            var pkg = Path.Combine(stage, "package");
            ZipFile.ExtractToDirectory(zip, pkg);
            File.Delete(zip);

            var mods = Path.Combine(pkg, "mods");
            if (!Directory.Exists(mods)) throw new InvalidOperationException("The zip has no mods folder.");
            VerifyAgainstSums(Path.Combine(pkg, "SHA256SUMS.txt"), pkg);

            var newDll = Directory.EnumerateFiles(mods, "phonemod-v*.dll").Select(f => Path.GetFileName(f)).FirstOrDefault()
                ?? throw new InvalidOperationException("The zip has no phonemod DLL.");
            var target = Path.Combine(vodkaFolder, "mods");
            Directory.CreateDirectory(target);

            foreach (var file in Directory.EnumerateFiles(mods, "*", SearchOption.AllDirectories))
            {
                var rel = Path.GetRelativePath(mods, file);
                var dest = Path.Combine(target, rel);
                if (rel.Equals("pandamart.ini", StringComparison.OrdinalIgnoreCase) && File.Exists(dest)) continue;
                Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
                File.Copy(file, dest, true);
            }
            DisableOtherDlls(target, newDll);
            log($"installed {release.Tag} into {target}.");
        }
        finally
        {
            DeleteStage(stage);
        }
    }

    /// <summary>
    /// The update: only the DLL is downloaded and copied into mods. The catalog and pandamart.ini are left as they are.
    /// Older phonemod DLLs and .asi files are disabled.
    /// </summary>
    public static async Task InstallDllAsync(Release release, string vodkaFolder, bool allowUnverified, Action<string> log, CancellationToken ct = default)
    {
        var asset = release.Dll ?? throw new InvalidOperationException("This release has no DLL.");
        RequireDigest(asset, allowUnverified);
        var stage = StageFolder(release.Tag, "dll");
        try
        {
            log($"downloading {asset.Name}...");
            var file = await DownloadAsync(asset, stage, ct);
            var target = Path.Combine(vodkaFolder, "mods");
            Directory.CreateDirectory(target);
            File.Copy(file, Path.Combine(target, asset.Name), true);
            DisableOtherDlls(target, asset.Name);
            log($"installed {asset.Name} into {target}.");
        }
        finally
        {
            DeleteStage(stage);
        }
    }

    /// <summary>
    /// PandaMart v8 is a VISE plugin. Its plugins folder goes into the folder that holds vise_core.dll.
    /// True when phonemod.asi is in that runner's plugins folder.
    /// </summary>
    public static bool InstalledInVise(string viseDir) => File.Exists(Path.Combine(viseDir, "plugins", "phonemod.asi"));

    /// <summary>
    /// The VISE install: the full zip is downloaded and checked, its plugins folder is merged into the plugins folder
    /// beside vise_core.dll. An existing pandamart.ini is kept, so the player's settings stay.
    /// </summary>
    public static async Task InstallToViseAsync(Release release, string viseDir, bool allowUnverified, Action<string> log, CancellationToken ct = default)
    {
        var asset = release.FullZip ?? throw new InvalidOperationException("This release has no full zip.");
        RequireDigest(asset, allowUnverified);
        var stage = StageFolder(release.Tag, "vise");
        try
        {
            log($"downloading {asset.Name}...");
            var zip = await DownloadAsync(asset, stage, ct);
            var pkg = Path.Combine(stage, "package");
            ZipFile.ExtractToDirectory(zip, pkg);
            File.Delete(zip);

            var plugins = FindPluginsFolder(pkg) ?? throw new InvalidOperationException("The zip has no plugins folder.");
            var root = Path.GetDirectoryName(plugins)!;
            var sums = Path.Combine(root, "SHA256SUMS.txt");
            if (File.Exists(sums)) VerifyAgainstSums(sums, root);

            var target = Path.Combine(viseDir, "plugins");
            Directory.CreateDirectory(target);
            foreach (var file in Directory.EnumerateFiles(plugins, "*", SearchOption.AllDirectories))
            {
                var rel = Path.GetRelativePath(plugins, file);
                var dest = Path.Combine(target, rel);
                if (rel.Equals("pandamart.ini", StringComparison.OrdinalIgnoreCase) && File.Exists(dest)) continue;
                Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
                File.Copy(file, dest, true);
            }
            log($"installed {release.Tag} into {target}.");
        }
        finally
        {
            DeleteStage(stage);
        }
    }

    private static string? FindPluginsFolder(string pkg)
    {
        if (Directory.Exists(Path.Combine(pkg, "plugins"))) return Path.Combine(pkg, "plugins");
        foreach (var dir in Directory.EnumerateDirectories(pkg))
            if (Directory.Exists(Path.Combine(dir, "plugins"))) return Path.Combine(dir, "plugins");
        return null;
    }

    /// <summary>Removes the PandaMart files from a VISE plugins folder. pandamart.ini (the settings) is kept.</summary>
    public static void DeleteFromVise(string viseDir)
    {
        var plugins = Path.Combine(viseDir, "plugins");
        if (!Directory.Exists(plugins)) return;
        foreach (var file in Directory.EnumerateFiles(plugins, "phonemod*"))
        {
            var name = Path.GetFileName(file);
            if (name.Contains(".dll", StringComparison.OrdinalIgnoreCase) || name.Contains(".asi", StringComparison.OrdinalIgnoreCase))
                File.Delete(file);
        }
        var catalog = Path.Combine(plugins, "catalog");
        if (Directory.Exists(catalog)) Directory.Delete(catalog, true);
    }

    /// <summary>
    /// Removes the PandaMart DLLs (enabled or disabled) and the catalog from the mods folder. pandamart.ini (the settings)
    /// and phonemod-saves (in VODKA's data folder) are kept.
    /// </summary>
    public static void Delete(string vodkaFolder)
    {
        var mods = Path.Combine(vodkaFolder, "mods");
        if (Directory.Exists(mods))
        {
            foreach (var file in Directory.EnumerateFiles(mods, "phonemod*"))
            {
                var name = Path.GetFileName(file);
                if (name.Contains(".dll", StringComparison.OrdinalIgnoreCase) || name.Contains(".asi", StringComparison.OrdinalIgnoreCase))
                    File.Delete(file);
            }
        }
        var catalog = Path.Combine(mods, "catalog");
        if (Directory.Exists(catalog)) Directory.Delete(catalog, true);
    }

    /// <summary>Disables every phonemod DLL and .asi file in the mods folder except <paramref name="keep"/>, by renaming it to .off.</summary>
    private static void DisableOtherDlls(string mods, string keep)
    {
        foreach (var file in Directory.EnumerateFiles(mods, "phonemod*").ToList())
        {
            var name = Path.GetFileName(file);
            if (name.Equals(keep, StringComparison.OrdinalIgnoreCase)) continue;
            if (!(name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".asi", StringComparison.OrdinalIgnoreCase))) continue;
            File.Move(file, file + ".off", true);
        }
    }

    private static void RequireDigest(Asset asset, bool allowUnverified)
    {
        if (asset.Sha256 == null && !allowUnverified) throw new UnverifiedReleaseException();
    }

    private static string StageFolder(string tag, string kind)
    {
        var safe = string.Concat(tag.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
        var dir = Path.Combine(Root, safe, kind);
        if (Directory.Exists(dir)) Directory.Delete(dir, true);
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static void DeleteStage(string stage)
    {
        try { if (Directory.Exists(stage)) Directory.Delete(stage, true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private static async Task<string> DownloadAsync(Asset asset, string dir, CancellationToken ct)
    {
        var path = Path.Combine(dir, asset.Name);
        using (var resp = await Http.GetAsync(asset.Url, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            resp.EnsureSuccessStatusCode();
            await using var fs = File.Create(path);
            await resp.Content.CopyToAsync(fs, ct);
        }
        if (asset.Sha256 != null)
        {
            string actual;
            using (var fs = File.OpenRead(path)) actual = Convert.ToHexString(SHA256.HashData(fs));
            if (!string.Equals(actual, asset.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(path);
                throw new InvalidOperationException($"{asset.Name} does not match its SHA-256. The download was not used.");
            }
        }
        return path;
    }

    /// <summary>Checks every file of the zip's mods folder against the zip's own SHA256SUMS.txt.</summary>
    private static void VerifyAgainstSums(string sumsPath, string pkg)
    {
        if (!File.Exists(sumsPath)) throw new InvalidOperationException("The zip has no SHA256SUMS.txt.");
        foreach (var line in File.ReadAllLines(sumsPath))
        {
            var m = HashLine.Match(line);
            if (!m.Success) continue;
            var rel = m.Groups[2].Value.Replace('/', '\\');
            if (!rel.StartsWith("mods\\", StringComparison.OrdinalIgnoreCase)) continue;
            var file = Path.Combine(pkg, rel);
            if (!File.Exists(file)) throw new InvalidOperationException($"{rel} is missing from the zip.");
            string actual;
            using (var fs = File.OpenRead(file)) actual = Convert.ToHexString(SHA256.HashData(fs));
            if (!string.Equals(actual, m.Groups[1].Value, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"{rel} does not match the zip's SHA-256 list.");
        }
    }
}
