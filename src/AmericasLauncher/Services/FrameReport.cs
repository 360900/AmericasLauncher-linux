// SPDX-License-Identifier: GPL-3.0-only
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.VisualBasic.FileIO;

namespace AmericasLauncher.Services;

/// <summary>One process and its busiest swap chain. Present intervals are not display scanout times.</summary>
internal sealed record FrameReport(
    int Intervals, double Seconds, double AverageFps, double? Low1Fps, double? Low01Fps,
    double MedianMs, double P95Ms, double P99Ms, double MaxMs,
    int Over100Ms, int Over250Ms, int Over500Ms, int SwapChains,
    [property: JsonIgnore] double[] PeakFrameTimes)
{
    private const int MaxRows = 500_000;
    internal const long MaxCsvBytes = 128L * 1024 * 1024;
    private const int GraphBuckets = 200;

    internal static FrameReport ReadFile(string path, CancellationToken token = default)
    {
        using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (input.Length > MaxCsvBytes) throw new InvalidDataException();
        using var reader = new StreamReader(input, Encoding.UTF8, true);
        var head = new char[4096];
        var read = reader.ReadBlock(head, 0, head.Length);
        input.Position = 0;
        reader.DiscardBufferedData();
        return new string(head, 0, read).Contains("fps,frametime,", StringComparison.Ordinal)
            ? ReadMangoHud(reader, token) : Read(reader, null, token);
    }

    // A MangoHud log: system information, then "fps,frametime,..." and one row per sample, the frame time in ms.
    internal static FrameReport ReadMangoHud(TextReader reader, CancellationToken token = default)
    {
        string? line;
        do line = reader.ReadLine() ?? throw new InvalidDataException();
        while (!line.StartsWith("fps,frametime,", StringComparison.Ordinal));
        var columns = line.Split(',').Length;
        var intervals = new List<double>();
        while ((line = reader.ReadLine()) != null)
        {
            token.ThrowIfCancellationRequested();
            var fields = line.Split(',');
            // The last row of a log cut off by a crash is short: it is left out.
            if (fields.Length != columns) continue;
            if (intervals.Count == MaxRows ||
                !double.TryParse(fields[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var ms) ||
                !double.IsFinite(ms) || ms < 0 || ms > 3_600_000)
                throw new InvalidDataException();
            if (ms >= 0.000001) intervals.Add(ms);
        }
        if (intervals.Count < 2) throw new InvalidDataException();
        return Summarize(intervals, 1);
    }

    // Both PresentMon 1.x and 2.x can report MsBetweenPresents. CPU work, display
    // duration and GPU busy time are different measurements and cannot substitute.
    internal static FrameReport Read(TextReader reader, int? expectedPid = null, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        using var csv = new TextFieldParser(reader) { HasFieldsEnclosedInQuotes = true, TrimWhiteSpace = true };
        csv.SetDelimiters(",");
        try
        {
            var headers = csv.ReadFields() ?? throw new InvalidDataException();
            int Column(string name)
            {
                int index = Array.FindIndex(headers, h => h.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (index < 0 || Array.FindLastIndex(headers, h => h.Equals(name, StringComparison.OrdinalIgnoreCase)) != index)
                    throw new InvalidDataException();
                return index;
            }

            int pidColumn = Column("ProcessID"), chainColumn = Column("SwapChainAddress"), msColumn = Column("MsBetweenPresents");
            var chains = new Dictionary<string, List<double>>(StringComparer.OrdinalIgnoreCase);
            int rows = 0;
            while (!csv.EndOfData)
            {
                token.ThrowIfCancellationRequested();
                var fields = csv.ReadFields();
                if (++rows > MaxRows || fields == null || fields.Length != headers.Length ||
                    !int.TryParse(fields[pidColumn], NumberStyles.None, CultureInfo.InvariantCulture, out var pid) ||
                    pid <= 0 || (expectedPid != null && expectedPid != pid))
                    throw new InvalidDataException();
                expectedPid = pid;
                var chain = fields[chainColumn];
                if (chain.Length is 0 or > 64) throw new InvalidDataException();
                if (!chains.TryGetValue(chain, out var intervals))
                {
                    if (chains.Count == 64) throw new InvalidDataException();
                    chains[chain] = intervals = [];
                }
                var value = fields[msColumn];
                if (intervals.Count == 0 && value is "NA" or "") continue;
                if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var ms) ||
                    !double.IsFinite(ms) || ms < 0 || ms > 3_600_000)
                    throw new InvalidDataException();
                if (ms == 0 && intervals.Count == 0) continue; // The first present may lack a previous timestamp.
                if (ms < 0.000001) throw new InvalidDataException();
                intervals.Add(ms);
            }

            var primary = chains.Values.MaxBy(c => c.Count);
            if (primary == null || primary.Count < 2 || chains.Values.Count(c => c.Count == primary.Count) != 1)
                throw new InvalidDataException();
            return Summarize(primary, chains.Count);
        }
        catch (MalformedLineException ex) { throw new InvalidDataException("Invalid CSV.", ex); }
    }

    private static FrameReport Summarize(List<double> intervals, int chains)
    {
        int n = intervals.Count;
        var peaks = new double[Math.Min(n, GraphBuckets)];
        for (int i = 0; i < n; i++)
        {
            int bucket = i * peaks.Length / n;
            peaks[bucket] = Math.Max(peaks[bucket], intervals[i]);
        }
        intervals.Sort();
        double totalMs = intervals.Sum();
        double Percentile(int p) => intervals[(n * p + 99) / 100 - 1];
        // A low is the rate over the slowest fraction, not a percentile of rounded FPS.
        double? Low(int denominator) => n < denominator ? null :
            1000 / intervals.TakeLast((n + denominator - 1) / denominator).Average();

        return new(n, totalMs / 1000, 1000 * n / totalMs, Low(100), Low(1000),
            Percentile(50), Percentile(95), Percentile(99), intervals[^1],
            intervals.Count(x => x > 100), intervals.Count(x => x > 250),
            intervals.Count(x => x > 500), chains, peaks);
    }

    // Deliberately omit imported paths, process IDs, application names and free-form notes.
    internal static string Export(FrameReport? a, FrameReport? b) =>
        JsonSerializer.Serialize(new { Metric = OperatingSystem.IsLinux() ? "MangoHud.frametime" : "PresentMon.MsBetweenPresents", A = a, B = b },
            new JsonSerializerOptions { WriteIndented = true });
}
