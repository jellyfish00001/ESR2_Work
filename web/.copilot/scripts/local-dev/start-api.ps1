# =============================================================================
# 腳本：start-api.ps1（啟動本機後端 ERS.Host）
# -----------------------------------------------------------------------------
# 用途：在目前終端啟動 API，log 會直接出現在這個視窗
# 位址：http://localhost:5000（Swagger：/swagger）
# 執行（在 web 目錄）：
#   powershell -ExecutionPolicy Bypass -File .\.copilot\scripts\local-dev\start-api.ps1
#   powershell -ExecutionPolicy Bypass -File .\.copilot\scripts\local-dev\start-api.ps1 -Keep
# 防呆：
#   - 路徑以本腳本位置計算，不依賴目前目錄
#   - 預設會停掉本專案既有 ERS.Host 再重啟（會重新編譯）
#   - 加 -Keep：已在跑則沿用，不重啟
#   - 埠被其他程式佔用：拒絕啟動，不誤殺
# =============================================================================
[CmdletBinding()]
param(
    [switch]$Keep
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '_local-dev.ps1')
Initialize-LocalDevConsole -Title 'ERS API :5000'

Write-Step '=== 啟動後端 ERS.Host ==='
Write-Step "目錄：$script:ApiHostDir"

$csproj = Join-Path $script:ApiHostDir 'ERS.Host.csproj'
$launch = Join-Path $script:ApiHostDir 'Properties\launchSettings.json'
if (-not (Test-Path $csproj)) {
    throw "找不到 $csproj"
}
if (-not (Test-Path $launch)) {
    throw "找不到 $launch"
}
Assert-Command -Name 'dotnet'

$pids = @(Get-ListeningPids -Port $script:ApiPort)
if ($pids.Count -gt 0) {
    Write-Step "埠 $script:ApiPort 已被佔用：" 'Yellow'
    [void](Show-PortStatus -Port $script:ApiPort -HealthUrl $script:ApiHealthUrl)
    $ours = Test-AllOurs -ProcessIds $pids -IsOurs ${function:Test-IsErsApiProcess}
    if (-not $ours) {
        throw "埠 $script:ApiPort 被其他程式佔用，拒絕啟動以免誤殺"
    }
    if ($Keep) {
        Write-Step "後端已在跑，沿用：$script:ApiUrl" 'Green'
        exit 0
    }
    Write-Step '正在停止既有後端後重啟...' 'Yellow'
    Stop-OursOnPort -Port $script:ApiPort -IsOurs ${function:Test-IsErsApiProcess}
}

Set-Location $script:ApiHostDir
Write-Step "編譯並啟動 → $script:ApiUrl （Swagger $script:ApiHealthUrl）" 'Green'
Write-Step '請保持此視窗開啟；Ctrl+C 可停止'
dotnet run --launch-profile ERS.Host
exit $LASTEXITCODE
