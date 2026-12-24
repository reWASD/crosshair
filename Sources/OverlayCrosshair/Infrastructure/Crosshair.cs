using System.Windows.Media;
using DiscSoft.NET.Base.ColorStuff;
using DiscSoft.NET.Base.ViewModel.BindableBase;
using System.Windows;
using System.Text.Json.Serialization;
using DiscSoft.NET.Common.Utils.Clases;
using DTOverlay;
using System.Windows.Forms;

namespace OverlayCrosshair.Infrastructure.KeyBindings
{
    public class Crosshair : ZBindableBase
    {
        private int _crosshairResourceIdx;
        private zColor _color;
        private zColor _edgingColor;
        private int _opacity;
        private int _size;
        private int _thickness;
        private int _edgingThickness;
        private int _horizontalDelta;
        private int _verticalDelta;
        private int _index = 0;

        public delegate void RestoreSettingsDelegate(Crosshair crosshair);
        public event RestoreSettingsDelegate RestoreSettingsEvent;


        private int _magnificationSizePercents;
        private double _magnification;
        private bool _useCrosshair = true;
        private bool _useMagnifier = true;

        public DTOverlay.OverlayCrosshair overlayCrosshair = new DTOverlay.OverlayCrosshair();
        public int HorizontalDelta
        {
            get => _horizontalDelta;
            set
            {
                if (value > 20 || value < -20)
                {
                    return;
                }

                if (SetProperty(ref _horizontalDelta, value))
                {
                    OnPropertyChanged(nameof(Margin));
                    OnPropertyChanged(nameof(ClippingMagnificationRect));
                    OnPropertyChanged(nameof(DeltaScaled));
                }
            }
        }
        public int VerticalDelta
        {
            get => _verticalDelta;
            set
            {
                if (value > 20 || value < -20)
                {
                    return;
                }
                if (SetProperty(ref _verticalDelta, value))
                {
                    OnPropertyChanged(nameof(Margin));
                    OnPropertyChanged(nameof(ClippingMagnificationRect));
                    OnPropertyChanged(nameof(DeltaScaled));
                }
            }

        }


        public int MagnificationSizePercents
        {
            get => _magnificationSizePercents;
            set
            {
                if (SetProperty(ref _magnificationSizePercents, value))
                {
                    OnPropertyChanged(nameof(ClippingMagnificationRect));
                }
            }
        }
        public double Magnification
        {
            get => _magnification;
            set
            {
                if (SetProperty(ref _magnification, value))
                {
                    OnPropertyChanged(nameof(DeltaScaled));
                }
            }
        }
        public bool UseCrosshair
        {
            get => _useCrosshair;
            set => SetProperty(ref _useCrosshair, value);
        }
        public bool UseMagnifier
        {
            get => _useMagnifier;
            set => SetProperty(ref _useMagnifier, value);
        }
        [JsonIgnore]
        public Point DeltaScaled
        {
            get
            {
                var clientArea = OverlayUtils.GetCurrentScreenBounds(App.Current.MainWindow);
                return new Point(-clientArea.Width * HorizontalDelta / 100.0 * (1.0 - 1.0 / Magnification), -clientArea.Height * VerticalDelta / 100.0 * (1.0 - 1.0 / Magnification));
            }
        }
        [JsonIgnore]
        public Rect ClippingMagnificationRect
        {
            get
            {
                var clientArea = OverlayUtils.GetCurrentScreenBounds(App.Current.MainWindow);
                if (MagnificationSizePercents == 100)
                {
                    return clientArea;
                }

                double height = clientArea.Height * MagnificationSizePercents / 100.0;
                return new Rect(clientArea.Width / 2.0 - height / 2.0 + clientArea.Width * HorizontalDelta / 100.0, clientArea.Height / 2.0 - height / 2.0 + clientArea.Height * VerticalDelta / 100.0, height, height);
            }
        }
        [JsonIgnore]
        public Thickness Margin => new Thickness(HorizontalDelta * 2, VerticalDelta * 2, 0, 0);


        public int CrosshairResourceIdx
        {
            get => _crosshairResourceIdx;
            set => SetProperty(ref _crosshairResourceIdx, value);
        }

        [JsonIgnore]
        public SolidColorBrush Brush => new (System.Windows.Media.Color.FromArgb(0xff, Color.R, Color.G, Color.B));

        [JsonIgnore]
        public SolidColorBrush EdgingBrush => new(System.Windows.Media.Color.FromArgb(EdgingColor.A, EdgingColor.R, EdgingColor.G, EdgingColor.B));

        public zColor Color
        {
            get => _color;
            set
            {
                if (SetProperty(ref _color, value))
                {
                    OnPropertyChanged(nameof(Brush));
                }
            }
        }

