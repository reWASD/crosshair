# Crosshair

Crosshair draws a crosshair and a magnifier over other windows on Windows. The overlay does not take clicks, so the mouse keeps working in the game underneath.

![Crosshair main window: crosshair and magnifier settings on the left, preview in the middle, backgrounds and offset on the right](docs/screenshot.jpg)

## Features

- 25 crosshair shapes with adjustable size, thickness, color, edging and opacity.
- A magnifier around the crosshair, from 1x to 16x. Its size is set as a percentage of the shorter side of the monitor.
- Horizontal and vertical offset from the center of the monitor.
- Choice of monitor when several are connected.

The crosshair and the magnifier work over windowed and borderless games. Exclusive full-screen mode is not supported: switch the game to windowed or borderless mode.

With the magnifier size set to 100% the whole screen is magnified.

## Requirements

- 64-bit Windows 10 or 11
- [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)

## Usage

Run `OverlayCrosshair.exe`, set up the crosshair and press **Turn On/Off**. The overlay stays on screen until you press the button again or close the application.

Settings are saved to `%ProgramData%\Disc-Soft\Crosshair\Crosshair.json` when the application closes. Delete this file to start from the defaults.

## Building

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The project has no NuGet dependencies.

```
dotnet build Sources/OverlayCrosshair.sln -c Release
```

To get a single `OverlayCrosshair.exe` in the `out` folder:

```
dotnet publish Sources/OverlayCrosshair/OverlayCrosshair.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=none -o out
```

Publish the 64-bit version: Windows does not support the magnifier in 32-bit applications on 64-bit systems.

## Source layout

- `Sources/OverlayCrosshair`: the application. `Overlay` holds the overlay windows and Win32 calls, `CrosshairView` the content of the main window, `Resources/SVG/Crosshair` the crosshair shapes.
- `Sources/DiscSoft.NET.Common`: shared WPF controls, converters and themes.

## License

[MIT](LICENSE)
