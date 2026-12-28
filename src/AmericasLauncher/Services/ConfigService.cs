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

    // Resolve once. Adding or removing the marker while the launcher is open must
    // never split a session's settings or save exports across two locations.
    public const string PortableMarker = "portable.txt";
    public const string PortableFolder = "LauncherData";
    public static readonly bool IsPortable = File.Exists(Path.Combine(LauncherUpdateService.PortableDir, PortableMarker));
    public static readonly string DataHome = IsPortable
        ? Path.Combine(LauncherUpdateService.PortableDir, PortableFolder)
        : LocalAppData;
    public static readonly string Root = RunnerPackage.RealFolder(Path.Combine(DataHome, "AmericasLauncher"));

    /// <summary>The Wine (Proton) prefix the runners run in on Linux.</summary>
    public static string Prefix => Path.Combine(Root, "prefix");

    /// <summary>%LOCALAPPDATA% as the runners see it: inside the prefix on Linux.</summary>
    public static string GameLocalAppData => OperatingSystem.IsWindows()
        ? DataHome
        : Path.Combine(Prefix, "drive_c", "users", "steamuser", "AppData", "Local");

    public static string ConfigFile => Path.Combine(Root, "config.json");
}

public sealed class ConfigService
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    // Serializes concurrent config.json writes from UI and background callers so two saves never race
    // on File.Replace / config.json.bak.
    private static readonly object SaveLock = new();
    private static readonly int[] RetryDelaysMs = [25, 50, 100, 200];

    /// <summary>
    /// Reads config.json. A file that cannot be read (cut off by a crash or a full disk, or edited by hand) is kept as
    /// config.json.corrupt and the copy from before the last save is used; only without one do the defaults apply.
    /// </summary>
    public AppConfig Load() => Load(Paths.ConfigFile, out _);

    internal static AppConfig Load(string path, out string? original)
    {
        if (TryRead(path, out original) is { } config) return config;
        try
        {
            if (File.Exists(path))
            {
                File.Copy(path, path + ".corrupt", overwrite: true);
                File.Delete(path);   // else the next save would keep the unreadable file as the .bak
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* the copy is only a help */ }
        original = null;
        return TryRead(path + ".bak") ?? new AppConfig();
    }

    internal static AppConfig? TryRead(string path) => TryRead(path, out _);

    private static AppConfig? TryRead(string path, out string? text)
    {
        text = null;
        try
        {
            if (!File.Exists(path)) return null;
            text = File.ReadAllText(path);
            return JsonSerializer.Deserialize<AppConfig>(text);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Raised when config.json cannot be written. The settings stay in memory for this session.</summary>
    public event Action<Exception>? SaveFailed;

    /// <summary>
    /// Writes config.json through a temporary file, so a crash while saving never leaves half a file, and keeps the
    /// file it replaces as config.json.bak.
    /// </summary>
    public void Save(AppConfig config)
    {
        try { SaveOrThrow(config); }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            SaveFailed?.Invoke(ex);
        }
    }

    // Installation must be able to undo its file replacement if settings cannot be committed.
    internal void SaveOrThrow(AppConfig config) => SaveOrThrow(Paths.ConfigFile, config);

    internal static void SaveOrThrow(string path, AppConfig config)
    {
        var json = JsonSerializer.Serialize(config, Options);
        lock (SaveLock)
            WriteAtomically(path, path + ".bak", json);
    }

    internal static void WriteAtomically(string path, string backupPath, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temp, content);
            for (var attempt = 0; ; attempt++)
            {
                try
                {
                    if (File.Exists(path))
                        File.Replace(temp, path, backupPath, ignoreMetadataErrors: true);
                    else
                        File.Move(temp, path);
                    return;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    if (attempt < RetryDelaysMs.Length)
                    {
                        Thread.Sleep(RetryDelaysMs[attempt]);
                        continue;
                    }
                    try { if (File.Exists(path)) File.Copy(path, backupPath, overwrite: true); }
                    catch (Exception backupEx) when (backupEx is IOException or UnauthorizedAccessException) { }
                    try { File.Move(temp, path, overwrite: true); }
                    catch (Exception moveEx) when (moveEx is IOException or UnauthorizedAccessException)
                    {
                        try { File.WriteAllText(path, content); }
                        catch (Exception writeEx) when (writeEx is IOException or UnauthorizedAccessException)
                        {
                            throw new IOException(writeEx.Message, new AggregateException(moveEx, writeEx));
                        }
                    }
                    return;
                }
            }
        }
        finally
        {
            try { if (File.Exists(temp)) File.Delete(temp); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    internal static string RunnerListPath => Path.Combine(AppContext.BaseDirectory, "Data", "runners.json");

    /// <summary>
    /// The runner list. It is read from Data\runners.json next to the exe; if that file is missing, unreadable or
    /// broken, the copy built into the exe is used and written back, so the launcher still starts (and repairs itself).
    /// Hand edits are kept until a build ships a different list; they are then saved as runners.json.bak.
    /// </summary>
    public static List<RunnerProfile> LoadProfiles() => LoadRunnerList(RunnerListPath, ReadEmbeddedRunners());

    internal static List<RunnerProfile> LoadRunnerList(string path, string embedded)
    {
        var shippedPath = path + ".shipped";   // the built-in list the file was last written from
        var onDisk = TryReadText(path);
        if (ParseRunners(embedded) is not { } bundled)
            return onDisk == null ? new() : ParseRunners(onDisk) ?? new();
        if (onDisk == null && File.Exists(path)) return bundled;  // locked, not missing
        var shipped = TryReadText(shippedPath);

        // A Windows checkout may embed CRLF where a release built from Git used LF.
        // Compare the two bundled copies without changing the player's file.
        var sameList = shipped == embedded || shipped?.Replace("\r\n", "\n") == embedded.Replace("\r\n", "\n");

        // Older versions didn't write a marker. Without a readable baseline we
        // cannot distinguish a hand edit from a previous version's defaults.
        // Record this build as the baseline and leave a valid file byte for byte.
        if (onDisk != null && (onDisk == embedded || sameList || shipped == null || ParseRunners(shipped) == null)
            && ParseRunners(onDisk) is { } kept)
        {
            if (!sameList) TryWrite(shippedPath, embedded, File.Exists(shippedPath));
            return kept;
        }

        // Replace and back up in one operation. A failed backup must leave the only copy of a hand edit intact.
        string? backup = null;
        if (onDisk != null && (onDisk != shipped || ParseRunners(onDisk) == null))
            backup = File.Exists(path + ".bak") ? $"{path}.{Guid.NewGuid():N}.bak" : path + ".bak";
        if (TryWrite(path, embedded, onDisk != null, backup))
            TryWrite(shippedPath, embedded, File.Exists(shippedPath));
        return bundled;
    }

    internal static List<RunnerProfile>? ParseRunners(string json)
    {
        try
        {
            var list = JsonSerializer.Deserialize<List<RunnerProfile>>(json);
            if (list is not { Count: > 0 }) return null;
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var profile in list)
            {
                if (profile == null || string.IsNullOrWhiteSpace(profile.Id)) return null;
                // Reserved entries are reported individually at startup. Even two
                // such entries must not trigger repair of the entire player file.
                if (RunnerRegistry.IsProfileId(profile.Id) && !ids.Add(profile.Id)) return null;
            }

            return list;
        }
        catch (JsonException) { return null; }
    }

    private static string? TryReadText(string path)
    {
        try { return File.ReadAllText(path); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    internal static bool TryWrite(string path, string text, bool replace, string? backup = null)
    {
        var temp = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(temp, text);
            if (replace) File.Replace(temp, path, backup);
            else File.Move(temp, path);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            try { File.Delete(temp); }
            catch (Exception cleanup) when (cleanup is IOException or UnauthorizedAccessException) { }
            return false;
        }
    }

    private static string ReadEmbeddedRunners()
    {
        using var stream = typeof(ConfigService).Assembly.GetManifestResourceStream("Data/runners.json");
        if (stream == null) return "[]";
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
