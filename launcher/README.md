# Killzone1-Remastered (launcher)

Launcher WinForms C# dedicato: scrive `PC-Extended\killzone.ini` e avvia `killzone.exe --no-launcher`.

## Compilare

```bat
build.bat
```

Richiede `csc` di .NET Framework 4.x. Output: `Killzone1-Remastered.exe` in questa cartella.

## Path

All’avvio risolve automaticamente `<GameRoot>` cercando una cartella `PC-Extended` accanto all’exe (o nel parent).  
ISO:

1. variabile d’ambiente `KILLZONE_ISO`, oppure  
2. `Paths.ISO` in `killzone.ini`, oppure  
3. `<GameRoot>\ISO\Killzone (USA) SCUS-97402.iso`

Nessun path `G:\…` hardcoded nel sorgente pubblico.

## Sezioni UI

Display · Graphics · Effetti · Qualità · FOV · Mouse / Mira · Audio / Altro
