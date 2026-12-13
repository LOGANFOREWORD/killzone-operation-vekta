# Guida installazione / esecuzione (IT)

## 0. Premessa

Questo repo fornisce il **launcher** e le istruzioni. Il motore del port è [KillzoneRecomp-Extended](https://github.com/Tzeentchnet/KillzoneRecomp-Extended).  
Progetto: **Killzone - Operation Vekta** (companion for-fun).  
Serve la **tua** ISO legale (Remastered USA → `SCUS-97402`).

## 1. Prepara Extended (upstream)

```powershell
git clone --recursive https://github.com/Tzeentchnet/KillzoneRecomp-Extended
cd KillzoneRecomp-Extended
```

Segui `docs/building.md` upstream (VS Build Tools C++, CMake, Python, generazione da ISO, build `killzone.exe`).

Opzionale — applica i miglioramenti locali di questo repo:

```powershell
# dalla root Extended, con working tree pulito al commit in patches/UPSTREAM_COMMIT.txt
git apply --ignore-whitespace percorso\a\killzone-pc-native-for-fun\patches\src\extended-local-improvements.patch
```

Oppure copia i file da `src-overlay/src/` sopra `src/` di Extended e ricompila.

## 2. Layout cartelle sul tuo PC (esempio)

```
Killzone 1\
  ISO\          ← la tua ISO (non nel git)
  PC-Extended\  ← killzone.exe + DLL + resources (non nel git)
  Killzone1-Remastered.exe   ← launcher compilato
  locales\      ← it.txt / en.txt
```

Variabili utili:

| Variabile | Significato |
|---|---|
| `KILLZONE_ROOT` | Cartella che contiene `PC-Extended\` |
| `KILLZONE_ISO` | Path assoluto alla ISO USA |
| `KILLZONE_LAUNCHER_LANG` | `it` o `en` |

## 3. Compila il launcher

```bat
cd launcher
build.bat
```

Copia `Killzone1-Remastered.exe` nella game root (o passa un path a `build.bat`).  
Copia anche la cartella `locales\`.

## 4. Avvio

1. Avvia **solo** il launcher (non lanciare a mano un `killzone.exe` dalla cartella `build\` senza cwd/ini/ISO).  
2. Regola Display / Graphics / Mouse / Audio.  
3. **PLAY** → scrive `PC-Extended\killzone.ini` (`Launcher.Show=0`) e avvia `killzone.exe --no-launcher`.  
4. **Applica** salva l’ini senza avviare.

### Profili utili nel launcher

- **UI nitida** (default stabile P0): D3D12 + CAS, upscaler off, VSync on — meno stress audio.  
- **Effetti full**: Vulkan + FSR1 — opt-in; può stressare l’audio sotto carico.  
- Env: `KZ_VU_CACHE_MB=256`, `KZ_AUDIO_BUFFER_MS=360`, `KZ_AUDIO_HIGH_MS=560`.  
- Se stutter/hitch: **ISO su NVMe** (non HDD) + UI nitida + VSync=FpsLimit al Hz monitor + VU 256 + audio 360/560 + `ThreadedGraphics=-1` (USA).  
- **Prima visita / hitch lungo**: la recomp può compilare codice VU al volo (cache a freddo). Aspetta il primo caricamento; le sessioni successive con VU 256 sono più stabili.  
- «Nativo» realistico = meno hitch recomp, **non** decompilazione totale in C++. Dettaglio: [STUTTER_E_NATIVO.md](STUTTER_E_NATIVO.md).

Checklist prove ordinate: [SMOKE_TEST.md](SMOKE_TEST.md) · verify env: `powershell -File tools\verify-env.ps1`.

## 5. Lingue gioco

Il boot USA Remastered è **English only** nel motore.  
Vedi [LINGUE_USA_BOOT.md](LINGUE_USA_BOOT.md).

## 6. Problemi comuni

| Sintomo | Cosa controllare |
|---|---|
| “PC-Extended mancante” | `KILLZONE_ROOT` o posiziona l’exe nella root giusta |
| “ISO mancante” | `KILLZONE_ISO` / `Paths.ISO` / file in `ISO\` |
| Mouse non muove la camera | Usa build Extended con i fix mouse (patch locale) + RawMouse on |
| Audio a scatti con FSR1 | Torna al profilo UI nitida / alza buffer audio |
| Doppia UI launcher gioco | Verifica `Launcher.Show=0` nell’ini |
| Scatti anche con UI nitida | ISO su NVMe? Log: `cache size: 256 MB`, niente `cache full`, `CD image` su SSD |
| Hitch solo in zone nuove | First-visit compile VU/GPU — atteso; non è un bug di settings |
