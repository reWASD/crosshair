using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace DTOverlay
{
    /// <summary>Shows the Windows magnifier control inside a WPF window.</summary>
    public class MagnificatorHost : HwndHost
    {
        private const int RefreshIntervalMs = 5;
        private const int OffscreenPosition = -10000; // WPF moves the control to its place during layout

        private readonly int _size;
        private readonly float _magnification;
        private System.Windows.Forms.Timer? _timer;

        public MagnificatorHost(int size, float magnification)
        {
            _size = size;
            _magnification = magnification;
            _timer = new System.Windows.Forms.Timer { Interval = RefreshIntervalMs };
            _timer.Tick += (_, _) => NativeMethods.InvalidateRect(MagnifierHandle, IntPtr.Zero, true);
            _timer.Start();
        }

        public IntPtr MagnifierHandle { get; private set; }

        public void ExcludeWindowFromMagnification(IntPtr hwnd) =>
            NativeMethods.MagSetWindowFilterList(MagnifierHandle, NativeMethods.MW_FILTERMODE_EXCLUDE, 1, [hwnd]);

        protected override HandleRef BuildWindowCore(HandleRef parent)
        {
            MagnifierHandle = NativeMethods.CreateWindowEx(
                NativeMethods.WS_EX_CLIENTEDGE,
                NativeMethods.MagnifierWindowClass,
                "MagnifierWindow",
                NativeMethods.WS_CHILD | NativeMethods.WS_VISIBLE | NativeMethods.MS_SHOWMAGNIFIEDCURSOR,
                OffscreenPosition, OffscreenPosition, _size, _size,
                parent.Handle, IntPtr.Zero, NativeMethods.GetModuleHandle(null), IntPtr.Zero);

            var transform = NativeMethods.MAGTRANSFORM.Scale(_magnification);
            NativeMethods.MagSetWindowTransform(MagnifierHandle, ref transform);

            return new HandleRef(this, MagnifierHandle);
        }

        protected override void DestroyWindowCore(HandleRef hwnd) => NativeMethods.DestroyWindow(hwnd.Handle);

        protected override void Dispose(bool disposing)
        {
            var timer = _timer;
            _timer = null;
            if (disposing)
                timer?.Dispose();

            base.Dispose(disposing);

            if (disposing && timer != null)
                NativeMethods.MagUninitialize();
        }
    }
}
