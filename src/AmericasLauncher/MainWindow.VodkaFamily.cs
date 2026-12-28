// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Vodka (NVIDIA, on Other Runners) and Vodka-RDNA (AMD Radeon, on Launch Game) share one profile panel.
/// Switching cards changes the shader compilation warning. Dismissing it only affects that runner.
/// </summary>
public partial class MainWindow
{
    private static bool IsBogdy(RunnerProfile? profile) => profile?.Definition.Id == RunnerIds.Bogdy;

    private const string VodkaRdnaFirstLaunchText =
        "First launch only: Vodka-RDNA compiles shaders on your AMD card. It can take about 10 to 25 minutes, and loads are slow, so don't close it. " +
        "Press A (or Enter) at the start screen. If the game closes during the first start, start it again: what was compiled is kept, and later starts take under a minute. " +
        "If the card resets during the first start, start it again. Keep your AMD Adrenalin driver up to date. Use FSR: the DLSS options need an NVIDIA card.";

    /// <summary>
    /// The data folder of a Vodka family runner under %APPDATA% (app.vglalala.vodka-rdna, app.kovak), or the folder its
    /// launch options point KOVAK_DATA_DIR / LARP_DATA_DIR to. Used by the Saves found list.
    /// </summary>
    private string FamilyDataFolder(string id)
    {
        var profile = id == RunnerIds.Kovak ? RuntimeKovakProfile() : RuntimeVodkaRdnaProfile();
        if (profile != null) return VodkaDataHome(profile) ?? Path.Combine(RunnerService.VodkaRootFor(profile), "data");
        return Path.Combine(id == RunnerIds.Kovak ? RunnerService.KovakRoot : RunnerService.VodkaRdnaRoot, "data");
        // (Vodka Continued is handled by its own profile above.)
    }

    // Keep Vodka's original XAML text in Tag so switching back from RDNA restores the correct warning.
    // CNF has its own text block because its status can refresh while a Vodka card is visible.
    private void UpdateVodkaFirstLaunchText(RunnerProfile profile)
    {
        if (VodkaFirstLaunchText == null) return;
        VodkaFirstLaunchText.Tag ??= VodkaFirstLaunchText.Text;
        VodkaFirstLaunchText.Text = profile.Definition.Id == RunnerIds.VodkaRdna
            ? Localizer.T(VodkaRdnaFirstLaunchText)
            : (string)VodkaFirstLaunchText.Tag;
    }
}
