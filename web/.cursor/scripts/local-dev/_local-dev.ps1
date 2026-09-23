# =============================================================================
# 腳本：_local-dev.ps1（本機前後端啟動共用函式）
# -----------------------------------------------------------------------------
# 用途：給 start-ui / start-api / start-all 引用，勿直接執行
# =============================================================================

$script:WebRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..')).Path
$script:ApiHostDir = Join-Path $script:WebRoot 'api\src\ERS.Host'
$script:UiDir = Join-Path $script:WebRoot 'ui'
$script:ApiPort = 5000
$script:UiPort = 4200
$script:ApiUrl = 'http://localhost:5000'
$script:UiUrl = 'http://localhost:4200'
$script:ApiHealthUrl = 'http://localhost:5000/swagger/index.html'
$script:UiHealthUrl = 'http://localhost:4200/'

function Write-Step {
    param([string]$Message, [string]$Color = 'Cyan')
    Write-Host $Message -ForegroundColor $Color
}

function Get-ListeningPids {
    param([int]$Port)
    $ids = @()
    $escaped = [regex]::Escape(":$Port")
    foreach ($line in (& netstat -ano)) {
        if ($line -notmatch 'LISTENING') {
            continue
        }
        if ($line -notmatch "$escaped\s") {
            continue
        }
        if ($line -match '\s(\d+)\s*$') {
            $processId = [int]$Matches[1]
            if ($processId -gt 0 -and $ids -notcontains $processId) {
                $ids += $processId
            }
        }
    }
    return @($ids)
}

function Get-ProcessMeta {
    param([int]$ProcessId)
    return Get-CimInstance Win32_Process -Filter "ProcessId=$ProcessId" -ErrorAction SilentlyContinue
}

function Get-ShortCommandLine {
    param($ProcessMeta)
    if (-not $ProcessMeta) {
        return ''
    }
    $cmd = [string]$ProcessMeta.CommandLine
    if ([string]::IsNullOrWhiteSpace($cmd)) {
        return $ProcessMeta.Name
    }
    if ($cmd.Length -gt 160) {
        return $cmd.Substring(0, 160) + '...'
    }
    return $cmd
}

function Test-IsErsApiProcess {
    param($ProcessMeta)
    if (-not $ProcessMeta) {
        return $false
    }
    $name = [string]$ProcessMeta.Name
    $cmd = [string]$ProcessMeta.CommandLine
    if ($name -like 'ERS.Host*') {
        return $true
    }
    if ($cmd -like '*ERS.Host*') {
        return $true
    }
    return $false
}

function Test-IsErsUiProcess {
    param($ProcessMeta)
    if (-not $ProcessMeta) {
        return $false
    }
    $cmd = [string]$ProcessMeta.CommandLine
    if ([string]::IsNullOrWhiteSpace($cmd)) {
        return $false
    }
    if ($cmd -like '*ng serve*') {
        return $true
    }
    if ($cmd -like '*@angular\cli*' -or $cmd -like '*@angular/cli*') {
        return $true
    }
    $uiMarker = Join-Path $script:WebRoot 'ui'
    if ($cmd -like "*$uiMarker*") {
        return $true
    }
    return $false
}

function Test-HttpOk {
    param([string]$Url)
    try {
        $response = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 4
        return [int]$response.StatusCode
    } catch {
        return $null
    }
}

function Show-PortStatus {
    param(
        [int]$Port,
        [string]$HealthUrl
    )
    $pids = @(Get-ListeningPids -Port $Port)
    if ($pids.Count -eq 0) {
        return @()
    }
    foreach ($processId in $pids) {
        $meta = Get-ProcessMeta -ProcessId $processId
        $name = if ($meta) { $meta.Name } else { '(unknown)' }
        Write-Step "  PID $processId  $name  $(Get-ShortCommandLine $meta)" 'Gray'
    }
    $code = Test-HttpOk -Url $HealthUrl
    if ($code) {
        Write-Step "  HTTP $HealthUrl => $code" 'Green'
    } else {
        Write-Step "  HTTP $HealthUrl 無回應（listen 中但服務可能未就緒或已卡住）" 'Yellow'
    }
    return $pids
}

function Test-AllOurs {
    param(
        [int[]]$ProcessIds,
        [scriptblock]$IsOurs
    )
    if (-not $ProcessIds -or $ProcessIds.Count -eq 0) {
        return $false
    }
    foreach ($processId in $ProcessIds) {
        $meta = Get-ProcessMeta -ProcessId $processId
        if (-not (& $IsOurs $meta)) {
            return $false
        }
    }
    return $true
}

function Stop-OursOnPort {
    param(
        [int]$Port,
        [scriptblock]$IsOurs
    )
    $allowedParent = @('dotnet', 'dotnet.exe', 'node', 'node.exe', 'powershell', 'powershell.exe', 'pwsh', 'pwsh.exe', 'cmd', 'cmd.exe')
    $pids = @(Get-ListeningPids -Port $Port)
    $stopIds = @()
    foreach ($processId in $pids) {
        $meta = Get-ProcessMeta -ProcessId $processId
        if (-not (& $IsOurs $meta)) {
            throw "埠 $Port 被非本專案程序佔用（PID $processId），已中止以免誤殺"
        }
        $stopIds += $processId
        if ($meta -and $meta.ParentProcessId -gt 8) {
            $parent = Get-ProcessMeta -ProcessId ([int]$meta.ParentProcessId)
            if ($parent -and $allowedParent -contains $parent.Name) {
                $stopIds += [int]$meta.ParentProcessId
            }
        }
    }
    $stopIds = $stopIds | Select-Object -Unique
    foreach ($id in $stopIds) {
        Write-Step "停止 PID $id" 'Yellow'
        Stop-Process -Id $id -Force -ErrorAction SilentlyContinue
    }
    $deadline = (Get-Date).AddSeconds(20)
    while ((Get-Date) -lt $deadline) {
        $left = @(Get-ListeningPids -Port $Port)
        if ($left.Count -eq 0) {
            Write-Step "埠 $Port 已釋放" 'Green'
            return
        }
        Start-Sleep -Milliseconds 400
    }
    throw "等待埠 $Port 釋放逾時，仍被 PID $((Get-ListeningPids -Port $Port) -join ',') 佔用"
}

function Assert-Command {
    param([string]$Name)
    if (-not (Get-Command $Name -ErrorAction SilentlyContinue)) {
        throw "找不到指令 '$Name'，請確認已安裝並在 PATH 中"
    }
}

function Start-InNewConsole {
    param(
        [string]$ScriptFile,
        [switch]$Keep
    )
    $psExe = Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
    $argList = @(
        '-NoExit',
        '-NoProfile',
        '-ExecutionPolicy', 'Bypass',
        '-File', $ScriptFile
    )
    if ($Keep) {
        $argList += '-Keep'
    }
    Start-Process -FilePath $psExe -ArgumentList $argList
}

function Initialize-LocalDevConsole {
    param([string]$Title)
    try {
        $Host.UI.RawUI.WindowTitle = $Title
    } catch {
    }
    try {
        chcp 65001 | Out-Null
        [Console]::OutputEncoding = [System.Text.UTF8Encoding]::new()
    } catch {
    }
}
