# Killzone - Operation Vekta

Companion **personale / for fun** intorno al port nativo non ufficiale di *Killzone* (PS2 → PC): launcher Windows (C#), preset, patch mira/input/audio e docs.  
**Questo repository non include il gioco, ISO, dump, asset Sony né `killzone.exe`.**

> **Bring your own disc.** Usa **la tua copia/dump legale** di Killzone (tipicamente ISO NTSC-U `SCUS-97402` per il profilo Remastered USA). Nessun file commerciale viene redistribuito qui.

> **Non ufficiale.** Non è un prodotto Sony / Guerrilla. L’autore del companion ha solo **esteso e migliorato** pezzi concreti sopra l’upstream — il lavoro pesante (recomp, host, renderer) è di KillzoneRecomp / KillzoneRecomp-Extended.

Repo GitHub: [LOGANFOREWORD/killzone-operation-vekta](https://github.com/LOGANFOREWORD/killzone-operation-vekta)

## Cosa c’è / cosa non c’è

| Incluso | Escluso (di proposito) |
|---|---|
| Sorgente launcher C# (`launcher/`) | ISO, `FILES*.DAT`, ELF, dump disco |
| Pack lingua IT/EN (`locales/`) | `PC/` / `PC-Extended/` con binari del titolo |
| Guida install/esecuzione (`docs/`) | `killzone.exe` ricompilato / DLL runtime |
| Screenshot UI launcher (`screenshots/`) | Texture pack, save, memory card |
| Patch/.diff e overlay **sorgente** rispetto a Extended (`patches/`, `src-overlay/`) | Intero fork binario o tree CMake completo |
| Esempio `killzone.ini` senza path personali | Segreti, backup, probe temporanei |

## Crediti (obbligatori)

### Upstream — lavoro principale

| Progetto | Link | Licenza (riepilogo) |
|---|---|---|
| **Killzone Recomp Extended** (continuazione attiva) | [Tzeentchnet/KillzoneRecomp-Extended](https://github.com/Tzeentchnet/KillzoneRecomp-Extended) | MIT sul codice proprio del repo; PCSX2/PS2Recomp e i **build** → GPL-3.0 |
| **KillzoneRecomp** (originale) | [drakolordx7/KillzoneRecomp](https://github.com/drakolordx7/KillzoneRecomp) | GPL-3.0 |
| **PS2Recomp** | [ran-j/PS2Recomp](https://github.com/ran-j/PS2Recomp) | GPL-3.0 (submodule upstream) |

### Cosa migliora questo companion (onesto, senza gonfiare)

Rispetto a un checkout Extended tipico, qui trovi:

- **Launcher WinForms custom** — UI IT/EN, navigazione sezioni, preset **UI nitida** / **Effetti full**, path portabili, scrittura verificata di `killzone.ini`
- **Mira KBM lineare** — delta × sens × scale; **RawMouse** / relative mouse senza curva OS
- **Scale pitch/yaw** separati (`MouseYawScale` / `MousePitchScale`) in ini + UI
- **Bypass / gestione scope mode 2** (sniper) e **mute pad look** mentre mira il mouse
- **Focus / relative mouse fixes** — re-grab dopo `FOCUS_LOST`, capture idempotente, fallback delta da motion events
- **Buffer audio** più ampi (`KZ_AUDIO_BUFFER_MS=360` / `KZ_AUDIO_HIGH_MS=560`) + **VU cache 256 MB** (`KZ_VU_CACHE_MB=256`)
- **Tip hitch** + docs IT/EN (install, legale, changelog locale, come applicare le patch)

Dettaglio completo: [CREDITS.md](CREDITS.md) · changelog locale: [docs/CHANGELOG_LOCAL.md](docs/CHANGELOG_LOCAL.md) · nota legale: [docs/LEGAL.md](docs/LEGAL.md)

## Requisiti

1. Windows 10/11 x64  
2. Una ISO Killzone **legale** supportata da Extended (per Remastered USA: `SCUS-97402`)  
3. Una build di **Killzone Recomp Extended** fatta da te (o ottenuta nei limiti della licenza upstream) nella cartella `PC-Extended\` accanto alla game root  
4. .NET Framework 4.x (per compilare il launcher con `csc`)

## Installazione / esecuzione (riassunto)

1. Clona e compila **KillzoneRecomp-Extended** seguendo la loro guida ufficiale (`docs/building.md` upstream).  
2. Copia l’output di gioco in una cartella tipo `...\Killzone 1\PC-Extended\` (solo sul **tuo** PC — non in questo repo).  
3. Metti l’ISO legale in `...\Killzone 1\ISO\` oppure imposta `KILLZONE_ISO` / `Paths.ISO`.  
4. Compila il launcher:
   ```bat
   cd launcher
   build.bat
   ```
5. Imposta `KILLZONE_ROOT` alla cartella che contiene `PC-Extended\`, **oppure** metti `Killzone1-Remastered.exe` nella game root.  
6. Copia `locales\` accanto all’exe (opzionale: `KILLZONE_LAUNCHER_LANG=it` o `en`; `KILLZONE_LOCALES=<dir>`).  
7. Avvia il launcher → **PLAY** (scrive `killzone.ini` e lancia `PC-Extended\killzone.exe --no-launcher`).

Patch Extended locali: `patches\apply-overlay.ps1` (commit in `patches\UPSTREAM_COMMIT.txt`; topic: `-Topics all|aim|input|audio|config`).  
Smoke path senza drive fisso: `tools\test-paths.ps1`. Verify env locale: `tools\verify-env.ps1`.  
Checklist prove: [docs/SMOKE_TEST.md](docs/SMOKE_TEST.md).

### Default stabile (P0)

- Profilo **UI nitida** (D3D12 + CAS, Upscaler off) + **VSync on**
- Env: `KZ_VU_CACHE_MB=256`, `KZ_AUDIO_BUFFER_MS=360`, `KZ_AUDIO_HIGH_MS=560` (bat Remastered o impostate dal launcher)
- Se stutter: **ISO su NVMe**, UI nitida + VSync=FpsLimit al Hz monitor + VU 256 + audio 360/560 + `ThreadedGraphics=-1` (USA)
- **Effetti full** (Vulkan+FSR1) resta opt-in
- «Nativo» realistico = meno hitch della recomp (**non** decompilazione totale). Vedi [docs/STUTTER_E_NATIVO.md](docs/STUTTER_E_NATIVO.md)

Guida completa (IT): [docs/GUIDA_IT.md](docs/GUIDA_IT.md) · Short EN: [docs/GUIDE_EN.md](docs/GUIDE_EN.md)  
Come applicare i miglioramenti C++ locali: [patches/README.md](patches/README.md)

## Screenshot

![Launcher nav](screenshots/01-launcher-nav.png)

![Launcher UI](screenshots/02-launcher-ui.png)

## English (short)

**Killzone - Operation Vekta** is a personal **for-fun** companion (custom WinForms launcher, KBM aim tweaks, audio/VU stability defaults, docs) around the unofficial Killzone PC recomp port. **No game files.** Build Extended from upstream, use your own legal ISO, build this C# launcher, point `KILLZONE_ROOT` at your game folder. Full credit to KillzoneRecomp / KillzoneRecomp-Extended authors — see [CREDITS.md](CREDITS.md).
