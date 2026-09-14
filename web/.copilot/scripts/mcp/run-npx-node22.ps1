$ErrorActionPreference = 'Stop'

. (Join-Path $PSScriptRoot 'resolve-mcp-node.ps1')

$nodeDir = Resolve-McpNodeDir
if (-not $nodeDir) {
  [Console]::Error.WriteLine('ERS MCP npx: need Node >= 20. Set ERS_MCP_NODE_DIR or install via nvm (v22+).')
  exit 1
}

$env:PATH = "$nodeDir;$env:PATH"
$npx = Join-Path $nodeDir 'npx.cmd'
if ($args.Count -eq 0) {
  [Console]::Error.WriteLine('ERS MCP npx: no arguments (expected e.g. -y @upstash/context7-mcp).')
  exit 1
}

& $npx @args
exit $LASTEXITCODE
