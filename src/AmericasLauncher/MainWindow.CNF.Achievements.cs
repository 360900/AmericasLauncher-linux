// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
#endif
#if AVALONIA
using DataTemplate = Avalonia.Controls.Templates.IDataTemplate;
#endif
using AmericasLauncher.Models;
using AmericasLauncher.Services;
#if !AVALONIA
using Microsoft.Win32;
#endif

namespace AmericasLauncher;

public partial class MainWindow
{
    private void CnfAchievements_Click(object sender, RoutedEventArgs e)
    {
        CnfGearMenu.IsOpen = false;
        if (CnfActive != CnfRunner.Community) return;
        // The bundled Series S/X scripts set LARP_DATA_DIR to this package's data folder.
        // An alternative folder is local to the viewer and never changes runner settings.
        var data = Path.Combine(CnfCommunityFolder, "data");
        var win = NewDialog("LarpCity · " + Localizer.T("Achievements"), 560, 510);
        win.MinWidth = 410;
        win.MinHeight = 390;
        using var lifetime = new CancellationTokenSource();
        win.Closed += (_, _) => lifetime.Cancel();

        var panel = new DockPanel { Margin = new Thickness(20) };
        var top = new StackPanel();
        var help = Txt(Localizer.T("Only IDs and progress recorded on this PC are available."));
        var path = Txt("", 12, "Text.Secondary");
        path.FlowDirection = FlowDirection.LeftToRight;
        path.TextWrapping = TextWrapping.NoWrap;
        path.TextTrimming = TextTrimming.CharacterEllipsis;
        var game = new ComboBox
        {
            Name = "AchievementTitle",
            MinWidth = 130, FlowDirection = FlowDirection.LeftToRight
        };
        AutomationProperties.SetName(game, Localizer.T("Game"));
        var row = new WrapPanel { Margin = new Thickness(0, 2, 0, 10) };
        var label = Txt(Localizer.T("Game"), 14, "Text.Heading");
        label.VerticalAlignment = VerticalAlignment.Center;
        label.Margin = new Thickness(0, 0, 12, 0);
        row.Children.Add(label);
        row.Children.Add(game);
        var summary = Txt("", 15, "Text.Heading");
        summary.Name = "AchievementSummary";
        summary.FontWeight = FontWeights.SemiBold;
        var warning = Txt(Localizer.T("Some records could not be read. Check the data folder and refresh."), 13, "Status.Attention");
        warning.Name = "AchievementWarning";
        warning.Visibility = Visibility.Collapsed;
        top.Children.Add(help);
        top.Children.Add(path);
        top.Children.Add(row);
        top.Children.Add(summary);
        top.Children.Add(warning);
        DockPanel.SetDock(top, Dock.Top);
        panel.Children.Add(top);

        var actions = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        Button ActionButton(string text, string name)
        {
            var button = new Button
            {
                Name = name, Content = Localizer.T(text), Style = (Style)FindResource("SecondaryButton"),
                Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(6, 5, 0, 0)
            };
            actions.Children.Add(button);
            return button;
        }
        var choose = ActionButton("Choose data folder", "AchievementFolder");
        var refresh = ActionButton("Refresh", "AchievementRefresh");
        var close = ActionButton("Close", "AchievementClose");
        close.IsCancel = true;
        DockPanel.SetDock(actions, Dock.Bottom);
        panel.Children.Add(actions);

        var entries = new ListBox
        {
            Name = "AchievementProgress", ItemTemplate = (DataTemplate)FindResource("AchievementEntry"),
            Background = Themed("Surface.Card"), BorderBrush = Themed("Border.Subtle"),
#if !AVALONIA
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
#endif
            FlowDirection = FlowDirection.LeftToRight
        };
        AutomationProperties.SetName(entries, Localizer.T("Achievements"));
        ScrollViewer.SetHorizontalScrollBarVisibility(entries, ScrollBarVisibility.Disabled);
        panel.Children.Add(entries);
        win.Content = panel;

        LarpAchievements.Library library = new([], false);
        void ShowTitle()
        {
            var current = library.Titles.FirstOrDefault(t => t.Id == game.SelectedItem as string);
            entries.ItemsSource = current?.Entries;
            var count = current?.Entries.Count ?? 0;
            var partial = library.Incomplete || current?.Incomplete == true;
            warning.Visibility = partial ? Visibility.Visible : Visibility.Collapsed;
            summary.Text = count == 0 && !partial
                ? Localizer.T("No local progress yet. LarpCity v1.3.1 and earlier do not record achievements.")
                : string.Format(Localizer.T("Recorded {0} · Completed {1}"), count, current?.Entries.Count(e => e.Percent == 100) ?? 0);
            if (count > 0) entries.ScrollIntoView(entries.Items[0]);
        }

        async Task RefreshAsync()
        {
            var previous = game.SelectedValue as string;
            path.ToolTip = path.Text = data;
            choose.IsEnabled = refresh.IsEnabled = game.IsEnabled = false;
            entries.ItemsSource = null;
            warning.Visibility = Visibility.Collapsed;
            summary.Text = Localizer.T("Loading...");
            try
            {
                var token = lifetime.Token;
                var result = await Task.Run(() => LarpAchievements.Read(data, token), token);
                if (token.IsCancellationRequested) return;
                library = result;
                var ids = library.Titles.Select(t => t.Id).ToArray();
                game.ItemsSource = ids;
                game.SelectedItem = ids.FirstOrDefault(id => id == previous)
                    ?? ids.FirstOrDefault(id => id == "7952987A") ?? ids.FirstOrDefault();
                game.IsEnabled = library.Titles.Count > 1;
                row.Visibility = library.Titles.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
                ShowTitle();
            }
            catch (OperationCanceledException) when (lifetime.IsCancellationRequested) { }
            finally { choose.IsEnabled = refresh.IsEnabled = true; }
        }

        game.SelectionChanged += (_, _) => ShowTitle();
        refresh.Click += async (_, _) => await RefreshAsync();
        choose.Click += async (_, _) =>
        {
            var picker = new OpenFolderDialog { Title = Localizer.T("Choose data folder"), InitialDirectory = data };
            if (picker.ShowDialog(win) != true) return;
            data = picker.FolderName;
            await RefreshAsync();
        };
        win.ContentRendered += async (_, _) => await RefreshAsync();
        win.ShowDialog();
    }
}
