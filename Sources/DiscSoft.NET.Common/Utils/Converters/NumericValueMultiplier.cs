using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace DiscSoft.NET.Common.Utils.Converters
{
    [MarkupExtensionReturnType(typeof(IValueConverter))]
    public class NumericValueMultiplier : MarkupExtension, IValueConverter, IMultiValueConverter
    {
        private static NumericValueMultiplier _converter;
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return _converter ?? (_converter = new NumericValueMultiplier());
        }

        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var castParameter = double.Parse(parameter.ToString(), CultureInfo.InvariantCulture);
            
            if (value is Thickness margin)
            {
                return new Thickness(margin.Left * castParameter, margin.Top * castParameter, margin.Right * castParameter, margin.Bottom * castParameter);
            }

            double parsed;
            if (double.TryParse(value.ToString(), out parsed))
            {
                return parsed * castParameter;
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        #endregion

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            double outValue = 1;
            foreach (var value in values)
            {
                double parsed;
                if (double.TryParse(value.ToString(), out parsed))
                {
                    outValue *= parsed;
                }
            }

            return outValue;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