        public zColor EdgingColor
        {
            get => _edgingColor;
            set
            {
                if (SetProperty(ref _edgingColor, value))
                {
                    OnPropertyChanged(nameof(EdgingBrush));
                }
            }
        }

        [JsonIgnore]
        public double UIOpacity => (double)Opacity / 100.0;
        public int Opacity
        {
            get => _opacity;
            set
            {
                if (SetProperty(ref _opacity, value))
                {
                    OnPropertyChanged(nameof(UIOpacity));
                }
            }
        }

        public int Size
        {
            get => _size;
            set => SetProperty(ref _size, value);
        }

        
        public int Thickness
        {
            get => _thickness;
            set
            {
                if (SetProperty(ref _thickness, value))
                {
                    OnPropertyChanged(nameof(EdgingThicknessValue));
                }
            }
        }

        [JsonIgnore]
        public int EdgingThicknessValue => _thickness + _edgingThickness;

        public int EdgingThickness
        {
            get => _edgingThickness;
            set
            {
                if (SetProperty(ref _edgingThickness, value))
                {
                    OnPropertyChanged(nameof(EdgingThicknessValue));
                }
            }
        }


        private RelayCommand _turnOnOffCommand;
        [JsonIgnore]
        public RelayCommand TurnOnOffCommand =>
            _turnOnOffCommand ?? (_turnOnOffCommand = new RelayCommand(TurnOnOffCommandExecute));

        public void TurnOnOffCommandExecute()
        {
            overlayCrosshair.Toggle(this);
        }

        public void Close()
        {
            overlayCrosshair.Close();
        }

        private string _SelectedMonitor;
        public string SelectedMonitor
        {
            get => _SelectedMonitor;
            set => SetProperty(ref _SelectedMonitor, value);
        }
        

        #region RestoreToDefaultsMagnification

        private bool IsMagnificationChanged()
        {
            return MagnificationSizePercents != Constants.MagnificationSizePercentsDefault ||
                   Math.Abs(Magnification - Constants.MagnificationDefault) > 0.001;
        }

        public void RestoreToDefaultsMagnification()
        {
            Magnification = Constants.MagnificationDefault;
            MagnificationSizePercents = Constants.MagnificationSizePercentsDefault;
            RestoreSettingsEvent?.Invoke(this);
        }
        #endregion

        #region RestoreToDefaultsCrosshair

        private bool IsCrosshairChanged()
        {
            return CrosshairResourceIdx != Constants.CrosshairResourceIdxDefault ||
                Size != Constants.CrosshairSizeDefault ||
                Opacity != Constants.CrosshairOpacityDefault ||
                Thickness != Constants.CrosshairThicknessDefaultPercents ||
                EdgingThickness != Constants.CrosshairEdgingThicknessDefault || 
                !Color.Equals(Constants.CrosshairColorDefault) ||
                !EdgingColor.Equals(Constants.CrosshairEdgingColorDefault) ||
                HorizontalDelta != 0 ||
                VerticalDelta != 0;
        }

        public void RestoreToDefaultsCrosshair()
        {
            CrosshairResourceIdx = Constants.CrosshairResourceIdxDefault;
            Size = Constants.CrosshairSizeDefault;
            Opacity = Constants.CrosshairOpacityDefault;
            Thickness = Constants.CrosshairThicknessDefaultPercents;
            EdgingThickness = Constants.CrosshairEdgingThicknessDefault;
            Color = Constants.CrosshairColorDefault;
            EdgingColor = Constants.CrosshairEdgingColorDefault;
            HorizontalDelta = 0;
            VerticalDelta = 0;
            OnPropertyChanged(nameof(zColor));
            RestoreSettingsEvent?.Invoke(this);
        }
        #endregion

        private RelayCommand _restoreToDefaultsCommand;
        [JsonIgnore]
        public RelayCommand RestoreToDefaultsCommand =>
            _restoreToDefaultsCommand ?? (_restoreToDefaultsCommand = new RelayCommand(RestoreToDefaults, RestoreToDefaultsCommandCanExecute));

        public bool RestoreToDefaultsCommandCanExecute()
        {
            return IsCrosshairChanged() || IsMagnificationChanged();
        }

        public void RestoreToDefaults()
        {
            UseCrosshair = true;
            UseMagnifier = true;
            RestoreToDefaultsMagnification();
            RestoreToDefaultsCrosshair();
            foreach (var screen in Screen.AllScreens)
            {
                if (screen.Primary)
                {
                    string name = screen.GetMonitorName();
                    SelectedMonitor = name;
                    break;
                }
            }

        }

        public Crosshair()
        {
            RestoreToDefaults();
        }

    }
}
