using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DiscSoft.NET.Base.ColorStuff;
using DiscSoft.NET.Common.Utils.Clases;
using Color = DiscSoft.NET.Base.ColorStuff.Color;

namespace DiscSoft.NET.Common.View.Controls
{
    /// <summary>
    /// Interaction logic for zColorPicker.xaml
    /// </summary>
    public partial class zColorPicker : UserControl
    {
        #region PredefinedColorsContainerNumberOfRows

        public static readonly DependencyProperty PredefinedColorsContainerNumberOfRowsProperty = DependencyProperty.Register(
            "PredefinedColorsContainerNumberOfRows", typeof(int), typeof(zColorPicker), new PropertyMetadata(2));

        public int PredefinedColorsContainerNumberOfRows
        {
            get { return (int)GetValue(PredefinedColorsContainerNumberOfRowsProperty); }
            set { SetValue(PredefinedColorsContainerNumberOfRowsProperty, value); }
        }

        #endregion // End - PredefinedColorsContainerNumberOfRows

        #region PredefinedColorsContainerNumberOfColumns

        public static readonly DependencyProperty PredefinedColorsContainerNumberOfColumnsProperty = DependencyProperty.Register(
            "PredefinedColorsContainerNumberOfColumns", typeof(int), typeof(zColorPicker), new PropertyMetadata(6));

        public int PredefinedColorsContainerNumberOfColumns
        {
            get { return (int)GetValue(PredefinedColorsContainerNumberOfColumnsProperty); }
            set { SetValue(PredefinedColorsContainerNumberOfColumnsProperty, value); }
        }

        #endregion // End - PredefinedColorsContainerNumberOfColumns

        #region PredefinedColors

        public static readonly DependencyProperty PredefinedColorsProperty = DependencyProperty.Register(
            "PredefinedColors", typeof(ObservableCollection<Color>), typeof(zColorPicker), new PropertyMetadata(default(ObservableCollection<Color>)));

        public ObservableCollection<Color> PredefinedColors
        {
            get { return (ObservableCollection<Color>)GetValue(PredefinedColorsProperty); }
            set { SetValue(PredefinedColorsProperty, value); }
        }

        #endregion // End - PredefinedColors

        #region Color

        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            "Color", typeof(zColor), typeof(zColorPicker), new PropertyMetadata(default(zColor)));

        public zColor Color
        {
            get { return (zColor)GetValue(ColorProperty); }
            set { SetValue(ColorProperty, value); }
        }

        #endregion // End - Color

        #region ChangeColor

        public ICommand ChangeColorCommand
        {
            get { return _changeColor ?? (_changeColor = new RelayCommand<Color>(ChangeColor)); }
        }

        private void ChangeColor(Color color)
        {
            zColor newColor = new zColor();
            newColor.SetColor(Base.ColorStuff.Color.FromArgb(color.A, color.R, color.G, color.B));
            Color = newColor;
        }

        private RelayCommand<Color> _changeColor;

        #endregion //End ChangeColor

        #region PreDefinedColorSquareSize

        public static readonly DependencyProperty PreDefinedColorSquareSizeProperty = DependencyProperty.Register(
            "PreDefinedColorSquareSize", typeof(double), typeof(zColorPicker), new PropertyMetadata(29d));

        public double PreDefinedColorSquareSize
        {
            get { return (double)GetValue(PreDefinedColorSquareSizeProperty); }
            set { SetValue(PreDefinedColorSquareSizeProperty, value); }
        }

        #endregion // End - PreDefinedColorSquareSize

        #region PreDefinedColorsMargin

        public static readonly DependencyProperty PreDefinedColorsMarginProperty = DependencyProperty.Register(
            "PreDefinedColorsMargin", typeof(Thickness), typeof(zColorPicker), new PropertyMetadata(new Thickness(5)));

        public Thickness PreDefinedColorsMargin
        {
            get { return (Thickness)GetValue(PreDefinedColorsMarginProperty); }
            set { SetValue(PreDefinedColorsMarginProperty, value); }
        }

        #endregion // End - PreDefinedColorsMargin

        public zColorPicker()
        {
            InitializeComponent();
        }
    }
}
