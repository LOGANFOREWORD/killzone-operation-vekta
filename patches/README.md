# Patch sorgente vs KillzoneRecomp-Extended

Queste patch **non** includono il gioco. Sono diff rispetto al codice upstream.

## Base (UPSTREAM)

- Remote: `https://github.com/Tzeentchnet/KillzoneRecomp-Extended.git` (vedi anche `UPSTREAM_REMOTE.txt` se presente)
- Commit: vedi `UPSTREAM_COMMIT.txt` (attualmente allineato a Extended HEAD usato per le patch locali)
- Elenco file: `CHANGES.md`

## Apply overlay (script)

```powershell
# Consigliato: script unico (checkout commit pinnato + patch + overlay)
.\patches\apply-overlay.ps1 -ExtendedRoot "D:\path\to\KillzoneRecomp-Extended"

# Oppure via env:
$env:KILLZONE_EXTENDED = "D:\path\to\KillzoneRecomp-Extended"
.\patches\apply-overlay.ps1

# Solo overlay file-per-file / solo patch:
.\patches\apply-overlay.ps1 -OverlayOnly
.\patches\apply-overlay.ps1 -PatchOnly -SkipCheckout
```

Manuale equivalente:

```powershell
git clone --recursive https://github.com/Tzeentchnet/KillzoneRecomp-Extended
cd KillzoneRecomp-Extended
git checkout (Get-Content ...\patches\UPSTREAM_COMMIT.txt).Trim()
# Opzione A — patch unificata:
git apply --ignore-whitespace ...\patches\src\extended-local-improvements.patch
# Opzione B — overlay file-per-file:
Copy-Item -Recurse -Force ...\src-overlay\src\* .\src\
```

Poi ricompila Extended (`CMakePresets` / guida upstream `docs/building.md`) e deploya l’output in `...\Killzone 1\PC-Extended\`.

**Commit pinnato:** contenuto letterale di [`UPSTREAM_COMMIT.txt`](UPSTREAM_COMMIT.txt) · remote [`UPSTREAM_REMOTE.txt`](UPSTREAM_REMOTE.txt).

## Perché non un dump del fork

Preferiamo patch + istruzioni di build upstream invece di pubblicare l’intero tree/binari Extended. Rispetta MIT (attribuzione) e evita di redistribuire artefatti GPL/gioco per errore.

## Nota mira / camera

Le patch mira sono **lineari KBM** (delta × sens × scale, RawMouse, focus/capture).  
**Nessun rewrite** della camera / cecchino in questa fase — solo stabilizzazione e packaging overlay.
