@echo off
setlocal
set REPO=%~dp0..
set DEST=%~1
if "%DEST%"=="" set DEST=G:\Games\Killzone 1
if not exist "%DEST%" (
  echo DEST mancante: %DEST%
  exit /b 1
)
xcopy /Y /I /Q "%REPO%\locales\*.txt" "%DEST%\locales\" >nul
copy /Y "%~dp0Killzone1-Remastered.exe" "%DEST%\Killzone1-Remastered.exe" >nul
echo Synced exe+locales -> %DEST%
endlocal