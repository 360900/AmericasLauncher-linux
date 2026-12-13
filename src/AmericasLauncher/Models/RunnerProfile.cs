// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace AmericasLauncher.Models;

public enum RunnerHealthState
{
    NotInstalled,
    UpToDate,
    UpdateAvailable,
    Broken,
    Installed    // present on disk, but no update result is available
}

public sealed class Dependency
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";

    /// <summary>winget package id, e.g. "Git.Git".</summary>
    [JsonPropertyName("wingetId")] public string WingetId { get; set; } = "";

    /// <summary>"command:&lt;exe&gt;" (found via PATH) or "vsbuildtools".</summary>
    [JsonPropertyName("check")] public string Check { get; set; } = "";

    /// <summary>Optional installer arguments passed through winget's --override.</summary>
    [JsonPropertyName("wingetOverride")] public string? WingetOverride { get; set; }
}

/// <summary>One recommended environment variable of a runner, with what it does.</summary>
public sealed class RecommendedSetting
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("value")] public string Value { get; set; } = "";
    [JsonPropertyName("desc")] public string Description { get; set; } = "";
}

/// <summary>The settings a runner's own project recommends for one kind of graphics card.</summary>
public sealed class RecommendedPreset
{
    [JsonPropertyName("summary")] public string Summary { get; set; } = "";

    /// <summary>Arguments added after the runner's own launch arguments.</summary>
    [JsonPropertyName("args")] public string Args { get; set; } = "";

    [JsonPropertyName("env")] public List<RecommendedSetting> Env { get; set; } = new();
}

