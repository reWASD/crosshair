using System.Windows;
using System.Windows.Media;

namespace DiscSoft.NET.Common.View.Controls.Buttons
{
    public partial class RecolorableImageButton : BaseColoredButton
    {
        public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        "Source", typeof(ImageSource), typeof(RecolorableImageButton), new PropertyMetadata(default(ImageSource)));


        public static readonly DependencyProperty ColorShiftBrushProperty = DependencyProperty.Register(
        "ColorShiftBrush", typeof(Brush), typeof(RecolorableImageButton), new PropertyMetadata(default(Brush)));

        public ImageSource Source
        {
            get { return (ImageSource)GetValue(SourceProperty); }
            set { SetValue(SourceProperty, value); }
        }

        public Brush ColorShiftBrush
        {
            get { return (Brush) GetValue(ColorShiftBrushProperty); }
            set { SetValue(ColorShiftBrushProperty, value); }
        }

        public RecolorableImageButton()
        {
            InitializeComponent();
        }
    }
}
