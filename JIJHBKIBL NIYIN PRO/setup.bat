@echo off
title Building NitinePro (.NET 3.5)
color 0A

set CSC="C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe"

echo ==========================================
echo [1/3] Compiling EgineNitineStop.dll ...
echo ==========================================
%CSC% /target:library /out:EgineNitineStop.dll /reference:System.dll,System.Xml.dll,System.ServiceProcess.dll,System.Drawing.dll,System.Windows.Forms.dll EgineNitineStop.cs
if errorlevel 1 goto ERROR

echo.
echo ==========================================
echo [2/3] Compiling NitineEngine.dll ...
echo ==========================================
%CSC% /target:library /out:NitineEngine.dll /reference:System.dll,System.Xml.dll,System.ServiceProcess.dll,System.Management.dll,EgineNitineStop.dll NitineEngine.cs NitineDiskOptimizer.cs
if errorlevel 1 goto ERROR

echo.
echo ==========================================
echo [3/3] Compiling NitinePro.exe ...
echo ==========================================
%CSC% /target:winexe /out:NitinePro.exe /reference:System.dll,System.Windows.Forms.dll,System.Drawing.dll,System.Xml.dll,System.ServiceProcess.dll,NitineEngine.dll,EgineNitineStop.dll NitineUI.cs AssemblyInfo.cs
if errorlevel 1 goto ERROR

echo.
echo ==========================================
echo [SUCCESS] Build completed without errors!
echo ==========================================
pause
exit /b 0

:ERROR
color 0C
echo.
echo ==========================================
echo [FAILED] Compilation error occurred!
echo ==========================================
pause
exit /b 1
