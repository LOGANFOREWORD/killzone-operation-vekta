# Checklist prove utente — Killzone Operation Vekta

Ordine consigliato. Segna ogni riga dopo la prova.  
**Non** include rewrite camera/cecchino né spostamento ISO.

## Preflight (una volta)

1. [ ] `launcher\build.bat` + `launcher\deploy-local.bat` (o copia manuale EXE + `locales\` in GameRoot)
2. [ ] `powershell -File tools\verify-env.ps1` → nessun FAIL hard (WARN ISO ok se path custom)
3. [ ] `powershell -File tools\test-paths.ps1` → OK fixture (non serve ISO reale)
4. [ ] `PC-Extended\killzone.exe` presente; ISO legale raggiungibile (`KILLZONE_ISO` / `ISO\`)

## P0 — Stabilità base

1. [ ] Avvio **solo** launcher (`Killzone1-Remastered.exe`) — niente doppia UI
2. [ ] Default **UI nitida** visibile (pulsante Primary); VSync on
3. [ ] **Applica** → esiste `PC-Extended\killzone.ini` con `Show=0`, `Upscaler=off`, `Renderer=d3d12`, `FpsLimit=120`
4. [ ] **PLAY** → parte Extended English USA; audio senza crackling grossolano
5. [ ] Env effettivi (bat o processo): `KZ_VU_CACHE_MB=256`, `KZ_AUDIO_BUFFER_MS=360`, `KZ_AUDIO_HIGH_MS=560`
6. [ ] Hitch prima visita: accettabile al primo load (JIT VU); sessioni dopo più fluide
7. [ ] Nav launcher: nessun testo sovrapposto / ghost al primo paint; cambio sezione pulito

## P1 — Mira / input / i18n / path

1. [ ] Lingua UI: `KILLZONE_LAUNCHER_LANG=it` e `=en` — label Display/Effetti/Mouse localizzate (non solo tip)
2. [ ] Mouse: Raw on, sens default ~3.0 / vert ~1.70 — flick ampi lineari (no “black hole”)
3. [ ] Dopo alt-tab / focus loss in borderless: mira torna a rispondere
4. [ ] Pad look non combatte il mouse mentre miri con KBM
5. [ ] Path portabili: con `KILLZONE_ROOT` + `KILLZONE_ISO` su cartella non-G: (o fixture) `--apply-only` ok

## P2 — Profili / patch / packaging

1. [ ] Opt-in **Effetti full** (Vulkan+FSR1): si applica; MotioneBlur resta off nel preset
2. [ ] Glow / Lens / Noise toggleabili; Fluidità 120 = Glow+Lens, no Motion
3. [ ] Patch: o unificata `extended-local-improvements.patch`, o topic  
   `apply-overlay.ps1 -Topics all` (aim → input → audio → config)
4. [ ] Docs: `patches/README.md` elenca temi; CI verde su push (build + test-paths) se usi GitHub

## Fuori da questa checklist (non fare ora)

- Rewrite camera / cecchino  
- Spostare ISO su NVMe (solo tip: preferibile SSD)  
- Upload ISO/binari su GitHub  
- Rebase enorme GS PCSX2  

## Comandi utili

```bat
cd launcher
build.bat
deploy-local.bat
```

```powershell
powershell -File tools\verify-env.ps1
powershell -File tools\test-paths.ps1
powershell -File patches\apply-overlay.ps1 -ExtendedRoot "G:\Games\KillzoneRecomp-Extended"
# oppure a pezzi:
powershell -File patches\apply-overlay.ps1 -Topics aim,input -PatchOnly
```
