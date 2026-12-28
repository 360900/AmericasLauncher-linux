// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

internal sealed record BuiltInRunner(string Id, string Title);

// The launcher knows these names even when a runner has no profile in runners.json.
// Installation methods and page placement belong to RunnerRegistry.
internal static class BuiltInRunners
{
    private static readonly Dictionary<string, BuiltInRunner> ById = new(StringComparer.OrdinalIgnoreCase);

    public static readonly BuiltInRunner Vodka = Register(RunnerIds.Vodka, "Vodka");
    public static readonly BuiltInRunner VodkaRdna = Register(RunnerIds.VodkaRdna, "Vodka-RDNA");
    public static readonly BuiltInRunner VodkaContinued = Register(RunnerIds.VodkaContinued, "Vodka Continued");
    public static readonly BuiltInRunner Bogdy = Register(RunnerIds.Bogdy, "VIctory - Bogdy");
    public static readonly BuiltInRunner Lmb = Register(RunnerIds.Lmb, "Larp More Better");
    public static readonly BuiltInRunner Kovak = Register(RunnerIds.Kovak, "Project-Kovak");

    public static readonly BuiltInRunner CnfOriginal = Register(RunnerIds.CnfOriginal, "Original CNF");
    public static readonly BuiltInRunner CnfCommunity = Register(RunnerIds.CnfCommunity, "Larpcity (Community)");
    public static readonly BuiltInRunner CnfAmd = Register(RunnerIds.CnfAmd, "Larp-AMD");
    public static readonly BuiltInRunner CnfGimzzy = Register(RunnerIds.CnfGimzzy, "Gimzzy");

    public static readonly BuiltInRunner Sandbar = Register(RunnerIds.Sandbar, "VIctory - SandBar");
    public static readonly BuiltInRunner Darner = Register(RunnerIds.Darner, "Darner");
    public static readonly BuiltInRunner FoxHound = Register(RunnerIds.FoxHound, "FoxHound");
    public static readonly BuiltInRunner ReVictory = Register(RunnerIds.ReVictory, "ReVIctory");
    public static readonly BuiltInRunner MiniXs = Register(RunnerIds.MiniXs, "MiniXS");
    public static readonly BuiltInRunner Tequila = Register(RunnerIds.Tequila, "Tequila");
    public static readonly BuiltInRunner Coroq = Register(RunnerIds.Coroq, "Coroq");
    public static readonly BuiltInRunner PengVIn = Register(RunnerIds.PengVIn, "PengVIn");

    public static readonly BuiltInRunner Custom = Register(RunnerIds.Custom, "Custom Runner 1");
    public static readonly BuiltInRunner Custom2 = Register(RunnerIds.Custom2, "Custom Runner 2");
    public static readonly BuiltInRunner Custom3 = Register(RunnerIds.Custom3, "Custom Runner 3");

    public static BuiltInRunner? Find(string? id) => id == null ? null : ById.GetValueOrDefault(id);

    public static string TitleFor(string id) => Find(id)?.Title ?? id;

    private static BuiltInRunner Register(string id, string title)
    {
        var runner = new BuiltInRunner(id, title);
        ById.Add(id, runner);
        return runner;
    }
}
