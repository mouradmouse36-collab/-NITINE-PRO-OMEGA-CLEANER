@echo off
title Building NitinePro Omega Suite Modules (.NET 3.5)
color 0A

set CSC="C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe"

echo [1/7] Building EgineNitineStop.dll ...
%CSC% /target:library /out:EgineNitineStop.dll /reference:System.dll,System.Xml.dll,System.ServiceProcess.dll,System.Drawing.dll,System.Windows.Forms.dll EgineNitineStop.cs

echo [2/7] Building NitineWarnings.exe ...
%CSC% /target:winexe /out:NitineWarnings.exe /reference:System.dll,System.Windows.Forms.dll,System.Drawing.dll,System.Xml.dll,System.ServiceProcess.dll,EgineNitineStop.dll NitineWarningsUI.cs

echo [3/7] Building NitinePro_Modes.exe ...
%CSC% /target:winexe /out:NitinePro_Modes.exe /reference:System.dll,System.Drawing.dll,System.Windows.Forms.dll,System.ServiceProcess.dll NitineModesPlugin.cs

echo [4/7] Building NitineExtraTools.exe ...
%CSC% /target:winexe /out:NitineExtraTools.exe /reference:System.dll,System.Drawing.dll,System.Windows.Forms.dll NitineExtraTools.cs

echo [5/7] Building NitineSettings.exe ...
%CSC% /target:winexe /out:NitineSettings.exe /reference:System.dll,System.Drawing.dll,System.Windows.Forms.dll NitineSettings.cs

echo [6/7] Building NitineMonitor.exe ...
%CSC% /target:winexe /out:NitineMonitor.exe /reference:System.dll,System.Drawing.dll,System.Windows.Forms.dll,System.ServiceProcess.dll NitineMonitor.cs

echo [7/7] Building NitineProcessGuard.exe & NitineHub.exe ...
%CSC% /target:winexe /out:NitineProcessGuard.exe /reference:System.dll,System.Drawing.dll,System.Windows.Forms.dll NitineProcessGuard.cs
%CSC% /target:winexe /out:NitineHub.exe /reference:System.dll,System.Drawing.dll,System.Windows.Forms.dll NitineHub.cs

echo.
echo [SUCCESS] All 7 tools are ready! Run NitineHub.exe as Administrator.
pause
