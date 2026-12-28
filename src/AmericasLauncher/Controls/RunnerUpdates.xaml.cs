// SPDX-License-Identifier: GPL-2.0-only
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher.Controls;

public partial class RunnerUpdates : UserControl
{
    /// <summary>Initializes the update controls shared by Launch Game and Other Runners.</summary>
    public RunnerUpdates() => InitializeComponent();

    /// <summary>Runs one batch at a time for this panel and shows an empty state when no runners are installed.</summary>
    internal async Task CheckAsync(IReadOnlyList<RunnerUpdateCheck> checks)
    {
        if (!CheckButton.IsEnabled) return;
        StatusRow.Visibility = Visibility.Visible;
        if (checks.Count == 0)
        {
            Summary.Text = Localizer.T("No installed runners");
            Summary.ToolTip = null;
            Summary.SetResourceReference(TextBlock.ForegroundProperty, "Text.Tertiary");
            return;
        }

        Bar.Maximum = checks.Count;
        ShowProgress(0);
        SetChecking(true);
        try
        {
            var results = await RunnerUpdateCheck.RunAsync(checks, ShowProgress);
            ShowResults(results);
        }
        finally
        {
            SetChecking(false);
        }
    }

    /// <summary>Swaps the summary and progress row and prevents a second click while checks are running.</summary>
    private void SetChecking(bool checking)
    {
        CheckButton.IsEnabled = !checking;
        CheckButton.Content = Localizer.T(checking ? "Checking for updates..." : "Check for all updates");
        ProgressRow.Visibility = checking ? Visibility.Visible : Visibility.Collapsed;
        Summary.Visibility = checking ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>Counts every completed check, including failures, toward the batch total.</summary>
    private void ShowProgress(int completed)
    {
        Bar.Value = completed;
        Count.Text = $"{completed} / {Bar.Maximum}";
    }

    /// <summary>Shows update counts and completion time, grouping failed and skipped checks under "Not checked".</summary>
    private void ShowResults(IEnumerable<(string Name, UpdateStatus Status)> results)
    {
        var updates = new List<string>();
        var uncheckedRunners = new List<string>();
        foreach (var (name, status) in results)
        {
            if (status == UpdateStatus.UpdateAvailable) updates.Add(name);
            else if (status != UpdateStatus.UpToDate) uncheckedRunners.Add(name);
        }

        var labels = new List<string>();
        var details = new List<string>();
        AddGroup("Updates", updates);
        AddGroup("Not checked", uncheckedRunners);

        var allCurrent = labels.Count == 0;
        if (allCurrent) labels.Add(Localizer.T("Up to date"));
        labels.Add(DateTime.Now.ToString("t"));
        Summary.Text = string.Join("  ·  ", labels);
        Summary.ToolTip = allCurrent ? null : string.Join(Environment.NewLine, details);
        Summary.SetResourceReference(TextBlock.ForegroundProperty, allCurrent ? "Status.Success" : "Status.Warning");

        // Show the count in the panel and the runner names in its tooltip.
        void AddGroup(string label, List<string> names)
        {
            if (names.Count == 0) return;
            var title = Localizer.T(label);
            labels.Add($"{title}: {names.Count}");
            details.Add($"{title}: {string.Join(", ", names)}");
        }
    }
}
