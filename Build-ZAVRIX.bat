@echo off
title Build ZAVRIX Browser
echo Building ZAVRIX Browser...
where dotnet >nul 2>nul
if errorlevel 1 (
  echo .NET 8 SDK is not installed.
  echo Install it from https://dotnet.microsoft.com/download/dotnet/8.0
  pause
  exit /b 1
)
dotnet publish "%~dp0ZAVRIX.Browser.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "%~dp0dist"
if errorlevel 1 (
  echo Build failed. Check the error above.
  pause
  exit /b 1
)
echo.
echo SUCCESS! Your app is here:
echo %~dp0dist\ZAVRIX.exe
pause
