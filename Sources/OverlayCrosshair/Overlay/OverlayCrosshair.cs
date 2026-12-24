using DiscSoft.NET.Base.Utils;
using OverlayCrosshair.Infrastructure.KeyBindings;

namespace DTOverlay
{

    public class OverlayCrosshair
    {
        public OverlayCrosshair()
        {
        }

        public bool IsShowed => crosshairWindow?.IsShowed == true;


        public void Toggle(Crosshair crosshair)
        {
            if (crosshairWindow?.IsShowed == true)
            {
                crosshairWindow.HideCross();
            }
            else
            {
                Show(crosshair);
            }
        }


        private void Show(Crosshair crosshair)
        {

            if (crosshairWindow == null)
            {
                Tracer.TraceWrite("OverlayCrosshair Show Create");
                crosshairWindow = new OverlayCrosshairView(crosshair);
            }
            else
            {
                Tracer.TraceWrite("OverlayCrosshair Show Redraw");
                crosshairWindow.Create(crosshair);
            }
        }

        public void Close()
        {
            crosshairWindow?.PreClose();
            crosshairWindow?.Close();
        }


        // -----------------------------------------------------------
        private OverlayCrosshairView? crosshairWindow = null;

       
    }
}
