// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Net.Http;
using System.Reflection.PortableExecutable;

namespace AmericasLauncher.Services;

/// <summary>Install a single Windows runner in a folder shared with the player's game.</summary>
internal static class RunnerExecutable
{
    internal static async Task InstallAsync(HttpClient client, string url, string target, Func<bool> current,
        Action remember, Action<long, long?>? progress = null, CancellationToken token = default, Func<Stream, Task>? verify = null)
    {
        // The selected folder and game executable can change while an HTTP request is pending.
        (long Length, DateTime Modified)? CheckTarget()
        {
            if (!Path.IsPathFullyQualified(target) || !current())
                throw new IOException("Check the runner folder and the selected game executable before installing.");
            var file = new FileInfo(target);
            for (var parent = file.Directory; parent != null; parent = parent.Parent)
                if (!parent.Exists || (parent.Attributes & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Choose a runner folder that exists and is not a link.");
            if (Directory.Exists(target) || file.LinkTarget != null ||
                (file.Exists && (file.Attributes & FileAttributes.ReparsePoint) != 0))
                throw new IOException("Cannot replace a folder or a linked file.");
            return file.Exists ? (file.Length, file.LastWriteTimeUtc) : null;
        }

        var previous = CheckTarget();
        // ResponseHeadersRead stops HttpClient's timeout when headers arrive. Bound the body too.
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(client.Timeout);
        token = timeout.Token;
        var part = target + "." + Guid.NewGuid().ToString("N") + ".part";
        var backup = part + ".old";
        bool owned = false;
        try
        {
            using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token);
            response.EnsureSuccessStatusCode();
            var length = response.Content.Headers.ContentLength;
            await using (var source = await response.Content.ReadAsStreamAsync(token))
            {
                CheckTarget();
                await using var copy = new FileStream(part, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None,
                    81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
                owned = true;
                var buffer = new byte[81920];
                int count;
                while ((count = await source.ReadAsync(buffer, token)) != 0)
                {
                    if (length.HasValue && copy.Position + count > length.Value)
                        throw new InvalidDataException("The download exceeded the expected size.");
                    await copy.WriteAsync(buffer.AsMemory(0, count), token);
                    progress?.Invoke(copy.Position, length);
                }
                if (copy.Position == 0 || (length.HasValue && copy.Position != length.Value))
                    throw new InvalidDataException("The download is incomplete.");
                copy.Position = 0;
                CheckExecutable(copy);
                if (verify != null)
                {
                    timeout.CancelAfter(Timeout.InfiniteTimeSpan);   // the player may be reading a question
                    await verify(copy);
                }
            }

            token.ThrowIfCancellationRequested();
            if (previous != CheckTarget()) throw new IOException("The installed file changed. Try again.");
            // Keep the previous executable until its replacement and the version in settings agree.
            if (previous != null) File.Replace(part, target, backup);
            else File.Move(part, target);
            owned = false;
            try { remember(); }
            catch (Exception saveError)
            {
                try
                {
                    if (previous != null) File.Move(backup, target, overwrite: true);
                    else File.Delete(target);
                }
                catch (Exception restoreError) when (restoreError is IOException or UnauthorizedAccessException)
                {
                    throw new IOException("Could not undo the update. Check " + (previous != null ? backup : target),
                        new AggregateException(saveError, restoreError));
                }
                throw;
            }
            if (previous != null) TryDelete(backup);
        }
        finally
        {
            if (owned) TryDelete(part);
        }
    }

    // Reject HTML error pages and files truncated inside a section, even on chunked transfers.
    // This is a file format check, not proof of the publisher's identity.
    private static void CheckExecutable(Stream file)
    {
        try
        {
            using var reader = new PEReader(file, PEStreamOptions.LeaveOpen);
            var headers = reader.PEHeaders;
            if (headers.IsExe && headers.PEHeader is { } image && image.SizeOfHeaders > 0 &&
                image.SizeOfHeaders <= file.Length && headers.SectionHeaders.Length > 0 &&
                headers.SectionHeaders.All(section => section.PointerToRawData >= 0 && section.SizeOfRawData >= 0 &&
                    (long)section.PointerToRawData + section.SizeOfRawData <= file.Length)) return;
        }
        catch (BadImageFormatException) { }
        throw new InvalidDataException("The download is not a complete Windows executable.");
    }

    private static void TryDelete(string path)
    {
        try { File.Delete(path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}
