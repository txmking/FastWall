@echo off
setlocal
cd /d "%~dp0"
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" (
    echo Error: .NET Framework 4.x compiler not found.
    pause
    exit /b 1
)
set ICON_OPT=
if exist "FastWall.ico" set ICON_OPT=/win32icon:FastWall.ico
"%CSC%" /nologo /target:winexe /optimize /codepage:65001 %ICON_OPT% /r:System.dll /r:System.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:FastWall.exe FastWall.cs
if errorlevel 1 (
    echo Build failed.
    pause
    exit /b 1
)
echo Build succeeded: FastWall.exe
