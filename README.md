# Killzone PC Native — for fun

Piccoli miglioramenti e un **launcher Windows (C#)** per giocare al port nativo di *Killzone* (PS2 → PC) costruito da upstream.  
**Questo repository non include il gioco, ISO, dump, asset Sony né `killzone.exe`.**

> **Bring your own disc.** Devi usare **la tua copia/dump legale** di Killzone (tipicamente ISO NTSC-U `SCUS-97402` per il profilo Remastered USA). Nessun file commerciale viene redistribuito qui.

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

Il lavoro pesante — recompiler, host, renderer, launcher built-in Extended — è di **upstream**:

- Continuazione attiva: [Tzeentchnet/KillzoneRecomp-Extended](https://github.com/Tzeentchnet/KillzoneRecomp-Extended) (MIT sul codice proprio del repo; parti PCSX2/PS2Recomp e i **build** restano GPL-3.0 — vedi `LICENSE` upstream)
- Progetto originale: [drakolordx7/KillzoneRecomp](https://github.com/drakolordx7/KillzoneRecomp)

Questo repo è solo **for fun**: estensioni/miglioramenti minori (launcher custom, preset, fix mouse/audio locali, docs IT). **Non** è un prodotto ufficiale Sony / Guerrilla, e **non** ci appropriamo del lavoro upstream.

Dettaglio: [CREDITS.md](CREDITS.md) · nota legale breve: [docs/LEGAL.md](docs/LEGAL.md)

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
6. Copia `locales\` accanto all’exe (opzionale: `KILLZONE_LAUNCHER_LANG=it` o `en`).  
7. Avvia il launcher → **PLAY** (scrive `killzone.ini` e lancia `PC-Extended\killzone.exe --no-launcher`).

Guida completa (IT): [docs/GUIDA_IT.md](docs/GUIDA_IT.md) · Short EN: [docs/GUIDE_EN.md](docs/GUIDE_EN.md)  
Come applicare i miglioramenti C++ locali: [patches/README.md](patches/README.md)

## Screenshot

![Launcher nav](screenshots/01-launcher-nav.png)

![Launcher UI](screenshots/02-launcher-ui.png)

## English (short)

Community **for-fun** extras around the unofficial Killzone PC recomp port. **No game files.** Build Extended from upstream, use your own legal ISO, build this C# launcher, point `KILLZONE_ROOT` at your game folder. Full credit to KillzoneRecomp / KillzoneRecomp-Extended authors.
