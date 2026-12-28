// SPDX-License-Identifier: GPL-2.0-only
using System.Runtime.InteropServices;
#if !AVALONIA
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
#endif
using AmericasLauncher.Services;

namespace AmericasLauncher;

// --minimized and --tray (MainWindow.CommandLine.cs) set only how the launcher starts:
//   --minimized  the window starts minimized on the taskbar.
//   --tray       the window starts hidden, with an icon in the notification area. Clicking the icon (or Show
//                Americas Launcher in its right-click menu) shows the window and removes the icon; Exit closes the
//                launcher.
// Nothing else changes: the launcher is never brought up by itself, and once shown it minimizes to the taskbar as usual.
public partial class MainWindow
{
    private bool _argMinimized;
    private bool _argTray;

#if !AVALONIA
    private const int TrayId = 1;
    private const int WmTrayIcon = 0x8000 + 1;   // WM_APP + 1
    private const int WmLButtonUp = 0x0202, WmLButtonDblClk = 0x0203, WmRButtonUp = 0x0205;
    private IntPtr _trayIcon;
    private bool _trayShown;
    private uint _taskbarCreated;
#endif

    /// <summary>Called at the end of the constructor, after Start maximized has set the state.</summary>
    private void ApplyStartWindowState()
    {
#if AVALONIA
        if (_argMinimized) WindowState = WindowState.Minimized;
#else
        if (_argTray)
        {
            // The window is shown once (minimized, without the focus) so --play and its dialogs work, then hidden.
            WindowState = WindowState.Minimized;
            ShowActivated = false;
            SourceInitialized += (_, _) => AddTrayIcon();
            Loaded += (_, _) => { if (_trayShown) Hide(); };
            Closed += (_, _) => RemoveTrayIcon();
        }
        else if (_argMinimized)
        {
            WindowState = WindowState.Minimized;
            ShowActivated = false;
        }
#endif
    }

#if AVALONIA
    private void ShowFromTray() { }
#else
    /// <summary>Shows the window from the tray and removes the icon: the tray is only how this start began.</summary>
    private void ShowFromTray()
    {
        RemoveTrayIcon();
        Show();
        WindowState = _config.StartMaximized ? WindowState.Maximized : WindowState.Normal;
        Activate();
    }

    private void AddTrayIcon()
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        if (hwnd == IntPtr.Zero) return;
        HwndSource.FromHwnd(hwnd)?.AddHook(TrayHook);
        _taskbarCreated = RegisterWindowMessage("TaskbarCreated");
        if (_trayIcon == IntPtr.Zero && Environment.ProcessPath is { } exe)
        {
            var small = new IntPtr[1];
            if (ExtractIconEx(exe, 0, null, small, 1) > 0) _trayIcon = small[0];
        }
        _trayShown = Notify(NimAdd);
    }

    private void RemoveTrayIcon()
    {
        if (!_trayShown) return;
        Notify(NimDelete);
        _trayShown = false;
    }

    private bool Notify(uint message)
    {
        var data = new NotifyIconData
        {
            cbSize = (uint)Marshal.SizeOf<NotifyIconData>(),
            hWnd = new WindowInteropHelper(this).Handle,
            uID = TrayId,
            uFlags = NifMessage | NifIcon | NifTip,
            uCallbackMessage = WmTrayIcon,
            hIcon = _trayIcon,
            szTip = "Americas Launcher"
        };
        return Shell_NotifyIcon(message, ref data);
    }

    private IntPtr TrayHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmTrayIcon && _trayShown)
        {
            switch ((int)(lParam.ToInt64() & 0xFFFF))
            {
                case WmLButtonUp:
                case WmLButtonDblClk:
                    ShowFromTray();
                    handled = true;
                    break;
                case WmRButtonUp:
                    ShowTrayMenu(hwnd);
                    handled = true;
                    break;
            }
        }
        else if (msg != 0 && msg == _taskbarCreated && _trayShown)
        {
            _trayShown = Notify(NimAdd);   // Explorer restarted: the icon is added again
        }
        return IntPtr.Zero;
    }

    private void ShowTrayMenu(IntPtr hwnd)
    {
        SetForegroundWindow(hwnd);   // so the menu closes when clicking elsewhere
        var show = new MenuItem { Header = Localizer.T("Show Americas Launcher"), FontWeight = FontWeights.SemiBold };
        show.Click += (_, _) => ShowFromTray();
        var exit = new MenuItem { Header = Localizer.T("Exit") };   // a context menu is not in the windows Localizer walks
        exit.Click += (_, _) => Close();
        var menu = new ContextMenu { Placement = PlacementMode.MousePoint };
        menu.Items.Add(show);
        menu.Items.Add(new Separator());
        menu.Items.Add(exit);
        menu.IsOpen = true;
    }

    // ---- Shell notification icon -----------------------------------------------------------------------------------

    private const uint NimAdd = 0, NimDelete = 2;
    private const uint NifMessage = 0x1, NifIcon = 0x2, NifTip = 0x4;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NotifyIconData
    {
        public uint cbSize;
        public IntPtr hWnd;
        public uint uID;
        public uint uFlags;
        public uint uCallbackMessage;
        public IntPtr hIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string szTip;
        public uint dwState;
        public uint dwStateMask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string szInfo;
        public uint uVersion;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string szInfoTitle;
        public uint dwInfoFlags;
        public Guid guidItem;
        public IntPtr hBalloonIcon;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "Shell_NotifyIconW")]
    private static extern bool Shell_NotifyIcon(uint message, ref NotifyIconData data);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "ExtractIconExW")]
    private static extern uint ExtractIconEx(string file, int index, IntPtr[]? large, IntPtr[]? small, uint count);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "RegisterWindowMessageW")]
    private static extern uint RegisterWindowMessage(string name);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hwnd);
#endif
}
