# Crediti — Killzone - Operation Vekta

Questo documento elenca **chi ha fatto cosa**, in modo onesto.  
Il port nativo esiste grazie al lavoro upstream; questo repository è un **companion personale / for fun**.

---

## Dichiarazione (leggere prima)

- **Progetto personale**, fatto per divertirsi e migliorare un po’ l’esperienza di gioco sul PC.
- **Non** è un prodotto ufficiale Sony Interactive Entertainment / Guerrilla Games.
- L’autore di questo fork (**LOGANFOREWORD**) **non** ha scritto il recompiler, l’host, il renderer GS/VU né il port principale: ha solo **esteso e migliorato** pezzi concreti sopra l’upstream (launcher custom, preset, fix mira/input/audio, docs).
- **Niente ISO, dump, asset Sony, `killzone.exe` o cartelle `PC-Extended` complete** in questo repo. Bring your own legal disc.

---

## Upstream (lavoro principale — credito obbligatorio)

Senza questi progetti non esisterebbe nulla di giocabile:

| Progetto | Chi | Ruolo | Licenza (riepilogo) | Link |
|---|---|---|---|---|
| **Killzone Recomp Extended** | Tzeentchnet / Killzone Recomp Extended Maintainers (copyright notice include anche drakolordx7) | Continuazione attiva del port: recomp, host, renderer, input, config, launcher built-in, test, 60 FPS / GPU headroom, VU/HLE fix, FSR, ecc. | **MIT** sul codice proprio del repository; componenti PCSX2/PS2Recomp e i **build collegati** restano **GPL-3.0** | https://github.com/Tzeentchnet/KillzoneRecomp-Extended |
| **KillzoneRecomp** | drakolordx7 | Port originale PS2 → PC via static recompilation | **GPL-3.0** (come da repo originale) | https://github.com/drakolordx7/KillzoneRecomp |
| **PS2Recomp** | ran-j e contributori | Static recompiler EE (submodule / dipendenza upstream) | **GPL-3.0** | https://github.com/ran-j/PS2Recomp |
| PCSX2-derived GS / VU / IPU / SPU2 (`ext/kz*`) | PCSX2 team / fork Extended | Emulazione grafica, microVU, audio SPU2 | **GPL-3.0-or-later** | vedi tree Extended |

### Commit di riferimento per le patch di questo repo

- Remote: `https://github.com/Tzeentchnet/KillzoneRecomp-Extended.git`
- Base: vedi `patches/UPSTREAM_COMMIT.txt`
- Elenco file toccati: `patches/CHANGES.md`

### Attribuzione MIT / GPL

- Le modifiche in `patches/` e `src-overlay/` **derivano** dal codice Extended: conservare copyright e notice MIT upstream.
- Se costruisci un `killzone.exe` che collega pezzi GPL (PCSX2/PS2Recomp), valgono gli obblighi **GPL-3.0** dichiarati da Extended (`LICENSE`, `LICENSE-GPL-3.0`).
- Questo repo pubblica solo launcher + docs + patch/overlay **sorgente** — non redistribuisce il binario del gioco.

---

## Questo repository (LOGANFOREWORD — “for fun”)

Nome pubblico: **Killzone - Operation Vekta** (companion / launcher + patch locali; slug GitHub `killzone-operation-vekta`).  
Scope: miglioramenti **locali e onesti**, non un rewrite del port.

### Cosa ha aggiunto / migliorato rispetto all’upstream (lista concreta)

#### Launcher WinForms custom (`launcher/`)

- Launcher C# dedicato (`Killzone1-Remastered.exe`) che scrive `killzone.ini` e avvia `killzone.exe --no-launcher`.
- UI con navigazione a colonna (Display, Graphics, Effetti, Qualità, FOV, Mouse/Mira, Audio/Altro).
- Pack lingua **IT/EN** (`locales/it.txt`, `locales/en.txt`; override `KILLZONE_LAUNCHER_LANG`).
- Preset **UI nitida** (D3D12+CAS, audio-safe) vs **Effetti full** (Vulkan+FSR1 opt-in).
- Path portabili: `KILLZONE_ROOT`, `KILLZONE_ISO`, discovery `PC-Extended`, prefs in `%LOCALAPPDATA%\Killzone1Remastered\`.
- Tip/config e commenti in `killzone.ini` allineati ai default Remastered (mira, VSync, profilo grafico).
- Tip hitch (IT/EN): VSync + UI nitida + `KZ_VU_CACHE_MB=256` + buffer audio.

#### Mira / input KBM (patch runtime su Extended)

- Mira **lineare** keyboard/mouse (delta × sens × scale), non una “riscrittura completa della camera”.
- **RawMouse** / relative mouse forzato lineare (niente curva OS soft-cap sul path mira).
- Scale separati **pitch / yaw** (`MouseYawScale`, `MousePitchScale`) esposti in ini e nel launcher.
- Bypass / gestione **scope mode 2** (sniper) per evitare clamp/reticle soft-window che “ammazzano” la mira mouse.
- **Mute pad look** mentre il mouse guida la mira (evita lag/stick che combattono ApplyLook).
- Fix **focus / relative mouse**: `SetCaptured` idempotente; re-assert grab dopo `FOCUS_LOST` (borderless/Vulkan); backup delta da motion events se il poll relative è vuoto.
- Piccoli aggiustamenti correlati (debt yaw, niente black-hole su `dt`/turnSpeed in hitch).

#### Audio / stabilità

- Buffer / reserve audio più ampi (`KZ_AUDIO_BUFFER_MS=360`, `KZ_AUDIO_HIGH_MS=560`) e profilo default meno aggressivo sotto FSR1/Vulkan.
- Cache microVU1 alzata via env (`KZ_VU_CACHE_MB=256`) per ridurre reset periodici “cache full”.
- Allineamento tip/config del launcher al profilo audio-safe / UI nitida.

#### Docs / packaging

- Guide IT/EN, nota legale, changelog locale, screenshot UI.
- Patch `.diff` + `src-overlay/` applicabili sopra Extended (senza tree CMake completo né binari).

### Cosa **non** rivendichiamo

- Non abbiamo creato il recompiler, l’HLE, KzGS/KzVU, il pacing 60 FPS upstream, FSR, ultrawide, ecc.
- Non è una “decompilazione da zero” né un remaster ufficiale.
- Non gonfiamo: niente claim tipo “rewrite camera completa”, “fix hitch totali”, “audio riscritto”.

---

## Marchi

*Killzone* e i relativi marchi appartengono ai rispettivi proprietari (Sony / Guerrilla Games).  
Progetto fan **non affiliato**.
