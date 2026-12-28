@echo off
setlocal
cd /d "%~dp0"
set "fx=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
if not exist dist mkdir dist
"%fx%\csc.exe" /nologo /target:winexe /optimize+ /lib:"%fx%\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll /win32icon:assets\DNSChanger.ico /resource:assets\icon.png,icon.png /out:DNSChanger.exe App.cs Version.cs || exit /b 1
copy /y DNSChanger.exe dist\DNSChanger.exe >nul || exit /b 1
"%fx%\csc.exe" /nologo /target:winexe /optimize+ /r:Microsoft.CSharp.dll,System.Drawing.dll,System.Windows.Forms.dll /resource:DNSChanger.exe,DNSChanger.exe /win32icon:assets\DNSChanger.ico /out:dist\Setup.exe Setup.cs Version.cs || exit /b 1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File package.ps1
exit /b %errorlevel%
