@echo off
rem Installed beside Run-agent.cmd. Set the environment of this console and its children.
if not exist "%~dp0Project\Commands\Chromium.cmd" exit /b 1
if not exist "%~dp0codex.exe" exit /b 1
set "CODEX_HOME=%~dp0State"
if /i "%VOS_TERMINAL_ROOT%"=="%~dp0" exit /b 0
set "PATH=%~dp0Project\Commands;%~dp0;%PATH%"
set "VOS_TERMINAL_ROOT=%~dp0"
exit /b 0
