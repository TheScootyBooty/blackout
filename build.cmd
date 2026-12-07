@echo off
rem Builds Blackout.exe with the C# compiler that ships with Windows (.NET Framework 4).
rem When the CI environment variable is set (GitHub Actions sets it), the script doesn't pause.
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
"%CSC%" /nologo /target:winexe /optimize /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:Blackout.exe Blackout.cs
if errorlevel 1 (
  echo Build failed.
  if not defined CI pause
  exit /b 1
)
echo Built Blackout.exe
if not defined CI pause
exit /b 0
