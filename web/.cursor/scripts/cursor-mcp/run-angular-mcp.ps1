# =============================================================================
# 腳本：run-angular-mcp.ps1（Angular CLI 文件 MCP 啟動）
# -----------------------------------------------------------------------------
# 用途：
#   由 mcp.json 的 angular-cli 呼叫；在 ui/ 目錄以 read-only 啟動 Angular CLI MCP，
#   供 Agent 查 Angular 實務／文件，不改本機專案
# 行為：
#   1) 若 ui/node_modules 已有含 mcp 的本地 @angular/cli → 用本地 ng.js
#   2) 否則 npx @angular/cli@20.3.25 mcp --read-only（釘版本，勿用浮點 @20）
#   工作目錄固定為 ui/（需能解析 angular.json）
# 相關：Node ≥ 20（resolve-mcp-node.ps1）；NG_DISABLE_VERSION_CHECK
# 通常勿手動跑；由 Cursor MCP 啟用
# =============================================================================
$ErrorActionPreference = 'Stop'

. (Join-Path $PSScriptRoot 'resolve-mcp-node.ps1')

$nodeDir = Resolve-McpNodeDir
if (-not $nodeDir) {
  [Console]::Error.WriteLine('ERS Angular MCP: need Node >= 20. Set ERS_MCP_NODE_DIR or install via nvm (v22+).')
  exit 1
}

$env:PATH = "$nodeDir;$env:PATH"
$nodeExe = Join-Path $nodeDir 'node.exe'
$webRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..')).Path
$uiRoot = Join-Path $webRoot 'ui'
$localNg = Join-Path $uiRoot 'node_modules\@angular\cli\bin\ng.js'
$localMcp = Join-Path $uiRoot 'node_modules\@angular\cli\src\commands\mcp'
$mcpArgs = @('mcp', '--read-only')

if (-not (Test-Path $uiRoot)) {
  [Console]::Error.WriteLine("ERS Angular MCP: ui folder not found at $uiRoot")
  exit 1
}

Set-Location $uiRoot

if ((Test-Path $localNg) -and (Test-Path $localMcp)) {
  [Console]::Error.WriteLine("ERS Angular MCP: local CLI ($localNg) with Node $nodeDir")
  & $nodeExe $localNg @mcpArgs
  exit $LASTEXITCODE
}

$npx = Join-Path $nodeDir 'npx.cmd'
# Pin patch: `@angular/cli@20` resolves to 20.0.5 which has no `mcp` subcommand.
# Force invoked CLI: without this, ng bootstraps ui/node_modules CLI (currently 19.x, no mcp).
$pin = '@angular/cli@20.3.25'
$env:NG_DISABLE_VERSION_CHECK = '1'
[Console]::Error.WriteLine("ERS Angular MCP: local CLI lacks mcp; npx $pin + NG_DISABLE_VERSION_CHECK (Node $nodeDir)")
& $npx -y $pin @mcpArgs
exit $LASTEXITCODE
