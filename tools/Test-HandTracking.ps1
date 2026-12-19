[CmdletBinding()]
param(
    [string]$Unity = 'C:\Program Files\Unity\Hub\Editor\6000.2.2f1\Editor\Unity.exe',
    [string]$ProjectRoot = (Split-Path -Parent $PSScriptRoot)
)

$ErrorActionPreference = 'Stop'
if (!(Test-Path -LiteralPath $Unity -PathType Leaf)) {
    throw 'Unity 6000.2.2f1 niet gevonden. Geef het pad naar Unity.exe op met -Unity.'
}
if (!(Test-Path -LiteralPath (Join-Path $ProjectRoot 'ProjectSettings\ProjectVersion.txt') -PathType Leaf)) {
    throw 'Geen Unity-project gevonden. Geef de projectmap op met -ProjectRoot.'
}
$ProjectRoot = (Resolve-Path -LiteralPath $ProjectRoot).Path
$logs = Join-Path ([IO.Path]::GetTempPath()) "spider-hand-checks-$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $logs | Out-Null

function Invoke-SpiderCheck($method, $marker, $file) {
    $log = Join-Path $logs $file
    $args = '-batchmode -nographics -quit -projectPath "{0}" -executeMethod {1} -logFile "{2}"' -f $ProjectRoot, $method, $log
    $run = Start-Process -FilePath $Unity -Wait -PassThru -WindowStyle Hidden -ArgumentList $args
    if ($run.ExitCode -ne 0 -or !(Test-Path -LiteralPath $log) -or
        !(Select-String -LiteralPath $log -Pattern ('^' + [regex]::Escape($marker) + '(?:\s|$)') -Quiet)) {
        throw "$method is niet geslaagd (exitcode $($run.ExitCode)). Log: $log"
    }
    Write-Output "$marker | $log"
}

Invoke-SpiderCheck 'SkylineTrackingChecks.Run' 'SKYLINE_TRACKING_OK' 'tracking-checks.log'
Invoke-SpiderCheck 'SkylineDualHandChecks.Run' 'SKYLINE_DUAL_HAND_OK' 'dual-hand-checks.log'
