# =============================================================================
# 腳本：start-all.ps1（同時啟動本機前端與後端）
# -----------------------------------------------------------------------------
# 用途：各開一個新 PowerShell 視窗跑 start-api / start-ui，方便同時看兩邊 log
# 位址：UI http://localhost:4200　API http://localhost:5000
# 執行（在 web 目錄）：
#   powershell -ExecutionPolicy Bypass -File .\.copilot\scripts\local-dev\start-all.ps1
#   powershell -ExecutionPolicy Bypass -File .\.copilot\scripts\local-dev\start-all.ps1 -Keep
# 防呆：
#   - 預設會停掉本專案既有行程再重啟
#   - 加 -Keep：已在跑則沿用，不開新視窗
#   - 埠被其他程式佔用：拒絕啟動，不誤殺
# =============================================================================
[CmdletBinding()]
param(
    [switch]$Keep
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '_local-dev.ps1')
Initialize-LocalDevConsole -Title 'ERS start-all'

Write-Step '=== 啟動本機前後端 ==='

$apiScript = Join-Path $PSScriptRoot 'start-api.ps1'
$uiScript = Join-Path $PSScriptRoot 'start-ui.ps1'
$needApi = $true
$needUi = $true

if ($Keep) {
    $apiPids = @(Get-ListeningPids -Port $script:ApiPort)
    if ($apiPids.Count -gt 0) {
        Write-Step "後端埠 $script:ApiPort 已在聽：" 'Yellow'
        [void](Show-PortStatus -Port $script:ApiPort -HealthUrl $script:ApiHealthUrl)
        if (Test-AllOurs -ProcessIds $apiPids -IsOurs ${function:Test-IsErsApiProcess}) {
            Write-Step "沿用既有後端：$script:ApiUrl" 'Green'
            $needApi = $false
        } else {
            throw "埠 $script:ApiPort 被其他程式佔用，請處理後再啟動"
        }
    }
    $uiPids = @(Get-ListeningPids -Port $script:UiPort)
    if ($uiPids.Count -gt 0) {
        Write-Step "前端埠 $script:UiPort 已在聽：" 'Yellow'
        [void](Show-PortStatus -Port $script:UiPort -HealthUrl $script:UiHealthUrl)
        if (Test-AllOurs -ProcessIds $uiPids -IsOurs ${function:Test-IsErsUiProcess}) {
            Write-Step "沿用既有前端：$script:UiUrl" 'Green'
            $needUi = $false
        } else {
            throw "埠 $script:UiPort 被其他程式佔用，請處理後再啟動"
        }
    }
}

if ($needApi) {
    Write-Step '開啟新視窗：後端' 'Cyan'
    Start-InNewConsole -ScriptFile $apiScript -Keep:$Keep
}
if ($needUi) {
    Write-Step '開啟新視窗：前端' 'Cyan'
    Start-InNewConsole -ScriptFile $uiScript -Keep:$Keep
}

if (-not $needApi -and -not $needUi) {
    Write-Step '前後端都已在跑，沿用既有行程（-Keep）' 'Green'
    Write-Step "UI  $script:UiUrl"
    Write-Step "API $script:ApiUrl"
    exit 0
}

Write-Step '已交給獨立視窗執行；請從工作列／終端清單切過去看編譯 log' 'Green'
Write-Step "UI  $script:UiUrl"
Write-Step "API $script:ApiUrl"
