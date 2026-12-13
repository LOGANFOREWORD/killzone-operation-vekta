@echo off
setlocal
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist "%CSC%" (
  echo csc.exe non trovato. Installa .NET Framework 4.x Developer Pack / Windows SDK.
  exit /b 1
)

set OUT=%~dp0Killzone1-Remastered.exe
if not "%~1"=="" set OUT=%~1

"%CSC%" /nologo /optimize+ /target:winexe ^
  /reference:System.Windows.Forms.dll /reference:System.Drawing.dll ^
  /out:"%OUT%" "%~dp0Killzone1Remastered.cs"
if errorlevel 1 exit /b 1

echo Built: %OUT%
echo Copia locales\ accanto all'exe (o imposta KILLZONE_LAUNCHER_LANG=it^|en).
echo Imposta KILLZONE_ROOT alla cartella che contiene PC-Extended\, oppure metti l'exe nella game root.
endlocal
