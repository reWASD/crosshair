using System.Windows;
using System.Windows.Media;

namespace DiscSoft.NET.Common.Utils
{
    public static class VisualTreeHelperExt
    {
        /// <summary>The nearest ancestor of the given type in the visual tree; from a template root it goes on to the templated control.</summary>
        public static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            while (child is Visual)
            {
                child = VisualTreeHelper.GetParent(child) ?? (child as FrameworkElement)?.TemplatedParent;
                if (child is T parent)
                    return parent;
            }

            return null;
        }

        /// <summary>The nearest ancestor of the given type by the Parent property. Works before the visual tree is built.</summary>
        public static T FindParentByParentProperty<T>(FrameworkElement child) where T : FrameworkElement
        {
            var parent = child?.Parent as FrameworkElement;
            while (parent != null && parent is not T)
                parent = parent.Parent as FrameworkElement;

            return parent as T;
        }
    }
}
