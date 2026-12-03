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
    private static string JsonText(System.Text.Json.JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) && v.ValueKind == System.Text.Json.JsonValueKind.String ? v.GetString() ?? "" : "";

    /// <summary>
    /// Install old: lists every Darner version in link-for-darner/link.txt (the first line is the newest),
    /// and downloads the one that is clicked into a folder the user picks.
    /// </summary>
    private async Task ShowNvidiaOldReleasesAsync()
    {
        if (_nvidiaBusy || _nvidiaRunning) return;

        var releases = new List<(string Tag, string Label, string Url)>();
        _nvidiaBusy = true;
        UpdateNvidiaState();
        NvidiaStatusText.Text = "Loading releases...";
        try
        {
            foreach (var (tag, url) in await GetNvidiaLinksAsync())
                releases.Add((tag, tag, url));
        }
        catch (Exception ex)
        {
            LocBox.Show("Could not load the releases: " + ex.Message, "Install old", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        finally
        {
            _nvidiaBusy = false;
            UpdateNvidiaState();
        }

        if (releases.Count == 0)
        {
            LocBox.Show("No releases with a darner.exe were found.", "Install old", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = NewDialog("Install an older version", 520, 560);
        var list = new StackPanel();
        foreach (var (tag, label, url) in releases)
        {
            var installed = string.Equals(tag, _config.NvidiaTag, StringComparison.OrdinalIgnoreCase);
            var button = new Button
            {
                Content = installed ? $"{label}  (installed)" : label,
                Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6),
                ToolTip = tag
            };
            button.Click += async (_, _) =>
            {
                win.Close();
                await NvidiaInstallAsync(tag, url);
            };
            list.Children.Add(button);
        }
        var scroll = new ScrollViewer { Content = list, Height = 410, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var close = new Button { Content = "Close", Style = (Style)FindResource("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new UIElement[] { Txt("Choose a release of darner.exe to download:", 14, "#F8FAFC"), scroll }, close);
        win.ShowDialog();
    }
}
