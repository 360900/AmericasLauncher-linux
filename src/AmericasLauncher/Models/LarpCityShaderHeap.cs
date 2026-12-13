// SPDX-License-Identifier: GPL-2.0-only
using System.Text.RegularExpressions;

namespace AmericasLauncher.Models;

internal sealed record LarpCityShaderHeap(string? Profile, int? SizeMiB)
{
    private const string LarpProfile = "Larp (shader heap)";

    public string ApplyScope => Profile switch
    {
        null => $"Apply assigns larp.exe to “{LarpProfile}” and changes the heap for every application using that profile.",
        LarpProfile => $"NVIDIA profile “{LarpProfile}”. Changes apply to every application using this profile.",
        _ => $"Apply updates both “{Profile}” and “{LarpProfile}”. Changes apply to every application using either profile."
    };

    public static LarpCityShaderHeap? Parse(string report)
    {
        // A full path as the row label means the runner could not verify that
        // changing the basename would update this profile. Only accept larp.exe.
        const string label = @"\A(?i:larp\.exe): ";
        const string application = @"(?:[^""\r\n]*[\\/])?(?i:larp\.exe)";
        const string inherited = @"not set \(the driver's 512 MiB\)";
        const string defaultDir = @"not set \(driver default\)";
        const string lookup = $"""(?:(?:, dxcache dir {defaultDir})?; lookup "{application}")?""";
        const string unassigned = $@"{label}in no profile, shader heap {inherited}{lookup}\z";
        if (Regex.IsMatch(report, unassigned, RegexOptions.CultureInvariant))
            return new(null, null);

        // 1.3.1 adds the matched application. Newer builds also report a
        // separate disk cache limit in MiB, which is not the shader heap.
        const string profile = @"profile ""(?<name>[^""\r\n]+)""";
        const string matched = $"""(?:, matched application "{application}" \(lookup "{application}"\))?""";
        const string unit = @" MiB \(0x[0-9a-fA-F]+\)";
        const string heap = $@", shader heap (?:(?<mb>[0-9]+){unit}|{inherited})";
        const string cap = $@"(?:not set \(inherits global/driver default\)|Unlimited \(0xFFFFFFFF\)|Disabled \(0 MiB\)|[0-9]+{unit})";
        const string cache = $"""(?:, dxcache dir (?:"[^"\r\n]*"|{defaultDir}), dxcache cap {cap})?""";
        var match = Regex.Match(report, label + profile + matched + heap + cache + @"\z", RegexOptions.CultureInvariant);
        if (!match.Success) return null;
        var name = match.Groups["name"].Value;
        if (!match.Groups["mb"].Success) return new(name, null);
        return int.TryParse(match.Groups["mb"].Value, out var size) ? new(name, size) : null;
    }
}
