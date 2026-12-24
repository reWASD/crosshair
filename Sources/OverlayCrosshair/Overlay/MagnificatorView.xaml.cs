using System.Windows;

namespace DTOverlay
{
    /// <summary>Transparent window with the magnified part of the screen.</summary>
    public partial class MagnificatorView : Window
    {
        private readonly int _size;
        private readonly float _magnification;
        private MagnificatorHost? _magnifier;

        public MagnificatorView(int size, float magnification)
        {
            _size = size;
            _magnification = magnification;
            InitializeComponent();
        }

        public IntPtr MagnifierHandle => _magnifier?.MagnifierHandle ?? IntPtr.Zero;

        public void ExcludeWindowFromMagnification(IntPtr hwnd) => _magnifier?.ExcludeWindowFromMagnification(hwnd);

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            OverlayUtils.SetExtStyle(this);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (_magnifier != null)
                return;

            Width = _size;
            Height = _size;
            _magnifier = new MagnificatorHost(_size, _magnification);
            ControlHostElement.Child = _magnifier;
        }

        protected override void OnClosed(EventArgs e)
        {
            _magnifier?.Dispose();
            _magnifier = null;
            base.OnClosed(e);
        }
    }
}
