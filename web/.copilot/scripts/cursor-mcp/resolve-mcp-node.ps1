# =============================================================================
# 腳本：resolve-mcp-node.ps1（共用：解析 Node ≥ 20 目錄）
# -----------------------------------------------------------------------------
# 用途：
#   提供函式 Resolve-McpNodeDir，供其他 MCP wrapper dot-source 後使用
#   不單獨作為入口執行（被 run-playwright / run-angular / run-npx 引用）
# 解析順序：
#   1) 環境變數 ERS_MCP_NODE_DIR（目錄內須有 node.exe）
#   2) 否則在 NVM_HOME 下找最新符合 v20+ 的安裝目錄
# 回傳：Node 安裝目錄完整路徑；找不到則 $null
# 相關：scripts/cursor-mcp/README.md、guides/environment-parameters.md
# =============================================================================
function Resolve-McpNodeDir {
  if ($env:ERS_MCP_NODE_DIR -and (Test-Path (Join-Path $env:ERS_MCP_NODE_DIR 'node.exe'))) {
    return $env:ERS_MCP_NODE_DIR
  }
  if ($env:NVM_HOME) {
    $found = Get-ChildItem $env:NVM_HOME -Directory -ErrorAction SilentlyContinue |
      Where-Object { $_.Name -match '^v(2[0-9]|[3-9]\d)' } |
      Sort-Object {
        if ($_.Name -match '^v(\d+)\.(\d+)\.(\d+)$') {
          [version]"$($Matches[1]).$($Matches[2]).$($Matches[3])"
        }
        else {
          [version]'0.0.0'
        }
      } -Descending |
      Select-Object -First 1
    if ($found -and (Test-Path (Join-Path $found.FullName 'node.exe'))) {
      return $found.FullName
    }
  }
  return $null
}
