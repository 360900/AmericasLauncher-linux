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
using Avalonia.VisualTree;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Small WPF look-alikes, so the window code stays line for line with the Windows build.

public enum Visibility { Visible, Hidden, Collapsed }

public enum MessageBoxButton { OK, OKCancel, YesNoCancel, YesNo }
public enum MessageBoxImage { None, Error, Question, Warning, Information }
public enum MessageBoxResult { None, OK, Cancel, Yes, No }
public enum MouseButtonState { Released, Pressed }

public static class ToolTipService
{
    public static void SetShowOnDisabled(Control element, bool value) => Avalonia.Controls.ToolTip.SetShowOnDisabled(element, value);
    public static void SetToolTip(Control element, object? value) => Avalonia.Controls.ToolTip.SetTip(element, value);
}

public static class WpfBrushCompat
{
    public static void Freeze(this SolidColorBrush _) { }
}

public static class Cursors
{
    public static Cursor Hand => new(StandardCursorType.Hand);
}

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

        /// <summary>A property that follows a theme resource, so a theme or language change reaches it.</summary>
        public IDisposable SetResourceReference(AvaloniaProperty property, string key) =>
            c.Bind(property, c.GetResourceObservable(key));

        public static AvaloniaProperty VisibilityProperty => Visual.IsVisibleProperty;

        public IDisposable SetBinding(AvaloniaProperty property, Avalonia.Data.BindingBase binding) =>
            c.Bind(property, binding);
    }

    extension(RoutedEventArgs e)
    {
        public object? OriginalSource => e.Source;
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
        public void BeginInvoke(Action action, DispatcherPriority priority) => d.Post(action, priority);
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
        var start = Directory.Exists(InitialDirectory) ? InitialDirectory : Directory.Exists(FolderName) ? FolderName : null;
        var path = NativePicker.Pick(storage =>
        {
            var options = new FolderPickerOpenOptions { Title = Title, AllowMultiple = false };
            if (start != null) options.SuggestedStartLocation = WpfCompat.Wait(storage.TryGetFolderFromPathAsync(start));
            var picked = WpfCompat.Wait(storage.OpenFolderPickerAsync(options));
            return picked.Count == 0 ? null : picked[0].TryGetLocalPath();
        }, folder: true, Title, start, null);
        if (path == null) return false;
        FolderName = path;
        return true;
    }
}

/// <summary>Microsoft.Win32.SaveFileDialog look-alike. When the desktop's file portal does not answer, a folder is
/// asked for instead (it has its own fallbacks) and the file is written there under the suggested name.</summary>
public sealed class SaveFileDialog
{
    public string Title { get; set; } = "";
    public string Filter { get; set; } = "";
    public string DefaultExt { get; set; } = "";
    public string FileName { get; set; } = "";
    public bool OverwritePrompt { get; set; } = true;

    public bool? ShowDialog(Avalonia.Controls.Window? owner = null)
    {
        if (WpfCompat.Storage is { } storage)
        {
            var asked = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                var file = WpfCompat.Wait(storage.SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    Title = Title, SuggestedFileName = FileName, DefaultExtension = DefaultExt.TrimStart('.'),
                    ShowOverwritePrompt = OverwritePrompt
                }));
                if (file?.TryGetLocalPath() is { } path) { FileName = path; return true; }
                if (asked.Elapsed >= TimeSpan.FromMilliseconds(1200)) return false;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }
        var folder = new OpenFolderDialog { Title = Title };
        if (folder.ShowDialog(owner) != true) return false;
        FileName = Path.Combine(folder.FolderName, FileName);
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
        var types = ParseFilter(Filter);
        var start = Directory.Exists(InitialDirectory) ? InitialDirectory : Path.GetDirectoryName(FileName);
        if (!Directory.Exists(start)) start = null;
        var path = NativePicker.Pick(storage =>
        {
            var options = new FilePickerOpenOptions { Title = Title, AllowMultiple = false, FileTypeFilter = types };
            if (start != null) options.SuggestedStartLocation = WpfCompat.Wait(storage.TryGetFolderFromPathAsync(start));
            var picked = WpfCompat.Wait(storage.OpenFilePickerAsync(options));
            return picked.Count == 0 ? null : picked[0].TryGetLocalPath();
        }, folder: false, Title, start, types);
        if (path == null) return false;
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

