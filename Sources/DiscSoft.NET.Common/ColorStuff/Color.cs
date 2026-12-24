namespace DiscSoft.NET.Base.ColorStuff
{
    /// <summary>ARGB color, one byte per channel.</summary>
    public readonly record struct Color(byte A, byte R, byte G, byte B)
    {
        public static Color FromArgb(byte a, byte r, byte g, byte b) => new(a, r, g, b);

        public static Color FromRgb(byte r, byte g, byte b) => new(byte.MaxValue, r, g, b);

        public override string ToString() => $"#{A:X2}{R:X2}{G:X2}{B:X2}";
    }

    public static class Colors
    {
        public static Color White => Color.FromRgb(255, 255, 255);
        public static Color Transparent => Color.FromArgb(0, 255, 255, 255);
    }
}
