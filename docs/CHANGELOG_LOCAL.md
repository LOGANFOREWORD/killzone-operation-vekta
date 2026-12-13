# Changelog miglioramenti locali (for fun)

Elenco onesto di ciò che abbiamo esteso/migliorato rispetto a un checkout Extended tipico.  
**Non** sostituisce il changelog upstream. Dettaglio crediti: [CREDITS.md](../CREDITS.md).

## 2026-12-13 — Anti-stutter (NVMe + VU log + ThreadedGraphics)

- Diagnosi: ISO su **HDD G:** (ST4000DM004) + present/VU/audio come fonti hitch residue; «nativo» = ridurre hitch recomp, non rewrite C++.
- Copia locale consigliata: ISO + PC-Extended + launcher su **NVMe E:** (originale G: tenuto); `Paths.ISO` aggiornato.
- Runtime: log startup `[kzvu] microVU1 program cache size: … MB`; warning se `KZ_VU_CACHE_MB` unset.
- Default launcher: `ThreadedGraphics=-1` (auto ON su USA); FramePacing resta 0 con VSync.
- Tip/docs: `tip_hitch`, [STUTTER_E_NATIVO.md](STUTTER_E_NATIVO.md), bat Remastered preferisce E:.

## 2026-12-13 — P1 residuo + P2 packaging/docs

- i18n: label tecniche UI (VSync, Glow, Renderer, SkipIntro, …) via `locales/` IT+EN; tip **first-visit compile** (JIT VU).
- Patch topic: `patches/src/topics/{01-aim,02-input,03-audio,04-config}.patch` + `-Topics` in `apply-overlay.ps1` (senza rewrite mira).
- CI: `.github/workflows/ci.yml` — build launcher (csc) + `tools/test-paths.ps1` + artifact EXE/locales.
- Docs: `docs/SMOKE_TEST.md` (checklist P0/P1/P2); `tools/verify-env.ps1` (VU 256 / audio buffers / deploy).
- Deploy locale: `launcher/deploy-local.bat` → GameRoot EXE + locales.

## 2026-12-13 — P1 launcher modular + i18n/path/packaging

- Launcher spezzato in moduli: `Loc` / `GamePaths` / `Settings` / `PrefsStore` / `IniWriter` / `MainForm` / `Controls` / `Theme` / `Util` / `Program`.
- i18n: SoT unica `locales/` IT+EN; stringhe UI principali via `Loc.T`; `lang/` deprecato come SoT.
- Path: `KILLZONE_ROOT` / `KILLZONE_ISO` / `KILLZONE_LOCALES` rafforzati; smoke `tools/test-paths.ps1` (fixture temp, no G:).
- Patch packaging: `patches/apply-overlay.ps1` + commit pinnato in `UPSTREAM_COMMIT.txt`.

## 2026-12-13 — Operation Vekta + P0 stabilità

- Rename pubblico: **Killzone - Operation Vekta** (repo `killzone-operation-vekta`).
- Default stabile: profilo **UI nitida** + VSync on; tip hitch IT/EN.
- Env: `KZ_VU_CACHE_MB=256`, `KZ_AUDIO_BUFFER_MS=360`, `KZ_AUDIO_HIGH_MS=560` (bat + launcher).
- Launcher Display: pulsante **UI nitida** in Primary (consigliato), **Effetti full** Secondary (opt-in).
- Docs patch overlay: `patches/README.md` + `UPSTREAM_COMMIT.txt`.

## Launcher (questo repo)

- UI WinForms wide con navigazione a colonna fissa (fix overlay/ghost text al primo paint).
- Pack lingua **IT/EN** (`locales/`, `KILLZONE_LAUNCHER_LANG`).
- Preset **UI nitida** (D3D12+CAS, audio-safe) vs **Effetti full** (Vulkan+FSR1).
- Scrittura/verifica `killzone.ini` (`Launcher.Show=0`, mouse, upscaler, display, tip/commenti).
- Path **portabili**: `KILLZONE_ROOT`, `KILLZONE_ISO`, discovery `PC-Extended`, prefs in `%LOCALAPPDATA%\Killzone1Remastered\`.

## Runtime Extended (patch / src-overlay)

Basato sul commit in `patches/UPSTREAM_COMMIT.txt`. In sintesi:

- **Mira KBM lineare** — delta × sens × scale; niente black-hole su `dt`/turnSpeed; debt yaw; pitch su ApplyLook.
- **RawMouse / relative** — motion unscaled (no OS pointer curve sul path mira).
- **MouseYawScale / MousePitchScale** — chiavi ini + UI launcher.
- **Scope mode 2** — bypass/gestione clamp reticle soft-window sullo sniper path.
- **Mute pad look** — mentre KBM guida la mira, scrub look stick per non combattere ApplyLook.
- **Focus / capture** — `SetCaptured` idempotente; re-assert grab/relative a fuoco; backup delta da motion events (mira morta dopo `FOCUS_LOST` in borderless/Vulkan).
- **Audio** — buffer/reserve più ampi; default profilo meno aggressivo sotto FSR1/Vulkan (riduce crackling).
- Piccole regolazioni `kz_config` / `kz_main` / `kz_timefix` / allineamento `--no-launcher`.

Per il dettaglio riga-per-riga usa `patches/src/extended-local-improvements.patch` e `patches/CHANGES.md`.
