# =============================================================================
# 腳本：run-npx-node22.ps1（以 Node ≥ 20 執行 npx）
# -----------------------------------------------------------------------------
# 用途：
#   先解析 Node ≥ 20 路徑，再以該環境的 npx.cmd 執行剩餘參數
#   供 mcp.json 中需 npx 的 MCP（例如 context7）使用，不依賴公司 PATH 的舊 Node
# 執行（範例，一般由 MCP 代呼）：
#   powershell -File run-npx-node22.ps1 -y @upstash/context7-mcp
# 參數：
#   本腳本後方的所有 args 原樣轉給 npx
# 依賴：resolve-mcp-node.ps1；ERS_MCP_NODE_DIR 或 nvm v20+
# =============================================================================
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
