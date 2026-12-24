using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DTOverlay
{
    /// <summary>Reads monitor names from the Windows display configuration.</summary>
    public static class MonitorNames
    {
        private const uint QDC_ONLY_ACTIVE_PATHS = 2;
        private const int ERROR_SUCCESS = 0;
        private const int ERROR_INSUFFICIENT_BUFFER = 122;
        private const int GET_SOURCE_NAME = 1;
        private const int GET_TARGET_NAME = 2;
        private const int ModeInfoSize = 64;

        /// <summary>
        /// Monitor name with the target id, for example "DELL U2720Q (4353)", or null if Windows does not report it.
        /// The id tells two monitors of the same model apart. The name is saved in the settings file, so its format must not change.
        /// </summary>
        public static string? GetMonitorName(this Screen screen)
        {
            foreach (var path in GetActivePaths())
            {
                var source = new SourceDeviceName { Header = Header<SourceDeviceName>(GET_SOURCE_NAME, path.SourceAdapter, path.SourceId) };
                if (DisplayConfigGetDeviceInfo(ref source) != ERROR_SUCCESS || source.GdiDeviceName != screen.DeviceName)
                    continue;

                var target = new TargetDeviceName { Header = Header<TargetDeviceName>(GET_TARGET_NAME, path.TargetAdapter, path.TargetId) };
                if (DisplayConfigGetDeviceInfo(ref target) == ERROR_SUCCESS)
                    return $"{target.FriendlyName} ({path.TargetId})";
            }

            return null;
        }

        private static PathInfo[] GetActivePaths()
        {
            int result;
            do
            {
                if (GetDisplayConfigBufferSizes(QDC_ONLY_ACTIVE_PATHS, out var pathCount, out var modeCount) != ERROR_SUCCESS)
                    return [];

                var paths = new PathInfo[pathCount];
                result = QueryDisplayConfig(QDC_ONLY_ACTIVE_PATHS, ref pathCount, paths, ref modeCount, new byte[modeCount * ModeInfoSize], IntPtr.Zero);
                if (result == ERROR_SUCCESS)
                    return paths[..(int)pathCount];
            }
            while (result == ERROR_INSUFFICIENT_BUFFER); // a monitor was connected between the two calls

            return [];
        }

        private static DeviceInfoHeader Header<T>(int type, Luid adapter, uint id) where T : struct =>
            new() { Type = type, Size = Marshal.SizeOf<T>(), Adapter = adapter, Id = id };

        [StructLayout(LayoutKind.Sequential)]
        private struct Luid
        {
            public uint Low;
            public int High;
        }

        /// <summary>DISPLAYCONFIG_PATH_INFO</summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct PathInfo
        {
            public Luid SourceAdapter;
            public uint SourceId;
            public uint SourceModeIndex;
            public uint SourceStatus;

            public Luid TargetAdapter;
            public uint TargetId;
            public uint TargetModeIndex;
            public uint OutputTechnology;
            public uint Rotation;
            public uint Scaling;
            public uint RefreshRateNumerator;
            public uint RefreshRateDenominator;
            public uint ScanLineOrdering;
            public int TargetAvailable;
            public uint TargetStatus;

            public uint Flags;
        }

        /// <summary>DISPLAYCONFIG_DEVICE_INFO_HEADER</summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct DeviceInfoHeader
        {
            public int Type;
            public int Size;
            public Luid Adapter;
            public uint Id;
        }

        /// <summary>DISPLAYCONFIG_SOURCE_DEVICE_NAME</summary>
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SourceDeviceName
        {
            public DeviceInfoHeader Header;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string GdiDeviceName;
        }

        /// <summary>DISPLAYCONFIG_TARGET_DEVICE_NAME</summary>
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct TargetDeviceName
        {
            public DeviceInfoHeader Header;
            public uint Flags;
            public uint OutputTechnology;
            public ushort EdidManufactureId;
            public ushort EdidProductCodeId;
            public uint ConnectorInstance;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
            public string FriendlyName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DevicePath;
        }

        [DllImport("user32.dll")]
        private static extern int GetDisplayConfigBufferSizes(uint flags, out uint pathCount, out uint modeCount);

        [DllImport("user32.dll")]
        private static extern int QueryDisplayConfig(uint flags, ref uint pathCount, [Out] PathInfo[] paths,
            ref uint modeCount, [Out] byte[] modes, IntPtr topologyId);

        [DllImport("user32.dll")]
        private static extern int DisplayConfigGetDeviceInfo(ref SourceDeviceName info);

        [DllImport("user32.dll")]
        private static extern int DisplayConfigGetDeviceInfo(ref TargetDeviceName info);
    }
}
