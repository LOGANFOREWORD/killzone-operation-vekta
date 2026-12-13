#Requires -Version 5.1
<#
.SYNOPSIS
  Verifica env / layout locali per Killzone - Operation Vekta (smoke pre-prove).

.DESCRIPTION
  Controlla path gioco, EXE launcher, locales, PC-Extended, ISO (se presente),
  e valori tipici VU/audio (KZ_VU_CACHE_MB, KZ_AUDIO_*). Non avvia il gioco.
  Non richiede drive G: fissi se passi -GameRoot / env KILLZONE_ROOT.
#>
[CmdletBinding()]
param(
    [string]$GameRoot = "",
    [string]$RepoRoot = "",
    [switch]$Strict
)

$ErrorActionPreference = "Continue"
$fail = 0
function Ok($m) { Write-Host "[OK]  $m" -ForegroundColor Green }
function Warn($m) { Write-Host "[WARN] $m" -ForegroundColor Yellow }
function Bad($m) {
    Write-Host "[FAIL] $m" -ForegroundColor Red
    $script:fail++
}

if ([string]::IsNullOrWhiteSpace($RepoRoot)) {
    $RepoRoot = Split-Path -Parent $PSScriptRoot
}
if ([string]::IsNullOrWhiteSpace($GameRoot)) {
    if (-not [string]::IsNullOrWhiteSpace($env:KILLZONE_ROOT)) {
        $GameRoot = $env:KILLZONE_ROOT.Trim()
    }
    else {
        $GameRoot = "G:\Games\Killzone 1"
    }
}

Write-Host "=== Killzone Operation Vekta — verify-env ==="
Write-Host "RepoRoot : $RepoRoot"
Write-Host "GameRoot : $GameRoot"
Write-Host ""

# --- Repo ---
foreach ($p in @(
    "launcher\build.bat",
    "locales\it.txt",
    "locales\en.txt",
    "patches\src\extended-local-improvements.patch",
    "patches\src\topics\01-aim.patch",
    "tools\test-paths.ps1"
)) {
    $full = Join-Path $RepoRoot $p
    if (Test-Path $full) { Ok "repo $p" } else { Bad "repo manca $p" }
}

# --- Game root ---
if (Test-Path $GameRoot) { Ok "GameRoot esiste" } else {
    Bad "GameRoot assente: $GameRoot"
    if ($Strict) { exit 1 }
}

$exe = Join-Path $GameRoot "Killzone1-Remastered.exe"
$locIt = Join-Path $GameRoot "locales\it.txt"
$locEn = Join-Path $GameRoot "locales\en.txt"
$extDir = Join-Path $GameRoot "PC-Extended"
$kzExe = Join-Path $extDir "killzone.exe"

if (Test-Path $exe) { Ok "launcher deployato: $exe" } else { Bad "launcher mancante in GameRoot" }
if (Test-Path $locIt) { Ok "locales\it.txt in GameRoot" } else { Bad "locales\it.txt mancante in GameRoot — esegui launcher\deploy-local.bat" }
if (Test-Path $locEn) { Ok "locales\en.txt in GameRoot" } else { Bad "locales\en.txt mancante in GameRoot" }

if (Test-Path $extDir) { Ok "PC-Extended presente" } else { Bad "PC-Extended assente (build Extended + deploy locale)" }
if (Test-Path $kzExe) { Ok "PC-Extended\killzone.exe" } else {
    if ($Strict) { Bad "killzone.exe mancante" } else { Warn "killzone.exe mancante (ok se non hai ancora buildato Extended)" }
}

# ISO discovery (non obbligatoria se KILLZONE_ISO)
$isoEnv = $env:KILLZONE_ISO
$isoOk = $false
if (-not [string]::IsNullOrWhiteSpace($isoEnv) -and (Test-Path $isoEnv)) {
    Ok "KILLZONE_ISO = $isoEnv"
    $isoOk = $true
    if ($isoEnv -notmatch "SCUS-97402" -and $isoEnv -notmatch "(?i)USA") {
        Warn "KILLZONE_ISO non sembra USA SCUS-97402 — Remastered Extended tipicamente vuole NTSC-U"
    }
}
else {
    $isoDir = Join-Path $GameRoot "ISO"
    if (Test-Path $isoDir) {
        $hits = @(Get-ChildItem $isoDir -Filter "*.iso" -ErrorAction SilentlyContinue)
        if ($hits.Count -gt 0) {
            $usa = @($hits | Where-Object { $_.Name -match "SCUS-97402" -or $_.Name -match "(?i)USA" })
            if ($usa.Count -gt 0) {
                Ok "ISO USA in GameRoot\ISO\: $($usa[0].Name)"
                $isoOk = $true
            }
            else {
                Warn "ISO presenti ma nessuna USA SCUS-97402 (trovata: $($hits[0].Name)) — Remastered English tipicamente vuole NTSC-U"
                $isoOk = $true
            }
        }
    }
}
if (-not $isoOk) {
    Warn "ISO non trovata via KILLZONE_ISO / GameRoot\ISO — serve per PLAY (copia legale tua)"
}

# Env consigliati (documentati; non falliscono se assenti — il bat/launcher li setta)
Write-Host ""
Write-Host "--- Env consigliati (P0) ---"
$vu = $env:KZ_VU_CACHE_MB
$ab = $env:KZ_AUDIO_BUFFER_MS
$ah = $env:KZ_AUDIO_HIGH_MS
if ($vu -eq "256") { Ok "KZ_VU_CACHE_MB=256" }
elseif ([string]::IsNullOrWhiteSpace($vu)) { Warn "KZ_VU_CACHE_MB non impostato in questa shell (il bat Remastered lo setta a 256)" }
else { Warn "KZ_VU_CACHE_MB=$vu (atteso tipico: 256)" }

if ($ab -eq "360") { Ok "KZ_AUDIO_BUFFER_MS=360" }
elseif ([string]::IsNullOrWhiteSpace($ab)) { Warn "KZ_AUDIO_BUFFER_MS non impostato in questa shell (bat → 360)" }
else { Warn "KZ_AUDIO_BUFFER_MS=$ab (atteso tipico: 360)" }

if ($ah -eq "560") { Ok "KZ_AUDIO_HIGH_MS=560" }
elseif ([string]::IsNullOrWhiteSpace($ah)) { Warn "KZ_AUDIO_HIGH_MS non impostato in questa shell (bat → 560)" }
else { Warn "KZ_AUDIO_HIGH_MS=$ah (atteso tipico: 560)" }

Write-Host ""
Write-Host "Tip hitch: UI nitida + VSync + VU 256 + buffer 360/560. Prima visita = possible JIT VU (vedi docs/SMOKE_TEST.md)."
Write-Host ""

if ($fail -gt 0) {
    Write-Host "Risultato: $fail FAIL" -ForegroundColor Red
    exit 1
}
Write-Host "Risultato: OK (nessun FAIL hard)" -ForegroundColor Green
exit 0
