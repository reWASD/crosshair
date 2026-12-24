using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using DiscSoft.NET.Common.Utils.AttachedBehaviours;

namespace DiscSoft.NET.Common.Utils.Converters
{
    public class RecolorableSVGDrawingIdResolveConverter : MarkupExtension, IValueConverter
    {
        private static RecolorableSVGDrawingIdResolveConverter _converter;
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return _converter ?? (_converter = new RecolorableSVGDrawingIdResolveConverter());
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Drawing drawing)
            {
                var id = DrawingInfo.GetId(drawing);
                if (string.IsNullOrEmpty(id))
                {
                    return "imageWithNoName";
                }

                return id;
            }

            return "noImage";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
