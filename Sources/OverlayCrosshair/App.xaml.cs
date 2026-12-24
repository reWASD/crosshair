using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;

namespace OverlayCrosshair
{
    static class Program
    {

        [DllImport("User32.dll")]
        private static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);
        private static readonly IntPtr DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new IntPtr(-4);

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);

            new App().Run();
        }
    }

    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            InitializeComponent();
            CheckDPIAwareResources();

            base.OnStartup(e);

            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
        }

        private void CheckDPIAwareResources()
        {
            var dpiXProperty = typeof(SystemParameters).GetProperty("DpiX", BindingFlags.NonPublic | BindingFlags.Static);
            var dpiX = (int)dpiXProperty.GetValue(null, null);


            CheckDPIAwareResources(dpiX, new Uri("/DiscSoft.NET.Common;component/Images/_Images4k.xaml", UriKind.Relative));
        }
        ResourceDictionary addedLangDict = null;
        private void CheckDPIAwareResources(int dpiX,  Uri x300uri)
        {

            Uri appropriateUri = null;
            if (dpiX <= 96)
            {
                if (addedLangDict != null)
                {
                    Current.Resources.MergedDictionaries.Remove(addedLangDict);
                    addedLangDict = null;
                }
                return;
            }
            appropriateUri = x300uri;

            if (appropriateUri != null)
            {
                if (addedLangDict != null)
                {
                    Current.Resources.MergedDictionaries.Remove(addedLangDict);
                }

                try
                {
                    addedLangDict = Application.LoadComponent(appropriateUri) as ResourceDictionary;
                    Current.Resources.MergedDictionaries.Add(addedLangDict);
                }
                catch (Exception)
                {
                }
            }
        }
    }

}