public sealed class RunnerProfile : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private RunnerHealthState _healthState = RunnerHealthState.NotInstalled;

    [JsonIgnore]
    public RunnerHealthState HealthState
    {
        get => _healthState;
        set
        {
            if (_healthState == value) return;
            _healthState = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HealthState)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StatusColor)));
        }
    }

    [JsonIgnore]
    public string StatusColor => HealthState switch
    {
        RunnerHealthState.Installed => "#94A3B8",
        RunnerHealthState.UpToDate => "#4ADE80",        // Green: Color.Success in the theme
        RunnerHealthState.Broken => "#F87171",          // Red: Color.Danger in the theme
        RunnerHealthState.UpdateAvailable => "#F0C850", // Yellow: Color.Warning in the theme
        _ => "#0F172A"                                  // Black (Not Installed)
    };
    [JsonPropertyName("id")] public string Id { get; set; } = "";

    private string _name = "";

    [JsonPropertyName("name")]
    public string Name
    {
        get => _name;
        set
        {
            if (_name == value) return;
            _name = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
        }
    }

    /// <summary>The three Custom Runner slots: their names can be changed on the Launch page.</summary>
    [JsonIgnore]
    public bool IsCustom => Id.StartsWith("custom", StringComparison.OrdinalIgnoreCase);
    /// <summary>Starred on the Launch page (from AppConfig.FavoriteRunnerIds; set when the list is built).</summary>
    private bool _isFavorite;

    [JsonIgnore]
    public bool IsFavorite
    {
        get => _isFavorite;
        set
        {
            if (_isFavorite == value) return;
            _isFavorite = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsFavorite)));
        }
    }

    /// <summary>The "Add Custom Runner" entry at the end of the Launch list: not a runner, never selected.</summary>
    public const string AddCustomItemId = "__add_custom";

    [JsonIgnore] public bool IsAddItem => Id == AddCustomItemId;

    /// <summary>
    /// Darner, FoxHound and ReVIctory: they come as a release, so the generic runner code (git, build, launch) skips
    /// them. Darner is installed, started and set up by its own page (Launch > Darner) and is listed on Launch too;
    /// FoxHound and ReVIctory have no page and are handled on the Launch page alone.
    /// </summary>
    [JsonIgnore] public bool IsPageRunner => Id.Equals("nvidia", StringComparison.OrdinalIgnoreCase)
        || Id.Equals("foxhound", StringComparison.OrdinalIgnoreCase)
        || Id.Equals("revictory", StringComparison.OrdinalIgnoreCase)
        || Id.Equals("minixs", StringComparison.OrdinalIgnoreCase);

    /// <summary>Who made it, shown after the name on the Launch page ("  by ..."). Empty for most runners.</summary>
    [JsonIgnore] public string Author { get; set; } = "";

    /// <summary>Shows a "New" badge beside the name on the Launch page.</summary>
    [JsonPropertyName("isNew")] public bool IsNew { get; set; }
    [JsonPropertyName("gitUrl")] public string GitUrl { get; set; } = "";
    [JsonPropertyName("branch")] public string? Branch { get; set; }
    [JsonPropertyName("dependencies")] public List<Dependency> Dependencies { get; set; } = new();

    /// <summary>Commands run (via cmd.exe) inside the cloned source folder.</summary>
    [JsonPropertyName("buildCommands")] public List<string> BuildCommands { get; set; } = new();

    /// <summary>Path of the built executable, relative to the source folder.</summary>
    [JsonPropertyName("exe")] public string Exe { get; set; } = "";

    /// <summary>Recommended settings by graphics card: "amd", "nvidia", or "both" when the project names no difference.</summary>
    [JsonPropertyName("recommended")] public Dictionary<string, RecommendedPreset> Recommended { get; set; } = new();

    /// <summary>The preset for the chosen graphics card ("amd" or "nvidia"); the "both" preset when there is no card-specific one.</summary>
    public RecommendedPreset? PresetFor(string gpu) =>
        Recommended.TryGetValue(gpu, out var p) ? p : Recommended.TryGetValue("both", out var b) ? b : null;

    /// <summary>The card the runner is best with, from its "Best with ..." note; AMD when unknown.</summary>
    [JsonIgnore] public string DefaultGpu =>
        (Notes ?? "").Contains("Nvidia", StringComparison.OrdinalIgnoreCase) ? "nvidia" : "amd";
   
    /// <summary>Arguments for the built executable. Supports {gameFolder} and {gameExe}.</summary>
    [JsonPropertyName("launchArgs")] public string LaunchArgs { get; set; } = "";

    /// <summary>True when the runner can choose between Xbox Series S and Series X (all VIctory forks and XCL).</summary>
    [JsonIgnore] public bool SupportsConsole => UsesConsoleEnv || IsNativeLinux || LaunchArgs.Contains("--execute");

    /// <summary>XCL picks the console from the XCL_DEVICE_TYPE environment variable; VIctory forks use --console.</summary>
    [JsonIgnore] public bool UsesConsoleEnv => string.Equals(Id, "xcl", StringComparison.OrdinalIgnoreCase);

    [JsonPropertyName("notes")] public string? Notes { get; set; }

    /// <summary>
    /// "linux": a native Linux runner, listed on Linux only. Its build commands run in bash as written (not translated
    /// for cargo-xwin) and <see cref="Launch"/> is started directly, not through Proton. Empty: a Windows runner.
    /// </summary>
    [JsonPropertyName("platform")] public string Platform { get; set; } = "";

    /// <summary>Native Linux runners: the program to start, relative to the source folder, with <see cref="LaunchArgs"/>.</summary>
    [JsonPropertyName("launch")] public string Launch { get; set; } = "";

    /// <summary>Optional bash command, run in the source folder, that stops the runner (after its processes are stopped).</summary>
    [JsonPropertyName("stopCommand")] public string StopCommand { get; set; } = "";

    [JsonIgnore] public bool IsNativeLinux => string.Equals(Platform, "linux", StringComparison.OrdinalIgnoreCase);

    /// <summary>Whether this runner can run on the current operating system.</summary>
    [JsonIgnore] public bool RunsHere => Platform.Length == 0 || (IsNativeLinux && OperatingSystem.IsLinux());

    public override string ToString() => Name;
}
