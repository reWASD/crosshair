using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using DiscSoft.NET.Common.Utils;
using Application = System.Windows.Application;
using UserControl = System.Windows.Controls.UserControl;

namespace DiscSoft.NET.Common.View.Controls
{
    /// <summary>
    /// Interaction logic for WindowHeaderButtons.xaml
    /// </summary>
    public partial class WindowHeaderButtons : UserControl, INotifyPropertyChanged
    {
        private Window _hostWindow;
            
        private ImageSource _normalizeIcoDefault;
        private ImageSource _maximizeIcoDefault;

        public ImageSource MaximizeIcoDefault
        {
            get
            {
                if (_hostWindow?.WindowState == WindowState.Normal)
                {
                    return _maximizeIcoDefault;
                }
                else
                {
                    return _normalizeIcoDefault;
                }
            }
        }

        public WindowHeaderButtons()
        {
            InitializeComponent();
            Loaded += WindowHeaderButtons_Loaded;
        }

        private bool FirstTimeInited = false;
        void WindowHeaderButtons_Loaded(object sender, RoutedEventArgs e)
        {
            _hostWindow = VisualTreeHelperExt.FindParent<Window>(this);

            if (_hostWindow != null && !FirstTimeInited)
            {
                _hostWindow.StateChanged += (s, ev) =>
                {
                    OnPropertyChanged("MaximizeIcoDefault");
                };
            }

            _normalizeIcoDefault = Application.Current.TryFindResource("IcoNormalizeDefault") as ImageSource;
            _maximizeIcoDefault = Application.Current.TryFindResource("IcoMaximizeDefault") as ImageSource;

            DataContext = this;
            OnPropertyChanged(nameof(MaximizeIcoDefault));
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            if (System.Windows.Interop.ComponentDispatcher.IsThreadModal)
            {
                _hostWindow.DialogResult = false;
            }
            else
            {
                _hostWindow.Close();
            }
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.WindowState = WindowState.Minimized;
        }

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            MaximizeNormalize();
        }

        private void MaximizeNormalize()
        {
            if (_hostWindow.WindowState == WindowState.Maximized)
            {
                _hostWindow.WindowState = WindowState.Normal;
            }
            else if (_hostWindow.WindowState == WindowState.Normal)
            {
                _hostWindow.WindowState = WindowState.Maximized;
            }
        }

        #region DependencyProperties

        public static readonly DependencyProperty VisibilityMinimizeButtonProperty =
 DependencyProperty.Register(
 "VisibilityMinimizeButton",
 typeof(Visibility),
 typeof(WindowHeaderButtons),
 new UIPropertyMetadata(Visibility.Visible));

        public Visibility VisibilityMinimizeButton
        {
            get { return (Visibility)GetValue(VisibilityMinimizeButtonProperty); }
            set { SetValue(VisibilityMinimizeButtonProperty, value); }
        }

        public static readonly DependencyProperty VisibilityMaximizeButtonProperty =
  DependencyProperty.Register(
  "VisibilityMaximizeButton",
  typeof(Visibility),
  typeof(WindowHeaderButtons),
  new UIPropertyMetadata(Visibility.Visible));

        public Visibility VisibilityMaximizeButton
        {
            get { return (Visibility)GetValue(VisibilityMaximizeButtonProperty); }
            set { SetValue(VisibilityMaximizeButtonProperty, value); }
        }

        public static readonly DependencyProperty VisibilityCloseButtonProperty =
  DependencyProperty.Register(
  "VisibilityCloseButton",
  typeof(Visibility),
  typeof(WindowHeaderButtons),
  new UIPropertyMetadata(Visibility.Visible));

        public Visibility VisibilityCloseButton
        {
            get { return (Visibility)GetValue(VisibilityCloseButtonProperty); }
            set { SetValue(VisibilityCloseButtonProperty, value); }
        }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
