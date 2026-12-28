// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;

namespace AmericasLauncher.Services;

/// <summary>
/// Downloads a release file and unpacks a release zip into its folder. Used by the runners that install from a
/// release: FoxHound, ReVIctory and Custom Runners whose GitHub repository publishes releases.
/// </summary>
public static class ReleaseDownload
{
    /// <summary>
    /// Downloads <paramref name="url"/> to <paramref name="file"/>. The bytes go to file.part first, which is moved to
    /// <paramref name="file"/> only once the download is complete. <paramref name="progress"/> gets the bytes read so
    /// far and the total (null when the server does not say it).
    /// </summary>
    public static async Task DownloadAsync(HttpClient http, string url, string file,
        Action<long, long?>? progress = null, CancellationToken ct = default)
    {
        // A connection the server or a network device cuts off ("unexpected EOF or 0 bytes from the transport stream")
        // is tried again from the start, up to three times. Errors that a retry cannot change are thrown at once.
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await DownloadOnceAsync(http, url, file, progress, ct);
                return;
            }
            catch (Exception ex) when (attempt < 3 && ex is IOException or HttpRequestException && !ct.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(2 * attempt), ct);
            }
        }
    }

    private static async Task DownloadOnceAsync(HttpClient http, string url, string file,
        Action<long, long?>? progress, CancellationToken ct)
    {
        var part = file + ".part";
        try
        {
            using (var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct))
            {
                resp.EnsureSuccessStatusCode();
                var total = resp.Content.Headers.ContentLength;
                await using var input = await resp.Content.ReadAsStreamAsync(ct);
                await using var output = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None);
                if (progress == null)
                {
                    await input.CopyToAsync(output, ct);
                }
                else
                {
                    var buffer = new byte[1 << 16];
                    long read = 0;
                    int n;
                    while ((n = await input.ReadAsync(buffer, ct)) > 0)
                    {
                        await output.WriteAsync(buffer.AsMemory(0, n), ct);
                        read += n;
                        progress(read, total);
                    }
                }
            }
            if (File.Exists(file)) File.Delete(file);
            File.Move(part, file);
        }
        finally
        {
            try { if (File.Exists(part)) File.Delete(part); } catch (IOException) { }
        }
    }

    /// <summary>
    /// Unpacks <paramref name="zip"/> beside <paramref name="root"/> and then puts it in place of <paramref name="root"/>,
    /// so the old copy is only replaced by a complete new one. A zip that wraps everything in one folder is unpacked
    /// one level down: <paramref name="isRoot"/> says whether a folder is the one that holds the program, and the
    /// first sub-folder for which it is true is used when the zip's top is not. <paramref name="keepFromOld"/> names
    /// the entries at the top of the old folder that move into the new one when the zip has none of that name
    /// (settings, caches, saves the program wrote there). If anything fails they are moved back first.
    /// </summary>
    public static void UnpackInto(string zip, string root, Func<string, bool> isRoot, string notFound,
        Func<string, bool>? keepFromOld = null)
    {
        // A new name every time: a folder left by a failed restore is never cleared by the next install.
        var staging = root + ".new." + Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(staging);
        var carried = new List<string>();
        try
        {
            ZipFile.ExtractToDirectory(zip, staging, overwriteFiles: true);

            if (!isRoot(staging))
            {
                var inner = Directory.GetDirectories(staging).FirstOrDefault(isRoot)
                            ?? throw new InvalidOperationException(notFound);
                foreach (var entry in Directory.GetFileSystemEntries(inner))
                    Directory.Move(entry, Path.Combine(staging, Path.GetFileName(entry)));
                Directory.Delete(inner);
            }

            if (keepFromOld != null) KeepFromOld(root, staging, keepFromOld, carried);
            FolderSwap.Replace(staging, root, ".old", keepAside: false);
        }
        catch (Exception error)
        {
            try
            {
                foreach (var name in carried)
                    Directory.Move(Path.Combine(staging, name), Path.Combine(root, name));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new IOException("The release was not installed and some of your files could not be put back. " +
                                      "They are in " + staging, new AggregateException(error, ex));
            }
            try { if (Directory.Exists(staging)) RunnerService.DeleteDirectorySafe(staging); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* only the new download is left */ }
            throw;
        }
    }

    /// <summary>
    /// Moves the top-level entries of <paramref name="oldRoot"/> that the new copy lacks into it, adding each name to
    /// <paramref name="moved"/> as it goes. Directory.Move moves files as well as folders.
    /// </summary>
    private static void KeepFromOld(string oldRoot, string newRoot, Func<string, bool> keep, List<string> moved)
    {
        if (!Directory.Exists(oldRoot)) return;
        foreach (var entry in Directory.GetFileSystemEntries(oldRoot))
        {
            var name = Path.GetFileName(entry);
            var target = Path.Combine(newRoot, name);
            if (!keep(name) || File.Exists(target) || Directory.Exists(target)) continue;
            Directory.Move(entry, target);
            moved.Add(name);
        }
    }
}
