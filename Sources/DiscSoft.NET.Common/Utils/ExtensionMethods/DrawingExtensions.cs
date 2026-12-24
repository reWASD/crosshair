using System.Windows.Media;

namespace DiscSoft.NET.Common.Utils.ExtensionMethods
{
    public static class DrawingExtensions
    {
        public static Drawing CloneWithChildren(this Drawing drawing)
        {
            return drawing?.Clone();
        }
    }
}
