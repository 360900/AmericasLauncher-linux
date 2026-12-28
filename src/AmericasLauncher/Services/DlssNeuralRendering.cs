// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
#if !AVALONIA
using Microsoft.Win32;
#endif

namespace AmericasLauncher.Services;

/// <summary>
/// DLSS 5 Neural Rendering (experimental, off by default in VODKA). The same pins as VODKA's own launcher
/// (launcher/src-tauri/src/runtimes.rs): one 745 MB archive, up to two DLLs on mixed systems.
///  - RTX 50 (Blackwell): the NVIDIA-signed nvngx_dlssnr.dll, in dlss\.
///  - RTX 20/30/40: the unsigned openNR build, in dlss-nr-compat\. It must never be on NGX's search path (dlss\).
/// </summary>
internal static class DlssNeuralRendering
{
    public const string Key = "DLSSNR";

    private const string ArchiveUrl =
        "https://github.com/ShyVortex/dlss-unlocked/releases/download/NR-v0.10.11/dlss-unlocked-standalone-NR-v0.10.11.zip";
    private const string ArchiveSha256 = "CCDAEED76F8A1CF4247909B11635B79AA23A727012A7BAF867C8B4796F7488E4";
    private const long MaxMemberBytes = 276_162_560;

    private const string Dll = "nvngx_dlssnr.dll";
    private const string SignedFolder = "dlss";
    private const string SignedMember = "OptiScaler/streamline/nvngx_dlssnr.dll";
    private const string SignedSha256 = "2BC19BC09A7B89DD44F73E2AC0108FCC586E2154BDD0830F242F4F040E28789F";
    private const string CompatFolder = "dlss-nr-compat";
    private const string CompatMember = "nvngx_dlssnr.dll";
    private const string CompatSha256 = "CDFA6C1EC784867182164C7836F324F087B5C9F374D0C9FE46F54999FEABF3ED";

    internal sealed record Build(string Folder, string Member, string Sha256)
    {
        public string RelativePath => Path.Combine(Folder, Dll);
    }

    private static readonly Build Signed = new(SignedFolder, SignedMember, SignedSha256);
    private static readonly Build Compat = new(CompatFolder, CompatMember, CompatSha256);
    private static readonly Lazy<Build[]> Required = new(() => BuildsFor(NvidiaGpuNames()));
    private static readonly HttpClient Http = CreateClient();

    // A workstation's model number alone is ambiguous (e.g. RTX 5000 Ada vs RTX PRO 5000 Blackwell).
    private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
    private static readonly Regex BlackwellName = new(
        @"\bRTX\s+(?:50[1-9]\d(?:Ti|D)?|PRO\s+(?:5000|\d{3,4}\s+Blackwell))\b", Options);
    private static readonly Regex OlderRtxName = new(
        @"\bRTX\s+(?:[234]0[1-9]\d(?:Ti|D)?|A\d{3,4}|\d{4}(?:\s+SFF)?\s+Ada)\b", Options);

    // The runner selects the adapter at launch. Registry order must not decide which builds are available.
    internal static Build[] BuildsFor(IEnumerable<string> names)
    {
        bool signed = false, compat = false;
        foreach (var name in names)
        {
            if (BlackwellName.IsMatch(name)) signed = true;
            else if (OlderRtxName.IsMatch(name)) compat = true;
        }
        if (!signed) return [Compat]; // Keep the previous fallback when detection is unavailable.
        return compat ? [Signed, Compat] : [Signed];
    }

    /// <summary>The build is one this PC needs: its path in Vodka's layout or in LMB's bin folder (LmbPathOf).</summary>
    public static bool Applies(string relativePath) =>
        Required.Value.Any(b => SamePath(relativePath, b.RelativePath) || SamePath(relativePath, LmbRelativePath(b)));

    /// <summary>
    /// Where a build's file goes in Larp More Better's bin folder, from its path in Vodka's layout (runtimes.json).
    /// LMB keeps both builds under dlssnr\, as InstallForLmbAsync puts them. Any other path is returned as it is.
    /// </summary>
    public static string LmbPathOf(string relativePath) =>
        new[] { Signed, Compat }.FirstOrDefault(b => SamePath(relativePath, b.RelativePath)) is { } build
            ? LmbRelativePath(build) : relativePath;

    private static bool SamePath(string a, string b) =>
        string.Equals(a.Replace('/', '\\'), b.Replace('/', '\\'), StringComparison.OrdinalIgnoreCase);

    public static bool Installed(string dir) =>
        Required.Value.All(b => File.Exists(Path.Combine(dir, b.RelativePath)));

