// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>Pairs a runner's display name with the asynchronous check used by the Actions panel.</summary>
internal sealed record RunnerUpdateCheck(string Name, Func<Task<UpdateStatus>> Check)
{
    /// <summary>Starts checks concurrently, reports each completion and returns results in the original list order.</summary>
    internal static Task<(string Name, UpdateStatus Status)[]> RunAsync(
        IReadOnlyList<RunnerUpdateCheck> checks, Action<int> progress)
    {
        var completed = 0;
        return Task.WhenAll(checks.Select(async item =>
        {
            var status = await item.CheckSafelyAsync();
            progress(Interlocked.Increment(ref completed));
            return (item.Name, status);
        }));
    }

    /// <summary>Converts a failed check to <see cref="UpdateStatus.Unknown"/> so the remaining runners can finish.</summary>
    private async Task<UpdateStatus> CheckSafelyAsync()
    {
        try { return await Check(); }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"{Name}: {ex.Message}");
            return UpdateStatus.Unknown;
        }
    }

    /// <summary>Checks whether the installation has a usable tag. Some manual installs store the literal value "unknown".</summary>
    internal static bool HasKnownTag(string? tag) =>
        !string.IsNullOrWhiteSpace(tag) && !tag.Equals("unknown", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Compares release tags by case-insensitive equality. Any difference counts as an update.
    /// An unknown installed tag yields <see cref="UpdateStatus.NotChecked"/>.
    /// A missing remote tag yields <see cref="UpdateStatus.Unknown"/>.
    /// </summary>
    internal static UpdateStatus CompareTags(string? installed, string? latest)
    {
        if (!HasKnownTag(installed)) return UpdateStatus.NotChecked;
        if (string.IsNullOrWhiteSpace(latest)) return UpdateStatus.Unknown;
        return string.Equals(installed, latest, StringComparison.OrdinalIgnoreCase)
            ? UpdateStatus.UpToDate : UpdateStatus.UpdateAvailable;
    }
}
