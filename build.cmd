@echo off
setlocal

set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe

if not exist "%CSC%" (
  echo Could not find csc.exe at "%CSC%".
  exit /b 1
)

"%CSC%" /nologo /target:winexe /platform:x64 ^
  /out:SoundServiceRestarter\RestartSoundServices.exe ^
  /win32manifest:SoundServiceRestarter\app.manifest ^
  /reference:System.dll ^
  /reference:System.Drawing.dll ^
  /reference:System.Windows.Forms.dll ^
  /reference:System.ServiceProcess.dll ^
  SoundServiceRestarter\Program.cs

if errorlevel 1 exit /b %errorlevel%

echo Built SoundServiceRestarter\RestartSoundServices.exe
