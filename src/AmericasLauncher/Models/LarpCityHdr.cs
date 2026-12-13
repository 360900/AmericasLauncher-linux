// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

public sealed record LarpCityHdr(bool Enable = false, int? PeakNits = null, int? PaperWhite = null, string? MonitorId = null, string? MonitorName = null)
{
    // LarpCity's launch.ps1 clears LARP_* before starting the game. hdr.rs also reads these aliases.
    public IReadOnlyDictionary<string, string?> Environment(bool? hdrActive = null, int? windowsWhite = null, int? windowsPeak = null)
    {
        var env = new Dictionary<string, string?>();
        if (hdrActive == false) return env;
        if (Enable) env["DARNER_HDR"] = "1";
        var peak = PeakNits ?? (Enable && windowsPeak.HasValue ? Math.Clamp(windowsPeak.Value, 200, 10000) : (int?)null);
        if (peak is >= 200 and <= 10000) env["DARNER_HDR_MAX_NITS"] = peak.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var white = PaperWhite ?? (Enable && windowsWhite.HasValue ? Math.Clamp(windowsWhite.Value, 80, 500) : (int?)null);
        if (white is >= 80 and <= 500) env["DARNER_HDR_PAPER_WHITE"] = white.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return env;
    }
}
