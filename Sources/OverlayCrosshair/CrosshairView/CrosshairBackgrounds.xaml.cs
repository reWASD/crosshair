using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OverlayCrosshair.Infrastructure;

namespace OverlayCrosshair.Controls.Crosshair
{
    /// <summary>
    /// Interaction logic for CrosshairBackgrounds.xaml
    /// </summary>
    public partial class CrosshairBackgrounds : UserControl
    {

        public static readonly DependencyProperty SelectedBackgroundIndexProperty = DependencyProperty.Register(
            "SelectedBackgroundIndex", typeof(int), typeof(CrosshairBackgrounds), new PropertyMetadata(0));

        public int SelectedBackgroundIndex
        {
            get { return (int)GetValue(SelectedBackgroundIndexProperty); }
            set { SetValue(SelectedBackgroundIndexProperty, value); }
        }



        public List<ImageSource> Backgrounds { get; set; }
        public CrosshairBackgrounds()
        {
            Backgrounds = new List<ImageSource>();
            for (int i = 0; i < Constants.CrosshairBackgroundsCount; i++)
            {
                Backgrounds.Add(Application.Current.TryFindResource("CrosshairBackground" + (i + 1)) as ImageSource);
            }

            InitializeComponent();
        }
    }
}