/// <summary>
/// Runs Avalonia's picker (the xdg-desktop-portal FileChooser), and falls back to zenity or kdialog
/// when the portal is missing or broken. A broken portal backend (e.g. xdg-desktop-portal-gnome whose
/// Nautilus crashes) makes Avalonia return "nothing picked" at once, so an empty answer that comes back
/// faster than anyone could cancel is treated as a failure, not a cancel.
/// </summary>
internal static class NativePicker
{
    private static readonly TimeSpan TooFastToBeACancel = TimeSpan.FromMilliseconds(1200);
    private static bool _portalBroken;

    public static string? Pick(Func<IStorageProvider, string?> portal, bool folder, string title, string? start, List<FilePickerFileType>? types)
    {
        if (!_portalBroken && WpfCompat.Storage is { } storage)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                var path = portal(storage);
                if (path != null || sw.Elapsed >= TooFastToBeACancel) return path;
            }
            catch (Exception ex) { Console.Error.WriteLine("[picker] portal failed: " + ex.Message); }
            Console.Error.WriteLine("[picker] the desktop portal file chooser did not open; trying zenity/kdialog.");
            _portalBroken = true;   // skip the dead portal for the rest of the session
        }
        return Helper(folder, title, start, types);
    }

    private static string? Helper(bool folder, string title, string? start, List<FilePickerFileType>? types)
    {
        var kde = (Environment.GetEnvironmentVariable("XDG_CURRENT_DESKTOP") ?? "").Contains("KDE", StringComparison.OrdinalIgnoreCase);
        var order = kde ? new[] { "kdialog", "zenity" } : new[] { "zenity", "kdialog" };
        foreach (var tool in order)
        {
            if (!HasTool(tool)) continue;
            var psi = new System.Diagnostics.ProcessStartInfo(tool) { RedirectStandardOutput = true, UseShellExecute = false };
            if (tool == "zenity")
            {
                psi.ArgumentList.Add("--file-selection");
                psi.ArgumentList.Add("--title=" + title);
                if (folder) psi.ArgumentList.Add("--directory");
                if (start != null) psi.ArgumentList.Add("--filename=" + start.TrimEnd('/') + "/");
                foreach (var t in types ?? [])
                    psi.ArgumentList.Add("--file-filter=" + t.Name + " | " + string.Join(' ', t.Patterns ?? ["*"]));
            }
            else
            {
                psi.ArgumentList.Add(folder ? "--getexistingdirectory" : "--getopenfilename");
                psi.ArgumentList.Add(start ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
                if (!folder && types is { Count: > 0 })
                    psi.ArgumentList.Add(string.Join('\n', types.Select(t => string.Join(' ', t.Patterns ?? ["*"]) + "|" + t.Name)));
                psi.ArgumentList.Add("--title");
                psi.ArgumentList.Add(title);
            }
            try
            {
                using var p = System.Diagnostics.Process.Start(psi)!;
                var output = p.StandardOutput.ReadToEndAsync();
                WpfCompat.Wait(p.WaitForExitAsync());   // keeps the window painting while the dialog is up
                var path = WpfCompat.Wait(output).Trim();
                return p.ExitCode == 0 && path.Length > 0 ? path : null;   // 1 = cancelled
            }
            catch (Exception ex) { Console.Error.WriteLine($"[picker] {tool} failed: {ex.Message}"); }
        }
        // No portal and no zenity/kdialog: say so instead of doing nothing when the button is clicked.
        MessageBox.Show(Localizer.T("No file chooser found. Install zenity or kdialog, or type the path in the box and press Enter."),
            string.IsNullOrWhiteSpace(title) ? "Americas Launcher" : title, MessageBoxButton.OK, MessageBoxImage.Information);
        return null;
    }

    private static bool HasTool(string name) =>
        (Environment.GetEnvironmentVariable("PATH") ?? "").Split(':', StringSplitOptions.RemoveEmptyEntries)
            .Any(d => File.Exists(Path.Combine(d, name)));
}

