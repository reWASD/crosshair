using System.Collections.ObjectModel;
using DiscSoft.NET.Base.ColorStuff;

namespace OverlayCrosshair.Controls.Crosshair
{
    public class CrosshairColorConstants
    {

        public static readonly ObservableCollection<Color> ColorCollection =
        [
            Color.FromRgb(0xff, 0xff, 0xff),
            Color.FromRgb(0x6e, 0xff, 0x28),
            Color.FromRgb(0xff, 0x1c, 0x1c),
            Color.FromRgb(0x68, 0xf0, 0xed),
            Color.FromRgb(0x00, 0x00, 0x00),

            Color.FromRgb(0xff, 0x97, 0x00),
            Color.FromRgb(0x35, 0x98, 0xfe),
            Color.FromRgb(0xff, 0xeb, 0x3c),
            Color.FromRgb(0xc0, 0x00, 0xff),
            Color.FromRgb(0x00, 0xff, 0x99)
        ];


        public static readonly ObservableCollection<Color> EdgingColorCollection =
        [
            Color.FromArgb(0x00, 0xff, 0xff, 0xff),
            Color.FromRgb(0x00, 0x00, 0x00),
            Color.FromRgb(0x6e, 0xff, 0x28),
            Color.FromRgb(0xff, 0x1c, 0x1c),
            Color.FromRgb(0x68, 0xf0, 0xed),

            Color.FromRgb(0xff, 0xff, 0xff),
            Color.FromRgb(0xff, 0x97, 0x00),
            Color.FromRgb(0x35, 0x98, 0xfe),
            Color.FromRgb(0xff, 0xeb, 0x3c),
            Color.FromRgb(0xc0, 0x00, 0xff),
        ];
    }
}
