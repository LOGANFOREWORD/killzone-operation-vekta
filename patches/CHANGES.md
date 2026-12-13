# Modifiche locali rispetto a Extended

Base: commit in `UPSTREAM_COMMIT.txt` su https://github.com/Tzeentchnet/KillzoneRecomp-Extended

## File toccati (contenuto reale; esclusi i patch ps2recomp solo EOL)

| File | Tema |
|------|------|
| `kz_aim.cpp` / `.h` | Mira mouse: niente black-hole su dt/turnSpeed, debt yaw, pitch ApplyLook |
| `kz_input.cpp` | Input mouse/pad: scrub look pad, take delta più robusto |
| `kz_audio.cpp` / `.h` | Piccoli aggiustamenti audio legati al profilo launcher |
| `kz_config.cpp` / `.h` | Chiavi config (es. scale mira) esposte all’ini |
| `kz_main.cpp` | Hook/init correlati alle patch aim/input |
| `kz_timefix.cpp` | Timing / hitch minori |
| `kz_launcher.cpp` | Allineamento con flusso `--no-launcher` |

## Non incluso

- Diff enormi su `patches/ps2recomp/*.patch` nel working tree locale: **solo fine riga CRLF**, nessun cambio funzionale → esclusi di proposito.
- `killzone.exe`, ISO, asset Sony.
