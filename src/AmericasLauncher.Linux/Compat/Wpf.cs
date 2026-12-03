// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;

namespace AmericasLauncher;

// Small WPF look-alikes, so the window code stays line for line with the Windows build.

public enum Visibility { Visible, Hidden, Collapsed }

public enum MessageBoxButton { OK, OKCancel, YesNoCancel, YesNo }
public enum MessageBoxImage { None, Error, Question, Warning, Information }
public enum MessageBoxResult { None, OK, Cancel, Yes, No }
public enum MouseButtonState { Released, Pressed }

/// <summary>System.Windows.Navigation.RequestNavigateEventArgs look-alike, raised by LinkText.</summary>
public sealed class RequestNavigateEventArgs(RoutedEvent e, Uri uri) : RoutedEventArgs(e)
{
    public Uri Uri { get; } = uri;
}

public static class WpfCompat
{

    extension(Visual v)
    {
        /// <summary>Hidden is shown as Collapsed (Avalonia has no "invisible but takes space").</summary>
        public Visibility Visibility
        {
            get => v.IsVisible ? Visibility.Visible : Visibility.Collapsed;
            set => v.IsVisible = value == Visibility.Visible;
        }
    }

    extension(PointerPressedEventArgs e)
    {
        public MouseButtonState ButtonState => e.Properties.IsLeftButtonPressed ? MouseButtonState.Pressed : MouseButtonState.Released;
    }

    extension(Control c)
    {
        public object? ToolTip
        {
            get => Avalonia.Controls.ToolTip.GetTip(c);
            set => Avalonia.Controls.ToolTip.SetTip(c, value);
        }
    }

    public static Avalonia.Controls.Window? MainWindowOrNull =>
        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;

    /// <summary>Runs the UI loop until <paramref name="task"/> ends (WPF modal semantics).</summary>
    public static T Wait<T>(Task<T> task)
    {
        Wait((Task)task);
        return task.Result;
    }

    public static void Wait(Task task)
    {
        if (!task.IsCompleted && Dispatcher.UIThread.CheckAccess())
        {
            var frame = new DispatcherFrame();
            task.ContinueWith(_ => Dispatcher.UIThread.Post(() => frame.Continue = false, DispatcherPriority.Send), TaskScheduler.Default);
            Dispatcher.UIThread.PushFrame(frame);
        }
        task.GetAwaiter().GetResult();
    }

    extension(Application? a)
    {
        public void Shutdown(int code = 0) => (a?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown(code);
    }

    extension(Dispatcher d)
    {
        public void BeginInvoke(DispatcherPriority priority, Action action) => d.Post(action, priority);
        public void BeginInvoke(Action action) => d.Post(action);
    }

    extension(StyledElement e)
    {
        /// <summary>WPF keyed styles are ControlThemes here.</summary>
        public Avalonia.Styling.ControlTheme? Style { get => e.Theme; set => e.Theme = value; }
    }

    /// <summary>WPF's static Clipboard; blocking.</summary>
    extension(IClipboard? c)
    {
        public string GetText() => c == null ? "" : Wait(c.TryGetTextAsync()) ?? "";
        public void SetText(string text) { if (c != null) Wait(c.SetTextAsync(text)); }
    }

    extension(ItemsControl c)
    {
        public string DisplayMemberPath { get => ""; set => c.DisplayMemberBinding = new Avalonia.Data.Binding(value); }
    }

    internal static IStorageProvider? Storage => MainWindowOrNull?.StorageProvider;
}

/// <summary>Microsoft.Win32.OpenFolderDialog look-alike.</summary>
public sealed class OpenFolderDialog
{
    public string Title { get; set; } = "";
    public string FolderName { get; set; } = "";
    public string InitialDirectory { get; set; } = "";
    public bool Multiselect { get; set; }

    public bool? ShowDialog(Avalonia.Controls.Window? owner = null)
    {
        if (WpfCompat.Storage is not { } storage) return false;
        var options = new FolderPickerOpenOptions { Title = Title, AllowMultiple = false };
        var start = Directory.Exists(InitialDirectory) ? InitialDirectory : Directory.Exists(FolderName) ? FolderName : null;
        if (start != null) options.SuggestedStartLocation = WpfCompat.Wait(storage.TryGetFolderFromPathAsync(start));
        var picked = WpfCompat.Wait(storage.OpenFolderPickerAsync(options));
        if (picked.Count == 0 || picked[0].TryGetLocalPath() is not { } path) return false;
        FolderName = path;
        return true;
    }
}

/// <summary>Microsoft.Win32.OpenFileDialog look-alike. Filter: "Name|*.a;*.b|...".</summary>
public sealed class OpenFileDialog
{
    public string Title { get; set; } = "";
    public string Filter { get; set; } = "";
    public string FileName { get; set; } = "";
    public string InitialDirectory { get; set; } = "";
    public bool CheckFileExists { get; set; } = true;

