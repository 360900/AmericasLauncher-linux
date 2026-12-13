// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

internal sealed record ModReport(string Build, string Name, int Yes, int Total)
{
    // The same threshold used by the Portwatch shelf. Keep the sample size visible.
    public bool Positive => Yes >= Total * 0.75;
    public string Label => $"{Name}  {Yes}/{Total}";
}

internal sealed record PortwatchMod(string Id, string Name, string Repo, string Host, string Category,
    string[] Also, string Description, string Version, int Likes, int Stars, DateTimeOffset Listed,
    IReadOnlyList<ModReport> Reports)
{
    public string ProjectUrl => $"https://portwatch-vi.xyz/mods/#{Uri.EscapeDataString(Id)}";
    public string RepoUrl => $"https://{Host}/{Repo}";
    public string Author => Repo.Split('/')[0];
    public string? BuiltIn => (Host + "/" + Repo).ToLowerInvariant() switch
    {
        "github.com/joeplenty/menyoo-dx12" => "Menyoo DX12",
        "github.com/acdevkit/kerosene" => "Kerosene",
        "github.com/sumo1433/sumonoir-achievements" => "SumoNoir Achievements",
        "github.com/kunaiss/gta-6-custom-radio-station" => "Custom Radio",
        "gitlab.com/worldsmithvi/worldsmithtrainervi" => "World Smith",
        "github.com/dashdogy/mfg-unlocker" => "MFG Unlocker",
        _ => null
    };

    public bool CanCheckRelease => Host == "github.com" && Category != "launchers" && BuiltIn == null
        && !Repo.Equals("letilav0/VISE", StringComparison.OrdinalIgnoreCase); // Loader setup replaces files beside the executable.

    public bool Matches(string search, string? category, string? build)
    {
        if (category != null && Category != category && !Also.Contains(category)) return false;
        if (build != null && !Reports.Any(r => r.Build == build && r.Positive)) return false;
        return search.Length == 0 || Name.Contains(search, StringComparison.OrdinalIgnoreCase)
            || Repo.Contains(search, StringComparison.OrdinalIgnoreCase)
            || Description.Contains(search, StringComparison.OrdinalIgnoreCase);
    }
}

internal sealed record PortwatchCatalog(IReadOnlyList<PortwatchMod> Mods, bool SnapshotOnly)
{
    internal static readonly Dictionary<string, string> Categories = new()
    {
        ["menus"] = "Mod menus", ["hooks"] = "Script hooks", ["graphics"] = "Graphics",
        ["fixes"] = "Fixes", ["fun"] = "Fun", ["multiplayer"] = "Multiplayer",
        ["launchers"] = "Launchers", ["other"] = "Other"
    };

    // The published snapshot supplies descriptions, release tags and hidden/archived flags.
    // The public Lab feed supplies the current listings and compatibility votes, not download URLs.
    internal static PortwatchCatalog Parse(JsonElement snapshot, JsonElement live)
    {
        bool hasLive = HasMods(live);
        if (!hasLive && !HasMods(snapshot)) throw new InvalidDataException("Could not load the Portwatch catalog.");
        var saved = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
        if (HasMods(snapshot))
            foreach (var entry in snapshot.GetProperty("mods").EnumerateArray())
                if (Text(entry, "id", 100) is { Length: > 0 } id) saved[id] = entry;

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var mods = new List<PortwatchMod>();
        foreach (var row in (hasLive ? live : snapshot).GetProperty("mods").EnumerateArray())
        {
            var id = Text(row, "id", 100);
            string status = Text(row, "status");
            if (!Slug.IsMatch(id) || (hasLive || status.Length != 0) && status != "listed") continue;
            saved.TryGetValue(id, out var original);
            var gh = Field(original, "gh");
            if (Flag(row, "hidden") || Flag(row, "archived") || Flag(row, "disabled") ||
                Flag(original, "hidden") || Flag(gh, "archived") || Flag(gh, "disabled")) continue;

            string repo = Text(row, "repo", 220);
            string name = Text(row, "name", 140);
            if (!Repository.IsMatch(repo) || name == "" || !seen.Add(id)) continue;
            string host = Text(row, "forge") switch
            {
                "" or "github" => "github.com", "gitlab" => "gitlab.com", "codefloe" => "codefloe.com",
                "codeberg" => "codeberg.org", _ => ""
            };
            if (host == "") continue;
            if (original.ValueKind != JsonValueKind.Undefined &&
                !string.Equals(repo, Text(original, "repo"), StringComparison.OrdinalIgnoreCase))
                gh = default; // A renamed listing must not inherit another project's metadata.

            string category = Text(row, "category");
            string[] also = ArrayField(row, "also").Where(x => x.ValueKind == JsonValueKind.String)
                .Select(x => x.GetString()!).Where(Categories.ContainsKey).Distinct().ToArray();
            var reports = new List<ModReport>();
            foreach (var w in ArrayField(row, "works"))
            {
                string build = Text(w, "build", 100);
                int total = Number(w, "n"), yes = Number(w, "yes", -1);
                if (build.Length == 0 || total < 1 || yes < 0 || yes > total) continue;
                reports.Add(new(build, Text(w, "name", 80) is { Length: > 0 } n ? n : build, yes, total));
            }

            string summary = Text(row, "summary", 600);
            if (summary == "") summary = Text(gh, "description", 600);
            if (summary == "") summary = Text(gh, "lead", 600);
            string version = Text(Field(gh, "release"), "tag", 80);
            if (version == "") version = Text(ArrayField(row, "releases").FirstOrDefault(), "version", 80);
            DateTimeOffset.TryParse(Text(row, "listedAt"), out var listed);
            mods.Add(new(id, name, repo, host, Categories.ContainsKey(category) ? category : "other", also,
                summary, version, Number(row, "likes"), Number(gh, "stars"), listed,
                reports.OrderByDescending(r => r.Total).ToArray()));
        }
        return new(mods, !hasLive);
    }

    private static readonly Regex Slug = new(@"^[a-zA-Z0-9][a-zA-Z0-9_.-]*$", RegexOptions.CultureInvariant);
    internal static readonly Regex Repository = new(@"\A[a-zA-Z0-9][a-zA-Z0-9._-]*/[a-zA-Z0-9_][a-zA-Z0-9._-]*\z", RegexOptions.CultureInvariant);

    internal static bool HasMods(JsonElement json) => Field(json, "mods").ValueKind == JsonValueKind.Array;
    internal static JsonElement Field(JsonElement item, string key) =>
        item.ValueKind == JsonValueKind.Object && item.TryGetProperty(key, out var value) ? value : default;
    internal static bool Flag(JsonElement item, string key) => Field(item, key).ValueKind == JsonValueKind.True;
    internal static IEnumerable<JsonElement> ArrayField(JsonElement item, string key) =>
        Field(item, key) is { ValueKind: JsonValueKind.Array } value ? value.EnumerateArray() : [];
    internal static string Text(JsonElement item, string key, int limit = 256)
    {
        if (Field(item, key) is not { ValueKind: JsonValueKind.String } value) return "";
        var s = value.GetString()!.Trim();
        return s.Length > limit || s.Any(c => char.IsControl(c) || c is >= '\u202a' and <= '\u202e' or >= '\u2066' and <= '\u2069') ? "" : s;
    }
    private static int Number(JsonElement item, string key, int fallback = 0) =>
        Field(item, key) is { ValueKind: JsonValueKind.Number } n && n.TryGetInt32(out int i) && i >= 0 ? i : fallback;
}
