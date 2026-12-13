# Setup / run (short EN)

**Killzone - Operation Vekta** ships a **C# launcher** and docs only. Build the game port from [KillzoneRecomp-Extended](https://github.com/Tzeentchnet/KillzoneRecomp-Extended). **Bring your own legal ISO** (USA Remastered path expects `SCUS-97402`). Stable defaults: Sharp UI + VSync, `KZ_VU_CACHE_MB=256`, audio buffers 360/560.

1. Build Extended per upstream `docs/building.md`. Optionally apply `patches/src/extended-local-improvements.patch`.  
2. Place the player folder as `PC-Extended\` under your game root (local only — never commit it).  
3. `cd launcher && build.bat` then put the exe + `locales\` next to that game root (or set `KILLZONE_ROOT`).  
4. Set `KILLZONE_ISO` if needed. Run the launcher → **PLAY**.

Italian full guide: [GUIDA_IT.md](GUIDA_IT.md). Credits: [../CREDITS.md](../CREDITS.md).
