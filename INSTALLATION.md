# Installation

1. Extract the complete ZIP to a folder you will keep.
2. Run `rb-FlipClock.exe`. If WebView2 Runtime is missing, it downloads and installs it from Microsoft (internet required).
3. The EXE copies the screensaver to `%LOCALAPPDATA%\FlipClock` and opens Windows Screen Saver Settings. .NET Framework 4.x is required.
4. Select `rb-FlipClock` and click **Settings** to configure the clock and effects.

Use `rb-FlipClock.scr /s` for fullscreen and `rb-FlipClock.scr /c` for settings. Windows invokes `/p <HWND>` for its small preview. Keep all DLL, HTML, JS, audio, image, and license files beside the SCR.

To uninstall, first select another screensaver. Then delete the extracted folder. A custom photo, if selected, is stored under `%LOCALAPPDATA%\FlipClock`.
