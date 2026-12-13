# Changelog miglioramenti locali (for fun)

Elenco onesto di ciò che abbiamo esteso/migliorato rispetto a un checkout Extended tipico.  
**Non** sostituisce il changelog upstream.

## Launcher (questo repo)

- UI wide con navigazione a colonna fissa (fix overlay/ghost text al primo paint).
- Preset **UI nitida** vs **Effetti full** (FSR1).
- Scrittura/verifica `killzone.ini` (`Launcher.Show=0`, mouse, upscaler, display).
- Path **portabili**: `KILLZONE_ROOT`, `KILLZONE_ISO`, discovery `PC-Extended`, prefs in `%LOCALAPPDATA%\Killzone1Remastered\`.
- Pack lingua `locales/it.txt` + `locales/en.txt` (`KILLZONE_LAUNCHER_LANG`).

## Runtime Extended (patch / src-overlay)

Basato sul commit in `patches/UPSTREAM_COMMIT.txt`. In sintesi (vedi anche LEGGIMI deploy locale storico):

- **Mouse → camera:** `SetCaptured` idempotente; re-assert grab/relative a fuoco; backup delta da motion events (evita mira morta dopo `FOCUS_LOST` in borderless/Vulkan).
- **Audio:** buffer più ampi; default profilo meno aggressivo sotto FSR1/Vulkan (riduce crackling).
- Altre piccole regolazioni config/input allineate al launcher Remastered.

Per il dettaglio riga-per-riga usa il file `.patch`.