    private static List<string> NvidiaGpuNames()
    {
        var names = new List<string>();
#if AVALONIA
        try
        {
            const string gpusDir = "/proc/driver/nvidia/gpus";
            if (!Directory.Exists(gpusDir)) return names;
            foreach (var gpuDir in Directory.EnumerateDirectories(gpusDir))
            {
                var info = Path.Combine(gpuDir, "information");
                if (!File.Exists(info)) continue;
                foreach (var line in File.ReadLines(info))
                {
                    if (line.StartsWith("Model:", StringComparison.OrdinalIgnoreCase))
                    {
                        var model = line["Model:".Length..].Trim();
                        if (model.Length > 0) names.Add(model);
                    }
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
#else
        try
        {
            using var classKey = Registry.LocalMachine.OpenSubKey(
                @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
            if (classKey == null) return names;
            foreach (var sub in classKey.GetSubKeyNames())
            {
                if (!Regex.IsMatch(sub, @"^\d{4}$")) continue;
                try
                {
                    using var adapter = classKey.OpenSubKey(sub);
                    if (adapter?.GetValue("DriverDesc") is string desc && desc.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase))
                        names.Add(desc);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException) { }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException) { }
#endif
        return names;
    }

    /// <summary>LMB keeps its models in bin\dlssnr\standard (RTX 50) and bin\dlssnr\fp16 (RTX 20/30/40), where its launcher looks.</summary>
    private static string LmbRelativePath(Build build) => Path.Combine("dlssnr", build == Signed ? "standard" : "fp16", Dll);

    public static bool InstalledForLmb(string binDir) =>
        Required.Value.All(b => File.Exists(Path.Combine(binDir, LmbRelativePath(b))));

    internal static Task<bool> InstallForLmbAsync(string binDir, Action<string> log, CancellationToken ct) =>
        InstallAsync(binDir, log, ct, LmbRelativePath);

    /// <summary>Download once, then verify every required DLL before replacing any installed file.</summary>
    internal static async Task<bool> InstallAsync(string outputDir, Action<string> log, CancellationToken ct,
        Func<Build, string>? destinationOf = null)
    {
        foreach (var build in Required.Value)
            log(build == Signed
                ? $"DLSS 5 Neural Rendering: Blackwell detected, using the NVIDIA-signed build in {build.Folder}\\."
                : $"DLSS 5 Neural Rendering: using the unsigned openNR build in {build.Folder}\\ (RTX 20/30/40).");
        log("Downloading the archive (about 745 MB) from github.com/ShyVortex/dlss-unlocked...");

        var temp = Path.Combine(Path.GetTempPath(), "AmericasLauncher-nr-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(temp);
            var archive = Path.Combine(temp, "nr.zip");
            using (var response = await Http.GetAsync(ArchiveUrl, HttpCompletionOption.ResponseHeadersRead, ct))
            {
                response.EnsureSuccessStatusCode();
                await using var source = await response.Content.ReadAsStreamAsync(ct);
                await using var target = File.Create(archive);
                await source.CopyToAsync(target, ct);
            }

            if (!string.Equals(Sha256(archive), ArchiveSha256, StringComparison.OrdinalIgnoreCase))
            {
                log("[!!] The archive does not match its pinned SHA-256. Nothing was installed.");
                return false;
            }

            using var zip = ZipFile.OpenRead(archive);
            return await InstallBuildsAsync(zip, Required.Value, outputDir, log, ct, destinationOf);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or InvalidDataException
                                   or UnauthorizedAccessException or OperationCanceledException)
        {
            log("[!!] DLSS 5 Neural Rendering was not installed: " + ex.Message);
            return false;
        }
        finally
        {
            try { Directory.Delete(temp, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    internal static async Task<bool> InstallBuildsAsync(ZipArchive zip, Build[] builds, string outputDir,
        Action<string> log, CancellationToken ct, Func<Build, string>? destinationOf = null)
    {
        var staging = Path.Combine(outputDir, ".dlssnr-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(staging);
            foreach (var build in builds)
            {
                var entry = zip.GetEntry(build.Member);
                if (entry == null || entry.Length > MaxMemberBytes)
                {
                    log($"[!!] {build.Member} is missing or larger than expected. Nothing was installed.");
                    return false;
                }
                var staged = Path.Combine(staging, build.Folder);
                await using (var source = entry.Open())
                await using (var target = File.Create(staged))
                    await source.CopyToAsync(target, ct);

                if (!string.Equals(Sha256(staged), build.Sha256, StringComparison.OrdinalIgnoreCase))
                {
                    log($"[!!] {build.Member} does not match its pinned SHA-256. Nothing was installed.");
                    return false;
                }
            }

            ct.ThrowIfCancellationRequested();
            foreach (var build in builds)
            {
                var relative = destinationOf?.Invoke(build) ?? build.RelativePath;
                var destination = Path.Combine(outputDir, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.Move(Path.Combine(staging, build.Folder), destination, overwrite: true);
                log($"[ok] {relative} installed.");
            }
            return true;
        }
        finally
        {
            try { Directory.Delete(staging, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        return client;
    }

    private static string Sha256(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }
}
