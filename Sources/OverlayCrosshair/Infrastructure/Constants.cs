using System.IO;
using DiscSoft.NET.Base.ColorStuff;
using DiscSoft.NET.Base;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable RedundantDefaultMemberInitializer

namespace OverlayCrosshair.Infrastructure
{
    public static class Constants
    {

        public static readonly string PROGRAMM_DATA_DIRECTORY_PATH =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), DTVersion.COMPANY_NAME_PREFIX, DTVersion.PRODUCT_NAME);


        /////////////////////
        /// Crosshair
        /////////////////////

        public const int CrosshairResourcesMaxCount = 25;
        
        public const int CrosshairResourceIdxDefault = 0;
        public const int CrosshairSizeDefault = 30;
        public const int CrosshairOpacityDefault = 1000;

        public static zColor CrosshairColorDefault => new(Colors.White);
        public static zColor CrosshairEdgingColorDefault => new(Colors.Transparent);

        public const ushort CrosshairSizeMinValue = 10;
        public const ushort CrosshairSizeMaxValue = 200;

        public const ushort CrosshairThicknessMinPercentsValue = 10;
        public const ushort CrosshairThicknessMaxPercentsValue = 100;
        public const ushort CrosshairThicknessDefaultPercents = 50;

        public const ushort CrosshairEdgingThicknessMin = 0;
        public const ushort CrosshairEdgingThicknessMax = 50;
        public const ushort CrosshairEdgingThicknessDefault = 0;

        public const double MagnificationMinValue = 1;
        public const double MagnificationMaxValue = 16;
        public const double MagnificationDefault = 2;

        public const ushort MagnificationSizePercentsMinValue = 10;
        public const ushort MagnificationSizePercentsMaxValue = 100;
        public const ushort MagnificationSizePercentsDefault = 20;


        public const int CrosshairBackgroundsCount = 9;

    }
}
