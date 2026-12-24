using System.Windows;
using System.Windows.Controls;

namespace OverlayCrosshair.Controls.Crosshair
{
    /// <summary>
    /// Interaction logic for CrosshairPosition.xaml
    /// </summary>
    public partial class CrosshairPosition : UserControl
    {

        public static readonly DependencyProperty CrosshairProperty = DependencyProperty.Register(
            "Crosshair", typeof(Infrastructure.KeyBindings.Crosshair), typeof(CrosshairPosition), new PropertyMetadata(null));

        public Infrastructure.KeyBindings.Crosshair Crosshair
        {
            get { return (Infrastructure.KeyBindings.Crosshair)GetValue(CrosshairProperty); }
            set { SetValue(CrosshairProperty, value); }
        }

        public static readonly DependencyProperty IsCenterlinesVisibleProperty = DependencyProperty.Register(
            "IsCenterlinesVisible", typeof(bool), typeof(CrosshairPosition), new PropertyMetadata(true));

        public bool IsCenterlinesVisible
        {
            get { return (bool)GetValue(IsCenterlinesVisibleProperty); }
            set { SetValue(IsCenterlinesVisibleProperty, value); }
        }


        public CrosshairPosition()
        {
            InitializeComponent();
        }

        private void UpButtonOnClick(object sender, RoutedEventArgs e)
        {
            Crosshair.VerticalDelta -= 1;
        }
        private void DownButtonOnClick(object sender, RoutedEventArgs e)
        {
            Crosshair.VerticalDelta += 1;
        }
        private void LeftButtonOnClick(object sender, RoutedEventArgs e)
        {
            Crosshair.HorizontalDelta -= 1;
        }
        private void RightButtonOnClick(object sender, RoutedEventArgs e)
        {
            Crosshair.HorizontalDelta += 1;
        }
        private void CenterButtonOnClick(object sender, RoutedEventArgs e)
        {
            Crosshair.HorizontalDelta = 0;
            Crosshair.VerticalDelta = 0;
        }

        private void CenterlinesOnClick(object sender, RoutedEventArgs e)
        {
            IsCenterlinesVisible = !IsCenterlinesVisible;
        }

    }
}
