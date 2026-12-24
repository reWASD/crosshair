using System.Windows;

namespace DiscSoft.NET.Common.Utils.AttachedBehaviours
{
    /// <summary>Marks parts of a vector image, so that code can find them.</summary>
    public static class DrawingInfo
    {
        public static readonly DependencyProperty IdProperty = DependencyProperty.RegisterAttached(
            "Id", typeof(string), typeof(DrawingInfo), new PropertyMetadata(string.Empty));

        public static string GetId(DependencyObject element) => (string)element.GetValue(IdProperty);

        public static void SetId(DependencyObject element, string value) => element.SetValue(IdProperty, value);
    }
}
