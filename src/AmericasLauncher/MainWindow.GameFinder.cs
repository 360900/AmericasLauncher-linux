// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Finds the game so nobody has to know which .exe to pick: by itself on the first start, and from
// Settings > Find my game. The player can always choose another folder or exe afterwards.
public partial class MainWindow
{
    private bool _findingGame;

    /// <summary>First start: looks only while nothing has been chosen yet, and says nothing when it finds nothing.</summary>
    private Task FindGameOnFirstStartAsync() =>
        _config.GameSearchDone || StartedToPlay || !NoGameChosen || WelcomePending ? Task.CompletedTask : FindGameAsync(askedByPlayer: false);

    private bool NoGameChosen => string.IsNullOrWhiteSpace(_config.GameFolder) && string.IsNullOrWhiteSpace(_config.GameExe);

    private async void FindGame_Click(object sender, RoutedEventArgs e) => await FindGameAsync(askedByPlayer: true);

    private async Task FindGameAsync(bool askedByPlayer)
    {
        if (_findingGame) return;
        _findingGame = true;
        FindGameButton.IsEnabled = false;
        FindGameNote.Text = Localizer.T("Searching your drives…");
        using var closing = new CancellationTokenSource();
        void Stop(object? s, EventArgs e) => closing.Cancel();
        Closed += Stop;
        try
        {
            var found = await Task.Run(() => GameFinder.Search(InstallFinder.DefaultRoots(), closing.Token), closing.Token);
            // The player may have chosen the files while the search ran.
            if (!askedByPlayer && !NoGameChosen) return;
            if (found.Count == 0)
            {
                if (askedByPlayer)
                    LocBox.Show("The game was not found. Choose the Game Folder and Game Executable yourself.",
                        "AmericasLauncher", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var exe = found.Count == 1 ? found[0] : ChooseGameCopy(found);
            _config.GameSearchDone = true;
            _configService.Save(_config);
            if (exe == null || Path.GetDirectoryName(exe) is not { } folder) return;
            SaveGamePaths(folder, exe);
            if (found.Count == 1)
                LocBox.Show(Localizer.T("Your game was found and selected:") + "\n\n" + exe + "\n\n" + Localizer.T("You can change it in Settings."),
                    "AmericasLauncher", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (OperationCanceledException) { }
        finally
        {
            Closed -= Stop;
            _findingGame = false;
            FindGameButton.IsEnabled = true;
            FindGameNote.Text = "";
        }
    }

    /// <summary>Several copies: which one to play. Null when cancelled.</summary>
    private string? ChooseGameCopy(IReadOnlyList<string> found)
    {
        var win = NewDialog(Localizer.T("Which copy of the game?"), 620, 420);
        win.SizeToContent = SizeToContent.Height;
        string? chosen = null;
        var list = new StackPanel();
        foreach (var exe in found)
        {
            var path = new TextBlock { Text = Path.GetDirectoryName(exe), TextTrimming = TextTrimming.CharacterEllipsis, FlowDirection = FlowDirection.LeftToRight };
            var button = new Button
            {
                Content = path, ToolTip = exe, Style = (Style)FindResource("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(14, 9, 14, 9), Margin = new Thickness(0, 0, 0, 6)
            };
            button.Click += (_, _) => { chosen = exe; win.Close(); };
            list.Children.Add(button);
        }
        var cancel = new Button { Content = Localizer.T("Cancel"), Style = (Style)FindResource("SecondaryButton"), MinWidth = 96, IsCancel = true };
        win.Content = DialogLayout(new UIElement[]
        {
            Txt("The game is in more than one folder. Choose the one to play; you can change it in Settings.", 13, "Text.Secondary"),
            new ScrollViewer { Content = list, MaxHeight = 300, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
        }, cancel);
        win.ShowDialog();
        return chosen;
    }
}
