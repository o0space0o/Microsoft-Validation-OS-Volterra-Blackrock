@echo off
call "%~dp0Terminal environment.cmd"
if errorlevel 1 goto :environmentfailed
set "VOS_AGENT_PATH=%~dp0codex.exe"
cd /d "%~dp0Project"
if errorlevel 1 goto :projectfailed
codex login status >nul 2>&1
if errorlevel 1 goto :signin
goto :agent

:signin
echo Starting ChatGPT device sign-in. Open the displayed link on another device.
echo Enter the nine letters or numbers shown, omitting the separating hyphen.
echo Use the new code shown here. Do not share the code in chat.
Plain-login.exe
if errorlevel 1 goto :loginfailed

:agent
set "VOS_CONSOLE_CHECK=1"
Plain-login.exe
set "VOS_CONSOLE_RESULT=%ERRORLEVEL%"
set "VOS_CONSOLE_CHECK="
if not "%VOS_CONSOLE_RESULT%"=="0" goto :consolefailed
echo Starting Codex. Read the current project status and work with the owner.
echo Chromium is available here. PairTool and audio helpers remain installed.
codex --no-daemon --search --model gpt-6.1-terra -c model_reasoning_effort=xhigh --sandbox danger-full-access --ask-for-approval never "Read AGENTS.md, Docs/Agent guide.md, Docs/Project map.md, Docs/Hardware validation.md and Docs/Work plan.md. Work with the owner on the current task. Consult the project map and relevant device notes; research current information online when useful and distinguish verified results from assumptions. Keep work in the project and show local previews in Chromium when appropriate. Discord group video worked with the recorded Chromium option, and Bluetooth headset and TV audio have worked; do not repeat pairing or change device settings without a reason. Preserve Windows, Linux, recovery, boot settings and account state. Keep identifiers and secrets private, respect access denials, keep practical knowledge and current limitations in concise Markdown without test traces, and keep the project small."
echo Codex has exited. The terminal remains open.
echo Run Run-agent.cmd to start it again, or shutdown /r /t 0 to restart to Windows.
exit /b

:loginfailed
echo Sign-in did not complete. The terminal remains open.
echo Run Run-agent.cmd to request a fresh code, or shutdown /r /t 0 to restart to Windows.
exit /b 1

:consolefailed
echo Sign-in may have succeeded, but this terminal cannot enable virtual-terminal output.
echo The terminal remains open so the display issue can be investigated.
echo Run shutdown /r /t 0 to restart to Windows.
exit /b 1

:projectfailed
echo The agent project directory is unavailable. The terminal remains open.
exit /b 1

:environmentfailed
echo The terminal environment or application launchers are missing. Check the image contents.
exit /b 1
