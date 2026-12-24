using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DiscSoft.NET.Common.Utils;
using DiscSoft.NET.Common.Utils.AttachedBehaviours;

namespace DiscSoft.NET.Common.View.Controls
{
    public partial class WindowTitle : UserControl
    {
        private Window _hostWindow;
        public static DependencyProperty IcoVisibilityProperty = DependencyProperty.Register("IcoVisibility", typeof(Visibility), typeof(WindowTitle), new PropertyMetadata(Visibility.Visible));

        public Visibility IcoVisibility
        {
            get { return (Visibility)GetValue(IcoVisibilityProperty); }
            set { SetValue(IcoVisibilityProperty, value); }
        }

        public static readonly DependencyProperty IcoWidthProperty = DependencyProperty.Register(
            "IcoWidth", typeof(double?), typeof(WindowTitle), new PropertyMetadata(default(double?)));

        public double? IcoWidth
        {
            get { return (double?)GetValue(IcoWidthProperty); }
            set { SetValue(IcoWidthProperty, value); }
        }

        public static readonly DependencyProperty IcoHeightProperty = DependencyProperty.Register(
            "IcoHeight", typeof(double?), typeof(WindowTitle), new PropertyMetadata(default(double?)));

        public double? IcoHeight
        {
            get { return (double?)GetValue(IcoHeightProperty); }
            set { SetValue(IcoHeightProperty, value); }
        }

        public WindowTitle()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        bool _isLoaded = false;

        private void OnLoaded(object sender, RoutedEventArgs routedEventArgs)
        {
            if (_isLoaded)
                return;
            _isLoaded = true;

            _hostWindow = VisualTreeHelperExt.FindParent<Window>(Parent);
            if (_hostWindow == null)
            {
                _hostWindow = VisualTreeHelperExt.FindParentByParentProperty<Window>(Parent as FrameworkElement);
            }
            if (_hostWindow != null)
            {
                _hostWindow.DpiChanged += HostWindowOnDpiChanged;
            }

            var titleImage = Template.FindName("WindowTitleIcon", this) as Image;
            if (titleImage != null)
            {
                titleImage.Source = _hostWindow?.Icon;
            }

            MouseDown += Header_MouseLeftButtonDown;
            MouseMove += Header_MouseMove;
            MouseDoubleClick += OnMouseDoubleClick;
        }

        private void HostWindowOnDpiChanged(object sender, DpiChangedEventArgs e)
        {
            var titleImage = Template.FindName("WindowTitleIcon", this) as Image;
            if (titleImage != null)
            {
                var src = titleImage.Source;
                titleImage.Source = null;
                titleImage.Source = src;
            }
        }

        bool _skipDoubleClick = false;
        private void OnMouseDoubleClick(object sender, MouseButtonEventArgs mouseButtonEventArgs)
        {
            _skipDoubleClick = true;

            if (CustomResizeBorderBehaviour.GetAllowResize(_hostWindow))
            {
                SwitchState();
            }
        }

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs mouseButtonEventArgs)
        {
            if (mouseButtonEventArgs.LeftButton == MouseButtonState.Pressed)
            {
                _hostWindow?.DragMove();
            }
        }

        private void Header_MouseMove(object sender, MouseEventArgs e)
        {
            if (_skipDoubleClick)
            {
                _skipDoubleClick = false;
                return;
            }

            if (_hostWindow?.WindowState == WindowState.Maximized)
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                {
                    var mouseX = e.GetPosition(this).X;
                    var width = _hostWindow.RestoreBounds.Width;
                    var x = mouseX - width / 2;

                    if (x < 0)
                    {
                        x = 0;
                    }
                    else
                        if (x + width > SystemParameters.VirtualScreenWidth)
                    {
                        x = SystemParameters.VirtualScreenWidth - width;
                    }

                    _hostWindow.Left = x;
                    _hostWindow.Top = 0;
                    _hostWindow.WindowState = WindowState.Normal;
                    _hostWindow.DragMove();
                }
            }
        }

        private void SwitchState()
        {
            switch (_hostWindow?.WindowState)
            {
                case WindowState.Normal:
                    {
                        _hostWindow.WindowState = WindowState.Maximized;
                        break;
                    }
                case WindowState.Maximized:
                    {
                        _hostWindow.WindowState = WindowState.Normal;
                        break;
                    }
            }
        }
    }
}
