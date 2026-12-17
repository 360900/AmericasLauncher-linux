// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Text;

namespace AmericasLauncher.Services;

/// <summary>
/// Turns the byte counts of a download into a short text: "45% (360 MB / 800 MB, 12.5 MB/s)". The text is made twice a
/// second at most, so a fast download does not flood the window. <paramref name="clock"/> is replaced in tests.
/// </summary>
public sealed class DownloadProgress(Action<string> show, Func<TimeSpan>? clock = null)
{
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(500);

    private readonly Func<TimeSpan> _clock = clock ?? StartClock();
    private TimeSpan? _lastTime;
    private long _lastRead;
    private double _speed;

    /// <summary>The progress callback of <see cref="ReleaseDownload.DownloadAsync"/>.</summary>
    public void Report(long read, long? total)
    {
        var now = _clock();
        if (_lastTime is not { } last)
        {
            // The first bytes only start the measurement: there is no speed yet.
            _lastTime = now;
            _lastRead = read;
            show(Describe(read, total, 0));
            return;
        }
        var elapsed = now - last;
        if (elapsed < Interval) return;

        var current = (read - _lastRead) / elapsed.TotalSeconds;
        // Smoothed, so the number can be read while the connection goes up and down.
        _speed = _speed <= 0 ? current : _speed * 0.7 + current * 0.3;
        _lastTime = now;
        _lastRead = read;
        show(Describe(read, total, _speed));
    }

    /// <summary>The percentage and the total are left out when the server does not say the size.</summary>
    public static string Describe(long read, long? total, double bytesPerSecond)
    {
        var speed = bytesPerSecond >= 1 ? $", {RunnerService.FormatBytes((long)bytesPerSecond)}/s" : "";
        return total is > 0
            ? $"{Math.Min(100, read * 100 / total.Value)}% ({RunnerService.FormatBytes(read)} / {RunnerService.FormatBytes(total.Value)}{speed})"
            : $"({RunnerService.FormatBytes(read)}{speed})";
    }

    /// <summary>
    /// The text for a line in a right-to-left language. WPF ignores the isolate and embedding characters there and shows
    /// "MB 360" for "360 MB"; a left-to-right mark on both sides of every space and sign keeps the order.
    /// </summary>
    public static string KeepLeftToRight(string text)
    {
        const char mark = '\u200E';
        var marked = new StringBuilder().Append(mark);
        foreach (var c in text)
        {
            if (char.IsLetterOrDigit(c) || c == '.') marked.Append(c);
            else marked.Append(mark).Append(c).Append(mark);
        }
        return marked.ToString();
    }

    private static Func<TimeSpan> StartClock()
    {
        var watch = Stopwatch.StartNew();
        return () => watch.Elapsed;
    }
}