public enum ResizeMode { NoResize, CanMinimize, CanResize, CanResizeWithGrip }

public static class FontWeights
{
    public const FontWeight Normal = FontWeight.Normal, SemiBold = FontWeight.SemiBold, Bold = FontWeight.Bold;
}

public static class SystemParameters
{
    public static bool ClientAreaAnimation => true;

    /// <summary>Work area of the screen the newest window is on, in DIPs.</summary>
    public static Rect WorkArea
    {
        get
        {
            var w = WpfWindow.Latest is { IsVisible: true } latest ? latest : WpfCompat.MainWindowOrNull;
            try
            {
                var screen = w == null ? null : w.Screens.ScreenFromWindow(w) ?? w.Screens.Primary;
                return screen == null ? new Rect(0, 0, 1e5, 1e5) : screen.WorkingArea.ToRect(screen.Scaling);
            }
            catch (ObjectDisposedException)
            {
                return new Rect(0, 0, 1e5, 1e5);
            }
        }
    }
}

/// <summary>The WPF Window members the shared window code calls without "this.".</summary>
public class WpfWindow : Avalonia.Controls.Window
{
    internal static WpfWindow? Latest { get; private set; }
    private PointerPressedEventArgs? _lastPress;
    private bool? _dialogResult;
    private readonly HashSet<Button> _cancelWired = new();

    public WpfWindow()
    {
        Latest = this;
        AddHandler(PointerPressedEvent, (_, e) => _lastPress = e, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    protected override Type StyleKeyOverride => typeof(Avalonia.Controls.Window);

    public new WindowBase? Owner { get => base.Owner; set => base.Owner = value; }

    public event EventHandler? StateChanged;

    /// <summary>WPF's ContentRendered: once, after the window is first on screen.</summary>
    public event EventHandler? ContentRendered;
    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        foreach (var button in this.GetVisualDescendants().OfType<Button>())
        {
            if (button.IsCancel && _cancelWired.Add(button))
                // As in WPF, a Cancel button closes its dialog even when it is also the default one. Its own handler
                // runs first and may have closed it already.
                button.Click += (_, _) => { if (IsVisible) DialogResult ??= false; };
        }
        Avalonia.Threading.Dispatcher.UIThread.Post(() => ContentRendered?.Invoke(this, EventArgs.Empty), Avalonia.Threading.DispatcherPriority.Background);
    }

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

    public object? FindName(string name) => this.FindControl<Avalonia.Controls.Control>(name);

    public object FindResource(object key) =>
        ResourceNodeExtensions.FindResource(this, key) ?? throw new KeyNotFoundException($"Resource '{key}' not found.");

    public object? TryFindResource(object key) => ResourceNodeExtensions.FindResource(this, key);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == WindowStateProperty) { StateChanged?.Invoke(this, EventArgs.Empty); OnStateChanged(); }
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        if (ReferenceEquals(Latest, this)) Latest = WpfCompat.MainWindowOrNull as WpfWindow;
    }

    /// <summary>Runs after the StateChanged handlers.</summary>
    protected virtual void OnStateChanged() { }
}

/// <summary>WPF BooleanToVisibilityConverter look-alike (targets Visual.IsVisibleProperty, which is bool).</summary>
public sealed class BooleanToVisibilityConverter : Avalonia.Data.Converters.IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) =>
        value is true;

    public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) =>
        value is true;
}
