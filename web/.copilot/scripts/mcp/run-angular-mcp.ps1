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
$pin = '@angular/cli@20.3.25'
$env:NG_DISABLE_VERSION_CHECK = '1'
[Console]::Error.WriteLine("ERS Angular MCP: local CLI lacks mcp; npx $pin + NG_DISABLE_VERSION_CHECK (Node $nodeDir)")
& $npx -y $pin @mcpArgs
exit $LASTEXITCODE
