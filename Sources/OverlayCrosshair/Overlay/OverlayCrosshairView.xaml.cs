using System.Windows;
using System.Windows.Interop;
using OverlayCrosshair.Infrastructure.KeyBindings;

namespace DTOverlay
{
    /// <summary>Transparent window with the crosshair. Also controls the magnifier window.</summary>
    public partial class OverlayCrosshairView : Window
    {
        private const double DefaultDpi = 96;

        private readonly OverlayCrosshairVM _vm = new();
        private MagnificatorView? _magnifierWindow;

        public OverlayCrosshairView(Crosshair crosshair)
        {
            InitializeComponent();
            DataContext = _vm;
            Create(crosshair);
        }

        public bool IsShowed { get; private set; }

        public void HideCross()
        {
            IsShowed = false;
            Hide();
            NativeMethods.MagSetFullscreenTransform(1.0f, 0, 0);

            if (_magnifierWindow != null)
            {
                _magnifierWindow.Hide();
                _magnifierWindow.Close();
                _magnifierWindow = null;
            }
        }

        public void Create(Crosshair crosshair)
        {
            IsShowed = true;
            _vm.Set(crosshair);

            if (_vm.UseMagnifier)
            {
                NativeMethods.MagInitialize();
                if (_vm.IsFullscreen)
                {
                    if (!MagnifyFullscreen())
                        return;
                }
                else
                {
                    _magnifierWindow ??= new MagnificatorView(_vm.SizeMag, _vm.Magnification);
                    _magnifierWindow.Show();
                    SetPosSizeMag();
                }
            }

            if (_vm.UseCrosshair && !_vm.IsFullscreen)
            {
                SetPosSizeCross();
                Show();
            }

            if (_vm.UseMagnifier && _vm.UseCrosshair)
                _magnifierWindow?.ExcludeWindowFromMagnification(new WindowInteropHelper(this).Handle);
        }

        public void PreClose() => _magnifierWindow?.Close();

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            OverlayUtils.SetExtStyle(this);
        }

        private bool MagnifyFullscreen()
        {
            var screen = OverlayUtils.GetDesktopWorkingArea(_vm.SelectedMonitor);
            var xOffset = (int)((screen.Width - screen.Width / _vm.Magnification) / 2);
            var yOffset = (int)((screen.Height - screen.Height / _vm.Magnification) / 2);
            return NativeMethods.MagSetFullscreenTransform(_vm.Magnification, xOffset, yOffset);
        }

        private void SetPosSizeCross()
        {
            if (!_vm.UseCrosshair)
                return;

            OverlayUtils.SetAlign(_vm.SelectedMonitor, _vm.VerticalDelta, _vm.HorizontalDelta, this, true);
            NativeMethods.SetWindowPos(new WindowInteropHelper(this).Handle, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0,
                NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_SHOWWINDOW);
            Activate();

            Width = _vm.Size;
            Height = _vm.Size;
        }

        private void SetPosSizeMag()
        {
            if (!_vm.UseMagnifier || _magnifierWindow == null)
                return;

            _magnifierWindow.Width = _vm.SizeMag;
            _magnifierWindow.Height = _vm.SizeMag;
            OverlayUtils.SetAlign(_vm.SelectedMonitor, _vm.VerticalDelta, _vm.HorizontalDelta, _magnifierWindow, true);

            double scale = _vm.Magnification;
            var dpiScale = DefaultDpi / OverlayUtils.GetDpi(_vm.SelectedMonitor);
            var monitor = OverlayUtils.GetDesktopSize(_vm.SelectedMonitor);
            var x = (int)(monitor.Left + (monitor.Width - _vm.SizeMag / dpiScale / scale) / 2 + 2);
            var y = (int)(monitor.Top + (monitor.Height - _vm.SizeMag / dpiScale / scale) / 2 + 2);
            NativeMethods.MagSetWindowSource(_magnifierWindow.MagnifierHandle, new NativeMethods.RECT
            {
                Left = x,
                Top = y,
                Right = x + (int)(_vm.SizeMag * scale),
                Bottom = (int)(y + _vm.SizeMag * scale)
            });
        }

        private void UpdateSize(object sender, SizeChangedEventArgs e)
        {
            SetPosSizeMag();
            SetPosSizeCross();
        }
    }
}
