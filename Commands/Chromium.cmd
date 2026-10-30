@echo off
setlocal DisableDelayedExpansion
set "VOS_CHROMIUM=%~dp0..\Chromium\chrome-win\chrome.exe"
if not exist "%VOS_CHROMIUM%" set "VOS_CHROMIUM=%~dp0..\Artifacts\Chromium\chrome-win\chrome.exe"
if not exist "%VOS_CHROMIUM%" (
    echo Chromium is missing from this project.
    exit /b 1
)
if not defined LOCALAPPDATA (
    echo The current user's local application data directory is unavailable.
    exit /b 1
)
if /i "%~1"=="--check" (
    echo Chromium is available. This launcher requests software video decoding.
    exit /b 0
)
start "" "%VOS_CHROMIUM%" --user-data-dir="%LOCALAPPDATA%\VolterraChromium\Profile" --disable-accelerated-video-decode --no-first-run https://discord.com/login
exit /b %ERRORLEVEL%
