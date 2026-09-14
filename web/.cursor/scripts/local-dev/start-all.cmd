@echo off
REM Cursor 終端請跑：.\.cursor\scripts\local-dev\start-all.ps1
REM 不要把本檔內容貼到 PowerShell（%~dp0 只在 cmd 有效）
title ERS start-all
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0start-all.ps1" %*
