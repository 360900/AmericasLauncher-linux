// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// The version of a Larp-AMD folder, also after its files were replaced by hand. The first line of its BUILD.txt names
/// the release: "larp.exe built from github.com/iceboerg00/larp-amd, tag amd-4.7.4, commit b6f8949 (...)".
/// </summary>
internal static class LarpAmdBuild
{
    private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;

    // amd-4.7.4, and v2026.12.06-amd-4.5.1 as releases were named before. Text after the version is a test build.
    private static readonly Regex TagFormat = new(@"^(?:v\d+\.\d+\.\d+-)?amd-(\d+(?:\.\d+)*)(-.+)?$", Options);
    private static readonly Regex BuildLine = new(@"\biceboerg00(?:/|--)larp-amd\b.*?\btag\s+([\w.-]*\w)", Options);

    /// <summary>
    /// The installed release tag. BUILD.txt counts only when it is newer than the saved tag, or when the saved tag names
    /// no release ("manual"): a release that shipped an old BUILD.txt must not be offered as an update forever.
    /// </summary>
    internal static string InstalledTag(string folder, string saved)
    {
        if (string.IsNullOrEmpty(saved) || TagIn(folder) is not { } built) return saved;
        return IsNewer(built, saved) == false ? saved : built;
    }

    /// <summary>The release tag on the first line of the folder's BUILD.txt, or null when it names none.</summary>
    internal static string? TagIn(string folder)
    {
        try
        {
            var file = new FileInfo(Path.Combine(folder, "BUILD.txt"));
            if (!file.Exists || file.Length > 64 * 1024 || (file.Attributes & FileAttributes.ReparsePoint) != 0) return null;
            var match = BuildLine.Match(File.ReadLines(file.FullName).FirstOrDefault() ?? "");
            return match.Success && TagFormat.IsMatch(match.Groups[1].Value) ? match.Groups[1].Value : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>Whether one Larp-AMD tag is newer than another; null when either is not a Larp-AMD version tag.</summary>
    internal static bool? IsNewer(string candidate, string current)
    {
        if (Parse(candidate) is not { } a || Parse(current) is not { } b) return null;
        for (var i = 0; i < Math.Max(a.Parts.Length, b.Parts.Length); i++)
        {
            var x = i < a.Parts.Length ? a.Parts[i] : 0;
            var y = i < b.Parts.Length ? b.Parts[i] : 0;
            if (x != y) return x > y;
        }
        return !a.Test && b.Test;
    }

    private static (int[] Parts, bool Test)? Parse(string tag)
    {
        var match = TagFormat.Match(tag);
        if (!match.Success) return null;
        var parts = match.Groups[1].Value.Split('.').Select(p => int.TryParse(p, out var n) ? n : 0).ToArray();
        return (parts, match.Groups[2].Success);
    }
}
