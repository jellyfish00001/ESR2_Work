# =============================================================================
# 腳本：run-db-readonly.ps1（後端 DB 唯讀 MCP 啟動）
# -----------------------------------------------------------------------------
# 用途：
#   由 mcp.json 的 ers-db-readonly 呼叫；啟動唯讀 PostgreSQL MCP（僅 SELECT）
#   供 Agent 核對 rno／狀態／入帳等；預設先 QAS，查無再切 PRD 並重啟 MCP
# 連線來源（優先序）：
#   1) 環境變數 ERS_DB_READONLY=postgresql://...（勿寫入 repo）
#   2) 否則讀 api/src/ERS.Host/appsettings.json 內註解的 *_read Default
#      目標庫：ERS_DB_READONLY_TARGET=qas|prd|dev（預設 qas）
#      qas/prd：註解 *_read；dev：註解 erswwdev Default（無獨立 *_read 時）
# 選用環境變數：
#   ERS_DB_SSLMODE=no-verify|require|verify-ca|verify-full|disable（預設 no-verify）
#   ERS_MCP_NODE_DIR 或 nvm v20+（本腳本內含 Node 解析）
# 注意：禁止將密碼／連線字串寫進 verify-log；通常勿手動跑
# 細節：guides/db-readonly.md、guides/environment-parameters.md
# =============================================================================
$ErrorActionPreference = 'Stop'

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

function Get-DbSslQuery {
  $mode = if ($env:ERS_DB_SSLMODE) { $env:ERS_DB_SSLMODE.Trim().ToLowerInvariant() } else { 'no-verify' }
  switch ($mode) {
    'no-verify' { return @{ Mode = $mode; Query = 'sslmode=no-verify' } }
    'require' { return @{ Mode = $mode; Query = 'sslmode=require&uselibpqcompat=true' } }
    'verify-ca' { return @{ Mode = $mode; Query = 'sslmode=verify-ca' } }
    'verify-full' { return @{ Mode = $mode; Query = 'sslmode=verify-full' } }
    'disable' { return @{ Mode = $mode; Query = 'sslmode=disable' } }
    default {
      throw "ERS_DB_SSLMODE must be no-verify|require|verify-ca|verify-full|disable (got: $mode)"
    }
  }
}

function ConvertTo-PostgresUrl([string]$NpgsqlStyle, [string]$SslQuery) {
  $parts = @{}
  foreach ($segment in ($NpgsqlStyle -split ';')) {
    if ([string]::IsNullOrWhiteSpace($segment)) { continue }
    $kv = $segment -split '=', 2
    if ($kv.Count -ne 2) { continue }
    $parts[$kv[0].Trim().ToLowerInvariant()] = $kv[1].Trim()
  }
  $hostName = $parts['host']
  $port = $parts['port']
  $database = $parts['database']
  $userId = $parts['user id']
  $password = $parts['password']
  if (-not $hostName -or -not $port -or -not $database -or -not $userId -or -not $password) {
    throw 'Incomplete Npgsql-style connection string (need host, Port, database, user id, Password).'
  }
  $encUser = [Uri]::EscapeDataString($userId)
  $encPass = [Uri]::EscapeDataString($password)
  # Corporate Postgres often requires TLS; mcp-postgres honors sslmode on the URL.
  return "postgresql://${encUser}:${encPass}@${hostName}:${port}/${database}?${SslQuery}"
}

function Ensure-PostgresSslMode([string]$Url, [string]$SslQuery) {
  if ($Url -match '(?i)([?&])sslmode=') {
    return $Url
  }
  if ($Url -match '\?') {
    return "${Url}&${SslQuery}"
  }
  return "${Url}?${SslQuery}"
}

function Get-AppsettingsReadOnlyUrl([string]$SslQuery) {
  $webRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
  $appsettings = Join-Path $webRoot 'api\src\ERS.Host\appsettings.json'
  if (-not (Test-Path $appsettings)) {
    throw "Host appsettings not found: $appsettings"
  }
  $target = if ($env:ERS_DB_READONLY_TARGET) { $env:ERS_DB_READONLY_TARGET.Trim().ToLowerInvariant() } else { 'qas' }
  if ($target -ne 'qas' -and $target -ne 'prd' -and $target -ne 'dev') {
    throw "ERS_DB_READONLY_TARGET must be qas, prd, or dev (got: $target)"
  }

  $lines = Get-Content -LiteralPath $appsettings
  $matchLine = $null

  if ($target -eq 'dev') {
    # Dev 無 *_read 帳號；取 erswwdev Default（啟用中或註解皆可，MCP 仍唯讀 SELECT）
    foreach ($line in $lines) {
      if ($line -match '^\s*(//\s*)?"Default"\s*:\s*"(host=[^"]*erswwdev[^"]*)"') {
        $matchLine = $Matches[2]
        break
      }
    }
    if (-not $matchLine) {
      throw 'No erswwdev Default connection (active or commented) for target=dev in Host appsettings.'
    }
    [Console]::Error.WriteLine('ERS DB MCP: target=dev (erswwdev Default; MCP still SELECT-only)')
  }
  else {
    $userSuffix = if ($target -eq 'prd') { 'prd_read' } else { 'qas_read' }
    foreach ($line in $lines) {
      if ($line -match '^\s*//\s*"Default"\s*:\s*"(host=[^"]+_read[^"]*)"') {
        $conn = $Matches[1]
        if ($conn -match [regex]::Escape($userSuffix)) {
          $matchLine = $conn
          break
        }
      }
    }
    if (-not $matchLine) {
      throw "No commented Default *_read connection for target=$target in Host appsettings."
    }
  }

  return (ConvertTo-PostgresUrl $matchLine $SslQuery)
}

$ssl = Get-DbSslQuery
[Console]::Error.WriteLine("ERS DB MCP: SSL mode=$($ssl.Mode)")

if ($env:ERS_DB_READONLY) {
  $env:DATABASE_URL = Ensure-PostgresSslMode $env:ERS_DB_READONLY $ssl.Query
}
else {
  try {
    $env:DATABASE_URL = Get-AppsettingsReadOnlyUrl $ssl.Query
  }
  catch {
    [Console]::Error.WriteLine("ERS DB MCP: set env ERS_DB_READONLY to a postgresql:// URL (read-only role), or keep commented *_read lines in Host appsettings. $_")
    [Console]::Error.WriteLine('See .copilot/guides/db-readonly.md')
    exit 1
  }
}

$nodeDir = Resolve-McpNodeDir
if (-not $nodeDir) {
  [Console]::Error.WriteLine('ERS DB MCP: need Node >= 20. Set ERS_MCP_NODE_DIR or install via nvm (v22+).')
  exit 1
}

$env:PATH = "$nodeDir;$env:PATH"
Set-Location $PSScriptRoot
& (Join-Path $nodeDir 'npx.cmd') -y @fauzitech/mcp-postgres
exit $LASTEXITCODE
