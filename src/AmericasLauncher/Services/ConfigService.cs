// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.Json;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

public static class Paths
{
    // Create: on Unix an absent folder would otherwise come back as "".
    private static readonly string LocalAppData =
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create);

    public static readonly string Root = Path.Combine(LocalAppData, "AmericasLauncher");

    /// <summary>The Wine (Proton) prefix the runners run in on Linux.</summary>
    public static string Prefix => Path.Combine(Root, "prefix");

    /// <summary>%LOCALAPPDATA% as the runners see it: inside the prefix on Linux.</summary>
    public static string GameLocalAppData => OperatingSystem.IsWindows()
        ? LocalAppData
        : Path.Combine(Prefix, "drive_c", "users", "steamuser", "AppData", "Local");

    public static string ConfigFile => Path.Combine(Root, "config.json");
}

public sealed class ConfigService
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public AppConfig Load()
    {
        try
        {
            if (File.Exists(Paths.ConfigFile))
                return JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(Paths.ConfigFile)) ?? new AppConfig();
        }
        catch (JsonException) { /* corrupt file: fall back to defaults */ }
        return new AppConfig();
    }

    public void Save(AppConfig config)
    {
        Directory.CreateDirectory(Paths.Root);
        File.WriteAllText(Paths.ConfigFile, JsonSerializer.Serialize(config, Options));
    }

    public static List<RunnerProfile> LoadProfiles()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "runners.json");
        return (JsonSerializer.Deserialize<List<RunnerProfile>>(File.ReadAllText(path)) ?? new()).Where(p => p.RunsHere).ToList();
    }
}
