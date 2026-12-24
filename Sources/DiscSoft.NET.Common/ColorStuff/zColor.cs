using DiscSoft.NET.Base.ViewModel.BindableBase;

namespace DiscSoft.NET.Base.ColorStuff
{
    public class zColor : ZBindableBase
    {
        #region Data

        private byte _a;

        public byte A
        {
            get { return _a; }
            set { SetProperty(ref _a, value); }
        }

        private byte _r;

        public byte R
        {
            get { return _r; }
            set { SetProperty(ref _r, value); }
        }

        private byte _g;

        public byte G
        {
            get { return _g; }
            set { SetProperty(ref _g, value); }
        }

        private byte _b;

        public byte B
        {
            get { return _b; }
            set { SetProperty(ref _b, value); }
        }

        #endregion // End - Data

        public zColor()
        {
        }

        public zColor(Color color)
        {
            A = color.A;
            R = color.R;
            G = color.G;
            B = color.B;
        }

        public Color GetColor()
        {
            return Color.FromArgb(A, R, G, B);
        }

        public override string ToString()
        {
            return $"#{A:X2}{R:X2}{G:X2}{B:X2}";
        }

        public void SetColor(Color color)
        {
            A = color.A;
            R = color.R;
            G = color.G;
            B = color.B;
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            Color? color = null;

            if (obj is zColor zcolor)
            {
                color = zcolor.GetColor();
            }

            if (obj is Color c)
            {
                color = c;
            }
            if (color == null)
            {
                return false;
            }

            return A == color.Value.A &&
                   R == color.Value.R &&
                   G == color.Value.G &&
                   B == color.Value.B;
        }

        public override int GetHashCode()
        {
            return A << 24 + R << 16 + G << 8 + B;
        }
    }
}
