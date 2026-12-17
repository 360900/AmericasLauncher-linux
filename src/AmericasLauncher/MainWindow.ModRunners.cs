// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Shared by the mods that install a file into a runner's mods folder (VarIable Weather, SixM): which runners
/// they are offered for, where each runner's mods folder is, and the GitHub release helpers.
/// Modmee and the others keep their own runner lists; these five are the runners the new mods support.
/// </summary>
public partial class MainWindow
{
    internal static readonly string[] ModRunnerNames = ["Vodka", "Vodka-RDNA", "Project-Kovak", "VIctory - Bogdy", "Larpcity (Community)", "Larp-AMD", "Gimzzy", "MiniXS"];

    /// <summary>The mods folder of a runner: Vodka's root\mods (LARP_MODS_DIR), beside bin for the CNF runners, and MiniXS's mods folder.</summary>
    private string? ModsDirFor(string runnerName) => runnerName switch
    {
        "Vodka" => RunnerService.VodkaModsDirectory,
        "Vodka-RDNA" => Path.Combine(RunnerService.VodkaRdnaRoot, "mods"),
        "Project-Kovak" => Path.Combine(RunnerService.KovakRoot, "mods"),
        "VIctory - Bogdy" => Path.Combine(BogdyPackage.Root, "mods"),
        "Larpcity (Community)" => CnfCommunityModsPath,
        "Larp-AMD" => CnfAmdModsPath,
        "Gimzzy" => CnfGimzzyModsPath,
        "MiniXS" => Path.Combine(MiniXsService.Dir, "mods"),
        _ => null,
    };

    /// <summary>Asks which of the supported runners to use (only those with a game exe, or the mod installed when <paramref name="usable"/> says so).</summary>
    private (MenyooRunner Runner, string Dir)? PickModRunner(string title, Func<MenyooRunner, string, bool> usable, string noneText) =>
        MenyooAskRunner(title, (r, dir) => ModRunnerNames.Contains(r.Name) && ModsDirFor(r.Name) != null && usable(r, dir), noneText);

    /// <summary>Downloaded files and release calls use one client that identifies the launcher, as GitHub requires.</summary>
    private static HttpClient ModHttpClient()
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        return client;
    }

    /// <summary>The download URL of the release asset whose name matches, or null.</summary>
    private static string? FindAssetUrl(JsonElement release, Func<string, bool> nameMatches)
    {
        if (!release.TryGetProperty("assets", out var assets)) return null;
        foreach (var asset in assets.EnumerateArray())
        {
            var name = asset.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
            if (nameMatches(name) && asset.TryGetProperty("browser_download_url", out var url))
                return url.GetString();
        }
        return null;
    }

    private static string TagOfRelease(JsonElement release) =>
        release.TryGetProperty("tag_name", out var t) ? t.GetString() ?? "" : "";

    /// <summary>Shows a list of releases with one radio each (the newest selected) and returns the one picked, or null.</summary>
    private (string Tag, JsonElement Release)? PickRelease(string title, List<JsonElement> releases, string groupName)
    {
        var tags = releases.Select(r => TagOfRelease(r)).ToList();
        var radios = tags.Select((tag, i) => new RadioButton
        {
            Content = tag,
            GroupName = groupName,
            IsChecked = i == 0,
            Margin = new Thickness(0, 0, 0, 6),
            Foreground = ThemeBrushes.Get("Text.Primary"),
        }).ToList();
        var ok = new Button { Content = "Install", Style = (Style)FindResource("PatriotBlueButton"), Padding = new Thickness(18, 8, 18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(title, 420, 420);
        (string, JsonElement)? chosen = null;
        ok.Click += (_, _) =>
        {
            var idx = radios.FindIndex(r => r.IsChecked == true);
            if (idx >= 0) chosen = (tags[idx], releases[idx]);
            win.Close();
        };
        var stack = new StackPanel();
        foreach (var r in radios) stack.Children.Add(r);
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Choose a release:", 14, "Text.Heading"),
            new ScrollViewer { Content = stack, MaxHeight = 280, VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
        }, ok, cancel);
        win.ShowDialog();
        return chosen;
    }

    /// <summary>The mod can't write its files while the game runs (Vodka's build and the game hold them).</summary>
    private bool ModBusy() => _launchCts != null || Progress.IsIndeterminate;
}
