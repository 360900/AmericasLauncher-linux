// SPDX-License-Identifier: GPL-2.0-only
using System.Runtime.Intrinsics.X86;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

internal static class VodkaBuild
{
    private const string Target = "-C target-cpu=x86-64-v3";

    // Each command gets a fresh cmd.exe. Fold only the shipped Vodka assignment into
    // its Cargo step. Leave other runners and user-written shell commands alone.
    internal static IEnumerable<(string Command, bool UseV3)> Steps(RunnerProfile runner)
    {
        var commands = runner.BuildCommands;
        var paired = runner.Id is RunnerIds.Vodka or RunnerIds.VodkaRdna && commands.Count >= 2
            && commands[0] == $"set \"RUSTFLAGS={Target}\""
            && commands[1] == "cargo build --release --locked -p larp"
            || runner.Id == RunnerIds.Kovak && commands.Count >= 2
            && commands[0] == $"set \"RUSTFLAGS={Target}\""
            && commands[1] == "cargo build --release --locked -p kovak --target x86_64-pc-windows-msvc";
        for (var i = paired ? 1 : 0; i < commands.Count; i++)
            yield return (commands[i], paired && i == 1);
    }

    // Avx2.IsSupported includes OS support for AVX state.
    private static bool SupportsV3()
    {
        if (!X86Base.X64.IsSupported || !Avx2.IsSupported || !Bmi1.IsSupported || !Bmi2.IsSupported
            || !Fma.IsSupported || !Lzcnt.IsSupported || !Popcnt.IsSupported || !Sse42.IsSupported)
            return false;

        // CPUID.01H:ECX features without corresponding .NET 8 intrinsics.
        const int required = (1 << 13) | (1 << 22) | (1 << 26) | (1 << 29); // CX16, MOVBE, XSAVE, F16C
        return (X86Base.CpuId(1, 0).Ecx & required) == required;
    }

    internal static IReadOnlyDictionary<string, string?>? CommandEnvironment(
        bool useV3, IReadOnlyDictionary<string, string?>? agility)
    {
        if (!useV3) return agility;
        return CargoEnvironment(agility, SupportsV3(), Environment.GetEnvironmentVariable("RUSTFLAGS"),
            Environment.GetEnvironmentVariable("CARGO_ENCODED_RUSTFLAGS"));
    }

    internal static IReadOnlyDictionary<string, string?>? CargoEnvironment(
        IReadOnlyDictionary<string, string?>? agility, bool supportsV3, string? rustFlags, string? encoded)
    {
        // Explicit compiler settings take precedence over the launcher's default.
        var applyTarget = supportsV3 && encoded == null && rustFlags == null;
        if (agility == null)
            return applyTarget ? new Dictionary<string, string?> { ["RUSTFLAGS"] = Target } : null;

        // Cargo ignores RUSTFLAGS when the Windows 10 Agility link arguments are
        // present. Encode plain flags separately so paths in link arguments stay intact.
        const string key = "CARGO_ENCODED_RUSTFLAGS";
        if (applyTarget) rustFlags = Target;
        if (encoded == null && rustFlags != null)
            encoded = string.Join('\u001f', rustFlags.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (string.IsNullOrEmpty(encoded)) return agility;
        return new Dictionary<string, string?>(agility) { [key] = encoded + '\u001f' + agility[key] };
    }
}
