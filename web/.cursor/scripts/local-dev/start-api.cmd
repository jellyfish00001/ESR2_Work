@echo off
REM Cursor 終端請跑：.\.cursor\scripts\local-dev\start-api.ps1
title ERS API :5000
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0start-api.ps1" %*
