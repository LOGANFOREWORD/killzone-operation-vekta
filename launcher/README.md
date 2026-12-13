# Killzone - Operation Vekta (launcher)

Launcher WinForms C# dedicato (`Killzone1-Remastered.exe`): scrive `PC-Extended\killzone.ini` e avvia `killzone.exe --no-launcher`.  
Default stabile: **UI nitida** + VSync; env `KZ_VU_CACHE_MB=256` e buffer audio 360/560.

## Moduli (P1)

| File | Ruolo |
|------|--------|
| `Program.cs` | Entry, launch, GPU pref, apply-only |
| `Loc.cs` | i18n IT/EN |
| `GamePaths.cs` | `KILLZONE_ROOT` / `KILLZONE_ISO` / discovery |
| `Settings.cs` | Profili UI nitida / Effetti full / mouse |
| `PrefsStore.cs` | Prefs `%LOCALAPPDATA%` + merge ini |
| `IniWriter.cs` | Scrittura/verifica `killzone.ini` |
| `MainForm.cs` | UI sezioni |
| `Controls.cs` / `Theme.cs` | Controlli custom |
| `Util.cs` | Helper condivisi |

## Compilare

```bat
build.bat
```

Richiede `csc` di .NET Framework 4.x. Output: `Killzone1-Remastered.exe` in questa cartella.

## Path

1. `KILLZONE_ROOT` → cartella che contiene `PC-Extended\`  
2. altrimenti walk da BaseDirectory cercando `PC-Extended`  
3. altrimenti parent dell’exe  

ISO:

1. `KILLZONE_ISO`  
2. `Paths.ISO` in `killzone.ini`  
3. `<GameRoot>\ISO\` (nomi USA / SCUS-97402)  

Lingue: SoT in `..\locales\` — copia accanto all’exe al deploy. Opzionale `KILLZONE_LOCALES`, `KILLZONE_LAUNCHER_LANG=it|en`.

Nessun path `G:\…` hardcoded nel sorgente pubblico.

Smoke path (fixture temp, no G:):

```powershell
..\tools\test-paths.ps1
```

Deploy su GameRoot (default `G:\Games\Killzone 1`):

```bat
deploy-local.bat
```

Verify layout/env:

```powershell
..\tools\verify-env.ps1
```

## Sezioni UI

Display · Graphics · Effetti · Qualità · FOV · Mouse / Mira · Audio / Altro  

Label opzioni (VSync, Glow, …) passano da `locales\` — niente stringhe tecniche leftover hardcoded dove c’è senso localizzare.
