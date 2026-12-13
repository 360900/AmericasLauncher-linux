// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

// The card that tells the player why a game run failed and what to do (Services\RunProblems.cs).
public partial class MainWindow
{
    /// <summary>Writes the problem to the runner's log and shows it in the window. Safe from any thread.</summary>
    private void ShowRunProblem(RunProblem? problem, Action<string> log)
    {
        if (problem == null) return;
        log("[!!] " + problem.Title);
        log("     " + problem.Fix);
        Dispatcher.BeginInvoke(() =>
        {
            RunProblemTitle.Text = Localizer.T(problem.Title);
            RunProblemFix.Text = Localizer.T(problem.Fix);
            RunProblemCard.Visibility = Visibility.Visible;
        });
    }

    private void HideRunProblem() => RunProblemCard.Visibility = Visibility.Collapsed;

    private void RunProblemClose_Click(object sender, RoutedEventArgs e) => HideRunProblem();
}
