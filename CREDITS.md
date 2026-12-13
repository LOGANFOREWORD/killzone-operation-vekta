# Crediti

## Upstream (lavoro principale)

Questo progetto **non** esisterebbe senza:

| Progetto | Autori / maintainers | Licenza (riepilogo) | Link |
|---|---|---|---|
| **Killzone Recomp Extended** | Tzeentchnet / Killzone Recomp Extended Maintainers; copyright notice include anche drakolordx7 | MIT sul codice proprio del repository; componenti PCSX2/PS2Recomp e i **build rilasciati** restano **GPL-3.0** | https://github.com/Tzeentchnet/KillzoneRecomp-Extended |
| **KillzoneRecomp** (originale) | drakolordx7 | GPL-3.0 (come da repo originale) | https://github.com/drakolordx7/KillzoneRecomp |
| **PS2Recomp** | ran-j e contributori | GPL-3.0 (submodule upstream) | https://github.com/ran-j/PS2Recomp |
| PCSX2-derived GS/VU/IPU/SPU2 (`ext/kz*`) | PCSX2 team / fork Extended | GPL-3.0-or-later | vedi tree Extended |

Commit di riferimento usato localmente per le patch di questo repo:

- Remote: `https://github.com/Tzeentchnet/KillzoneRecomp-Extended.git`
- Base: vedi `patches/UPSTREAM_COMMIT.txt`

**Attribuzione MIT:** le modifiche in `patches/` e `src-overlay/` derivano dal codice Extended. Conserviamo copyright e notice MIT upstream; non rimuovere le intestazioni di licenza se redistribuisci quei file.

## Questo repository (“for fun”)

- Launcher Windows C# custom (`launcher/Killzone1Remastered.cs`), pack lingua, docs IT, preset UI, path portabili.
- Piccoli fix/estensioni runtime applicabili sopra Extended (mouse capture, buffer audio, default profilo “UI nitida”, ecc.) — vedi `docs/CHANGELOG_LOCAL.md`.
- Onestà: **piccoli miglioramenti / estensioni for fun**, non un fork “ufficiale” né un claim sul port completo.

## Marchi

*Killzone* e i relativi marchi appartengono ai rispettivi proprietari (Sony / Guerrilla Games). Questo è un progetto fan non affiliato.
