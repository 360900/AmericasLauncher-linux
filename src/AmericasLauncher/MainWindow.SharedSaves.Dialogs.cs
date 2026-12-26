// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;
using Runner = AmericasLauncher.Services.SharedSaves.Runner;
using Slot = AmericasLauncher.Services.SaveBackupStore.SharedSlot;

namespace AmericasLauncher;

public partial class MainWindow
{
    private bool _choosingSharedSaves;
    private bool _updatingSharedSwitch;

    // UI Automation changes IsChecked without raising Click. Ignore only the updates
    // we make to show the committed state, so mouse, keyboard and automation agree.
    private void ShowSharedSwitch(bool? enabled)
    {
        _updatingSharedSwitch = true;
        try { SharedSavesToggle.IsChecked = enabled; }
        finally { _updatingSharedSwitch = false; }
    }

    private async void SharedSavesToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (_updatingSharedSwitch) return;
        bool enable = SharedSavesToggle.IsChecked == true;
        ShowSharedSwitch(!enable);
        if (_choosingSharedSaves || _switchingSaves) return;
        string? warning = null;
        _choosingSharedSaves = true;
        try
        {
            RefreshSharedSaveFolder();
            await Task.Yield(); // Let the input event finish before opening a modal dialog.
            if (!SharedSavesToggle.IsVisible) return;
            if (SaveRestoreBlockedByGameOrBusy())
            {
                LocBox.Show("Close the game and wait for save or folder operations to finish first.", "Shared saves",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (enable)
            {
                var status = await GetSharedSavesAsync();
                if (!SharedSavesToggle.IsVisible || status.Enabled || status.NeedsRecovery) return;
                if (ChooseSharedRunners(status) is not { } choice) return;
                await SetSharedSavesEnabledAsync(true, choice.Runners, choice.Start);
            }
            else
            {
                // Turning off must also work after a partial switch or with unreadable slots.
                if (_sharedSaves.Read() is not { Enabled: true } group) return;
                string prompt = Localizer.T("Restore each runner’s original saves? Shared progress will stay in this folder.")
                    + "\n\n" + string.Join(", ", group.Runners.Select(r => r.Name)) + "\n\n" + _sharedSaves.DataFolder(group);
                if (LocBox.Show(prompt, "Shared saves", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;
                await SetSharedSavesEnabledAsync(false);
            }
        }
        catch (Exception ex) { warning = ex.Message; }
        finally
        {
            _choosingSharedSaves = false;
            RefreshSharedSaveFolder();
            UpdateAutoSaveButtons();
            if (SaveBackupView.IsVisible) await RefreshSaveBackupPageAsync();
        }
        if (warning != null) LocBox.Show(warning, "Shared saves", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private async void SharedFolderView_Click(object sender, RoutedEventArgs e)
    {
        if (_choosingSharedSaves || _switchingSaves) return;
        _choosingSharedSaves = true;
        try
        {
            RefreshSharedSaveFolder();
            var status = await GetSharedSavesAsync(scanPersonal: false);
            if (!SaveFoldersPanel.IsVisible || status.StartedFrom == null) return;
            ShowSharedSlots(status.Slots, status.Folder, status);
        }
        catch (Exception ex) { LocBox.Show(ex.Message, "Shared saves", MessageBoxButton.OK, MessageBoxImage.Warning); }
        finally
        {
            _choosingSharedSaves = false;
            RefreshSharedSaveFolder();
        }
    }

    private (List<Runner> Runners, Runner? Start)? ChooseSharedRunners(SharedSaves.Status status)
    {
        bool first = status.StartedFrom == null;
        var win = SharedDialog("Shared saves");
        var body = new StackPanel();
        var apply = SharedDialogButton(first ? "Turn on" : "Resume", primary: true);
        var cancel = SharedDialogButton("Cancel");
        var rows = new List<(SharedSaves.Choice Choice, CheckBox Member, RadioButton Start, TextBlock Details)>();
        var heading = CardTitle(first ? "Choose runners" : "Resume shared saves");
        heading.Margin = new Thickness(0, 0, 0, 6);
        body.Children.Add(heading);
        if (!first)
        {
            body.Children.Add(Txt(status.Slots.MaxBy(s => s.Save.SavedAtUtc) is { } latest
                ? SlotDetails(latest) : "No readable saves", 13, "Text.Heading"));
            body.Children.Add(SharedPath(status.Folder));
        }
        body.Children.Add(Txt(first
            ? "Choose at least two runners for the same game. All saves from the starting runner will be copied."
            : "Choose at least two runners. Progress made while sharing was off stays separate."));
        body.Children.Add(Txt("Use compatible save versions. The launcher does not merge or convert saves.", 12, "Status.Attention"));
        if (!status.CanEnable)
            body.Children.Add(Txt("Start two runners for the same game and save in at least one of them.", 13, "Status.Attention"));

        foreach (var choice in status.Runners)
        {
            var runner = choice.Runner;
            var member = new CheckBox
            {
                Content = new TextBlock { Text = runner.Name, Tag = "ProperName", FlowDirection = FlowDirection.LeftToRight },
                Tag = runner.Id,
                FontWeight = FontWeights.SemiBold,
                IsChecked = !first && choice.PreviouslyIncluded && choice.Problem == null
            };
            var start = new RadioButton
            {
                Content = "Start here", GroupName = "SharedStart", Tag = runner.Id,
                Visibility = first && choice.Personal?.HasSaves == true ? Visibility.Visible : Visibility.Collapsed,
            };
            AutomationProperties.SetAutomationId(member, "SharedMember-" + runner.Id);
            AutomationProperties.SetName(member, runner.Name);
            AutomationProperties.SetAutomationId(start, "SharedStart-" + runner.Id);
            AutomationProperties.SetName(start, Localizer.T("Start here") + " · " + runner.Name);
            var line = new DockPanel();
            DockPanel.SetDock(start, Dock.Right);
            line.Children.Add(start);
            line.Children.Add(member);
            var details = Txt("", 12);
            details.Margin = new Thickness(26, 5, 0, 3);
            var path = SharedPath(runner.Folder);
            path.Margin = new Thickness(26, 0, 0, 0);
            var content = new StackPanel { Margin = new Thickness(14, 11, 14, 11) };
            content.Children.Add(line);
            content.Children.Add(details);
            content.Children.Add(path);
            body.Children.Add(Card(content, 7));
            rows.Add((choice, member, start, details));

#if AVALONIA
            start.IsCheckedChanged += (_, _) =>
            {
                if (start.IsChecked != true) return;
                if (member.IsChecked == true) UpdateSelection();
                else member.IsChecked = true;
            };
            member.IsCheckedChanged += (_, _) =>
            {
                if (member.IsChecked == true) UpdateSelection();
                else { start.IsChecked = false; UpdateSelection(); }
            };
#else
            start.Checked += (_, _) =>
            {
                if (member.IsChecked == true) UpdateSelection();
                else member.IsChecked = true;
            };
            member.Checked += (_, _) => UpdateSelection();
            member.Unchecked += (_, _) => { start.IsChecked = false; UpdateSelection(); };
#endif
        }

        if (first)
        {
            body.Children.Add(Txt("Shared save folder", 13, "Text.Heading"));
            body.Children.Add(SharedPath(status.Folder));
        }

        void UpdateSelection()
        {
            var selected = rows.Where(r => r.Member.IsChecked == true).ToList();
            var title = status.Title ?? selected.FirstOrDefault().Choice?.Runner.Title;
            foreach (var (choice, member, start, details) in rows)
            {
                var problem = choice.Problem;
                if (problem == null && title != null && !string.Equals(choice.Runner.Title, title, StringComparison.OrdinalIgnoreCase))
                    problem = "Different game title.";
                member.IsEnabled = start.IsEnabled = problem == null;
                details.Text = problem != null ? Localizer.T(problem)
                    : choice.Personal?.Slots.MaxBy(s => s.SavedAtUtc) is { } slot ? SaveDetails(slot)
                    : Localizer.T("No readable saves");
                details.FlowDirection = Localizer.RightToLeft && (problem != null || choice.Personal?.HasSaves != true)
                    ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
                details.Foreground = Themed(problem != null ? "Status.Attention" : "Text.Secondary");
            }
            apply.IsEnabled = selected.Count >= 2 && (!first || selected.Any(r => r.Start.IsChecked == true));
        }

        UpdateSelection();
        apply.Click += (_, _) => win.DialogResult = true;
        win.Content = DialogLayout(SharedScroll(body), cancel, apply);
        if (win.ShowDialog() != true) return null;
        var chosen = rows.Where(r => r.Member.IsChecked == true).Select(r => r.Choice.Runner).ToList();
        return (chosen, rows.SingleOrDefault(r => r.Start.IsChecked == true).Choice?.Runner);
    }

    private static string SaveDetails(SaveScanner.SaveSlot save)
    {
        var title = string.IsNullOrWhiteSpace(save.Title) ? save.Container : save.Title;
        return $"{title} · {SaveScanner.FormatProgress(save.Progress)} · v{save.Version} · {save.SavedAtUtc.ToLocalTime():g}";
    }

    private static string SlotDetails(Slot slot) =>
        (slot.WrittenBy?.Name ?? Localizer.T("Unknown runner")) + " · " + SaveDetails(slot.Save);

    private void ShowSharedSlots(IReadOnlyList<Slot> slots, string source, SharedSaves.Status? live = null)
    {
        var win = SharedDialog("View saves");
        var body = new StackPanel();
        body.Children.Add(CardTitle(live == null ? "Shared save backups" : "Shared saves"));
        body.Children.Add(SharedPath(source));
        if (live?.NeedsRecovery == true)
        {
            foreach (var member in live.Runners.Where(r => r.Included && r.Problem != null))
            {
                body.Children.Add(Txt(member.Runner.Name + " · " + Localizer.T(member.Problem!), 13, "Status.Attention"));
                body.Children.Add(SharedPath(member.Runner.Folder));
            }
        }
        if (slots.Count == 0) body.Children.Add(Txt("No readable saves"));
        foreach (var slot in slots.Where(s => s?.Save != null).OrderByDescending(s => s.Save.SavedAtUtc))
        {
            var contents = new StackPanel { Margin = new Thickness(14, 10, 14, 10) };
            var label = Txt(slot.WrittenBy == null ? Localizer.T("Unknown runner")
                : string.Format(Localizer.T("Last saved by {0}"), slot.WrittenBy.Name), 14, "Text.Heading");
            label.Tag = "ProperName";
            label.FontWeight = FontWeights.SemiBold;
            contents.Children.Add(label);
            var details = Txt(SaveDetails(slot.Save));
            details.FlowDirection = FlowDirection.LeftToRight;
            contents.Children.Add(details);
            // The same container name can occur under several user profiles.
            string? header = slot.Save.Identity?.Split('|')[0];
            contents.Children.Add(SharedPath(Path.GetDirectoryName(Path.GetDirectoryName(header)) ?? slot.Save.Container));
            body.Children.Add(Card(contents, 7));
        }
        win.Content = DialogLayout(SharedScroll(body), SharedDialogButton("Close"));
        win.ShowDialog();
    }

    private Window SharedDialog(string title)
    {
        var win = NewDialog(title, Math.Min(620, SystemParameters.WorkArea.Width), Math.Min(570, SystemParameters.WorkArea.Height));
        win.MinWidth = 440;
        win.MinHeight = 260;
        return win;
    }

    private Button SharedDialogButton(string text, bool primary = false) => new()
    {
        Content = text, Style = (Style)FindResource(primary ? "PatriotRedButton" : "SecondaryButton"),
        IsCancel = !primary, Padding = new Thickness(20, 8, 20, 8), Margin = new Thickness(8, 0, 0, 0)
    };

    private static TextBlock SharedPath(string path) => new()
    {
        Text = path, FlowDirection = FlowDirection.LeftToRight, Tag = "ProperName",
        TextWrapping = TextWrapping.Wrap, FontSize = 12, Foreground = Themed("Text.Muted"),
        Margin = new Thickness(0, 4, 0, 10)
    };

    private static ScrollViewer SharedScroll(StackPanel body) => new()
    {
        Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(0, 0, 10, 0)
    };
}
