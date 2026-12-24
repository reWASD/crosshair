using System;
using System.Windows.Markup;

namespace DiscSoft.NET.Common.Utils.Markup_Extensions
{
    public abstract class CastObjectToT<T> : MarkupExtension where T : struct
    {
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return rValue;
        }

        private T rValue;
        public CastObjectToT(object o)
        {
            if (o is T)
            {
                rValue = (T)o;
            }
            rValue = (T)Convert.ChangeType(o, typeof(T));
        }
    }

    public class CastObjectToInt : CastObjectToT<int> { public CastObjectToInt(object o) : base(o) { } }
    public class CastObjectToDouble : CastObjectToT<double> { public CastObjectToDouble(object o) : base(o) { } }
}
