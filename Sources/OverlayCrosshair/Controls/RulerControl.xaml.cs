using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OverlayCrosshair.Controls
{
    /// <summary>
    /// Interaction logic for RulerControl.xaml
    /// </summary>
    public partial class RulerControl : UserControl
    {
        #region MinValue

        public static readonly DependencyProperty MinValueProperty = DependencyProperty.Register(
            "MinValue", typeof(int), typeof(RulerControl), new PropertyMetadata(default(int), ReinitRuler));

        public int MinValue
        {
            get { return (int)GetValue(MinValueProperty); }
            set { SetValue(MinValueProperty, value); }
        }

        #endregion // End - MinValue

        #region MaxValue

        public static readonly DependencyProperty MaxValueProperty = DependencyProperty.Register(
            "MaxValue", typeof(int), typeof(RulerControl), new PropertyMetadata(default(int), ReinitRuler));

        public int MaxValue
        {
            get { return (int)GetValue(MaxValueProperty); }
            set { SetValue(MaxValueProperty, value); }
        }

        #endregion // End - MaxValue

        #region Increment

        public static readonly DependencyProperty IncrementProperty = DependencyProperty.Register(
            "Increment", typeof(int), typeof(RulerControl), new PropertyMetadata(default(int), ReinitRuler));

        public int Increment
        {
            get { return (int)GetValue(IncrementProperty); }
            set { SetValue(IncrementProperty, value); }
        }

        #endregion // End - Increment

        #region FontSize

        public static readonly DependencyProperty FontSizeProperty = DependencyProperty.Register(
            "FontSize", typeof(double), typeof(RulerControl), new PropertyMetadata(8.0, ReinitRuler));

        public double FontSize
        {
            get { return (double)GetValue(FontSizeProperty); }
            set { SetValue(FontSizeProperty, value); }
        }

        #endregion // End - Increment

        private static void ReinitRuler(DependencyObject o, DependencyPropertyChangedEventArgs args)
        {
            RulerControl ruler = o as RulerControl;
            ruler.ReinitRuler();
        }

        private void ReinitRuler()
        {
            if (Increment == 0)
            {
                return;
            }

            int count = (MaxValue - MinValue) / Increment;

            rulerGrid.ColumnDefinitions.Clear();
            rulerGrid.Children.Clear();
            
            for (int i = 0; i < count; i++)
            {
                ColumnDefinition column = new ColumnDefinition();
                rulerGrid.ColumnDefinitions.Add(column);
            }

            var tb = new TextBlock();
            tb.Margin = new Thickness(-1, 0, 0, 0);
            tb.HorizontalAlignment = HorizontalAlignment.Left;
            tb.VerticalAlignment = System.Windows.VerticalAlignment.Bottom;
            tb.FontSize = FontSize;
            tb.Text = MinValue.ToString();
            tb.Foreground = new SolidColorBrush(Colors.White);
            rulerGrid.Children.Add(tb);

            var border = new Border();
            border.Width=1;
            border.Height=4;
            border.HorizontalAlignment = HorizontalAlignment.Left;
            border.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            border.BorderThickness = new Thickness(1,1,1,1);
            border.BorderBrush = new SolidColorBrush(Colors.White);
            rulerGrid.Children.Add(border);


            for (int i = 0; i < count; i++)
            {
                string text = (MinValue + (i + 1) * Increment).ToString();
                
                var tbox = new TextBlock();
                tbox.Margin = new Thickness(0, 0, -0.1875 * FontSize  * text.Length, 0);
                tbox.HorizontalAlignment = HorizontalAlignment.Right;
                tbox.VerticalAlignment = System.Windows.VerticalAlignment.Bottom;
                tbox.FontSize = FontSize;
                tbox.Text = text;
                tbox.Foreground = new SolidColorBrush(Colors.White);
                Grid.SetColumn(tbox, i);
                rulerGrid.Children.Add(tbox);

                var b = new Border();
                b.Width = 1;
                b.Height = 4;
                b.HorizontalAlignment = HorizontalAlignment.Right;
                b.VerticalAlignment = System.Windows.VerticalAlignment.Top;
                b.BorderThickness = new Thickness(1, 1, 1, 1);
                b.BorderBrush = new SolidColorBrush(Colors.White);
                Grid.SetColumn(b, i);
                rulerGrid.Children.Add(b);
            }

        }

        public RulerControl()
        {
            InitializeComponent();
        }
    }
}
