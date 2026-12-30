using System.ComponentModel;
using System.Reflection;
using System.Runtime.InteropServices;
using ProjectConnection.Helpers;
using Uno.UI.Xaml;

namespace ProjectConnection.Services;

public sealed class SettingsWindowService(
    IServiceProvider services,
    DispatchHelpers dispatcher,
    ThemeCoordinator themeCoordinator)
{
    private Window? _mainWindow;
    private Window? _window;

    public void SetMainWindow(Window mainWindow) => _mainWindow = mainWindow;

    public Task OpenAsync() => dispatcher.RunOnMainThreadAsync(() =>
    {
        if (_window is not null)
        {
            _window.Activate();
            return;
        }

        var page = new SettingPage();
        
        
        var window = new Window { Content = page };
        var windowTheme = window.GetThemeService();
        window.Closed += (_, _) =>
        {
            themeCoordinator.Unregister(windowTheme);
            if (ReferenceEquals(_window, window))
                _window = null;
        };
        _window = window;
        _window.Activate();
        themeCoordinator.Register(windowTheme);
        page.DataContext = services.GetRequiredService<MainViewModel>();

        if (_mainWindow is not null)
            SetNativeOwner(_mainWindow, window);
    });

    public Task CloseAsync() => dispatcher.RunOnMainThreadAsync(() =>
        _window?.Close());

    private static void SetNativeOwner(Window ownerWindow, Window settingsWindow)
    {
        var ownerNative = WindowHelper.GetNativeWindow(ownerWindow);
        var settingsNative = WindowHelper.GetNativeWindow(settingsWindow);

        if (OperatingSystem.IsWindows())
        {
            SetWindowsOwner(
                ReadNativeHandle(ownerNative, "Hwnd"),
                ReadNativeHandle(settingsNative, "Hwnd"));
        }
        else if (OperatingSystem.IsMacOS())
        {
            SetMacOSOwner(
                ReadNativeHandle(ownerNative, "Handle"),
                ReadNativeHandle(settingsNative, "Handle"));
        }
        else if (OperatingSystem.IsLinux())
        {
            // This succeeds for the X11 backend. It is a no-op for Linux framebuffer.
            SetX11TransientParent(
                ReadNativeHandle(ownerNative, "WindowId"),
                ReadNativeHandle(settingsNative, "WindowId"));
        }
    }

    private static IntPtr ReadNativeHandle(object? nativeWindow, string propertyName)
    {
        if (nativeWindow is null)
            return IntPtr.Zero;

        var property = nativeWindow.GetType().GetProperty(
            propertyName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var value = property?.GetValue(nativeWindow);

        return value switch
        {
            IntPtr pointer => pointer,
            UIntPtr pointer => unchecked((IntPtr)pointer.ToUInt64()),
            long number => new IntPtr(number),
            ulong number => unchecked((IntPtr)(long)number),
            int number => new IntPtr(number),
            uint number => new IntPtr(unchecked((int)number)),
            _ => IntPtr.Zero
        };
    }

    private static void SetWindowsOwner(IntPtr ownerHwnd, IntPtr settingsHwnd)
    {
        if (ownerHwnd == IntPtr.Zero || settingsHwnd == IntPtr.Zero)
            return;

        Marshal.SetLastPInvokeError(0);

        if (IntPtr.Size == 8)
            SetWindowLongPtr64(settingsHwnd, GwlHwndParent, ownerHwnd);
        else
            SetWindowLong32(settingsHwnd, GwlHwndParent, ownerHwnd.ToInt32());

        var error = Marshal.GetLastPInvokeError();
        if (error != 0)
            throw new Win32Exception(error);
    }

    private static void SetMacOSOwner(IntPtr ownerWindow, IntPtr settingsWindow)
    {
        if (ownerWindow == IntPtr.Zero || settingsWindow == IntPtr.Zero)
            return;

        var selector = SelRegisterName("addChildWindow:ordered:");
        if (selector != IntPtr.Zero)
            ObjCAddChildWindow(ownerWindow, selector, settingsWindow, 1); // NSWindowAbove
    }

    private static void SetX11TransientParent(IntPtr ownerWindowId, IntPtr settingsWindowId)
    {
        if (ownerWindowId == IntPtr.Zero || settingsWindowId == IntPtr.Zero)
            return;

        var display = XOpenDisplay(IntPtr.Zero);
        if (display == IntPtr.Zero)
            return;

        try
        {
            XSetTransientForHint(display, settingsWindowId, ownerWindowId);
            XFlush(display);
        }
        finally
        {
            XCloseDisplay(display);
        }
    }

    private const int GwlHwndParent = -8;

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
    private static extern IntPtr SetWindowLongPtr64(
        IntPtr hWnd,
        int nIndex,
        IntPtr dwNewLong);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongW", SetLastError = true)]
    private static extern int SetWindowLong32(
        IntPtr hWnd,
        int nIndex,
        int dwNewLong);

    [DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "sel_registerName")]
    private static extern IntPtr SelRegisterName(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string selector);

    [DllImport("/usr/lib/libobjc.A.dylib", EntryPoint = "objc_msgSend")]
    private static extern void ObjCAddChildWindow(
        IntPtr receiver,
        IntPtr selector,
        IntPtr childWindow,
        nint ordered);

    [DllImport("libX11.so.6", EntryPoint = "XOpenDisplay")]
    private static extern IntPtr XOpenDisplay(IntPtr displayName);

    [DllImport("libX11.so.6", EntryPoint = "XSetTransientForHint")]
    private static extern int XSetTransientForHint(
        IntPtr display,
        IntPtr window,
        IntPtr parentWindow);

    [DllImport("libX11.so.6", EntryPoint = "XFlush")]
    private static extern int XFlush(IntPtr display);

    [DllImport("libX11.so.6", EntryPoint = "XCloseDisplay")]
    private static extern int XCloseDisplay(IntPtr display);
}
