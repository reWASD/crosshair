using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using DiscSoft.NET.Base.ColorStuff;

namespace DiscSoft.NET.Common.Utils.Converters
{
    [MarkupExtensionReturnType(typeof(IValueConverter))]
    [ValueConversion(typeof(Base.ColorStuff.Color), typeof(SolidColorBrush))]
    public class ColorToSolidBrushConverter : MarkupExtension, IValueConverter
    {
        private static ColorToSolidBrushConverter _converter;
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return _converter ?? (_converter = new ColorToSolidBrushConverter());
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isReturnString = parameter is string str && str.ToLower() == "s";

            if (value is Base.ColorStuff.Color color)
            {
                return isReturnString? color.ToString() : new SolidColorBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B));
            }

            if (value is zColor zColor)
            {
                var c = zColor.GetColor();
                return isReturnString ? c.ToString() : new SolidColorBrush(System.Windows.Media.Color.FromArgb(c.A, c.R, c.G, c.B));
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
