@echo off
REM Cursor 終端請跑：.\.cursor\scripts\local-dev\start-ui.ps1
title ERS UI :4200
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0start-ui.ps1" %*
