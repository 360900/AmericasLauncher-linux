// SPDX-License-Identifier: GPL-2.0-only
using System.Runtime.CompilerServices;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher.Controls;

public partial class RunnerConsole : UserControl
{
    private sealed class InputState
    {
        public string Draft = "";
        public string Prompt = "";
    }

    // A reused custom slot has the same ID but a new log. Weak keys let the old input
    // state be collected once the old log is no longer referenced.
    private readonly ConditionalWeakTable<RunnerLog, InputState> _inputStates = new();
    private InputState? _currentInputState;

    public RunnerConsole() => InitializeComponent();

    internal event Action<string, string>? SendRequested;
    internal event Action<AnsiLogBox>? ExportRequested;

    internal void BindLog(RunnerLog? source)
    {
        if (!LogBox.BindLog(source)) return;
        if (_currentInputState != null) _currentInputState.Draft = Input.Text;

        _currentInputState = source == null ? null : _inputStates.GetOrCreateValue(source);
        RestoreInputState();
    }

    private void RestoreInputState()
    {
        // Even switching between two empty drafts must discard the previous runner's undo history.
        Input.IsUndoEnabled = false;
        Input.Text = _currentInputState?.Draft ?? "";
        Input.IsUndoEnabled = true;
        Input.CaretIndex = Input.Text.Length;
        SetPrompt(_currentInputState?.Prompt ?? "");
    }

    // A script can ask or finish a question while another card is selected.
    internal void SetPromptFor(RunnerLog source, string text)
    {
        var state = _inputStates.GetOrCreateValue(source);
        state.Prompt = text;
        if (state == _currentInputState) SetPrompt(text);
    }

    private void SetPrompt(string text)
    {
        Prompt.Text = text;
        Prompt.Visibility = text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
    }

    internal bool RefreshLog() => LogBox.RefreshLog();

    internal void FocusInputFor(string runnerKey)
    {
        if (IsVisible && LogBox.RunnerKey == runnerKey) Input.Focus();
    }

    private void Input_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        SendInput();
    }

    private void Send_Click(object sender, RoutedEventArgs e) => SendInput();

    private void SendInput()
    {
        if (LogBox.RunnerKey is not { } runnerKey) return;
        var text = Input.Text;
        Input.Clear();
        SendRequested?.Invoke(runnerKey, text);
    }

    private void Export_Click(object sender, RoutedEventArgs e) => ExportRequested?.Invoke(LogBox);
}
