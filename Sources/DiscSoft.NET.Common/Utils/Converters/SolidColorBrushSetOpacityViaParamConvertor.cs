using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;

namespace DiscSoft.NET.Common.Utils.Converters
{
    [MarkupExtensionReturnType(typeof(IValueConverter))]
    [ValueConversion(typeof(SolidColorBrush), typeof(Color))]
    public class SolidColorBrushSetOpacityViaParamConvertor : MarkupExtension, IValueConverter
    {
        private static SolidColorBrushSetOpacityViaParamConvertor _converter;
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return _converter ?? (_converter = new SolidColorBrushSetOpacityViaParamConvertor());
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is SolidColorBrush)
            {
                var scBrush = (SolidColorBrush)value;
                if (parameter is double)
                {
                    scBrush.Opacity = (double)parameter;
                }
                else if (parameter is string)
                {
                    var text = ((string)parameter).Replace(',', '.');
                    double dValue ;
                    if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out dValue))
                    {
                        var newColor = scBrush.Color;
                        newColor.A = (byte) Math.Round(dValue*byte.MaxValue);
                        value = new SolidColorBrush(newColor);
                    }
                }
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
