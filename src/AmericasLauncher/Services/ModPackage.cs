// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Reflection.PortableExecutable;

namespace AmericasLauncher.Services;

internal static class ModPackage
{
    // Keep the validated file open until every chosen runner has been updated.
    private static FileStream ScratchFile() => new(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()),
        FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None, 81920,
        FileOptions.Asynchronous | FileOptions.DeleteOnClose);

    internal static async Task<FileStream> DownloadAsync(HttpClient client, string url, string? zipMember = null)
    {
        using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        var dll = ScratchFile();
        try
        {
            if (zipMember == null)
            {
                await DownloadTo(dll);
                await DownloadCheck.EnsureAsync(client, url, dll);
            }
            else
            {
                using var archive = ScratchFile();
                await DownloadTo(archive);
                await DownloadCheck.EnsureAsync(client, url, archive);
                using var zip = new ZipArchive(archive, ZipArchiveMode.Read);
                var entries = zip.Entries.Where(e => Path.GetFileName(e.FullName)
                    .Equals(zipMember, StringComparison.OrdinalIgnoreCase)).Take(2).ToArray();
                if (entries.Length == 0) throw new InvalidDataException(Localizer.T("The zip has no MFGUnlocker.dll."));
                if (entries.Length > 1) throw new InvalidDataException("The zip contains more than one " + zipMember + ".");
                using var input = entries[0].Open();
                VerifiedZip.CopyChecked(entries[0], input, dll, new byte[81920]);
            }
            CheckDll(dll);
            return dll;
        }
        catch
        {
            dll.Dispose();
            throw;
        }

        async Task DownloadTo(FileStream output)
        {
            await response.Content.CopyToAsync(output);
            if (response.Content.Headers.ContentLength is long length && output.Length != length)
                throw new InvalidDataException("The download was incomplete.");
            output.Position = 0;
        }
    }

    internal static void CheckDll(Stream dll, bool requireX64 = false)
    {
        // An HTTP success may be an HTML error page. Read headers only, never load downloaded code.
        dll.Position = 0;
        using var pe = new PEReader(dll, PEStreamOptions.LeaveOpen);
        var headers = pe.PEHeaders;
        if ((requireX64 && headers.CoffHeader.Machine != Machine.Amd64) || !headers.IsDll || headers.PEHeader == null || headers.SectionHeaders.Length == 0 ||
            headers.SectionHeaders.Any(s => s.PointerToRawData < 0 || s.SizeOfRawData < 0 ||
                (long)s.PointerToRawData + s.SizeOfRawData > dll.Length))
            throw new InvalidDataException("The download is not a complete DLL.");
    }

    private static string Target(string folder, string name)
    {
        if (!Path.IsPathFullyQualified(folder) || !Path.GetFileName(folder).Equals("mods", StringComparison.OrdinalIgnoreCase)
            || Path.GetFileName(name) != name)
            throw new IOException("Invalid mods folder or file name.");
        var file = new FileInfo(Path.Combine(folder, name));
        for (FileSystemInfo? part = file; part != null; part = part is DirectoryInfo dir ? dir.Parent : file.Directory)
            if (part.LinkTarget != null || (part.Exists && (part.Attributes & FileAttributes.ReparsePoint) != 0))
                throw new IOException("Cannot change a linked file or folder: " + part.FullName);
        return file.FullName;
    }

    internal static void Delete(string folder, string name) => File.Delete(Target(folder, name));

    internal static void Install(Stream dll, string folder, string name, string currentFolder)
    {
        if (!string.Equals(folder, currentFolder, StringComparison.OrdinalIgnoreCase))
            throw new IOException("The runner folder changed during the download. Try again.");
        var target = Target(folder, name);
        Directory.CreateDirectory(folder);
        // Only the final rename touches the installed file. A full disk or locked target
        // must leave the previous version usable, even on a different drive from TEMP.
        var stage = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".tmp");
        var created = false;
        try
        {
            using (var output = new FileStream(stage, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                created = true;
                dll.Position = 0;
                dll.CopyTo(output);
            }
            File.Move(stage, target, overwrite: true);
            created = false;
        }
        finally
        {
            if (created) File.Delete(stage);
        }
    }
}
