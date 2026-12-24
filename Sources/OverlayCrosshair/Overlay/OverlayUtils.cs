using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Media;

namespace DTOverlay
{
    public static class OverlayUtils
    {
        private const int DefaultDpi = 96;
        private const int MDT_EFFECTIVE_DPI = 0;
        private const int QUNS_RUNNING_D3D_FULL_SCREEN = 3;

        /// <summary>The screen with the given name, or the primary one.</summary>
        private static Screen FindScreen(string monitor)
        {
            var screen = string.IsNullOrEmpty(monitor)
                ? null
                : Screen.AllScreens.FirstOrDefault(item => item.GetMonitorName() == monitor);
            return screen ?? Screen.PrimaryScreen!;
        }

        public static Rectangle GetDesktopSize(string monitor) => FindScreen(monitor).Bounds;

        public static Rectangle GetDesktopWorkingArea(string monitor, bool isAllScreen = false)
        {
            var screen = FindScreen(monitor);
            return isAllScreen ? screen.Bounds : screen.WorkingArea;
        }

        public static int GetDpi(string monitor)
        {
            var area = GetDesktopWorkingArea(monitor);
            var handle = NativeMethods.MonitorFromPoint(new NativeMethods.POINT { X = area.Left + 1, Y = area.Top + 1 }, 0);
            return NativeMethods.GetDpiForMonitor(handle, MDT_EFFECTIVE_DPI, out var dpi, out _) == 0 ? (int)dpi : DefaultDpi;
        }

        /// <summary>Moves the window to the center of the monitor, shifted by the given offset in pixels.</summary>
        public static void SetAlign(string monitor, float offsetY, float offsetX, Window window, bool isAllScreen = false)
        {
            var area = GetDesktopWorkingArea(monitor, isAllScreen);
            var scale = GetDpi(monitor) / (double)DefaultDpi;
            var left = area.X + (area.Width - window.ActualWidth * scale) / 2 + offsetX;
            var top = area.Y + (area.Height - window.ActualHeight * scale) / 2 + offsetY;

            NativeMethods.SetWindowPos(new WindowInteropHelper(window).Handle, IntPtr.Zero, (int)left, (int)top, 0, 0,
                NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOZORDER | NativeMethods.SWP_NOACTIVATE);
        }

        /// <summary>Keeps the window on top, lets the mouse through and hides it from the taskbar and Alt+Tab.</summary>
        public static void SetExtStyle(Window window)
        {
            NativeMethods.SetWindowLong(new WindowInteropHelper(window).Handle, NativeMethods.GWL_EXSTYLE,
                NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_LAYERED | NativeMethods.WS_EX_TOOLWINDOW |
                NativeMethods.WS_EX_TOPMOST | NativeMethods.WS_EX_TRANSPARENT);
        }

        /// <summary>True when an exclusive full-screen Direct3D application is running.</summary>
        public static bool IsFullscreenExclusive() =>
            NativeMethods.SHQueryUserNotificationState(out var state) == 0 && state == QUNS_RUNNING_D3D_FULL_SCREEN;

        public static Rect GetCurrentScreenBounds(Window window)
        {
            var screen = Screen.FromPoint(new System.Drawing.Point((int)window.Left, (int)window.Top));
            var dpiScale = VisualTreeHelper.GetDpi(window);

            return new Rect
            {
                Width = screen.Bounds.Width / dpiScale.DpiScaleX,
                Height = screen.Bounds.Height / dpiScale.DpiScaleY
            };
        }
    }
}
