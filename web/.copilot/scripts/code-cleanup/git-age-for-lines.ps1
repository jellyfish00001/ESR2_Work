# =============================================================================
# git-age-for-lines.ps1 — 對候選區塊計算 git 日期（檔案級 fallback）
# =============================================================================
$ErrorActionPreference = 'Stop'
$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
$GitRoot = Resolve-Path (Join-Path $WebRoot '..')
$OutDir = Join-Path $WebRoot '.copilot\temp\code-cleanup'
$CutoffDate = [DateTime]'2026-03-02'
$RawPath = Join-Path $OutDir 'commented-blocks-raw.json'
if (-not (Test-Path $RawPath)) { Write-Error "Run find-commented-blocks.ps1 first" }

$raw = Get-Content $RawPath -Raw | ConvertFrom-Json
$blocks = @($raw)
$fileDateCache = @{}

function Get-FileLastChangeDate([string]$RelFile) {
    $key = $RelFile -replace '\\', '/'
    if ($fileDateCache.ContainsKey($key)) { return $fileDateCache[$key] }
    $gitPath = "web/$key"
    $prevEap = $ErrorActionPreference
    $ErrorActionPreference = 'SilentlyContinue'
    $ci = git -C $GitRoot log -1 --format=%ci -- $gitPath 2>$null
    $ErrorActionPreference = $prevEap
    $dt = $null
    if ($ci -and $ci -match '^\d{4}-\d{2}-\d{2}') {
        $dt = [DateTime]::Parse($ci.Substring(0, 19))
    }
    $fileDateCache[$key] = $dt
    return $dt
}

$aged = @()
foreach ($item in $blocks) {
    $relFile = [string]$item.file
    $date = Get-FileLastChangeDate $relFile
    $eligible = $false
    $status = 'manual-review'
    if ($date) {
        if ($date -le $CutoffDate) { $eligible = $true; $status = 'eligible' }
        else { $status = 'hold-recent' }
    }
    $aged += [ordered]@{
        id             = "CC-$($relFile -replace '[^a-zA-Z0-9]', '-')-$($item.startLine)"
        file           = $relFile
        startLine      = [int]$item.startLine
        endLine        = [int]$item.endLine
        lineCount      = [int]$item.lineCount
        commentedSince = if ($date) { $date.ToString('yyyy-MM-dd') } else { $null }
        eligible       = $eligible
        status         = $status
        kind           = if ($item.kind) { [string]$item.kind } else { 'code' }
        sample         = [string]$item.sample
    }
}

$agedPath = Join-Path $OutDir 'commented-blocks-aged.json'
$aged | ConvertTo-Json -Depth 5 | Set-Content -Path $agedPath -Encoding UTF8
Write-Host "Aged $($aged.Count) blocks, eligible: $(($aged | Where-Object { $_.eligible }).Count) -> $agedPath"
