// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>Both URLs come from this tag. Only Community can also provide an UPDATE archive.</summary>
internal sealed record CnfRelease(string Tag, string Url, string? UpdateUrl)
{
    public UpdateStatus CompareWith(string installedTag)
    {
        if (!RunnerUpdateCheck.HasKnownTag(installedTag)) return UpdateStatus.NotChecked;
        return IsNewerTag(Tag, installedTag) ? UpdateStatus.UpdateAvailable : UpdateStatus.UpToDate;
    }

    /// <summary>
    /// True when the release tag <paramref name="candidate"/> is newer than <paramref name="current"/>.
    /// A stable tag beats a prerelease with the same numbers (v1.2.4 is newer than v1.2.4-rc.1).
    /// </summary>
    private static bool IsNewerTag(string candidate, string current)
    {
        if (LarpAmdBuild.IsNewer(candidate, current) is { } newer) return newer;

        static (int[] Parts, bool Pre)? Parse(string tag)
        {
            var m = System.Text.RegularExpressions.Regex.Match(tag, @"^[vV]?(\d+(?:\.\d+)*)(.*)$");
            if (!m.Success) return null;
            var parts = m.Groups[1].Value.Split('.').Select(x => int.TryParse(x, out var n) ? n : 0).ToArray();
            return (parts, m.Groups[2].Value.Length > 0);
        }
        var a = Parse(candidate);
        var b = Parse(current);
        if (a is null || b is null) return !string.Equals(candidate, current, StringComparison.OrdinalIgnoreCase);
        var len = Math.Max(a.Value.Parts.Length, b.Value.Parts.Length);
        for (var i = 0; i < len; i++)
        {
            var x = i < a.Value.Parts.Length ? a.Value.Parts[i] : 0;
            var y = i < b.Value.Parts.Length ? b.Value.Parts[i] : 0;
            if (x != y) return x > y;
        }
        return !a.Value.Pre && b.Value.Pre;
    }
}

internal readonly record struct CnfInstallation(string Folder, string Platform, string Tag, bool Installed);

/// <summary>
/// The list, detail panel and Stable Last share one release per CNF variant.
/// All calls resume on the UI thread. A later request replaces the earlier one
/// even if both target the same installation and the first response arrives last.
/// </summary>
internal sealed class CnfReleaseChecks(
    Func<CnfRunner, CnfInstallation> installationFor,
    Func<CnfRunner, string, Task<CnfRelease>> readRelease)
{
    private sealed class Request(CnfInstallation installation, CnfRelease? previous)
    {
        public CnfInstallation Installation { get; } = installation;
        public CnfRelease? Release { get; set; } = previous;
        public bool Pending { get; set; } = true;
        public bool Succeeded { get; set; }
    }

    private readonly Dictionary<CnfRunner, Request> _requests = new();

    private Request? Current(CnfRunner runner) =>
        _requests.TryGetValue(runner, out var request) && request.Installation == installationFor(runner)
            ? request : null;

    public CnfRelease? Latest(CnfRunner runner) => Current(runner)?.Release;
    public bool IsChecking(CnfRunner runner) => Current(runner)?.Pending == true;
    public void Invalidate(CnfRunner runner) => _requests.Remove(runner);

    // Keep a known update visible during a retry or network failure. Only a
    // successful, completed check may supply URLs without another request.
    public Task<CnfRelease?> ForInstallAsync(CnfRunner runner) =>
        Current(runner) is { Succeeded: true } check ? Task.FromResult(check.Release) : CheckAsync(runner);

    public async Task<CnfRelease?> CheckAsync(CnfRunner runner)
    {
        var installation = installationFor(runner);
        var request = new Request(installation, Latest(runner));
        _requests[runner] = request;
        try
        {
            var release = await readRelease(runner, installation.Platform);
            if (Current(runner) != request) return null;
            request.Release = release;
            request.Succeeded = true;
            return release;
        }
        catch when (Current(runner) != request)
        {
            // A superseded failure must not overwrite a newer success in the panel.
            return null;
        }
        finally { request.Pending = false; }
    }
}
