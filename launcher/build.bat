@echo off
setlocal EnableDelayedExpansion
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist "%CSC%" (
  echo csc.exe non trovato. Installa .NET Framework 4.x Developer Pack / Windows SDK.
  exit /b 1
)

set OUT=%~dp0Killzone1-Remastered.exe
if not "%~1"=="" set OUT=%~1

set SRC=
for %%F in (
  "%~dp0Loc.cs"
  "%~dp0Util.cs"
  "%~dp0GamePaths.cs"
  "%~dp0Settings.cs"
  "%~dp0PrefsStore.cs"
  "%~dp0IniWriter.cs"
  "%~dp0Theme.cs"
  "%~dp0Controls.cs"
  "%~dp0MainForm.cs"
  "%~dp0Program.cs"
) do (
  if exist "%%~fF" set SRC=!SRC! "%%~fF"
)

"%CSC%" /nologo /optimize+ /target:winexe ^
  /reference:System.Windows.Forms.dll /reference:System.Drawing.dll ^
  /out:"%OUT%" !SRC!
if errorlevel 1 exit /b 1

echo Built: %OUT%
echo Copia locales\ accanto all'exe (o imposta KILLZONE_LAUNCHER_LANG=it^|en).
echo Imposta KILLZONE_ROOT alla cartella che contiene PC-Extended\, oppure metti l'exe nella game root.
echo Opzionale: KILLZONE_ISO, KILLZONE_LOCALES.
endlocal
