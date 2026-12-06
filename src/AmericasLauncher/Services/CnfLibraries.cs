// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;

namespace AmericasLauncher.Services;

/// <summary>
/// What CNF's configure.cmd (bin\libraries.ps1) fetches: DLSS, Streamline and FSR into bin\dlss, bin\streamline and
/// bin\fsr. configure.cmd is PowerShell, which Proton does not have, so on Linux the launcher does it. The same files
/// from the same places, each kept only if its SHA-256 is the expected one.
/// </summary>
public static class CnfLibraries
{
    private sealed record Set(string Name, string What, string? Base, string? Archive, (string File, string Sha256)[] Files);

    private static readonly Set[] Sets =
    [
        new("dlss", "NVIDIA DLSS 310.9.16 (upscaling on RTX cards)",
            "https://github.com/NVIDIA/DLSS/raw/9981c6350dc58c0ce21f024fd65e31e851c31689/lib/Windows_x86_64/rel", null,
            [("nvngx_dlss.dll", "d00b5b0ab29c3ca101b70c3a5ecb3a01b7ef33766a3383a28a18623083e6123e")]),
        // Streamline's files are only in its release zip: only these entries are read out of it (about 10 MB of 276).
        new("streamline", "NVIDIA Streamline 2.14.16 (DLSS frame generation on RTX 40 and 50 cards)", null,
            "https://github.com/NVIDIA-RTX/Streamline/releases/download/v2.14.16/streamline-sdk-v2.14.16.zip",
            DarnerSdkService.StreamlineDlls
                .Where(d => d.Name is "sl.interposer.dll" or "sl.common.dll" or "sl.dlss_g.dll" or "sl.reflex.dll" or "sl.pcl.dll" or "nvngx_dlssg.dll")
                .ToArray()),
        new("fsr", "AMD FidelityFX 2.4.0 (FSR upscaling and frame generation on any card)",
            "https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/raw/7539ae8b6568ad29ed78a753404351daf3b5cca7/Kits/FidelityFX/signedbin", null,
            [
                ("amd_fidelityfx_loader_dx12.dll", "e2191d3c0828be45eb8affd4e3ec0378f2293adc345b772a7170edcf3b021ecb"),
                ("amd_fidelityfx_upscaler_dx12.dll", "aad4fccccb29084a655f9a4f9f613bd22c8c03fb4a0f8840148cc6543b4ccace"),
                ("amd_fidelityfx_framegeneration_dx12.dll", "e6843252f58b0341a0d80f6a20bc0d840643ee95bc48c22cac08745344577bb6"),
            ]),
    ];

    private static List<(string File, string Sha256)> MissingFiles(string bin, Set s) =>
        s.Files.Where(f => !File.Exists(Path.Combine(bin, s.Name, f.File))).ToList();

    /// <summary>The sets with a file missing (as launch.ps1 checks: by name only).</summary>
    public static List<string> Missing(string bin) => Sets.Where(s => MissingFiles(bin, s).Count > 0).Select(s => s.Name).ToList();

    /// <summary>Downloads what is missing of each set. A set that fails is reported and left out; the game runs without it.</summary>
    public static async Task FetchMissingAsync(string bin, Action<string> log, CancellationToken ct)
    {
        foreach (var s in Sets)
        {
            var missing = MissingFiles(bin, s);
            if (missing.Count == 0) continue;
            var dir = Path.Combine(bin, s.Name);
            log($"{s.What} is not in bin\\{s.Name}: downloading it (as configure.cmd does)...");
            try
            {
                Directory.CreateDirectory(dir);
                if (s.Archive != null)
                {
                    await using var remote = await DarnerSdkService.HttpRangeStream.OpenAsync(DarnerSdkService.Http, s.Archive, ct);
                    await Task.Run(() =>
                    {
                        using var zip = new ZipArchive(remote, ZipArchiveMode.Read);
                        foreach (var (file, _) in missing)
                        {
                            ct.ThrowIfCancellationRequested();
                            var entry = zip.GetEntry("bin/x64/" + file) ?? throw new IOException($"the archive has no bin/x64/{file}");
                            using var src = entry.Open();
                            using var dst = File.Create(Path.Combine(dir, file + ".part"));
                            src.CopyTo(dst);
                        }
                    }, ct);
                }
                else
                {
                    foreach (var (file, _) in missing)
                        await DarnerSdkService.DownloadAsync($"{s.Base}/{file}", Path.Combine(dir, file + ".part"), ct);
                }
                foreach (var (file, sha) in missing)
                {
                    var part = Path.Combine(dir, file + ".part");
                    if (!await Task.Run(() => DarnerSdkService.HashMatches(part, sha), ct))
                    {
                        foreach (var (f, _) in missing) DarnerSdkService.TryDelete(Path.Combine(dir, f + ".part"));
                        throw new IOException($"{file} is not the file expected");
                    }
                }
                foreach (var (file, _) in missing)
                {
                    File.Move(Path.Combine(dir, file + ".part"), Path.Combine(dir, file), overwrite: true);
                    log($"  {file}");
                }
                log($"  in {dir}");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log($"  not downloaded: {ex.Message}. The game runs without it.");
            }
        }
    }
}
