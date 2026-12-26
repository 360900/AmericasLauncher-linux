// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;

namespace AmericasLauncher.Services;

internal sealed class RunnerLogService
{
    private readonly ConcurrentDictionary<string, RunnerLog> _logs = new(StringComparer.OrdinalIgnoreCase);

    public RunnerLog Get(string key) => _logs.GetOrAdd(key, static id => new RunnerLog(id));

    // Capture the log itself. A late callback after a custom slot is reused can only write to its old log.
    public Action<string> WriterFor(string key) => Get(key).Write;

    public void Remove(string key) => _logs.TryRemove(key, out _);
}

internal sealed class RunnerLog(string key)
{
    public string Key { get; } = key;

    private const int MaxLines = 2_500;
    private const int MaxChars = 200_000;
    private const int MaxLineLength = MaxChars / 2 - 1;
    private readonly List<string> _lines = new();
    private int _chars;
    private long _first;

    public bool IsEmpty
    {
        get { lock (_lines) return _lines.Count == 0; }
    }

    public void Write(string line)
    {
        // Keep the tail of exceptionally long lines, as the console does for long compiler output.
        if (line.Length > MaxLineLength) line = line[^MaxLineLength..];
        lock (_lines)
        {
            _lines.Add(line);
            _chars += line.Length + 1;
            if (_lines.Count <= MaxLines && _chars <= MaxChars) return;

            // Trim in batches so a busy build doesn't shift the list for every line.
            var drop = 0;
            while (_lines.Count - drop > MaxLines * 4 / 5 || _chars > MaxChars / 2)
                _chars -= _lines[drop++].Length + 1;
            _lines.RemoveRange(0, drop);
            _first += drop;
        }
    }

    public long TailStart(int count)
    {
        lock (_lines) return _first + Math.Max(0, _lines.Count - count);
    }

    // Card and session each have their own absolute position. A slow reader can fall behind a trim.
    public (long First, long Start, string[] Lines) Read(long position, int limit = MaxLines)
    {
        lock (_lines)
        {
            var start = Math.Max(_first, position);
            var index = (int)(start - _first);
            if (index >= _lines.Count) return (_first, start, []);
            var lines = new string[Math.Min(limit, _lines.Count - index)];
            _lines.CopyTo(index, lines, 0, lines.Length);
            return (_first, start, lines);
        }
    }
}
