# Installazione / Installation

## Prerequisiti

1. **ISO legale** Killzone NTSC-U (`SCUS-97402`). Non è inclusa e non va caricata su GitHub.
2. **KillzoneRecomp-Extended** — clone e build, oppure una release ufficiale dal loro repo:  
   https://github.com/Tzeentchnet/KillzoneRecomp-Extended  
3. Windows x64, .NET Framework 4.x (`csc` per compilare il launcher).
4. Toolchain Extended (CMake, VS, dipendenze) se ricompili con le patch.

## Layout cartelle consigliato

```
<GameRoot>\
  PC-Extended\
    killzone.exe          ← build Extended (tua, non da questo repo)
    killzone.ini          ← generato/aggiornato dal launcher
  ISO\
    Killzone (USA) SCUS-97402.iso   ← la TUA copia
  Killzone1-Remastered.exe          ← output di launcher\build.bat
  (oppure tools\launcher\Killzone1-Remastered.exe)
```

Il launcher cerca `PC-Extended` nella cartella dell’exe, nel parent, o nel grandparent.

## Passi

### A) Extended stock (solo launcher)

1. Ottieni/builda Extended e copia `killzone.exe` in `PC-Extended\`.
2. Clona questo repo.
3. `cd launcher` → `build.bat`.
4. Copia `Killzone1-Remastered.exe` in `<GameRoot>\` (o `tools\launcher\`).
5. Crea/modifica `PC-Extended\killzone.ini` con la tua ISO, oppure:

```bat
set KILLZONE_ISO=C:\path\to\Killzone-SCUS-97402.iso
```

6. Avvia **Killzone1-Remastered.exe**.  
   - Regola Display / Graphics / Effetti / FOV / Mouse / Audio.  
   - Play → scrive ini con `Launcher.Show=0` e lancia `killzone.exe --no-launcher`.

Esempio ini: [`config/killzone.ini.example`](../config/killzone.ini.example).

### B) Con le patch aim/input di questo companion

1. Clona Extended al commit in `patches/UPSTREAM_COMMIT.txt` (o master recente e risolvi eventuali conflitti).
2. Applica il diff:

```bat
cd KillzoneRecomp-Extended
git apply --ignore-whitespace path\to\killzone-pc-native-for-fun\patches\src\extended-local-improvements.patch
```

   In alternativa copia i file da `src-overlay\src\` sopra `src\` di Extended.

3. Ricompila Extended e metti il nuovo `killzone.exe` in `PC-Extended\`.
4. Continua dal punto A.3 (launcher).

## Cosa non fare

- Non usare il launcher built-in di Extended se vuoi il flusso Remastered di questo companion (`--no-launcher` + ini gestita da noi).
- Non pushare ISO / exe di gioco su GitHub.
- Non aspettarti italiano in-game sul boot USA: vedi `LINGUE_USA_BOOT.md`.

## Verifica rapida

- All’avvio del launcher lo stato deve indicare ISO OK.  
- Dopo “Applica” / Play, in `killzone.ini` devono comparire le opzioni scelte e `Launcher.Show=0`.  
- Il processo avviato è `PC-Extended\killzone.exe` con `--no-launcher`.
