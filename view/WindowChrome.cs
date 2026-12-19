using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace HabitTracker.View;

/// Оформление системного заголовка окна Windows.
public static class WindowChrome
{
    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
    /// Включает тёмный заголовок окна
    public static void ApplyDarkTitleBar(Window window)
    {
        try
        {
            var h = new WindowInteropHelper(window).Handle; var on = 1;
            if (DwmSetWindowAttribute(h, 20, ref on, 4) != 0) DwmSetWindowAttribute(h, 19, ref on, 4);
        }
        catch { }
    }
}
