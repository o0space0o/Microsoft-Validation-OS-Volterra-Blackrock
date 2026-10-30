@echo off
setlocal
if not exist "%~dp0..\Commands\Chromium.cmd" (
    echo The Chromium command is missing from this project.
    exit /b 1
)
rem Compatibility entry point; keep browser options in one place.
call "%~dp0..\Commands\Chromium.cmd" %*
exit /b %ERRORLEVEL%
