using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DiscSoft.NET.Common.Utils.AttachedBehaviours
{
    public class ImageRecolor
    {
        /// <summary>Shows the image as a silhouette of one color. The shape comes from the alpha channel of the source.</summary>
        public static void ChangeImageColor(Image img, Color color)
        {
            if (img?.Source is BitmapSource bitmap)
                img.Source = FillShape(bitmap, color);
        }

        private static BitmapSource FillShape(BitmapSource bitmap, Color color)
        {
            var source = new FormatConvertedBitmap(bitmap, PixelFormats.Bgra32, null, 0);
            var stride = source.PixelWidth * 4;
            var data = new byte[stride * source.PixelHeight];
            source.CopyPixels(data, stride, 0);

            for (var pixel = 0; pixel < data.Length; pixel += 4)
            {
                var alpha = data[pixel + 3];
                if (alpha == 0)
                    continue;

                data[pixel] = color.B;
                data[pixel + 1] = color.G;
                data[pixel + 2] = color.R;
                data[pixel + 3] = (byte)(alpha * color.A / 255);
            }

            return BitmapSource.Create(source.PixelWidth, source.PixelHeight, bitmap.DpiX, bitmap.DpiY, source.Format, null, data, stride);
        }

        public static void ChangeSVGColor(Image img, Brush brush, bool isColorShiftFill = true, bool isColorShiftStroke = true, bool isColorShiftInvisible = true, int thicknessScalePercent = 100)
        {
            var imgAsDrawingGroup = img.Source as DrawingImage;
            if (imgAsDrawingGroup != null)
            {
                ChangeColorForDrawing(imgAsDrawingGroup.Drawing, brush, isColorShiftFill, isColorShiftStroke, isColorShiftInvisible, thicknessScalePercent);
            }
        }

        private static void SetFillForDrawingGroup(DrawingGroup group, Brush brush, bool isColorShiftFill, bool isColorShiftStroke, bool isColorShiftInvisible, int thicknessScalePercent = 100)
        {
            foreach (Drawing drawing in group.Children)
            {
                ChangeColorForDrawing(drawing, brush, isColorShiftFill, isColorShiftStroke, isColorShiftInvisible, thicknessScalePercent);
            }
        }

        private static void ChangeColorForDrawing(Drawing drawing, Brush brush, bool isColorShiftFill, bool isColorShiftStroke, bool isColorShiftInvisible, int thicknessScalePercent = 100)
        {
            if (drawing is DrawingGroup)
                SetFillForDrawingGroup(drawing as DrawingGroup, brush, isColorShiftFill, isColorShiftStroke, isColorShiftInvisible, thicknessScalePercent);

            else if (drawing is GeometryDrawing)
            {
                var geo = drawing as GeometryDrawing;
                var brushAsSolid = geo.Brush as SolidColorBrush;

                if (isColorShiftFill && (isColorShiftInvisible || (geo.Brush != null && geo.Brush.Opacity != 0 && (brushAsSolid == null || brushAsSolid.Color.A != 0))))
                {
                    geo.Brush = brush; // For changing FILL
                }

                if (geo.Geometry is EllipseGeometry ellipse && DrawingInfo.GetId(drawing) != "noResize")
                {
                    ellipse.RadiusX *= thicknessScalePercent / 100.0;
                    ellipse.RadiusY *= thicknessScalePercent / 100.0;
                }

                if (isColorShiftStroke && (isColorShiftInvisible || (geo.Pen != null && geo.Pen?.Brush?.Opacity != 0)))
                {
                    if (geo.Pen == null)
                    {
                        geo.Pen = new Pen(brush, thicknessScalePercent / 100.0);
                    }
                    else
                    {
                        geo.Pen.Brush = brush;
                        if (thicknessScalePercent != 100)
                        {
                            geo.Pen.Thickness *= thicknessScalePercent / 100.0;
                        }
                    }
                }
            }
            else if (drawing is GlyphRunDrawing)
            {
                ((GlyphRunDrawing)drawing).ForegroundBrush = brush;
            }
        }
    }
}
