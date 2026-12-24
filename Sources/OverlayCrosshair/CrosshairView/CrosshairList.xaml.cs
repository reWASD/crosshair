using System.Windows;
using System.Windows.Controls;

namespace OverlayCrosshair.Controls.Crosshair
{
    /// <summary>
    /// Interaction logic for CrosshairList.xaml
    /// </summary>
    public partial class CrosshairList : UserControl
    {
        public static readonly DependencyProperty SelectedCrosshairProperty = DependencyProperty.Register(
            "SelectedCrosshair", typeof(int), typeof(CrosshairList), new PropertyMetadata(default(int)));

        public int SelectedCrosshair
        {
            get { return (int)GetValue(SelectedCrosshairProperty); }
            set { SetValue(SelectedCrosshairProperty, value); }
        }

        public CrosshairList()
        {
            InitializeComponent();
        }
    }
}
