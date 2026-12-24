using DiscSoft.NET.Base.ViewModel.BindableBase;
using System.Windows.Media;
using System.Drawing;
using OverlayCrosshair.Infrastructure.KeyBindings;

namespace DTOverlay
{


    public class OverlayCrosshairVM : ZBindableBase
    {
        public void Set(Crosshair cross)
        {
            SelectedMonitor = cross.SelectedMonitor;
            CrosshairType = cross.CrosshairResourceIdx;
            Opacity = cross.Opacity / 100.0f;
            Thickness = cross.Thickness;
            EdgingThickness = cross.Thickness + cross.EdgingThickness;
            Brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(cross.Color.R, cross.Color.G, cross.Color.B));
            EdgingBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(cross.EdgingColor.A, cross.EdgingColor.R, cross.EdgingColor.G, cross.EdgingColor.B));

            Rectangle desktopWorkingArea = OverlayUtils.GetDesktopWorkingArea(SelectedMonitor, true);
            var dpiX = OverlayUtils.GetDpi(SelectedMonitor);
            var dpiCoeeficient = (double)96 / dpiX;
            int calcSide = Math.Min(desktopWorkingArea.Height, desktopWorkingArea.Width);
            SizeMag = (int)(calcSide * cross.MagnificationSizePercents / 100 * dpiCoeeficient);
            IsFullscreenExclusive = OverlayUtils.IsFullscreenExclusive();
            IsFullscreen = cross.MagnificationSizePercents >= 100 || IsFullscreenExclusive;
            Magnification = (float)cross.Magnification;
            UseMagnifier = cross.UseMagnifier;
            UseCrosshair = cross.UseCrosshair;

            // The full-screen zoom also magnifies the crosshair window, so its size and offset are reduced by the same factor.
            var zoomCompensation = UseMagnifier && IsFullscreen && !IsFullscreenExclusive && Magnification > 0 ? 1.0 / Magnification : 1.0;
            Size = calcSide * cross.Size / 1000 * dpiCoeeficient * zoomCompensation;
            HorizontalDelta = (int)(desktopWorkingArea.Width * cross.HorizontalDelta / 100 * zoomCompensation);
            VerticalDelta = (int)(desktopWorkingArea.Height * cross.VerticalDelta / 100 * zoomCompensation);
        }

        public string SelectedMonitor;
        double _Opacity;
        public double Opacity {
            get => _Opacity;
            set => SetProperty(ref _Opacity, value);
        }

        int _Thickness;
        public int Thickness {
            get => _Thickness;
            set => SetProperty(ref _Thickness, value);
        }

        int _edgingThickness;
        public int EdgingThickness
        {
            get => _edgingThickness;
            set => SetProperty(ref _edgingThickness, value);
        }

        public int HorizontalDelta { get; set; }

        double _Size;
        public double Size {
            get => _Size ; 
            set => SetProperty(ref _Size, value);
        }
        public int VerticalDelta { get; set; }

        float _Magnification;
        public float Magnification
        {
            get => _Magnification;
            set => SetProperty(ref _Magnification, value);
        }

        int _SizeMag;
        public int SizeMag
        {
            get => _SizeMag;
            set => SetProperty(ref _SizeMag, value);
        }

        SolidColorBrush _Brush;
        public SolidColorBrush Brush { 
            get => _Brush;
            set => SetProperty(ref _Brush, value);
        }

        SolidColorBrush _edgingBrush;
        public SolidColorBrush EdgingBrush
        {
            get => _edgingBrush;
            set => SetProperty(ref _edgingBrush, value);
        }


        private int _crosshairType;
        public int CrosshairType
        {
            get => _crosshairType;
            set => SetProperty(ref _crosshairType, value);
        }

        private bool _UseMagnifier;
        public bool UseMagnifier
        {
            get => _UseMagnifier;
            set => SetProperty(ref _UseMagnifier, value);
        }

        private bool _IsFullscreen;
        public bool IsFullscreen
        {
            get => _IsFullscreen;
            set => SetProperty(ref _IsFullscreen, value);
        }

        private bool _IsFullscreenExclusive;
        /// <summary>An exclusive full-screen game is running: windows cannot be drawn over it.</summary>
        public bool IsFullscreenExclusive
        {
            get => _IsFullscreenExclusive;
            set => SetProperty(ref _IsFullscreenExclusive, value);
        }

        private bool _UseCrosshair;
        public bool UseCrosshair
        {
            get => _UseCrosshair;
            set => SetProperty(ref _UseCrosshair, value);
        }

    }
}
