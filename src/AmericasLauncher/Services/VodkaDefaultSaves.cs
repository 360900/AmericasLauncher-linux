// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AmericasLauncher.Services;

internal static class VodkaDefaultSaves
{
    internal static string? RedirectedRoot(bool portable, string customRoot, string? option,
        string defaultRoot, Func<string?> previousRoot) =>
        !portable && string.IsNullOrWhiteSpace(customRoot) && option == null
            && !string.Equals(previousRoot(), defaultRoot, StringComparison.OrdinalIgnoreCase) ? defaultRoot : null;

    internal static bool ProtectsStorage(string path, string? previousRoot, string? redirectedRoot) =>
        RunnerCleanup.OverlapsPlayerCopy(path, new[] { previousRoot, redirectedRoot }.OfType<string>());

    internal static string? TitleFolder(string root, string gameExe)
    {
        if (!GamePaths.GameExeExists(gameExe)) return null;
        try
        {
            using var file = File.OpenRead(Path.Combine(Path.GetDirectoryName(gameExe)!, "MicrosoftGame.config"));
            const int limit = 1024 * 1024;
            if (file.Length > limit) return null;
            using var utf8 = new StreamReader(file, new UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: false);
            var text = utf8.ReadToEnd().TrimStart('\uFEFF').Replace("\r\n", "\n").Replace('\r', '\n');
            using var reader = XmlReader.Create(new StringReader(text),
                new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, MaxCharactersInDocument = limit });
            var document = XDocument.Load(reader, LoadOptions.SetLineInfo);
            var game = document.Root;
            if (game?.Name != "Game" || document.Declaration?.Encoding is { Length: > 0 } encoding &&
                !encoding.Equals("utf-8", StringComparison.OrdinalIgnoreCase)
                || document.DescendantNodes().OfType<XProcessingInstruction>().Any()
                || game.DescendantsAndSelf().Attributes().Any(a => a.Value.Contains('>'))) return null;
            var ids = game.Elements().Where(e => e.Name.LocalName == "TitleId").Take(2).ToArray();
            if (ids.Length != 1 || ids[0].Name != "TitleId") return null;

            // Vodka reads the raw text before the next '<', with limited entity
            // decoding. Validate the actual token, not the normalized XML value.
            var position = (IXmlLineInfo)ids[0];
            var offset = 0;
            for (var line = 1; line < position.LineNumber; line++) offset = text.IndexOf('\n', offset) + 1;
            offset += position.LinePosition - 2;
            if (offset < 0) return null;
            var token = Regex.Match(text[offset..], @"\A<TitleId>[ \t\n]*([0-9a-fA-F]{1,8})[ \t\n]*</TitleId>");
            return token.Success && uint.TryParse(token.Groups[1].Value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var id) && id != 0
                ? Path.Combine(root, id.ToString("X8", CultureInfo.InvariantCulture)) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or XmlException or ArgumentException)
        {
            return null;
        }
    }

    internal static bool CanWaitForSettings(string path)
    {
        try
        {
            File.GetAttributes(path);
            return CanWrite(path, directory: false);
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            // A first run can create the title folder too. Verify the chain
            // up to the first existing ancestor and recheck the created file.
            for (var parent = Path.GetDirectoryName(path); parent != null; parent = Path.GetDirectoryName(parent))
            {
                try { File.GetAttributes(parent); return CanWrite(parent, directory: true); }
                catch (Exception missing) when (missing is FileNotFoundException or DirectoryNotFoundException) { }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException) { return false; }
            }
            return false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    internal static bool CanPromoteBackup(string path)
    {
        if (!CanWrite(path, directory: true)) return false;
        FolderTransfer.Measure(path);
        return true;
    }

    // Reject links and source checkouts before a newly discovered location can be written.
    internal static bool CanWrite(string path, bool directory)
    {
        try
        {
            var attributes = File.GetAttributes(path);
            if ((attributes & FileAttributes.ReparsePoint) != 0 ||
                ((attributes & FileAttributes.Directory) != 0) != directory) return false;
            FolderTransfer.CheckPath(path);
            for (var dir = Path.GetDirectoryName(path); dir != null; dir = Path.GetDirectoryName(dir))
            {
                if ((File.GetAttributes(dir) & FileAttributes.Directory) == 0) return false;
                try
                {
                    if ((File.GetAttributes(Path.Combine(dir, ".larp-root")) & FileAttributes.Directory) == 0)
                        return false;
                }
                catch (FileNotFoundException) { }
                catch (DirectoryNotFoundException) { }
            }
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return false;
        }
    }
}
