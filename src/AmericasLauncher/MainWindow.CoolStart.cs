// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    private bool CanResetStorage()
    {
        if (IsEnabled && !LauncherBusy) return true;
        LocBox.Show("Wait for the current operation or game to finish before resetting storage.",
            "Cool Start", MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    // The local save library lives under Paths.Root. Never remove that root or a folder the
    // user supplied for a cache, game or runner. Only consider known builds and default caches.
    private Dictionary<string, Action> CoolStartTargets()
    {
        var targets = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase);
        void Add(string path, Action forget)
        {
            if (CanResetDirectory(path)) targets[path] = forget;
        }

        if (string.IsNullOrWhiteSpace(RunnerService.CustomRunnersRoot))
        {
            foreach (var profile in _profiles.Where(p => !p.IsPageRunner))
            {
                if (string.IsNullOrWhiteSpace(profile.Id) || profile.Id is "." or ".."
                    || profile.Id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) continue;
                Add(RunnerService.SourceDir(profile), () => _config.InstalledVersions.Remove(profile.Id));
            }
        }
        if (string.IsNullOrWhiteSpace(FoxHoundFolderOverride) && FoxHoundInstalled)
            Add(FoxHoundRoot, () => _config.FoxHoundTag = "");
        if (string.IsNullOrWhiteSpace(CnfFolderOverride) && CnfFilesPresentIn(CnfDefaultFolder))
            Add(CnfDefaultFolder, () => _config.CnfTag = "");
        if (string.IsNullOrWhiteSpace(CnfCommunityFolderOverride) && CnfFilesPresentIn(CnfCommunityDefaultFolder))
            Add(CnfCommunityDefaultFolder, () => _config.CnfCommunityTag = "");
        if (string.IsNullOrWhiteSpace(CnfAmdFolderOverride) && CnfFilesPresentIn(CnfAmdDefaultFolder))
            Add(CnfAmdDefaultFolder, () => _config.CnfAmdTag = "");
        if (!Paths.IsPortable && CnfFilesPresentIn(CnfGimzzyFolder)) Add(CnfGimzzyFolder, () => _config.CnfGimzzyTag = "");

        var defaults = Paths.IsPortable ? new[] { "victory" } : new[] { "darner", "victory", "xcl", "revictory" };
        foreach (var name in defaults)
            Add(Path.Combine(Paths.DataHome, name, "cache"), () => { });
        if (string.IsNullOrWhiteSpace(RunnerService.VodkaRoot)) Add(VodkaCacheDir(), () => { });
        return targets;
    }

    private bool CanResetDirectory(string path)
    {
        if (!Directory.Exists(path) || !AtOrUnder(path, Paths.DataHome) || ProtectedStoragePath(path)) return false;
        foreach (var other in new[] { _config.GameFolder, _config.GameExe, _config.NvidiaFolder, _config.ReVIctoryFolder,
                     RunnerService.CustomCacheRoot, RunnerService.CustomRunnersRoot, RunnerService.VodkaRoot, FoxHoundFolderOverride,
                     CnfFolderOverride, CnfCommunityFolderOverride, CnfAmdFolderOverride }.Concat(LinkedFolders()))
        {
            if (AtOrUnder(path, other) || AtOrUnder(other, path)) return false;
        }
        return Paths.IsPortable || !AtOrUnder(path, AppContext.BaseDirectory);
    }

    private bool ConfirmCoolStart(IEnumerable<string> targets)
    {
        var win = NewDialog("Cool Start", 560, 390);
        win.SizeToContent = SizeToContent.Height;
        win.ResizeMode = ResizeMode.NoResize;
        var remove = new Button { Content = "Delete", Style = (Style)FindResource("QuietDangerButton"),
            Padding = new Thickness(18, 8, 18, 8), Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Style = (Style)FindResource("SecondaryButton"),
            Padding = new Thickness(18, 8, 18, 8), IsDefault = true, IsCancel = true };
        remove.Click += (_, _) => win.DialogResult = true;
        var paths = Txt(string.Join("\n\n", targets), 12, "Text.Secondary");
        paths.FlowDirection = FlowDirection.LeftToRight;
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("Remove the builds and caches listed below?", 15, "Text.Heading"),
            Txt("This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept."),
            new ScrollViewer { Content = paths, MaxHeight = 220, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
        }, remove, cancel);
        win.Loaded += (_, _) => cancel.Focus();
        return win.ShowDialog() == true;
    }
}
