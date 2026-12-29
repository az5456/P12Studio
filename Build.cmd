@rem SPDX-License-Identifier: GPL-3.0-only
@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /win32icon:P12Studio.ico /resource:Wordmark.png,Wordmark.png /resource:P12Studio.png,Printer.png /out:P12Studio.exe Editor.cs Radio.cs
