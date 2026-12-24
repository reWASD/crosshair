using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OverlayCrosshair.Infrastructure;
using OverlayCrosshair.Infrastructure.KeyBindings;
using OverlayCrosshair.Utils;

namespace OverlayCrosshair.Views
{
    /// <summary>
    /// Interaction logic for CrosshairView.xaml
    /// </summary>
    public partial class CrosshairView : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
        private int _crosshairBackgrondIndex;

        public int CrosshairBackgrondIndex
        {
            get => _crosshairBackgrondIndex;
            set
            {
                if (_crosshairBackgrondIndex == value)
                {
                    return;
                }

                _crosshairBackgrondIndex = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CrosshairBackground));
            }
        }

        private Crosshair _currentCrosshair;
        public Crosshair CurrentCrosshair
        {
            get => _currentCrosshair;
            set
            {
                if (_currentCrosshair == value)
                {
                    return;
                }

                _currentCrosshair = value;
                OnPropertyChanged();
            }
        }

        private bool _isCenterlinesVisible;

        public bool IsCenterlinesVisible
        {
            get => _isCenterlinesVisible;
            set
            {
                if (_isCenterlinesVisible == value)
                {
                    return;
                }

                _isCenterlinesVisible = value;
                OnPropertyChanged();
            }
        }
        private Rect? _currentScreenWorkArea = null;

        public Rect CurrentScreenWorkArea => (_currentScreenWorkArea ?? (_currentScreenWorkArea = UiParts.GetCurrentScreenWorkArea())).Value;

        public ImageSource CrosshairBackground =>
            Application.Current.TryFindResource("CrosshairBackground" + (CrosshairBackgrondIndex + 1)) as ImageSource;

        public CrosshairView()
        {
            App.Current.MainWindow.Closing += OnAppClosing;
            CurrentCrosshair = UiParts.Load<Crosshair>(Path.Combine(Constants.PROGRAMM_DATA_DIRECTORY_PATH, "Crosshair.json"));
            if (CurrentCrosshair == null)
            {
                CurrentCrosshair = new Crosshair();
            }
            IsCenterlinesVisible = true;
            InitializeComponent();
        }

        private void OnAppClosing(object? sender, CancelEventArgs e)
        {
            CurrentCrosshair.Close();
            UiParts.Save(CurrentCrosshair, Path.Combine(Constants.PROGRAMM_DATA_DIRECTORY_PATH, "Crosshair.json"));
        }
    }
}
