#Requires -Version 5.1
<#
.SYNOPSIS
  Fixture path senza dipendere da G:\ — verifica KILLZONE_ROOT / KILLZONE_ISO / --apply-only.
#>
[CmdletBinding()]
param(
    [string]$LauncherExe = "",
    [string]$RepoRoot = ""
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($RepoRoot)) {
    $RepoRoot = Split-Path -Parent $PSScriptRoot
}
if ([string]::IsNullOrWhiteSpace($LauncherExe)) {
    $LauncherExe = Join-Path $RepoRoot "launcher\Killzone1-Remastered.exe"
}
if (-not (Test-Path $LauncherExe)) {
    throw "Launcher mancante: $LauncherExe — esegui launcher\build.bat prima."
}

$fixture = Join-Path $env:TEMP ("kz-opvekta-fixture-" + [guid]::NewGuid().ToString("N").Substring(0, 8))
$ext = Join-Path $fixture "PC-Extended"
$isoDir = Join-Path $fixture "ISO"
New-Item -ItemType Directory -Path $ext -Force | Out-Null
New-Item -ItemType Directory -Path $isoDir -Force | Out-Null

# Stub exe + ISO (byte dummy — non è un dump reale)
Set-Content -Path (Join-Path $ext "killzone.exe") -Value "stub-exe" -Encoding ASCII
$isoPath = Join-Path $isoDir "Killzone (USA) SCUS-97402.iso"
Set-Content -Path $isoPath -Value "stub-iso" -Encoding ASCII

# Prefs isolate
$prefsDir = Join-Path $env:TEMP "Killzone1Remastered-fixture-prefs"
New-Item -ItemType Directory -Path $prefsDir -Force | Out-Null
$env:LOCALAPPDATA = $prefsDir  # WinForms prefs sotto LocalAppData\Killzone1Remastered — override non totale
# Meglio: usiamo solo KILLZONE_ROOT/ISO; prefs finiscono comunque in LocalAppData reale, ok per smoke.

$env:KILLZONE_ROOT = $fixture
$env:KILLZONE_ISO = $isoPath
$env:KILLZONE_LOCALES = Join-Path $RepoRoot "locales"
$env:KILLZONE_LAUNCHER_LANG = "en"

Write-Host "Fixture : $fixture"
Write-Host "ROOT    : $env:KILLZONE_ROOT"
Write-Host "ISO     : $env:KILLZONE_ISO"
Write-Host "EXE     : $LauncherExe"

$p = Start-Process -FilePath $LauncherExe -ArgumentList "--apply-only","--ui-sharp" -Wait -PassThru -NoNewWindow
if ($p.ExitCode -ne 0) {
    Remove-Item -Recurse -Force $fixture -ErrorAction SilentlyContinue
    throw "apply-only fallito, exit=$($p.ExitCode)"
}

$ini = Join-Path $ext "killzone.ini"
if (-not (Test-Path $ini)) {
    throw "killzone.ini non creato nella fixture"
}
$iniText = Get-Content $ini -Raw
foreach ($needle in @("Show=0","Upscaler=off","Renderer=d3d12","FpsLimit=120","RawMouse=1")) {
    if ($iniText -notmatch [regex]::Escape($needle)) {
        throw "ini fixture manca chiave attesa: $needle"
    }
}
if ($iniText -notmatch [regex]::Escape($isoPath.Replace("\","\\")) -and $iniText -notlike "*$isoPath*") {
    # Paths.ISO deve contenere il path ISO
    if ($iniText -notlike "*SCUS-97402*") {
        throw "Paths.ISO non punta all'ISO fixture"
    }
}

Write-Host "OK path fixture: KILLZONE_ROOT + KILLZONE_ISO + apply-only UI nitida"
Remove-Item -Recurse -Force $fixture -ErrorAction SilentlyContinue
exit 0
