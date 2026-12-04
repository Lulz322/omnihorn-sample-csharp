@echo off
rem build.bat           builds 1.0.0 and 2.0.0
rem build.bat 3.0.0     builds any other version
setlocal
cd /d "%~dp0"
if not defined DOTNET_EXE set "DOTNET_EXE=%LOCALAPPDATA%\mise\installs\dotnet\8.0.418\dotnet.exe"
set "DOTNET_CLI_TELEMETRY_OPTOUT=1"
set "DOTNET_NOLOGO=1"

if "%~1"=="" (
  call :build 1.0.0 || exit /b 1
  call :build 2.0.0 || exit /b 1
) else (
  call :build "%~1" || exit /b 1
)
echo.
echo Done. Upload a folder from "%~dp0Release".
exit /b 0

:build
set "V=%~1"
echo %V%| findstr /r "^[1-9][0-9]*\.[0-9][0-9]*\.[0-9][0-9]*$" >nul || (echo Version must look like 3.0.0 & exit /b 1)
set "OUT=Release\%V%"
echo === Building %V%
if exist "%OUT%" rmdir /s /q "%OUT%"
if exist "%OUT%" (echo Cannot replace %OUT%. Close the app and try again. & exit /b 1)
if not exist Release mkdir Release
"%DOTNET_EXE%" publish src\Stopwatch.csproj -c Release -r win-x64 --self-contained true --artifacts-path build -p:Version=%V% -p:DebugType=none -o "%OUT%" || exit /b 1
rem A crash-dump helper. Removed so that Stopwatch.exe is the only exe to start.
if exist "%OUT%\createdump.exe" del /q "%OUT%\createdump.exe"
echo === Ready: %OUT%
exit /b 0
