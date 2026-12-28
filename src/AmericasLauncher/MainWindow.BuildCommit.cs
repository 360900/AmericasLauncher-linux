// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
#endif

namespace AmericasLauncher;

// The build's git commit, shown at the bottom of Settings > General so a player can say which build they run.
public partial class MainWindow
{
    private void ShowBuildCommit()
    {
        if (BuildCommitText == null) return;
        var version = typeof(MainWindow).Assembly.GetName().Version?.ToString() ?? "";
        BuildCommitText.Text = $"Version {version}  ·  commit {BuildInfo.Commit}";
    }

    private void BuildCommitCopy_Click(object sender, RoutedEventArgs e)
    {
        try { Clipboard.SetText(BuildInfo.Commit); }
        catch (System.Runtime.InteropServices.ExternalException) { }
    }
}
