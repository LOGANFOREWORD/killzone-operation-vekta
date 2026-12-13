# Changelog miglioramenti locali (for fun)

Elenco onesto di ciò che abbiamo esteso/migliorato rispetto a un checkout Extended tipico.  
**Non** sostituisce il changelog upstream. Dettaglio crediti: [CREDITS.md](../CREDITS.md).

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
