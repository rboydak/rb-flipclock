# rb- FlipClock V01

An animated Windows screensaver with a flip clock, rain or snow, and selectable city scenes.

![Screensaver banner](assets/rb-flipclock(Orta).png)

## About the Screensaver

rb- FlipClock runs as a Windows SCR screensaver. It uses a Chromium-based WebView2 renderer for the clock and effects.

## Key Features

- 12 or 24 hour flip clock with adjustable size and blinking separator
- Rain and snow effects with optional audio
- Rain density, background dimming, and city scene choices
- Custom photo selection and live settings preview
- Fullscreen operation across connected displays

## Screenshots

![Rain scene](assets/screenshot-01.png)
![Settings menu illustration](assets/settings-menu.png)
![City scene](assets/screenshot-02.png)
![Alternative scene](assets/screenshot-03.png)

The settings image is an illustrative composite of the updated interface. The Istanbul scene is an original generated image inspired by an Ortaköy sunset reference. [View the background image](assets/istanbul-ortakoy-sunset.jpg).

## Download

Download the Windows ZIP from [Releases](https://github.com/rboydak/rb-flipclock/releases) after publication.

## System Requirements

Windows with .NET Framework 4.x and Microsoft Edge WebView2 Runtime. The package contains x86 native WebView2 loader and managed DLLs. Windows 10 and 11 are the intended platforms. Full compatibility and hardware requirements have not been measured across machines.

## Installation Instructions

Download the Windows ZIP and extract every file into one folder. Run `rb-FlipClock.exe` to install the screensaver. If WebView2 Runtime is missing, the EXE downloads it from Microsoft (internet required). See [INSTALLATION.md](INSTALLATION.md).

## Configuration

Use **Settings** in Windows Screen Saver Settings, or run `rb-FlipClock.scr /c`. Select an effect, adjust the clock and background, and save.

## Uninstallation

Select a different screensaver in Windows settings, then delete the extracted folder. If you used the separate EXE installer before, remove `%LOCALAPPDATA%\FlipClock` after switching away from this screensaver.

## Performance Information

Rain uses WebGL when available and a canvas fallback otherwise. CPU, GPU, memory consumption, and long-running stability have not been benchmarked.

## Frequently Asked Questions

**Why does the effect differ on my PC?** WebView2 Runtime and graphics driver behavior may differ. Check that WebView2 Runtime is installed.

**Can I use my own image?** Yes. Choose **My photo** in the background settings.

## Security and File Verification

Compare the ZIP SHA256 to `SHA256SUMS.txt`. The current binary is unsigned, so Windows SmartScreen may show a warning. No external antivirus scan is claimed.

## License

Original project code is [MIT licensed](LICENSE.txt). The rain effect, audio, and Microsoft WebView2 have [separate notices](AUDIO_CREDITS.md) and license files in the repository and ZIP.

## Source code

The C# screensaver source, HTML, JavaScript, assets, and `compile.bat` are included here. Build on Windows with .NET Framework 4.x and the included WebView2 assemblies.

## Developer Information

Created in 2026 by Recep Boydak. Rain effect adapted from [Codrops RainEffect](https://github.com/codrops/RainEffect).

## Contact and Feedback

recepboydak@gmail.com. After the repository is published, use GitHub Issues for reproducible reports.
