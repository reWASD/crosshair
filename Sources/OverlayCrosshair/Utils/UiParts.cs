using DiscSoft.NET.Base.Utils;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using System.Text.Json;
using OverlayCrosshair.Infrastructure;

namespace OverlayCrosshair.Utils
{
    static public class UiParts
    {
        public static Rect GetCurrentScreenWorkArea()
        {

            var window = App.Current.MainWindow;
            var screen = Screen.FromPoint(new System.Drawing.Point((int)window.Left, (int)window.Top));
            var dpiScale = VisualTreeHelper.GetDpi(window);

            return new Rect
            {
                Width = screen.Bounds.Width / dpiScale.DpiScaleX,
                Height = screen.Bounds.Height / dpiScale.DpiScaleY
            };

        }

        public static T Load<T>(string binFilePath)
        {
            Tracer.TraceWrite($"Load bin file {binFilePath}");

            T result = default(T);
            try
            {
                if (File.Exists(binFilePath))
                {
                    using (var stream = DSUtils.WaitForFile(binFilePath, FileMode.Open, FileAccess.Read, FileShare.None))
                    using (var reader = new StreamReader(stream))
                    {
                        string json = reader.ReadToEnd();
                        result = JsonSerializer.Deserialize<T>(json);
                    }
                }
            }
            catch (Exception e)
            {
                Tracer.TraceException(e);
            }

            return result;
        }

        public static bool Save(object obj, string binFilePath)
        {
            Tracer.TraceWrite($"Save bin file {binFilePath}");

            try
            {
                if (!Directory.Exists(Constants.PROGRAMM_DATA_DIRECTORY_PATH))
                {
                    Tracer.TraceWrite($"Creating {Constants.PROGRAMM_DATA_DIRECTORY_PATH}");
                    Directory.CreateDirectory(Constants.PROGRAMM_DATA_DIRECTORY_PATH);
                }

                using (var stream = DSUtils.WaitForFile(binFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (StreamWriter sw = new StreamWriter(stream))
                {
                    Tracer.TraceWrite($"Opened {binFilePath} for writing");

                    string json = JsonSerializer.Serialize(obj);

                    sw.Write(json);
                }

                DSUtils.GrantAccess(binFilePath);
            }
            catch (Exception e)
            {
                Tracer.TraceException(e);
                return false;
            }

            return true;
        }
    }
}
