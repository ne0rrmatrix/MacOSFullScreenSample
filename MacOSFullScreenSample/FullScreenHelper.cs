using System.Diagnostics;
using System.Runtime.InteropServices;
#if MACCATALYST


/// <summary>
/// Helper class to toggle full-screen mode for the main window in Mac Catalyst.
/// </summary>
public static class FullScreenHelper
{
    // P/Invoke declarations for Objective-C runtime
    [DllImport("/usr/lib/libobjc.dylib")]
    static extern IntPtr objc_getClass(string name);

    [DllImport("/usr/lib/libobjc.dylib")]
    static extern IntPtr sel_registerName(string name);

    [DllImport("/usr/lib/libobjc.dylib")]
    static extern IntPtr objc_msgSend(IntPtr receiver, IntPtr selector);

    [DllImport("/usr/lib/libobjc.dylib")]
    static extern IntPtr objc_msgSend(IntPtr receiver, IntPtr selector, IntPtr arg1);

    [DllImport("/usr/lib/libobjc.dylib")]
    static extern IntPtr objc_msgSend(IntPtr receiver, IntPtr selector, int arg1);

    [DllImport("/usr/lib/libobjc.dylib")]
    static extern bool class_respondsToSelector(IntPtr cls, IntPtr sel);

    /// <summary>
    /// Toggles the full-screen mode for the main window.
    /// </summary>
    public static void ToggleFullScreen()
    {
        try
        {
            // Get the NSApplication shared instance
            var nsApplicationClass = objc_getClass("NSApplication");
            var sharedApplicationSel = sel_registerName("sharedApplication");
            var nsApp = objc_msgSend(nsApplicationClass, sharedApplicationSel);

            // Get the main window
            var mainWindowSel = sel_registerName("mainWindow");
            var nsWindow = objc_msgSend(nsApp, mainWindowSel);

            if (nsWindow != IntPtr.Zero)
            {
                // Check if window responds to toggleFullScreen:
                var toggleFullScreenSel = sel_registerName("toggleFullScreen:");
                var windowClass = objc_msgSend(nsWindow, sel_registerName("class"));

                if (class_respondsToSelector(windowClass, toggleFullScreenSel))
                {
                    // Toggle fullscreen on the main window
                    objc_msgSend(nsWindow, toggleFullScreenSel, nsWindow);
                    Debug.WriteLine("Successfully toggled fullscreen");
                }
                else
                {
                    Debug.WriteLine("Window does not respond to toggleFullScreen:");
                }
            }
            else
            {
                Debug.WriteLine("Main window not found");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error toggling fullscreen: {ex.Message}");
        }
    }
}
#endif