using System;

namespace AmericasLauncher.Services;

/// <summary>
/// The budget plan Tequila's GameSetup derives from the chosen RAM and VRAM tiers and the detected card
/// (ported from tools/safeguards.rs derive_plan). A value of 0 means "default" (auto) in options.ini.
/// </summary>
public sealed record TequilaBudget(
    string Console,
    string UpscalerMode,
    string MaxResolution,
    long CardBudgetMb,
    long StreamBudgetMb,
    long RamBudgetMb,
    long KeptMipsMb);

public static class TequilaPlan
{
    /// <summary>The live numbers the plan is derived from (same meaning as Tequila's HardwareCaps).</summary>
    public sealed record Caps(bool IsUma, long DedicatedMb, long WddmBudgetMb, long OsRamMb, long TotalUmaMb);

    /// <summary>Caps read from the detected hardware.</summary>
    public static Caps CapsFrom(HardwareDetect.HardwareReport report) =>
        new(report.Gpu.IsUma, report.Gpu.DedicatedMb, report.Gpu.WddmBudgetMb, report.OsRamMb, report.TotalUmaMb);

    /// <summary>
    /// ramKey: 8gb, 16gb, 24gb, 32gb+. vramKey: 6gb, 8gb, 12gb, 16gb+, uma-auto (the values GameSetup writes
    /// to options.ini as ram_tier and vram_tier).
    /// </summary>
    public static TequilaBudget Derive(Caps caps, string ramKey, string vramKey)
    {
        long totalUma = caps.TotalUmaMb > 0 ? caps.TotalUmaMb : caps.OsRamMb;
        string vram = vramKey.ToLowerInvariant();
        string ram = ramKey.ToLowerInvariant();

        string maxRes;
        string console;
        string upscalerMode;
        long streamBudget;
        long keptMips;
        switch (vram)
        {
            case "6gb":
                (console, upscalerMode, streamBudget, keptMips, maxRes) = ("series-s", "performance", 1_600, 128, "1080p");
                break;
            case "8gb":
                (console, upscalerMode, streamBudget, keptMips, maxRes) = ("series-s", "balanced", 2_200, 256, "1080p");
                break;
            case "12gb":
                (console, upscalerMode, streamBudget, keptMips, maxRes) = ("series-x", "quality", 3_400, 512, "1440p");
                break;
            case "16gb+":
                (console, upscalerMode, streamBudget, keptMips, maxRes) = ("series-x", "quality", 0, 1_024, "2160p");
                break;
            default: // uma-auto
                if (totalUma < 20_000)
                    (console, upscalerMode, streamBudget, keptMips, maxRes) = ("series-s", "balanced", 2_000, 128, "1080p");
                else if (totalUma < 28_000)
                    (console, upscalerMode, streamBudget, keptMips, maxRes) = ("series-x", "quality", 3_400, 512, "1440p");
                else
                    (console, upscalerMode, streamBudget, keptMips, maxRes) = ("series-x", "quality", 0, 1_536, "2160p");
                break;
        }

        long cardBudget = WddmSafeCardBudgetMb(caps, vram, totalUma);

        long ramBudget;
        switch (ram)
        {
            case "8gb":
                console = "series-s";
                streamBudget = streamBudget == 0 ? 2_000 : Math.Min(streamBudget, 2_000);
                ramBudget = 8_192;
                break;
            case "16gb":
                ramBudget = 12_288;
                break;
            case "24gb":
                ramBudget = 18_432;
                break;
            default: // 32gb+
                ramBudget = 0;
                break;
        }

        return new TequilaBudget(console, upscalerMode, maxRes, cardBudget, streamBudget, ramBudget, keptMips);
    }

    /// <summary>
    /// Card budget in MB from the live WDDM budget minus a safety reserve; 0 when the auto ceiling should be used.
    /// </summary>
    public static long WddmSafeCardBudgetMb(Caps caps, string vram, long totalUma)
    {
        if (vram == "uma-auto")
        {
            if (totalUma < 20_000) return 6_500;
            if (totalUma < 28_000) return 10_500;
            return 0;
        }

        long tierCeiling = vram switch
        {
            "6gb" => 5_800,
            "8gb" => 7_600,
            "12gb" => 11_600,
            _ => 15_600,
        };
        long effectiveWddm = caps.WddmBudgetMb > 0
            ? caps.WddmBudgetMb
            : caps.DedicatedMb > 0 ? caps.DedicatedMb : tierCeiling;

        if (vram == "16gb+" && effectiveWddm >= 15_000)
            return 0;

        long reserve = vram is "6gb" or "8gb" ? 900 : 1_024;
        return Math.Max(3_600, Math.Min(effectiveWddm, tierCeiling) - reserve);
    }
}
