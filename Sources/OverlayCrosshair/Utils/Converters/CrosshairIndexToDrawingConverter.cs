using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using OverlayCrosshair.Infrastructure;

namespace OverlayCrosshair.Utils.Converters
{
    [ValueConversion(typeof(int), typeof(Drawing))]
    public class CrosshairIndexToDrawingConverter : MarkupExtension, IValueConverter
    {
        private static CrosshairIndexToDrawingConverter _converter;
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return _converter ?? (_converter = new CrosshairIndexToDrawingConverter());
        }


        public static object GetDrawingForCrosshairIndex(int crosshairIndex)
        {
            int idx = crosshairIndex + 1;
            if (idx > Constants.CrosshairResourcesMaxCount)
            {
                return null;
            }

            return App.Current.TryFindResource("Crosshair" + idx.ToString("D2")) as Drawing;
        }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;

            var castValue = (int)value;

            return GetDrawingForCrosshairIndex(castValue) ;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
