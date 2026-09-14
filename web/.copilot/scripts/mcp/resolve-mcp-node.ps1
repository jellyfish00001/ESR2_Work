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
