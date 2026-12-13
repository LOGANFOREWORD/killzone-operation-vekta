# Stutter e cosa significa «nativo» qui

## Onestà tecnica (obbligatoria)

**Non** esiste in questo progetto un rewrite native completo di Killzone PS2 in C++ moderno ottenuto da decompilazione totale.

Il motore resta una **recompilation / host** (KillzoneRecomp-Extended): codice guest PS2 + VU JIT (microVU) + GS/host PC.  
«Renderlo nativo su PC» in senso **realistico** qui significa:

| Si può (ROI alto) | Non si può (aspettativa falsa) |
|---|---|
| Ridurre hitch da **VU cache flush** (`KZ_VU_CACHE_MB=256`) | Decompilare tutto il gioco in C++ idiomatico e riscrivere il motore |
| Evitare **I/O lento** (ISO/streaming su HDD) spostando su **NVMe** | Eliminare ogni stutter strutturale della recomp |
| Present path sano: **VSync ≈ FpsLimit ≈ Hz monitor**, A/B exclusive vs borderless | «Accuracy patch» magica che rende il feel identico a un FPS PC AAA |
| Buffer audio larghi (underrun sotto hitch) | Rimuovere first-visit compile (VU/shader) senza warmup |
| `ThreadedGraphics=-1` su ISO **USA** (worker VIF1) | Trattare PCSX2/recomp come se fossero codice originale Guerrilla |

Cause tipiche di stutter **residue** anche con UI nitida:

1. **First-visit compile** — nuovi programmi VU / pipeline GPU al primo ingresso in un’area  
2. **microVU cache full** se si resta a 64 MB (flush mid-game → hitch lunghi)  
3. **ISO su HDD** — `sceCdRead` / streaming asset blocca  
4. **Present/DWM** — borderless + composition; A/B: `WindowMode=fullscreen`  
5. **Audio underrun** se present/VU stallano il callback SDL  
6. **FramePacing** — utile per FG esterno; con VSync on di solito lasciare `0`

## Verifica in ~2 minuti

1. Avvia da `E:\Games\Killzone 1\` (o bat Remastered che preferisce E:).  
2. Apri `PC-Extended\killzone.log` (o stderr): cerca  
   `[kzvu] microVU1 program cache size: 256 MB`  
3. Cerca `CD image: E:\Games\...` (non `G:\` HDD).  
4. Cerca `threaded graphics (VIF1 worker): on` con ISO USA e `ThreadedGraphics=-1`.  
5. Gioca 2–3 minuti in un’area già visitata: non devono comparire  
   `microVU1 program cache full`.  
6. Se ancora hitch solo in aree nuove → first-visit (atteso); se ovunque → prova exclusive fullscreen o controlla underrun audio nel log.

## Cosa è stato fatto in questa passata (locale macchina)

- Copia **ISO + PC-Extended + launcher** su **NVMe E:**; originale **G: HDD tenuto**  
- `Paths.ISO` → `E:\Games\Killzone 1\ISO\...SCUS-97402.iso`  
- Log startup VU cache size; rebuild/deploy `killzone.exe`  
- Default `ThreadedGraphics=-1`; tip launcher aggiornati  
- Bat Remastered preferisce E: se presente  
