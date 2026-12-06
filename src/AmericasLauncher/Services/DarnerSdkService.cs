// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;

namespace AmericasLauncher.Services;

/// <summary>
/// What "darner get-dlss" and "darner get-fsr" do, for Linux. darner.exe does both with an embedded Windows PowerShell
/// script, and Proton has no PowerShell, so under Proton they stop at once. This fetches the same files from the
/// same places into the same folders under the prefix's %LOCALAPPDATA%\darner, where darner.exe looks for them.
/// </summary>
public static class DarnerSdkService
{
    internal static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        c.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        return c;
    }

    private static string DarnerHome => Path.Combine(Paths.GameLocalAppData, "darner");

    // ---- get-dlss: NVIDIA Streamline with DLSS and DLSS frame generation ------------------------------------

    private const string StreamlineTag = "v2.14.16";

    /// <summary>
    /// The files the game loads, with the SHA-256 of NVIDIA's copies in the Streamline v2.14.16 release (each checked
    /// to carry NVIDIA's Authenticode signature). darner.exe checks the signature on Windows; here the hash stands in.
    /// </summary>
    internal static readonly (string Name, string Sha256)[] StreamlineDlls =
    [
        ("sl.interposer.dll", "b1d7395aebd7b9722841d64dcf7433680020b6a8e421f851c16d5ba0c2182edf"),
        ("sl.common.dll", "38eea3b4209afc455636ea372b5933d65fcc13becec6c84d101dcfc4d8648f75"),
        ("sl.dlss.dll", "18871eea87c90345da97d8109faa81ea7d5840e8d99b51b55b0e46cfa177f84e"),
        ("sl.dlss_g.dll", "3ed9538df724993bea8a050195a6a78b9c8c8a566d5b05ade477aab3c390e90f"),
        ("sl.reflex.dll", "443577e869352436ff7ec8f4d9c90418d3e95368436ce219261e0f4f07a38122"),
        ("sl.pcl.dll", "5698c38e722318681f215c9fe68e45b9bedd51378acc699d8eee26e961e57770"),
        ("nvngx_dlss.dll", "d00b5b0ab29c3ca101b70c3a5ecb3a01b7ef33766a3383a28a18623083e6123e"),
        ("nvngx_dlssg.dll", "8d59d49b36410dd6b62fef2503a5871d347415bd85d943fa0848563a95dd50c7"),
    ];

    /// <summary>Same as darner get-dlss: about 70 MB taken out of NVIDIA's Streamline release zip on GitHub.</summary>
    public static async Task<bool> GetDlssAsync(Action<string> log, CancellationToken ct)
    {
        var sl = Path.Combine(DarnerHome, "nvidia-sdk", "Streamline");
        var bin = Path.Combine(sl, "bin", "x64");
        log($"NVIDIA Streamline {StreamlineTag} with DLSS and frame generation, from github.com/NVIDIA-RTX/Streamline (about 70 MB):");
        if (await Task.Run(() => StreamlineDlls.All(d => HashMatches(Path.Combine(bin, d.Name), d.Sha256)), ct))
        {
            log($"  all there already: {bin}");
            return true;
        }

        var url = $"https://github.com/NVIDIA-RTX/Streamline/releases/download/{StreamlineTag}/streamline-sdk-{StreamlineTag}.zip";
        Directory.CreateDirectory(bin);
        // Only the wanted entries are read: the zip is 263 MB, they are about 70. ZipArchive reads synchronously.
        await using var remote = await HttpRangeStream.OpenAsync(Http, url, ct);
        await Task.Run(() =>
        {
            using var zip = new ZipArchive(remote, ZipArchiveMode.Read);
            foreach (var entry in zip.Entries)
            {
                var path = entry.FullName.Replace('\\', '/');
                if (path.Contains("/development/", StringComparison.OrdinalIgnoreCase)) continue;
                var name = Path.GetFileName(path);
                string? to = null;
                if (path.Contains("bin/x64/", StringComparison.OrdinalIgnoreCase) &&
                    (StreamlineDlls.Any(d => d.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) ||
                     (name.Contains("license", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))))
                    to = Path.Combine(bin, name);
                else if (name.Equals("license.txt", StringComparison.OrdinalIgnoreCase) && path.Count(c => c == '/') <= 1)
                    to = Path.Combine(sl, name);
                if (to == null) continue;

                ct.ThrowIfCancellationRequested();
                using (var src = entry.Open())
                using (var dst = File.Create(to + ".part"))
                    src.CopyTo(dst);
                File.Move(to + ".part", to, overwrite: true);
                log($"  {Path.GetRelativePath(sl, to)}  {entry.Length / 1048576.0:N1} MB");
            }
        }, ct);

        var bad = await Task.Run(() => StreamlineDlls.Where(d => !HashMatches(Path.Combine(bin, d.Name), d.Sha256)).Select(d => d.Name).ToList(), ct);
        foreach (var name in bad) TryDelete(Path.Combine(bin, name));
        if (bad.Count > 0)
        {
            log($"[!!] Not NVIDIA's {StreamlineTag} files, or missing (removed): {string.Join(", ", bad)}");
            return false;
        }
        log($"  licences: {Path.Combine(sl, "license.txt")} (Streamline) and the *.license.txt files in {bin} (DLSS, Reflex)");
        log("Done. They are used from the next start.");
        return true;
    }

    // ---- get-fsr: AMD FidelityFX (FSR 3 frame generation, FSR 4 upscaler) ------------------------------------

    private const string FidelityFxTag = "v2.4.0";

    /// <summary>The files the game loads, and the SHA-256 darner's own script checks them against.</summary>
    private static readonly (string Name, string Sha256)[] FidelityFxDlls =
    [
        ("amd_fidelityfx_loader_dx12.dll", "e2191d3c0828be45eb8affd4e3ec0378f2293adc345b772a7170edcf3b021ecb"),
        ("amd_fidelityfx_framegeneration_dx12.dll", "e6843252f58b0341a0d80f6a20bc0d840643ee95bc48c22cac08745344577bb6"),
        ("amd_fidelityfx_upscaler_dx12.dll", "aad4fccccb29084a655f9a4f9f613bd22c8c03fb4a0f8840148cc6543b4ccace"),
    ];

    /// <summary>Same as darner get-fsr: about 85 MB from AMD's FidelityFX SDK on GitHub, each file checked by SHA-256.</summary>
    public static async Task<bool> GetFsrAsync(Action<string> log, CancellationToken ct)
    {
        var bin = Path.Combine(DarnerHome, "amd-fidelityfx");
        var baseUrl = $"https://raw.githubusercontent.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK/{FidelityFxTag}/Kits/FidelityFX";
        log($"AMD FSR 3 frame generation and FSR 4 upscaler (FidelityFX SDK {FidelityFxTag}), from github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK (about 85 MB):");
        Directory.CreateDirectory(bin);
        foreach (var (name, sha) in FidelityFxDlls)
        {
            var to = Path.Combine(bin, name);
            if (await Task.Run(() => HashMatches(to, sha), ct)) { log($"  {name} already there"); continue; }
            await DownloadAsync($"{baseUrl}/signedbin/{name}", to + ".part", ct);
            if (!await Task.Run(() => HashMatches(to + ".part", sha), ct))
            {
                TryDelete(to + ".part");
                log($"[!!] {name} is not the file darner was tested with; not kept.");
                return false;
            }
            File.Move(to + ".part", to, overwrite: true);
            log($"  {name}  {new FileInfo(to).Length / 1048576.0:N1} MB");
        }
        try
        {
            var lic = Path.Combine(bin, "amd-fidelityfx-license.md");
            await DownloadAsync($"{baseUrl}/docs/license.md", lic + ".part", ct);
            File.Move(lic + ".part", lic, overwrite: true);
            log($"  licence: {lic}");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log($"  (AMD's licence text could not be fetched: {ex.Message})");
        }
        log("Done. They are used from the next start.");
        return true;
    }

    // ---- helpers ----------------------------------------------------------------------------------------------

    internal static async Task DownloadAsync(string url, string to, CancellationToken ct)
    {
        using var resp = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
        resp.EnsureSuccessStatusCode();
        await using var src = await resp.Content.ReadAsStreamAsync(ct);
        await using var dst = File.Create(to);
        await src.CopyToAsync(dst, ct);
    }

    internal static bool HashMatches(string path, string sha256)
    {
        if (!File.Exists(path)) return false;
        using var f = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(f)).ToLowerInvariant() == sha256;
    }

    internal static void TryDelete(string path)
    {
        try { File.Delete(path); } catch { /* best effort */ }
    }

    /// <summary>A read-only, seekable view of a file on a web server that serves byte ranges (enough for ZipArchive).</summary>
    internal sealed class HttpRangeStream : Stream
    {
        private const int Chunk = 1 << 20;
        private readonly HttpClient _http;
        private readonly Uri _uri;
        private readonly CancellationToken _ct;
        private long _pos;
        private byte[] _buf = [];
        private long _bufAt = -1;

        private HttpRangeStream(HttpClient http, Uri uri, long length, CancellationToken ct)
        {
            _http = http; _uri = uri; Length = length; _ct = ct;
        }

        public static async Task<HttpRangeStream> OpenAsync(HttpClient http, string url, CancellationToken ct)
        {
            using var head = await http.SendAsync(new HttpRequestMessage(HttpMethod.Head, url), ct);
            head.EnsureSuccessStatusCode();
            var real = head.RequestMessage?.RequestUri ?? new Uri(url);   // after GitHub's redirect
            var length = head.Content.Headers.ContentLength ?? throw new IOException("The server did not say how long the file is.");
            return new HttpRangeStream(http, real, length, ct);
        }

        public override long Length { get; }
        public override bool CanRead => true;
        public override bool CanSeek => true;
        public override bool CanWrite => false;
        public override long Position { get => _pos; set => _pos = value; }

        public override long Seek(long offset, SeekOrigin origin) => _pos = origin switch
        {
            SeekOrigin.Begin => offset,
            SeekOrigin.Current => _pos + offset,
            _ => Length + offset
        };

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (_pos >= Length || count == 0) return 0;
            if (_bufAt < 0 || _pos < _bufAt || _pos >= _bufAt + _buf.Length) Fill(_pos, Math.Max(count, Chunk));
            var n = (int)Math.Min(count, _bufAt + _buf.Length - _pos);
            Array.Copy(_buf, _pos - _bufAt, buffer, offset, n);
            _pos += n;
            return n;
        }

        private void Fill(long at, int want)
        {
            var last = Math.Min(Length - 1, at + want - 1);
            using var req = new HttpRequestMessage(HttpMethod.Get, _uri);
            req.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(at, last);
            using var resp = _http.Send(req, _ct);
            if (resp.StatusCode != System.Net.HttpStatusCode.PartialContent)
                throw new IOException("The server does not give parts of the file.");
            using var s = resp.Content.ReadAsStream(_ct);
            using var m = new MemoryStream();
            s.CopyTo(m);
            _buf = m.ToArray();
            _bufAt = at;
        }

        public override void Flush() { }
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
