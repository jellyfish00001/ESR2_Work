<#
.SYNOPSIS
  Document Layer 入口（固定 UTF-8 主控台編碼後轉呼叫 doc.py）
.EXAMPLE
  powershell -ExecutionPolicy Bypass -File .copilot/scripts/document/doc.ps1 read .copilot/tasks/規格.docx
#>
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$OutputEncoding = [System.Text.Encoding]::UTF8
$env:PYTHONIOENCODING = 'utf-8'

$python = (Get-Command python -ErrorAction SilentlyContinue)
if (-not $python) { $python = (Get-Command py -ErrorAction SilentlyContinue) }
if (-not $python) {
  Write-Error '找不到 python；請安裝 Python 3.10+ 後執行 pip install -r .copilot/scripts/document/requirements.txt'
  exit 3
}

& $python.Source (Join-Path $PSScriptRoot 'doc.py') @args
exit $LASTEXITCODE
