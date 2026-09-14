$ErrorActionPreference = 'Stop'

. (Join-Path $PSScriptRoot 'resolve-mcp-node.ps1')

$nodeDir = Resolve-McpNodeDir
if (-not $nodeDir) {
  [Console]::Error.WriteLine('ERS Playwright MCP: need Node >= 20. Set ERS_MCP_NODE_DIR or install via nvm (v22+).')
  exit 1
}

$env:PATH = "$nodeDir;$env:PATH"
$webRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..')).Path
$tempRoot = Join-Path $webRoot '.copilot\temp'

$baseUrl = if ($env:ERS_UI_BASE_URL) { $env:ERS_UI_BASE_URL } else { 'http://localhost:4200' }
$profileDir = if ($env:ERS_PLAYWRIGHT_PROFILE_DIR) { $env:ERS_PLAYWRIGHT_PROFILE_DIR } else { Join-Path $tempRoot 'pw-profile' }
$outputDir = if ($env:ERS_PLAYWRIGHT_OUTPUT_DIR) { $env:ERS_PLAYWRIGHT_OUTPUT_DIR } else { Join-Path $tempRoot 'screenshots' }
$browser = if ($env:ERS_PLAYWRIGHT_BROWSER) { $env:ERS_PLAYWRIGHT_BROWSER.Trim().ToLowerInvariant() } else { 'chrome' }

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

& (Join-Path $nodeDir 'npx.cmd') @playwrightArgs
exit $LASTEXITCODE
