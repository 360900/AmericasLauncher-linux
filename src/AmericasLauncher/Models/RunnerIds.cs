// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

// These values are written to files and command lines. Changing a title, an enum
// member or the page that lists a runner must not change its ID.
internal static class RunnerIds
{
    public const string Sandbar = "sandbar";
    public const string Custom = "custom";
    public const string Custom2 = "custom2";
    public const string Custom3 = "custom3";
    public const string Vodka = "vodka";
    public const string VodkaRdna = "vodka-rdna";
    public const string VodkaContinued = "vodka-continued";
    public const string Kovak = "kovak";
    public const string Bogdy = "victory-bogdy";
    public const string Darner = "darner";
    public const string FoxHound = "foxhound";
    public const string ReVictory = "revictory";
    public const string MiniXs = "minixs";
    public const string Tequila = "tequila";
    public const string Coroq = "coroq";
    public const string PengVIn = "pengvin";
    public const string Lmb = "lmb";
    public const string CnfOriginal = "cnf-original";
    public const string CnfCommunity = "cnf-community";
    public const string CnfAmd = "cnf-amd";
    public const string CnfGimzzy = "cnf-gimzzy";

    // These are the only slots backed by Settings. A hand-added profile such
    // as "custom42" is a regular Git profile and must appear in Other Runners.
    public static IReadOnlyList<string> CustomSlots { get; } = [Custom, Custom2, Custom3];

    public static bool IsCustomSlot(string? id) =>
        id != null && CustomSlots.Contains(id, StringComparer.OrdinalIgnoreCase);
}

// These tokens select a launcher action or a legacy shortcut.
// A profile using the same ID could appear in a list but open a different target.
internal static class ReservedRunnerIds
{
    public const string QuickPlay = "quickplay";
    public const string AddCustomItem = "__add_custom";
    public const string LegacyCnfPrefix = "cnf:";
}
