@echo off
setlocal
pushd "%~dp0"
set "CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo .NET Framework C# derleyicisi bulunamadi.
    popd
    exit /b 1
)

if not exist dist mkdir dist
"%CSC%" /platform:x86 /r:webview2\Microsoft.Web.WebView2.Core.dll /r:webview2\Microsoft.Web.WebView2.WinForms.dll /target:winexe /out:dist\rb-FlipClock.exe /win32icon:raindrop.ico FlipClockScreensaver.cs /r:System.Windows.Forms.dll /r:System.Drawing.dll
if errorlevel 1 goto :failed
"%CSC%" /platform:x86 /r:webview2\Microsoft.Web.WebView2.Core.dll /r:webview2\Microsoft.Web.WebView2.WinForms.dll /target:winexe /out:dist\rb-FlipClock.scr /win32icon:raindrop.ico FlipClockScreensaver.cs /r:System.Windows.Forms.dll /r:System.Drawing.dll
if errorlevel 1 goto :failed
copy /y webview2\Microsoft.Web.WebView2.Core.dll dist\ >nul
if errorlevel 1 goto :failed
copy /y webview2\Microsoft.Web.WebView2.WinForms.dll dist\ >nul
if errorlevel 1 goto :failed
copy /y webview2\WebView2Loader.dll dist\ >nul
if errorlevel 1 goto :failed
copy /y webview2\LICENSE-WebView2.txt dist\rb-FlipClock-LICENSE-WebView2.txt >nul
if errorlevel 1 goto :failed
copy /y flipclock.html dist\rb-FlipClock.html >nul
if errorlevel 1 goto :failed
copy /y rb-FlipClock-city-scenes.js dist\rb-FlipClock-city-scenes.js >nul
if errorlevel 1 goto :failed
copy /y rb-FlipClock-rain-effect.js dist\rb-FlipClock-rain-effect.js >nul
if errorlevel 1 goto :failed
copy /y rain-drop-alpha.png dist\rb-FlipClock-rain-drop-alpha.png >nul
if errorlevel 1 goto :failed
copy /y rain-drop-color.png dist\rb-FlipClock-rain-drop-color.png >nul
if errorlevel 1 goto :failed
copy /y rain-drop-shine.png dist\rb-FlipClock-rain-drop-shine.png >nul
if errorlevel 1 goto :failed
copy /y rain-texture-fg.png dist\rb-FlipClock-rain-texture-fg.png >nul
if errorlevel 1 goto :failed
copy /y rain-texture-bg.png dist\rb-FlipClock-rain-texture-bg.png >nul
if errorlevel 1 goto :failed
copy /y LICENSE_CODROPS.md dist\rb-FlipClock-LICENSE-CODROPS.md >nul
if errorlevel 1 goto :failed
copy /y rain.mp3 dist\rb-FlipClock-rain.mp3 >nul
if errorlevel 1 goto :failed
copy /y winter.mp3 dist\rb-FlipClock-winter.mp3 >nul
if errorlevel 1 goto :failed
copy /y raindrop.ico dist\rb-FlipClock.ico >nul
if errorlevel 1 goto :failed
echo Hazir: dist\rb-FlipClock.exe ve dist\rb-FlipClock.scr
popd
exit /b 0

:failed
echo Derleme basarisiz.
popd
exit /b 1
