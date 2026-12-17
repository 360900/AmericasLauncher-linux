using System.IO;
// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The Vodka family on the Larp Based page: Vodka (NVIDIA) and Vodka-RDNA (AMD Radeon) are two cards with the same
/// launcher panel. Which one the panel shows is _vodkaFamilyId; the warning under the card follows it.
/// </summary>
public partial class MainWindow
{
    /// <summary>VIctory - Bogdy: on the Larp Based page, not in the Launch list.</summary>
    private static bool IsBogdy(RunnerProfile? profile) => profile?.Id == "victory-bogdy";

    /// <summary>The Vodka family card the panel shows: "vodka" or "vodka-rdna".</summary>
    private string _vodkaFamilyId = "vodka";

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
        var profile = id == "kovak" ? RuntimeKovakProfile() : RuntimeRdnaProfile();
        if (profile != null) return VodkaDataHome(profile) ?? Path.Combine(RunnerService.VodkaRootFor(profile), "data");
        return Path.Combine(id == "kovak" ? RunnerService.KovakRoot : RunnerService.VodkaRdnaRoot, "data");
    }

    /// <summary>The first-launch note is Vodka's and Vodka-RDNA's; VIctory - Bogdy has none.</summary>
    private void UpdateVodkaNoticeVisibility() =>
        VodkaFirstLaunchCard.Visibility = _vodkaFamilyId is "vodka" or "vodka-rdna" && FirstLaunchNoticeShown(_vodkaFamilyId)
            ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>Vodka-RDNA's warning in the first-launch note; Vodka's own text is kept (in Tag) and shown again for Vodka.</summary>
    private void ApplyVodkaFamilyTexts()
    {
        if (CnfFirstLaunchText == null) return;
        CnfFirstLaunchText.Tag ??= CnfFirstLaunchText.Text;
        CnfFirstLaunchText.Text = _vodkaFamilyId == "vodka-rdna"
            ? Localizer.T(VodkaRdnaFirstLaunchText)
            : (string)CnfFirstLaunchText.Tag;
    }
}
