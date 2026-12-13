# Setup / run (short EN)

**Killzone - Operation Vekta** ships a **C# launcher** and docs only. Build the game port from [KillzoneRecomp-Extended](https://github.com/Tzeentchnet/KillzoneRecomp-Extended). **Bring your own legal ISO** (USA Remastered path expects `SCUS-97402`). Stable defaults: Sharp UI + VSync, `KZ_VU_CACHE_MB=256`, audio buffers 360/560, `ThreadedGraphics=-1` (USA).

“Native” here realistically means **fewer recomp hitches** (VU cache, ISO on NVMe, present/audio) — **not** a full C++ decompile. See [STUTTER_E_NATIVO.md](STUTTER_E_NATIVO.md).

1. Build Extended per upstream `docs/building.md`. Optionally apply `patches/src/extended-local-improvements.patch` (or topic patches via `apply-overlay.ps1 -Topics all`).  
2. Place the player folder as `PC-Extended\` under your game root (local only — never commit it). Prefer **NVMe** for ISO + game folder.  
3. `cd launcher && build.bat` then `deploy-local.bat` (or copy exe + `locales\` next to that game root / set `KILLZONE_ROOT`).  
4. Set `KILLZONE_ISO` if needed. Run the launcher → **PLAY**.  
5. First-visit hitch: cold VU JIT compile is normal; later sessions benefit from `KZ_VU_CACHE_MB=256`. Confirm log: `microVU1 program cache size: 256 MB`.

Smoke checklist: [SMOKE_TEST.md](SMOKE_TEST.md) · `powershell -File tools\verify-env.ps1`.  
Italian full guide: [GUIDA_IT.md](GUIDA_IT.md). Credits: [../CREDITS.md](../CREDITS.md).
