@echo off
setlocal DisableDelayedExpansion
set "monitor=%~dp0..\Scripts\PerformanceMonitor.exe"
set "gpu=%~dp0..\Scripts\GpuActivity.exe"
set "benchmark=%~dp0..\Scripts\ComputeBenchmark.exe"
if not exist "%monitor%" set "monitor=%~dp0..\Artifacts\Performance monitor.exe"
if not exist "%gpu%" set "gpu=%~dp0..\Artifacts\Gpu activity.exe"
if not exist "%benchmark%" set "benchmark=%~dp0..\Artifacts\Compute benchmark.exe"
if not exist "%monitor%" goto missing
if not exist "%gpu%" goto missing
if not exist "%benchmark%" goto missing
if /i "%~1"=="--check" goto check
if /i "%~1"=="gpu" goto gpu
if /i "%~1"=="benchmark" goto benchmark
"%monitor%" %*
exit /b %errorlevel%
:check
if not "%~2"=="" goto usage
echo Performance helpers are available. Runtime and hardware tests are separate.
exit /b 0
:gpu
if not "%~2"=="" goto usage
"%gpu%"
exit /b %errorlevel%
:benchmark
if not "%~2"=="" goto usage
"%benchmark%"
exit /b %errorlevel%
:missing
echo A performance helper is missing from this project.
exit /b 1
:usage
echo Use Performance [--samples 1-60], Performance gpu, or Performance benchmark.
exit /b 2
