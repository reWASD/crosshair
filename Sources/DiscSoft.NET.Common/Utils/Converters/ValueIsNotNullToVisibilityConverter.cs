using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace DiscSoft.NET.Common.Utils.Converters
{
    [MarkupExtensionReturnType(typeof(IValueConverter))]
    [ValueConversion(typeof(object), typeof(Visibility))]
    public class ValueIsNotNullToVisibilityConverter : MarkupExtension, IValueConverter
    {
        private static ValueIsNotNullToVisibilityConverter _converter;

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return _converter ?? (_converter = new ValueIsNotNullToVisibilityConverter());
        }

        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool bValue = value != null;
            var strVal = value as string;
            var hidden = parameter?.ToString() == "hidden";
            //reverse conversion (false=>Visible, true=>collapsed) on any given parameter
            if (strVal != null && strVal == "")
            {
                bValue = false;
            }

            bool output = (!hidden && parameter == null) ? bValue : !bValue;
            return output ? Visibility.Visible : hidden ? Visibility.Hidden : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
