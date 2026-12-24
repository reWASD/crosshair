using System.Windows;
using System.Windows.Controls;

namespace OverlayCrosshair.Controls
{
    /// <summary>
    /// Interaction logic for ScrollableSliderWithReset.xaml
    /// </summary>
    public partial class ScrollableSliderWithReset : UserControl
    {
        #region Dependency Properties


        public static readonly DependencyProperty TickFrequencyProperty = DependencyProperty.Register(
            "TickFrequency", typeof(double), typeof(ScrollableSliderWithReset), new PropertyMetadata(1.0));

        public double TickFrequency
        {
            get { return (double)GetValue(TickFrequencyProperty); }
            set { SetValue(TickFrequencyProperty, value); }
        }

        public static readonly DependencyProperty ScrollStepProperty = DependencyProperty.Register(
            "ScrollStep", typeof(int), typeof(ScrollableSliderWithReset), new PropertyMetadata(1));

        public int ScrollStep
        {
            get { return (int)GetValue(ScrollStepProperty); }
            set { SetValue(ScrollStepProperty, value); }
        }

        public static readonly DependencyProperty InvertFillProperty = DependencyProperty.Register(
            "InvertFill", typeof(bool), typeof(ScrollableSliderWithReset), new PropertyMetadata(default(bool)));

        public bool InvertFill
        {
            get { return (bool)GetValue(InvertFillProperty); }
            set { SetValue(InvertFillProperty, value); }
        }


        public static readonly DependencyProperty ResetButtonVisibleProperty = DependencyProperty.Register(
            "ResetButtonVisible", typeof(bool), typeof(ScrollableSliderWithReset), new PropertyMetadata(false));

        public bool ResetButtonVisible
        {
            get { return (bool)GetValue(ResetButtonVisibleProperty); }
            set { SetValue(ResetButtonVisibleProperty, value); }
        }


        public static readonly DependencyProperty ScrollableSliderStyleProperty = DependencyProperty.Register(
            "ScrollableSliderStyle", typeof(Style), typeof(ScrollableSliderWithReset), new PropertyMetadata(default(Style)));

        public Style ScrollableSliderStyle
        {
            get { return (Style)GetValue(ScrollableSliderStyleProperty); }
            set { SetValue(ScrollableSliderStyleProperty, value); }
        }

        public static readonly DependencyProperty IsSnapToTickEnabledProperty = DependencyProperty.Register(nameof(IsSnapToTickEnabled), typeof(bool), typeof(ScrollableSliderWithReset), new PropertyMetadata(false));

        public bool IsSnapToTickEnabled
        {
            get { return (bool)GetValue(IsSnapToTickEnabledProperty); }
            set { SetValue(IsSnapToTickEnabledProperty, value); }
        }

        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(nameof(Maximum), typeof(double), typeof(ScrollableSliderWithReset));

        public double Maximum
        {
            get { return (double)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }

        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(nameof(Minimum), typeof(double), typeof(ScrollableSliderWithReset));

        public double Minimum
        {
            get { return (double)GetValue(MinimumProperty); }
            set { SetValue(MinimumProperty, value); }
        }

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(nameof(Value), typeof(double), typeof(ScrollableSliderWithReset));

        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public static readonly DependencyProperty DefaultValueProperty = DependencyProperty.Register(nameof(DefaultValue), typeof(double), typeof(ScrollableSliderWithReset));

        public double DefaultValue
        {
            get { return (double)GetValue(DefaultValueProperty); }
            set { SetValue(DefaultValueProperty, value); }
        }
        public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register(nameof(SmallChange), typeof(double), typeof(ScrollableSliderWithReset));

        public double SmallChange
        {
            get { return (double)GetValue(SmallChangeProperty); }
            set { SetValue(SmallChangeProperty, value); }
        }
        public static readonly DependencyProperty LargeChangeProperty = DependencyProperty.Register(nameof(LargeChange), typeof(double), typeof(ScrollableSliderWithReset));

        public double LargeChange
        {
            get { return (double)GetValue(LargeChangeProperty); }
            set { SetValue(LargeChangeProperty, value); }
        }

        #endregion // End - Dependency Properties

        public ScrollableSliderWithReset()
        {
            InitializeComponent();
        }

        private void ResetButton_OnClick(object sender, RoutedEventArgs e)
        {
            Value = DefaultValue;
        }
    }
}
