ZAVRIX BROWSER - Windows x64

This is a Windows browser project using Microsoft's WebView2 engine.

BUILD:
1. Install the .NET 8 SDK for Windows:
   https://dotnet.microsoft.com/download/dotnet/8.0
2. Extract this ZIP to a folder.
3. Double-click Build-ZAVRIX.bat.
4. After a successful build, the EXE will be in the dist folder:
   ZAVRIX.exe

Notes:
- The build downloads the WebView2 NuGet package, so internet is needed during the first build.
- The target is Windows 10/11, 64-bit.
- Microsoft Edge WebView2 Runtime may be needed on the PC. Most recent Windows/Edge installations already have it.
- This package contains the full source and build script, not a precompiled EXE. This ChatGPT build environment is Linux and cannot compile a native Windows EXE here.
