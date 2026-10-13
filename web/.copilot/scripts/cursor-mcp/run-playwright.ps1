# =============================================================================
# 腳本：run-playwright.ps1（前端畫面 MCP 啟動）
# -----------------------------------------------------------------------------
# 用途：
#   由 mcp.json 的 ers-playwright 呼叫；用 Node ≥ 20 啟動 Playwright MCP，
#   供 Agent 在「使用者同意後」操作本機 UI、截圖、snapshot
# 行為：
#   - 持久化 Chrome profile（不用 --isolated）：headed 登入一次後可 headless 重用
#   - 產物目錄：.copilot/temp/screenshots；profile：.copilot/temp/pw-profile
# 相關環境變數：
#   ERS_UI_BASE_URL（預設 http://localhost:4200）
#   ERS_PLAYWRIGHT_HEADED=1（有頭瀏覽器／首次 SSO）
#   ERS_PLAYWRIGHT_PROFILE_DIR、ERS_PLAYWRIGHT_OUTPUT_DIR、ERS_PLAYWRIGHT_BROWSER
#   ERS_MCP_NODE_DIR 或 nvm v20+（透過 resolve-mcp-node.ps1）
# 通常勿手動跑；Cursor MCP 會啟用。細節：guides/ui-verify.md
# =============================================================================
$ErrorActionPreference = 'Stop'

. (Join-Path $PSScriptRoot 'resolve-mcp-node.ps1')

$nodeDir = Resolve-McpNodeDir
if (-not $nodeDir) {
  [Console]::Error.WriteLine('ERS Playwright MCP: need Node >= 20. Set ERS_MCP_NODE_DIR or install via nvm (v22+).')
  exit 1
}

$env:PATH = "$nodeDir;$env:PATH"

# $PSScriptRoot = .../web/.copilot/scripts/cursor-mcp → web root is three levels up
$webRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..')).Path
$tempRoot = Join-Path $webRoot '.copilot\temp'

$baseUrl = if ($env:ERS_UI_BASE_URL) { $env:ERS_UI_BASE_URL } else { 'http://localhost:4200' }

$profileDir = if ($env:ERS_PLAYWRIGHT_PROFILE_DIR) {
  $env:ERS_PLAYWRIGHT_PROFILE_DIR
} else {
  Join-Path $tempRoot 'pw-profile'
}

$outputDir = if ($env:ERS_PLAYWRIGHT_OUTPUT_DIR) {
  $env:ERS_PLAYWRIGHT_OUTPUT_DIR
} else {
  Join-Path $tempRoot 'screenshots'
}

$browser = if ($env:ERS_PLAYWRIGHT_BROWSER) {
  $env:ERS_PLAYWRIGHT_BROWSER.Trim().ToLowerInvariant()
} else {
  'chrome'
}

$allowedBrowsers = @('chrome', 'msedge', 'chromium')
if ($allowedBrowsers -notcontains $browser) {
  [Console]::Error.WriteLine("ERS Playwright MCP: ERS_PLAYWRIGHT_BROWSER must be chrome|msedge|chromium (got '$browser').")
  exit 1
}

if (-not (Test-Path $profileDir)) {
  New-Item -ItemType Directory -Force -Path $profileDir | Out-Null
}
if (-not (Test-Path $outputDir)) {
  New-Item -ItemType Directory -Force -Path $outputDir | Out-Null
}

# Headless by default; set ERS_PLAYWRIGHT_HEADED=1 for SSO login / watch browser.
# Flags confirmed via: npx @playwright/mcp@latest --help
#   --browser, --user-data-dir, --output-dir, --headless, --isolated
$playwrightArgs = @(
  '-y', '@playwright/mcp@latest',
  '--browser', $browser,
  '--user-data-dir', $profileDir,
  '--output-dir', $outputDir
)
if ($env:ERS_PLAYWRIGHT_HEADED -ne '1') {
  $playwrightArgs += '--headless'
}

[Console]::Error.WriteLine("ERS Playwright MCP: base UI expected at $baseUrl (set ERS_UI_BASE_URL to override)")
[Console]::Error.WriteLine("ERS Playwright MCP: browser=$browser; profile=$profileDir; output=$outputDir")
if ($env:ERS_PLAYWRIGHT_HEADED -eq '1') {
  [Console]::Error.WriteLine('ERS Playwright MCP: headed mode — complete SSO login in the browser window if needed')
} else {
  [Console]::Error.WriteLine('ERS Playwright MCP: headless (set ERS_PLAYWRIGHT_HEADED=1 to show browser for first login)')
}

& (Join-Path $nodeDir 'npx.cmd') @playwrightArgs
exit $LASTEXITCODE