    public bool? ShowDialog(Avalonia.Controls.Window? owner = null)
    {
        if (WpfCompat.Storage is not { } storage) return false;
        var options = new FilePickerOpenOptions { Title = Title, AllowMultiple = false, FileTypeFilter = ParseFilter(Filter) };
        var start = Directory.Exists(InitialDirectory) ? InitialDirectory : Path.GetDirectoryName(FileName);
        if (Directory.Exists(start)) options.SuggestedStartLocation = WpfCompat.Wait(storage.TryGetFolderFromPathAsync(start!));
        var picked = WpfCompat.Wait(storage.OpenFilePickerAsync(options));
        if (picked.Count == 0 || picked[0].TryGetLocalPath() is not { } path) return false;
        FileName = path;
        return true;
    }

    private static List<FilePickerFileType>? ParseFilter(string filter)
    {
        var parts = filter.Split('|');
        if (parts.Length < 2) return null;
        var types = new List<FilePickerFileType>();
        for (var i = 0; i + 1 < parts.Length; i += 2)
            types.Add(new FilePickerFileType(parts[i]) { Patterns = parts[i + 1].Split(';', StringSplitOptions.RemoveEmptyEntries) });
        return types;
    }
}

public enum ResizeMode { NoResize, CanMinimize, CanResize, CanResizeWithGrip }

public static class FontWeights
{
    public const FontWeight Normal = FontWeight.Normal, SemiBold = FontWeight.SemiBold, Bold = FontWeight.Bold;
}

public static class SystemParameters
{
    /// <summary>Work area of the screen the newest window is on, in DIPs.</summary>
    public static Rect WorkArea
    {
        get
        {
            var w = WpfWindow.Latest;
            var screen = w == null ? null : w.Screens.ScreenFromWindow(w) ?? w.Screens.Primary;
            return screen == null ? new Rect(0, 0, 1e5, 1e5) : screen.WorkingArea.ToRect(screen.Scaling);
        }
    }
}

/// <summary>The WPF Window members the shared window code calls without "this.".</summary>
public class WpfWindow : Avalonia.Controls.Window
{
    internal static WpfWindow? Latest { get; private set; }
    private PointerPressedEventArgs? _lastPress;
    private bool? _dialogResult;

    public WpfWindow()
    {
        Latest = this;
        AddHandler(PointerPressedEvent, (_, e) => _lastPress = e, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    protected override Type StyleKeyOverride => typeof(Avalonia.Controls.Window);

    public new WindowBase? Owner { get => base.Owner; set => base.Owner = value; }

    public event EventHandler? StateChanged;

    public ResizeMode ResizeMode
    {
        get => CanResize ? ResizeMode.CanResize : ResizeMode.NoResize;
        set => CanResize = value is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip;
    }

    /// <summary>Like WPF: setting it closes the dialog, and ShowDialog() returns it.</summary>
    public bool? DialogResult { get => _dialogResult; set { _dialogResult = value; Close(); } }

    /// <summary>Modal and blocking like WPF's ShowDialog(); the UI keeps running in a nested frame.</summary>
    public bool? ShowDialog()
    {
        var owner = Owner as Avalonia.Controls.Window ?? WpfCompat.MainWindowOrNull;
        if (owner is { IsVisible: true } && !ReferenceEquals(owner, this)) WpfCompat.Wait(ShowDialog(owner));
        else
        {
            var closed = new TaskCompletionSource();
            Closed += (_, _) => closed.TrySetResult();
            Show();
            WpfCompat.Wait(closed.Task);
        }
        return _dialogResult;
    }

    public void DragMove()
    {
        if (_lastPress is { } e && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) BeginMoveDrag(e);
    }

    public object FindResource(object key) =>
        ResourceNodeExtensions.FindResource(this, key) ?? throw new KeyNotFoundException($"Resource '{key}' not found.");

    public object? TryFindResource(object key) => ResourceNodeExtensions.FindResource(this, key);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == WindowStateProperty) { StateChanged?.Invoke(this, EventArgs.Empty); OnStateChanged(); }
    }

    /// <summary>Runs after the StateChanged handlers.</summary>
    protected virtual void OnStateChanged() { }
}
