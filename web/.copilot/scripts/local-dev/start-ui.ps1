# =============================================================================
# 腳本：start-ui.ps1（啟動本機前端 Angular）
# -----------------------------------------------------------------------------
# 用途：在目前終端啟動 UI，log 會直接出現在這個視窗
# 位址：http://localhost:4200
# 執行（在 web 目錄）：
#   powershell -ExecutionPolicy Bypass -File .\.copilot\scripts\local-dev\start-ui.ps1
#   powershell -ExecutionPolicy Bypass -File .\.copilot\scripts\local-dev\start-ui.ps1 -Keep
# 防呆：
#   - 路徑以本腳本位置計算，不依賴目前目錄
#   - 缺 node_modules 時先 npm install
#   - 預設會停掉本專案既有 ng serve 再重啟
#   - 加 -Keep：已在跑則沿用，不重啟
#   - 埠被其他程式佔用：拒絕啟動，不誤殺
# =============================================================================
[CmdletBinding()]
param(
    [switch]$Keep
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '_local-dev.ps1')
Initialize-LocalDevConsole -Title 'ERS UI :4200'

Write-Step '=== 啟動前端 Angular ==='
Write-Step "目錄：$script:UiDir"

$pkg = Join-Path $script:UiDir 'package.json'
if (-not (Test-Path $pkg)) {
    throw "找不到 $pkg"
}
Assert-Command -Name 'node'
Assert-Command -Name 'npm'

$nodeModules = Join-Path $script:UiDir 'node_modules\@angular\cli'
if (-not (Test-Path $nodeModules)) {
    Write-Step '找不到 node_modules，開始 npm install（第一次會較久）' 'Yellow'
    Set-Location $script:UiDir
    npm install
    if ($LASTEXITCODE -ne 0) {
        throw 'npm install 失敗'
    }
}

$pids = @(Get-ListeningPids -Port $script:UiPort)
if ($pids.Count -gt 0) {
    Write-Step "埠 $script:UiPort 已被佔用：" 'Yellow'
    [void](Show-PortStatus -Port $script:UiPort -HealthUrl $script:UiHealthUrl)
    $ours = Test-AllOurs -ProcessIds $pids -IsOurs ${function:Test-IsErsUiProcess}
    if (-not $ours) {
        throw "埠 $script:UiPort 被其他程式佔用，拒絕啟動以免誤殺"
    }
    if ($Keep) {
        Write-Step "前端已在跑，沿用：$script:UiUrl" 'Green'
        exit 0
    }
    Write-Step '正在停止既有前端後重啟...' 'Yellow'
    Stop-OursOnPort -Port $script:UiPort -IsOurs ${function:Test-IsErsUiProcess}
}

Set-Location $script:UiDir
Write-Step "啟動 → $script:UiUrl" 'Green'
Write-Step '請保持此視窗開啟；Ctrl+C 可停止'
npm start
exit $LASTEXITCODE
