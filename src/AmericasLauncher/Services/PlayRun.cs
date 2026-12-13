// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;

namespace AmericasLauncher.Services;

/// <summary>One runner session. Use a monotonic clock so a system clock change cannot add or lose play time.</summary>
internal sealed class PlayRun(string name, long started)
{
    private static readonly TimeSpan MaxGap = TimeSpan.FromMinutes(2);
    private TimeSpan _elapsed;
    private long _counted = started;

    public string Name { get; } = name;
    public long Seconds => (long)Math.Round(_elapsed.TotalSeconds);

    /// <summary>Only the newly earned seconds, preserving fractions between checkpoints and capping sleep gaps.</summary>
    public long Count(long now)
    {
        if (now <= _counted) return 0;
        var gap = Stopwatch.GetElapsedTime(_counted, now);
        _counted = now;
        var before = Seconds;
        _elapsed += gap > MaxGap ? MaxGap : gap;
        return Seconds - before;
    }
}
