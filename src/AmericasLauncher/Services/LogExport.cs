// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

internal static partial class LogExport
{
    // Imported reports and runner output may contain other Windows profiles too.
    [GeneratedRegex(@"[a-z]:[\\/]+Users[\\/]+[^\\/\r\n""<>]+([\\/]+|$|[""<>])",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Multiline | RegexOptions.NonBacktracking)]
    private static partial Regex OtherProfiles();

    // Another player's Linux home folder, as a report pasted into a log can hold (also as Proton writes it).
    [GeneratedRegex(@"(?:Z:)?[\\/](?:var[\\/])?home[\\/][^\\/\r\n""<>\s]+", RegexOptions.IgnoreCase | RegexOptions.NonBacktracking)]
    private static partial Regex OtherHomes();

    [GeneratedRegex(@"((?:https?|ssh|ftp)://)[^/?#\s""<>]+@", RegexOptions.IgnoreCase | RegexOptions.NonBacktracking)]
    private static partial Regex UrlUserInfo();

    [GeneratedRegex(@"((?:https?|ssh|ftp)://[^\s?#""<>]+)[?#][^\s""<>]*", RegexOptions.IgnoreCase | RegexOptions.NonBacktracking)]
    private static partial Regex UrlQuery();

    internal static string WithHeader(string log, string version, string runnerName)
    {
        if (string.IsNullOrWhiteSpace(log)) return "";
        return string.Join(Environment.NewLine,
            $"Americas Launcher v{version}",
            $"Runner: {runnerName.ReplaceLineEndings(" ")}",
            "----------------------------------------",
            "", log);
    }

    internal static string Preview(string log, string gameFolder, string launcherFolder, string userFolder)
    {
        var paths = new[] { (gameFolder, "<game>"), (launcherFolder, "<launcher>"), (userFolder, "<user>") };
        foreach (var (path, label) in paths.Where(p => !string.IsNullOrWhiteSpace(p.Item1))
                     .OrderByDescending(p => p.Item1.Length))
        {
            var trimmed = path.TrimEnd('\\', '/');
            if (trimmed.Length < 3 || !Path.IsPathFullyQualified(trimmed)) continue;
            var root = trimmed.Replace('/', '\\');
            string[] written = [root, root.Replace('\\', '/'), root.Replace("\\", "\\\\")];
            // A Windows program under Proton writes a Linux path as Z:\home\...
            if (!OperatingSystem.IsWindows()) written = [.. written.Select(w => "Z:" + w), .. written];
            foreach (var form in written) log = log.Replace(form, label, StringComparison.OrdinalIgnoreCase);
        }
        log = OtherHomes().Replace(log, "<user>");
        log = OtherProfiles().Replace(log, "<user>$1");
        log = UrlUserInfo().Replace(log, "$1");
        return UrlQuery().Replace(log, "$1");
    }

    internal static void Save(string path, string text)
    {
        if (!Path.GetExtension(path).Equals(".txt", StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException();
        using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        using var writer = new StreamWriter(output, new UTF8Encoding(false));
        writer.Write(text);
    }
}
