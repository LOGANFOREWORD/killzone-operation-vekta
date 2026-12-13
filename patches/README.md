# Patch sorgente vs KillzoneRecomp-Extended

Queste patch **non** includono il gioco. Sono diff rispetto al codice upstream.

## Base

- Remote: vedi `UPSTREAM_REMOTE.txt`
- Commit: vedi `UPSTREAM_COMMIT.txt`

```powershell
git clone --recursive https://github.com/Tzeentchnet/KillzoneRecomp-Extended
cd KillzoneRecomp-Extended
git checkout (Get-Content ...\patches\UPSTREAM_COMMIT.txt)
git apply --ignore-whitespace ...\patches\src\extended-local-improvements.patch
```

In alternativa, copia i file da `../src-overlay/src/` sopra `src/` e ricompila.

## Perché non un dump del fork

Preferiamo patch + istruzioni di build upstream invece di pubblicare l’intero tree/binari Extended. Rispetta MIT (attribuzione) e evita di redistribuire artefatti GPL/gioco per errore.
