@echo off
setlocal EnableExtensions EnableDelayedExpansion
rem Existing internal Validation OS startup shell; no persistent diagnostic log.
if /i "%SystemDrive%"=="X:" goto :notready
if not exist "%SystemDrive%\Volterra agent\Run-agent.cmd" goto :notready
if not exist "%SystemDrive%\Volterra agent\Project\AGENTS.md" goto :notready
call "%SystemDrive%\Volterra agent\Terminal environment.cmd"
if errorlevel 1 goto :notready

echo Microsoft Validation OS is starting the terminal agent.
set /a check=0
:waitnetwork
set /a check+=1
echo Network readiness check !check! of 7.
netsh interface show interface | findstr /C:" Connected " | findstr /C:"Ethernet" >nul 2>&1
if not errorlevel 1 (
    ping -n 1 -w 2000 www.microsoft.com >nul 2>&1
    if not errorlevel 1 goto :networkready
)
if !check! GEQ 7 goto :networkready
ping -n 6 -w 1000 127.0.0.1 >nul 2>&1
goto :waitnetwork

:networkready
echo Network checks finished. A failed ping does not prove the network is unavailable.
if exist "%SystemDrive%\Volterra agent\Agent probe.exe" (
    set "VOS_AGENT_PATH=%SystemDrive%\Volterra agent\codex.exe"
    "%SystemDrive%\Volterra agent\Agent probe.exe"
)
echo Opening the agent. No automatic restart is scheduled.
echo Opening a separate terminal in the project directory.
echo Available app command: Chromium.
start "Terminal" /D "%SystemDrive%\Volterra agent\Project" "%ComSpec%" /k
endlocal
call "%SystemDrive%\Volterra agent\Run-agent.cmd"
exit /b

:notready
echo The installed Validation OS agent was not found on this system drive.
echo No agent or restart was requested.
exit /b 1
