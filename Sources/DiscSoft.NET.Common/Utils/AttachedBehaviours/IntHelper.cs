using System.Windows;
using System.Windows.Controls;

namespace DiscSoft.NET.Common.Utils.AttachedBehaviours
{
    public class IntHelper : DependencyObject
    {
        public static int GetIntArray(DependencyObject obj)
        {
            return (int)obj.GetValue(IntArrayProperty);
        }

        public static void SetIntArray(DependencyObject obj, int value)
        {
            obj.SetValue(IntArrayProperty, value);
        }

        public static readonly DependencyProperty IntArrayProperty =
            DependencyProperty.RegisterAttached("IntArray", typeof(int), typeof(IntHelper), new PropertyMetadata(0, OnIntArrayChanged));

        private static void OnIntArrayChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            var control = sender as ItemsControl;

            if (control != null)
            {
                if (e.NewValue is int count)
                {
                    var _intArray = new int[count];
                    for (int i = 0; i < count; i++)
                    {
                        _intArray[i] = i;
                    }

                    control.ItemsSource = _intArray;
                }
            }
        }
    }
}
