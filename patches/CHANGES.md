# Modifiche locali rispetto a Extended

Base: commit in `UPSTREAM_COMMIT.txt` su https://github.com/Tzeentchnet/KillzoneRecomp-Extended

## File toccati (contenuto reale; esclusi i patch ps2recomp solo EOL)

| File | Tema | Topic patch |
|------|------|-------------|
| `kz_aim.cpp` / `.h` | Mira mouse: niente black-hole su dt/turnSpeed, debt yaw, pitch ApplyLook | `topics/01-aim.patch` |
| `kz_input.cpp` | Input mouse/pad: scrub look pad, take delta più robusto | `topics/02-input.patch` |
| `kz_audio.cpp` / `.h` | Piccoli aggiustamenti audio legati al profilo launcher | `topics/03-audio.patch` |
| `kz_config.cpp` / `.h` | Chiavi config (es. scale mira) esposte all’ini | `topics/04-config.patch` |
| `kz_main.cpp` | Hook/init correlati alle patch aim/input | `topics/04-config.patch` |
| `kz_timefix.cpp` | Timing / hitch minori | `topics/04-config.patch` |
| `kz_launcher.cpp` | Allineamento con flusso `--no-launcher` | `topics/04-config.patch` |
| `kz_vu.cpp` (+ `ext/kzvu` locale) | Warning se `KZ_VU_CACHE_MB` unset; log size cache a startup (anti-hitch diag) | overlay / build Extended locale |

La unificata `extended-local-improvements.patch` = somma dei topic (stesso contenuto).

## Non incluso

- Diff enormi su `patches/ps2recomp/*.patch` nel working tree locale: **solo fine riga CRLF**, nessun cambio funzionale → esclusi di proposito.
- `killzone.exe`, ISO, asset Sony.
