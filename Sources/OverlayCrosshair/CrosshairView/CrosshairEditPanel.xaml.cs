using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Forms;
using DTOverlay;

namespace OverlayCrosshair.Controls.Crosshair
{
    /// <summary>
    /// Interaction logic for CrosshairEditPanel.xaml
    /// </summary>
    public partial class CrosshairEditPanel : System.Windows.Controls.UserControl,  INotifyPropertyChanged
    {

        public bool IsManyMonitors => Monitors?.Count > 1;
        public ObservableCollection<string> Monitors { get; set; } = new();

        public event PropertyChangedEventHandler PropertyChanged;

        public CrosshairEditPanel()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            foreach (var screen in Screen.AllScreens)
            {
                string name = screen.GetMonitorName();
                Monitors.Add(name);
            }
            OnPropertyChanged(nameof(IsManyMonitors));
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
