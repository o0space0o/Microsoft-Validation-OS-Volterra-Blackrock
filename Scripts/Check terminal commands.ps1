[CmdletBinding()]
param([string]$AgentRoot)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
$initialize = ''
if ($AgentRoot) {
    $AgentRoot = (Get-Item -LiteralPath $AgentRoot).FullName.TrimEnd('\')
    $project = Join-Path $AgentRoot 'Project'
    $initialize = 'call "' + (Join-Path $AgentRoot 'Terminal environment.cmd') + '" && '
}
$commandDirectory = Join-Path $project 'Commands'
if ($project -match '[%"\r\n]') { throw 'This command check requires a path without CMD expansion characters.' }
$commandNames = @('Chromium','Performance')
$batchFiles = @($commandNames | ForEach-Object { Join-Path $commandDirectory ($_ + '.cmd') })
if ($AgentRoot) {
    $batchFiles += @(Join-Path $AgentRoot 'Run-agent.cmd'; Join-Path $AgentRoot 'Terminal environment.cmd'; Join-Path (Split-Path -Parent $AgentRoot) 'Windows\Diagnostics.cmd')
} else {
    $batchFiles += @('Run agent.cmd','Terminal environment.cmd','Collect diagnostics.cmd','Run Chromium without accelerated video.cmd') | ForEach-Object { Join-Path $PSScriptRoot $_ }
}
foreach ($path in $batchFiles) {
    $bytes = [IO.File]::ReadAllBytes($path)
    $text = [Text.Encoding]::UTF8.GetString($bytes)
    if ($text -match '(?<!\r)\n|\r(?!\n)' -or -not $text.EndsWith("`r`n",[StringComparison]::Ordinal) -or $text.Contains([char]0) -or $text.StartsWith([string][char]0xfeff,[StringComparison]::Ordinal)) { throw "Batch file must be BOM-free with CRLF line endings: $path" }
}
function Invoke-ConsoleCheck([string]$command) {
    $start = [Diagnostics.ProcessStartInfo]::new()
    $start.FileName = Join-Path $env:SystemRoot 'System32\cmd.exe'
    $start.Arguments = '/d /v:off /s /c "' + $initialize + $command + '"'
    $start.WorkingDirectory = $env:SystemRoot
    $start.UseShellExecute = $false
    $start.CreateNoWindow = $true
    $start.RedirectStandardOutput = $true
    $start.RedirectStandardError = $true
    if (-not $AgentRoot) { $start.EnvironmentVariables['PATH'] = $commandDirectory + ';' + $env:PATH }
    $start.EnvironmentVariables.Remove('VOS_TERMINAL_ROOT')
    $process = [Diagnostics.Process]::new()
    try {
        $process.StartInfo = $start
        if (-not $process.Start()) { throw 'The command-check console did not start.' }
        $stdout = $process.StandardOutput.ReadToEndAsync()
        $stderr = $process.StandardError.ReadToEndAsync()
        if (-not $process.WaitForExit(15000)) { $process.Kill(); throw 'The command-check console timed out.' }
        $output = $stdout.GetAwaiter().GetResult()
        $errors = $stderr.GetAwaiter().GetResult()
        if ($process.ExitCode -ne 0) { throw "Terminal command check failed: $output $errors" }
        return @($output -split '\r?\n' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
    } finally { $process.Dispose() }
}
function Find-ConsoleCommand([string]$name, [string]$expected) {
    if ($name -notmatch '^[A-Za-z0-9 _-]+$') { throw 'Unsupported command name.' }
    $where = Join-Path $env:SystemRoot 'System32\where.exe'
    if (Test-Path -LiteralPath $where -PathType Leaf) {
        $found = @(Invoke-ConsoleCheck ('"' + $where + '" ' + $name))
        if (-not $found.Count) { throw "The terminal cannot find $name." }
        return (Get-Item -LiteralPath $found[0]).FullName
    }

    # Validation OS may omit where.exe. Ask CMD's built-in FOR to resolve the
    # expected filename, then check current directory, PATH and PATHEXT in
    # search order before running any launcher.
    $leaf = Split-Path -Leaf $expected
    if ([IO.Path]::GetFileNameWithoutExtension($leaf) -ine $name -or $leaf -notmatch '^[A-Za-z0-9 _-]+\.[A-Za-z0-9]+$') { throw 'Unsupported expected command.' }
    $found = @(Invoke-ConsoleCheck ('for %I in ("' + $leaf + '") do @echo %~$PATH:I'))
    if (-not $found.Count -or (Get-Item -LiteralPath $found[0]).FullName -ine (Get-Item -LiteralPath $expected).FullName) { throw "The terminal does not resolve the expected $name command." }

    $environment = @(Invoke-ConsoleCheck 'set PATH')
    $pathLine = @($environment | Where-Object { $_.StartsWith('PATH=',[StringComparison]::OrdinalIgnoreCase) })
    $extensionLine = @($environment | Where-Object { $_.StartsWith('PATHEXT=',[StringComparison]::OrdinalIgnoreCase) })
    if ($pathLine.Count -ne 1 -or $extensionLine.Count -gt 1) { throw 'The terminal search environment is unavailable.' }
    $extensions = if ($extensionLine.Count) { @($extensionLine[0].Substring(8).Split(';') | Where-Object { $_ }) } else { @('.COM','.EXE','.BAT','.CMD') }
    if (-not $extensions.Count -or @($extensions | Where-Object { $_ -notmatch '^\.[A-Za-z0-9]+$' }).Count -or $extensions -inotcontains [IO.Path]::GetExtension($leaf)) { throw 'The terminal executable extensions are unsupported.' }
    $directories = @($env:SystemRoot) + @($pathLine[0].Substring(5).Split(';') | Where-Object { $_ })
    $expectedFull = (Get-Item -LiteralPath $expected).FullName
    $matches = [Collections.Generic.List[object]]::new()
    $directoryIndex = -1
    foreach ($entry in $directories) {
        $directoryIndex++
        $directory = $entry.Trim().Trim([char]'"')
        if (-not $directory) { continue }
        if (-not [IO.Path]::IsPathRooted($directory)) { $directory = Join-Path $env:SystemRoot $directory }
        $extensionIndex = -1
        foreach ($extension in $extensions) {
            $extensionIndex++
            $candidate = Join-Path $directory ($name + $extension)
            if (Test-Path -LiteralPath $candidate -PathType Leaf) {
                $matches.Add([pscustomobject]@{ Path = (Get-Item -LiteralPath $candidate).FullName; Directory = $directoryIndex; Extension = $extensionIndex })
            }
        }
    }
    if (-not $matches.Count) { throw "The terminal cannot find the expected $name command." }
    $byDirectory = $matches | Sort-Object Directory,Extension | Select-Object -First 1
    $byExtension = $matches | Sort-Object Extension,Directory | Select-Object -First 1
    if ($byDirectory.Path -ine $expectedFull -or $byExtension.Path -ine $expectedFull) { throw "The terminal could resolve an unexpected $name command first." }
    return $expectedFull
}
foreach ($name in $commandNames) {
    $expected = Join-Path $commandDirectory ($name + '.cmd')
    $found = Find-ConsoleCommand $name $expected
    if ($found -ine (Get-Item -LiteralPath $expected).FullName) { throw "The terminal does not resolve the expected $name command." }
}
if ($AgentRoot) {
    $lines = @(Invoke-ConsoleCheck 'set CODEX_HOME')
    if ($lines -notcontains ('CODEX_HOME=' + (Join-Path $AgentRoot 'State'))) { throw 'The terminal does not use the candidate sign-in directory.' }
    $codexPath = Find-ConsoleCommand 'codex' (Join-Path $AgentRoot 'codex.exe')
    if ($codexPath -ine (Join-Path $AgentRoot 'codex.exe')) { throw 'The terminal does not resolve the candidate Codex executable first.' }
}
foreach ($name in $commandNames) {
    Invoke-ConsoleCheck ('call "' + (Join-Path $commandDirectory ($name + '.cmd')) + '" --check') | Out-Null
}
$chromium = [IO.File]::ReadAllText((Join-Path $commandDirectory 'Chromium.cmd'))
if ($chromium -notmatch '--disable-accelerated-video-decode' -or $chromium -match '--no-sandbox') { throw 'The Chromium command does not retain the required browser options.' }
Write-Host 'Chromium and Performance resolve from an unrelated working directory; their --check modes passed.'
if ($AgentRoot) { Write-Host 'The candidate console also resolves its own Codex and protected sign-in directory.' }
Write-Host 'No application, browser profile or pairing was opened. Physical application testing remains required.'
