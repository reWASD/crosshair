using System.Windows;

namespace OverlayCrosshair.Utils.AttachedBehaviours
{
    public class ScaleByMonitorSizeService
    {

        private static Rect? _currentScreenWorkArea = null;

        private static Rect CurrentScreenWorkArea => (_currentScreenWorkArea ?? (_currentScreenWorkArea = UiParts.GetCurrentScreenWorkArea())).Value;

        public static readonly DependencyProperty WidthProperty = DependencyProperty.RegisterAttached(
            "Width",
            typeof(int),
            typeof(ScaleByMonitorSizeService),
            new PropertyMetadata(0, OnWidthChanged)
        );

        public static object GetWidth(DependencyObject d)
        { return d.GetValue(WidthProperty); }

        public static void SetWidth(DependencyObject d, int value)
        { d.SetValue(WidthProperty, value); }

        private static void OnWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as FrameworkElement;
            if (control == null)
                return;
            if (e.NewValue is int intVal)
            {
                control.Width = CurrentScreenWorkArea.Height * intVal / 1000.0;
            }
        }

        
        public static readonly DependencyProperty HeightProperty = DependencyProperty.RegisterAttached(
            "Height",
            typeof(int),
            typeof(ScaleByMonitorSizeService),
            new PropertyMetadata(0, OnHeightChanged)
        );

        public static object GetHeight(DependencyObject d)
        { return d.GetValue(HeightProperty) as object; }

        public static void SetHeight(DependencyObject d, int value)
        { d.SetValue(HeightProperty, value); }

        private static void OnHeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as FrameworkElement;
            if (control == null)
                return;
            if (e.NewValue is int intVal)
            {
                control.Height = CurrentScreenWorkArea.Height * intVal / 1000.0;
            }
        }

        public static readonly DependencyProperty MarginProperty = DependencyProperty.RegisterAttached(
            "Margin",
            typeof(Thickness),
            typeof(ScaleByMonitorSizeService),
            new PropertyMetadata(new Thickness(), OnMarginChanged)
        );

        public static object GetMargin(DependencyObject d)
        { return d.GetValue(MarginProperty) as object; }

        public static void SetMargin(DependencyObject d, Thickness value)
        { d.SetValue(MarginProperty, value); }

        private static void OnMarginChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as FrameworkElement;
            if (control == null)
                return;
            if (e.NewValue is Thickness margin)
            {

                control.Margin = new Thickness(CurrentScreenWorkArea.Width * margin.Left / 100.0,
                    CurrentScreenWorkArea.Height * margin.Top / 100.0,
                    CurrentScreenWorkArea.Width * margin.Right / 100.0,
                    CurrentScreenWorkArea.Height * margin.Bottom / 100.0);
            }
        }

    }
}
