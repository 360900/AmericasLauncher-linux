// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Linux: NVIDIA's Streamline (DLSS, frame generation) and AMD's FSR 3 files where Darner looks for them.
/// On Windows Darner fetches them itself with PowerShell, which Proton does not have.
/// Same versions and files as Darner's scripts/get-nvidia-sdks.ps1 and get-amd-fsr.ps1.
/// </summary>
public static class DarnerSdks
{
    private const string StreamlineTag = "v2.14.16";
    private static readonly string[] StreamlineDlls =
        { "sl.interposer.dll", "sl.common.dll", "sl.dlss.dll", "sl.dlss_g.dll", "sl.reflex.dll", "sl.pcl.dll", "nvngx_dlss.dll", "nvngx_dlssg.dll" };

    private const string FsrTag = "v2.4.0";
    private static readonly (string Name, string Sha256)[] FsrDlls =
    {
        ("amd_fidelityfx_loader_dx12.dll", "E2191D3C0828BE45EB8AFFD4E3EC0378F2293ADC345B772A7170EDCF3B021ECB"),
        ("amd_fidelityfx_framegeneration_dx12.dll", "E6843252F58B0341A0D80F6A20BC0D840643EE95BC48C22CAC08745344577BB6"),
    };

    private static string Home => Path.Combine(Paths.GameLocalAppData, "darner");
    private static string Streamline => Path.Combine(Home, "nvidia-sdk", "Streamline");
    private static string StreamlineBin => Path.Combine(Streamline, "bin", "x64");
    private static string StreamlineStamp => Path.Combine(StreamlineBin, "streamline-tag.txt");
    private static string Fsr => Path.Combine(Home, "amd-fidelityfx");

    private static bool _failed;   // tried once this session

    public static async Task EnsureAsync(Action<string> log, CancellationToken ct)
    {
        if (!OperatingSystem.IsLinux() || _failed) return;
        try
        {
            if (Proton.HasNvidia) await EnsureStreamlineAsync(log, ct);
            await EnsureFsrAsync(log, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _failed = true;
            log("[!!] Could not download the DLSS / FSR files, so the game runs without them: " + ex.Message);
        }
    }

    private static async Task EnsureStreamlineAsync(Action<string> log, CancellationToken ct)
    {
        if (StreamlineDlls.All(d => File.Exists(Path.Combine(StreamlineBin, d))) &&
            File.Exists(StreamlineStamp) && File.ReadAllText(StreamlineStamp).Trim() == StreamlineTag) return;
        log($"[..] Downloading NVIDIA Streamline {StreamlineTag} (DLSS and frame generation; about 260 MB, once)...");
        Directory.CreateDirectory(StreamlineBin);
        var zip = Path.Combine(Streamline, "streamline.zip.part");
        try
        {
            using var http = Tools.Http();
            await using (var src = await http.GetStreamAsync(
                $"https://github.com/NVIDIA-RTX/Streamline/releases/download/{StreamlineTag}/streamline-sdk-{StreamlineTag}.zip", ct))
            await using (var dst = File.Create(zip))
                await src.CopyToAsync(dst, ct);
            var got = new HashSet<string>();
            using (var archive = ZipFile.OpenRead(zip))
                foreach (var e in archive.Entries)
                {
                    var name = e.FullName.Replace('\\', '/');
                    if (name.EndsWith('/') || name.Contains("/development/")) continue;
                    string? to = null;
                    if (Regex.IsMatch(name, "(^|/)bin/x64/[^/]+$") &&
                        (StreamlineDlls.Contains(e.Name) || Regex.IsMatch(e.Name, @"license.*\.txt$", RegexOptions.IgnoreCase)))
                        to = Path.Combine(StreamlineBin, e.Name);
                    else if (Regex.IsMatch(name, @"^([^/]+/)?license\.txt$", RegexOptions.IgnoreCase))
                        to = Path.Combine(Streamline, "license.txt");
                    if (to == null) continue;
                    e.ExtractToFile(to, true);
                    got.Add(e.Name);
                }
            var lost = StreamlineDlls.Except(got).ToList();
            if (lost.Count > 0) throw new InvalidDataException("not in NVIDIA's archive: " + string.Join(", ", lost));
            File.WriteAllText(StreamlineStamp, StreamlineTag + "\n");
            log("[ok] DLSS files downloaded (NVIDIA's licences: " + Streamline + ").");
        }
        finally { File.Delete(zip); }
    }

    private static async Task EnsureFsrAsync(Action<string> log, CancellationToken ct)
    {
        static string Hash(string f) { using var s = File.OpenRead(f); return Convert.ToHexString(SHA256.HashData(s)); }
        var missing = FsrDlls.Where(d => !File.Exists(Path.Combine(Fsr, d.Name)) || Hash(Path.Combine(Fsr, d.Name)) != d.Sha256).ToList();
        if (missing.Count == 0) return;
        log($"[..] Downloading AMD FSR 3 frame generation (FidelityFX SDK {FsrTag}; about 30 MB, once)...");
        Directory.CreateDirectory(Fsr);
        var url = $"https://raw.githubusercontent.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/{FsrTag}/Kits/FidelityFX";
        using var http = Tools.Http();
        foreach (var (name, sha) in missing)
        {
            var to = Path.Combine(Fsr, name);
            var part = to + ".part";
            await using (var src = await http.GetStreamAsync($"{url}/signedbin/{name}", ct))
            await using (var dst = File.Create(part))
                await src.CopyToAsync(dst, ct);
            if (Hash(part) != sha)
            {
                File.Delete(part);
                throw new InvalidDataException($"{name} is not the file Darner was tested with");
            }
            File.Move(part, to, true);
        }
        try { await File.WriteAllTextAsync(Path.Combine(Fsr, "amd-fidelityfx-license.md"), await http.GetStringAsync($"{url}/docs/license.md", ct), ct); }
        catch (HttpRequestException) { }
        log("[ok] FSR 3 files downloaded (AMD's licence: " + Fsr + ").");
    }
}
