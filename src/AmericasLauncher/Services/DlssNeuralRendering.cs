// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace AmericasLauncher.Services;

/// <summary>
/// DLSS 5 Neural Rendering (experimental, off by default in VODKA). The same pins as VODKA's own launcher
/// (launcher/src-tauri/src/runtimes.rs): one 745 MB archive, one DLL taken out of it.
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

    // RTX 50 series, including RTX PRO Blackwell. "RTX 5000 Ada" is an older card with the same model number.
    private static readonly Regex BlackwellName = new(@"\bRTX (PRO )?50\d{2}\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly HttpClient Http = CreateClient();
    private static readonly Lazy<bool> Blackwell = new(() => IsBlackwell(NvidiaGpuName()));

    /// <summary>True when this PC has an RTX 50 (Blackwell) NVIDIA card, which gets the signed build.</summary>
    public static bool IsBlackwellCard => Blackwell.Value;

    /// <summary>The one file this PC needs, relative to vodka.exe's folder.</summary>
    public static string RelativePath => Path.Combine(IsBlackwellCard ? SignedFolder : CompatFolder, Dll);

    /// <summary>True when <paramref name="relativePath"/> is the file this PC needs (the other variant does not count here).</summary>
    public static bool Applies(string relativePath) =>
        string.Equals(relativePath.Replace('/', '\\'), RelativePath, StringComparison.OrdinalIgnoreCase);

    internal static bool IsBlackwell(string gpuName) =>
        !string.IsNullOrWhiteSpace(gpuName) && BlackwellName.IsMatch(gpuName) &&
        !gpuName.Contains("Ada", StringComparison.OrdinalIgnoreCase);

    /// <summary>The name of the first NVIDIA display adapter in the registry, or "" when there is none.</summary>
    private static string NvidiaGpuName()
    {
        try
        {
            using var classKey = Registry.LocalMachine.OpenSubKey(
                @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
            if (classKey == null) return "";
            foreach (var sub in classKey.GetSubKeyNames())
            {
                if (!Regex.IsMatch(sub, @"^\d{4}$")) continue;
                using var adapter = classKey.OpenSubKey(sub);
                if (adapter?.GetValue("DriverDesc") is string desc && desc.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase))
                    return desc;
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException) { }
        return "";
    }

    /// <summary>
    /// Downloads the pinned archive, takes the one DLL this PC needs out of it and puts it into
    /// <paramref name="outputDir"/>. Nothing is replaced unless the DLL matches its pinned SHA-256.
    /// </summary>
    internal static async Task<bool> InstallAsync(string outputDir, Action<string> log, CancellationToken ct)
    {
        var signed = IsBlackwellCard;
        var (folder, member, sha) = signed
            ? (SignedFolder, SignedMember, SignedSha256)
            : (CompatFolder, CompatMember, CompatSha256);
        log(signed
            ? $"DLSS 5 Neural Rendering: RTX 50 detected, using the NVIDIA-signed build in {folder}\\."
            : $"DLSS 5 Neural Rendering: using the unsigned openNR build in {folder}\\ (RTX 20/30/40).");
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
            var entry = zip.GetEntry(member);
            if (entry == null)
            {
                log($"[!!] {member} is not in the archive. Nothing was installed.");
                return false;
            }
            if (entry.Length > MaxMemberBytes)
            {
                log($"[!!] {member} is larger than expected. Nothing was installed.");
                return false;
            }

            var dir = Path.Combine(outputDir, folder);
            Directory.CreateDirectory(dir);
            var staged = Path.Combine(dir, Dll + ".new");
            await using (var source = entry.Open())
            await using (var target = File.Create(staged))
                await source.CopyToAsync(target, ct);

            if (!string.Equals(Sha256(staged), sha, StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(staged);
                log($"[!!] {Dll} does not match its pinned SHA-256. The installed file was not changed.");
                return false;
            }

            File.Move(staged, Path.Combine(dir, Dll), overwrite: true);
            log($"[ok] {Path.Combine(folder, Dll)} installed.");
            return true;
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
