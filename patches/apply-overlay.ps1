#Requires -Version 5.1
<#
.SYNOPSIS
  Applica le patch / overlay locali di Killzone - Operation Vekta su un checkout Extended.

.DESCRIPTION
  1) Verifica (o fa checkout) del commit in UPSTREAM_COMMIT.txt
  2) Applica patches\src\extended-local-improvements.patch  (se presente)
  3) Copia src-overlay\src\* sopra .\src\  (file-per-file, overlay)

  Non tocca binari di gioco / ISO. Non scrive nella cartella vanilla del titolo.

.PARAMETER ExtendedRoot
  Path del clone KillzoneRecomp-Extended (default: variabile KILLZONE_EXTENDED o sibling tipico).

.PARAMETER SkipCheckout
  Non eseguire git checkout del commit pinnato (usa il working tree com'è).

.PARAMETER PatchOnly
  Solo git apply, niente copy overlay.

.PARAMETER OverlayOnly
  Solo copia src-overlay, niente git apply.
#>
[CmdletBinding()]
param(
    [string]$ExtendedRoot = "",
    [switch]$SkipCheckout,
    [switch]$PatchOnly,
    [switch]$OverlayOnly
)

$ErrorActionPreference = "Stop"
$RepoRoot = Split-Path -Parent $PSScriptRoot
$CommitFile = Join-Path $PSScriptRoot "UPSTREAM_COMMIT.txt"
$PatchFile = Join-Path $PSScriptRoot "src\extended-local-improvements.patch"
$OverlaySrc = Join-Path $RepoRoot "src-overlay\src"

if (-not (Test-Path $CommitFile)) {
    throw "Manca UPSTREAM_COMMIT.txt in $PSScriptRoot"
}
$WantCommit = (Get-Content $CommitFile -Raw).Trim()
if ([string]::IsNullOrWhiteSpace($WantCommit)) {
    throw "UPSTREAM_COMMIT.txt vuoto"
}

if ([string]::IsNullOrWhiteSpace($ExtendedRoot)) {
    $envExt = $env:KILLZONE_EXTENDED
    if (-not [string]::IsNullOrWhiteSpace($envExt) -and (Test-Path $envExt)) {
        $ExtendedRoot = $envExt.Trim()
    }
    else {
        $cand = @(
            (Join-Path (Split-Path $RepoRoot -Parent) "KillzoneRecomp-Extended"),
            "G:\Games\KillzoneRecomp-Extended"
        )
        foreach ($c in $cand) {
            if (Test-Path (Join-Path $c ".git")) { $ExtendedRoot = $c; break }
        }
    }
}

if ([string]::IsNullOrWhiteSpace($ExtendedRoot) -or -not (Test-Path (Join-Path $ExtendedRoot ".git"))) {
    throw @"
Checkout Extended non trovato.
Passa -ExtendedRoot <path> oppure imposta KILLZONE_EXTENDED.
Upstream: https://github.com/Tzeentchnet/KillzoneRecomp-Extended
Commit pinnato: $WantCommit
"@
}

$ExtendedRoot = (Resolve-Path $ExtendedRoot).Path
Write-Host "ExtendedRoot : $ExtendedRoot"
Write-Host "Want commit  : $WantCommit"

Push-Location $ExtendedRoot
try {
    $head = (git rev-parse HEAD).Trim()
    Write-Host "HEAD attuale : $head"

    if (-not $SkipCheckout) {
        if ($head -ne $WantCommit) {
            Write-Host "Checkout $WantCommit ..."
            git fetch --all --tags 2>$null | Out-Null
            git checkout $WantCommit
            if ($LASTEXITCODE -ne 0) { throw "git checkout $WantCommit fallito" }
        }
        else {
            Write-Host "Già sul commit pinnato."
        }
    }
    else {
        Write-Host "SkipCheckout: lascio HEAD=$head"
    }

    if (-not $OverlayOnly) {
        if (Test-Path $PatchFile) {
            Write-Host "git apply --ignore-whitespace $PatchFile"
            git apply --ignore-whitespace --check $PatchFile
            if ($LASTEXITCODE -ne 0) {
                Write-Warning "Check patch fallito (tree già patchato?). Provo apply comunque…"
            }
            git apply --ignore-whitespace $PatchFile
            if ($LASTEXITCODE -ne 0) {
                Write-Warning "git apply ha restituito errore — se i file sono già allineati all'overlay, usa -OverlayOnly."
            }
            else {
                Write-Host "Patch applicata."
            }
        }
        else {
            Write-Warning "Patch unificata assente: $PatchFile"
        }
    }

    if (-not $PatchOnly) {
        if (-not (Test-Path $OverlaySrc)) {
            throw "src-overlay assente: $OverlaySrc"
        }
        $dest = Join-Path $ExtendedRoot "src"
        if (-not (Test-Path $dest)) { throw "Manca cartella src in Extended: $dest" }
        Write-Host "Overlay copy: $OverlaySrc -> $dest"
        Copy-Item -Path (Join-Path $OverlaySrc "*") -Destination $dest -Recurse -Force
        Write-Host "Overlay copiato."
    }

    Write-Host ""
    Write-Host "OK. Ora ricompila Extended (CMakePresets / docs/building.md upstream)"
    Write-Host "e deploya l'output in <GameRoot>\PC-Extended\."
    Write-Host "Commit di riferimento: $WantCommit  (vedi anche patches\UPSTREAM_REMOTE.txt)"
}
finally {
    Pop-Location
}
