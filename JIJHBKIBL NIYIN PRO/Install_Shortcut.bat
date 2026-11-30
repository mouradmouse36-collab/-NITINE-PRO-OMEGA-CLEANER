@echo off
title Installing NitinePro v16 Desktop Shortcut
set TARGET=%~dp0NitineHub.exe
set SHORTCUT=%USERPROFILE%\Desktop\NitinePro Omega Suite v16.lnk
set VBS=%TEMP%\create_nitine_lnk.vbs

echo Set oWS = WScript.CreateObject("WScript.Shell") > "%VBS%"
echo Set oLink = oWS.CreateShortcut("%SHORTCUT%") >> "%VBS%"
echo oLink.TargetPath = "%TARGET%" >> "%VBS%"
echo oLink.WorkingDirectory = "%~dp0" >> "%VBS%"
echo oLink.Description = "NITINE PRO OMEGA SUITE v16 - Windows 7 Optimizer" >> "%VBS%"
echo oLink.Save >> "%VBS%"

cscript //nologo "%VBS%"
del "%VBS%"
echo [SUCCESS] Desktop shortcut created!
pause
