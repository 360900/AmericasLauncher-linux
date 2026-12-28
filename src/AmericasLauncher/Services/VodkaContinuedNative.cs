// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// Vodka Continued's experimental native renderer (1.1.2 or newer). It is another program, native\vodka-native.exe,
/// that Play starts instead of vodka-continued.exe, the way Vodka Continued's own launcher does: the same LARP_*
/// variables, plus the console and stream budget, which vodka-continued.exe would take as arguments.
/// </summary>
public static class VodkaContinuedNative
{
    /// <summary>Kept with the launch options. It is AL's own switch and is not passed to the game.</summary>
    public const string OptionName = "AL_RENDERER";
    public const string OptionValue = "native";

    public static bool IsChosen(RunnerProfile profile, RunnerLaunchOptions? options) =>
        profile.Definition.Id == RunnerIds.VodkaContinued && options != null
        && options.Env.Any(pair => pair.Key.Equals(OptionName, StringComparison.OrdinalIgnoreCase)
            && pair.Value.Equals(OptionValue, StringComparison.OrdinalIgnoreCase));

    public static string ExePath(string runnerFolder) => Path.Combine(runnerFolder, "native", "vodka-native.exe");

    /// <summary>Why this PC cannot run it, or null. The renderer itself checks the rest of the card.</summary>
    public static string? Refusal(string gpuArchitecture, int windowsBuild)
    {
        if (gpuArchitecture == "AMD RDNA 2") return "The native renderer does not work on Radeon RX 6000 cards.";
        return windowsBuild < 26100 ? "The native renderer needs Windows 11 24H2 or newer." : null;
    }

    /// <summary>
    /// The program and arguments of a native start. <paramref name="env"/> is the environment Play built; the
    /// variables only the native renderer reads are added to it.
    /// </summary>
    internal static (string Exe, string Args) Start(string runnerFolder, string gameExe, string extraArgs,
        string consoleMode, bool nvidia, Dictionary<string, string?> env)
    {
        var exe = ExePath(runnerFolder);
        if (!File.Exists(exe))
            throw new FileNotFoundException("The native renderer is missing. Install Vodka Continued 1.1.2 or newer.", exe);

        if (consoleMode != "off") env.TryAdd("LARP_CONSOLE", consoleMode == "s" ? "series-s" : "series-x");
        var words = extraArgs.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var at = Array.IndexOf(words, "--stream-budget");
        if (at >= 0 && at + 1 < words.Length && words[at + 1].All(char.IsDigit))
            env.TryAdd("LARP_STREAM_BUDGET_MB", words[at + 1]);
        // Its prepared program and shader pack go beside the shader cache. Its saves stay in LARP_DATA_DIR.
        if (env.GetValueOrDefault("LARP_CACHE_DIR") is { Length: > 0 } cache)
            env.TryAdd("VODKA_NATIVE_ROOT", Path.Combine(cache, "native"));

        var game = Path.GetDirectoryName(gameExe)!.TrimEnd('\\', '/');
        return (exe, $"play \"{game}\" --hosted" + (nvidia ? " --nvidia" : ""));
    }
}
