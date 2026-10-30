[CmdletBinding()]
param(
    [string]$StartupPath = (Join-Path $PSScriptRoot 'Collect diagnostics.cmd'),
    [string]$CommandProcessor = (Join-Path $env:SystemRoot 'System32\cmd.exe'),
    [switch]$CompareLineEndings
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$project = (Get-Item -LiteralPath (Split-Path -Parent $PSScriptRoot)).FullName
$buildRoot = Join-Path $project 'Build'
$fixture = Join-Path $buildRoot ('Startup check-' + [guid]::NewGuid().ToString('N'))
$source = [IO.File]::ReadAllText((Get-Item -LiteralPath $StartupPath).FullName)
$utf8 = [Text.UTF8Encoding]::new($false)

function Replace-Once([string]$text, [string]$old, [string]$replacement) {
    if ([regex]::Matches($text, [regex]::Escape($old)).Count -ne 1) { throw 'Startup changed; review the test substitutions before proceeding.' }
    return $text.Replace($old, $replacement)
}

function Invoke-Scenario([string]$text, [string]$name, [int]$linkResult, [int]$pingResult, [int]$expectedChecks, [bool]$missingAgent = $false) {
    $text = Replace-Once $text 'netsh interface show interface | findstr /C:" Connected " | findstr /C:"Ethernet" >nul 2>&1' ('"%ComSpec%" /d /c exit ' + $linkResult)
    $text = Replace-Once $text 'ping -n 1 -w 2000 www.microsoft.com >nul 2>&1' ('"%ComSpec%" /d /c exit ' + $pingResult)
    $text = Replace-Once $text 'ping -n 6 -w 1000 127.0.0.1 >nul 2>&1' '"%ComSpec%" /d /c exit 0'
    $text = Replace-Once $text 'start "Terminal" /D "%SystemDrive%\Volterra agent\Project" "%ComSpec%" /k' 'echo Terminal handoff'
    $script = Join-Path $fixture 'Diagnostics.cmd'
    [IO.File]::WriteAllText($script, $text, $utf8)
    $start = [Diagnostics.ProcessStartInfo]::new()
    $start.FileName = (Get-Item -LiteralPath $CommandProcessor).FullName
    $start.Arguments = '/d /v:off /s /c ""' + $script + '""'
    $start.WorkingDirectory = $env:SystemRoot
    $start.UseShellExecute = $false
    $start.CreateNoWindow = $true
    $start.RedirectStandardOutput = $true
    $start.RedirectStandardError = $true
    $start.EnvironmentVariables['SystemDrive'] = if ($missingAgent) { Join-Path $fixture 'Missing installation' } else { $fixture }
    $start.EnvironmentVariables['ComSpec'] = $start.FileName
    $process = [Diagnostics.Process]::new()
    try {
        $process.StartInfo = $start
        if (-not $process.Start()) { throw 'Could not start the startup-check console.' }
        $stdout = $process.StandardOutput.ReadToEndAsync()
        $stderr = $process.StandardError.ReadToEndAsync()
        if (-not $process.WaitForExit(20000)) { $process.Kill(); throw 'Startup check timed out.' }
        $output = $stdout.GetAwaiter().GetResult()
        $errors = $stderr.GetAwaiter().GetResult()
        $checks = [regex]::Matches($output, 'Network readiness check \d+ of 7\.').Count
        $terminal = [regex]::Matches($output, '(?m)^Terminal handoff\r?$').Count
        $agent = [regex]::Matches($output, '(?m)^Agent handoff\r?$').Count
        $expectedExit = if ($missingAgent) { 1 } else { 0 }
        $expectedHandoffs = if ($missingAgent) { 0 } else { 1 }
        [pscustomobject]@{
            Scenario = $name
            Passed = ($process.ExitCode -eq $expectedExit -and $checks -eq $expectedChecks -and $terminal -eq $expectedHandoffs -and $agent -eq $expectedHandoffs -and [string]::IsNullOrWhiteSpace($errors))
            NetworkChecks = $checks
            TerminalHandoffs = $terminal
            AgentHandoffs = $agent
            Error = $errors.Trim()
        }
    } finally { $process.Dispose() }
}

try {
    if ((Get-Item -LiteralPath $buildRoot).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'The build directory is redirected.' }
    $agentRoot = Join-Path $fixture 'Volterra agent'
    New-Item -ItemType Directory -Path (Join-Path $agentRoot 'Project') | Out-Null
    [IO.File]::WriteAllText((Join-Path $agentRoot 'Project\AGENTS.md'), '# Test fixture', $utf8)
    [IO.File]::WriteAllText((Join-Path $agentRoot 'Terminal environment.cmd'), "@echo off`r`nexit /b 0`r`n", $utf8)
    [IO.File]::WriteAllText((Join-Path $agentRoot 'Run-agent.cmd'), "@echo off`r`necho Agent handoff`r`nexit /b 0`r`n", $utf8)
    if ($CompareLineEndings) {
        Invoke-Scenario $source 'Original line endings, disconnected' 1 1 7
        $windowsText = [regex]::Replace($source, '\r?\n', "`r`n")
        Invoke-Scenario $windowsText 'Windows line endings, disconnected' 1 1 7
    } else {
        if ($source -match '(?<!\r)\n|\r(?!\n)' -or -not $source.EndsWith("`r`n")) { throw 'Startup must use CRLF line endings, including its final line.' }
        $results = @(
            Invoke-Scenario $source 'Network ready' 0 0 1
            Invoke-Scenario $source 'Disconnected network' 1 1 7
            Invoke-Scenario $source 'Ping unavailable' 0 1 7
            Invoke-Scenario $source 'Missing agent' 1 1 0 $true
        )
        $results | Select-Object Scenario,Passed,NetworkChecks,TerminalHandoffs,AgentHandoffs | Format-Table -AutoSize | Out-Host
        if (@($results | Where-Object { -not $_.Passed }).Count) { throw (($results | Where-Object { -not $_.Passed } | ForEach-Object { $_.Scenario + ': ' + $_.Error }) -join '; ') }
        Write-Host 'Startup control-flow checks passed. Network, terminal windows and the agent were simulated; no app or profile was opened.'
    }
} finally {
    if (Test-Path -LiteralPath $fixture) {
        $resolved = (Get-Item -LiteralPath $fixture -Force).FullName
        if (-not $resolved.StartsWith($buildRoot + '\Startup check-', [StringComparison]::OrdinalIgnoreCase) -or (Get-Item -LiteralPath $fixture -Force).Attributes -band [IO.FileAttributes]::ReparsePoint -or @(Get-ChildItem -LiteralPath $fixture -Force -Recurse -Attributes ReparsePoint).Count) { throw 'Unexpected fixture path; temporary files were preserved.' }
        Remove-Item -LiteralPath $resolved -Force -Recurse
    }
}
