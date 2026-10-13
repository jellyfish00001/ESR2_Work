# =============================================================================
# apply-eligible-removals.ps1 — 移除 inventory 中 eligible 的註解程式區塊
# 執行（web/ 根）：powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/apply-eligible-removals.ps1 [-IncludeGodFiles]
# =============================================================================
param([switch]$IncludeGodFiles)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'comment-cleanup-common.ps1')
$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
$OutDir = Join-Path $WebRoot '.copilot\temp\code-cleanup'
$AgedPath = Join-Path $OutDir 'commented-blocks-aged.json'
$raw = Get-Content $AgedPath -Raw | ConvertFrom-Json
$blocks = @($raw | Where-Object { $_.eligible -eq $true })

if (-not $IncludeGodFiles) {
    $godManifest = Get-Content (Join-Path $WebRoot '.copilot\manifests\god-files.json') -Raw | ConvertFrom-Json
    $godPaths = @($godManifest.files | ForEach-Object { $_.path -replace '\\', '/' })
    $blocks = @($blocks | Where-Object { $godPaths -notcontains ($_.file -replace '\\', '/') })
}

$byFile = @{}
foreach ($b in $blocks) {
    $f = $b.file -replace '\\', '/'
    if (-not $byFile.ContainsKey($f)) { $byFile[$f] = @() }
    $byFile[$f] += $b
}

$removedCount = 0
$filesChanged = @()

foreach ($rel in $byFile.Keys) {
    $fullPath = Join-Path $WebRoot ($rel -replace '/', '\')
    if (-not (Test-Path $fullPath)) { Write-Warning "Missing: $rel"; continue }
    $lines, $encoding, $usesCrLf = Read-SourceLines $fullPath
    $fileBlocks = @($byFile[$rel] | Sort-Object { [int]$_.startLine } -Descending)
    foreach ($blk in $fileBlocks) {
        $start = [int]$blk.startLine - 1
        $end = [int]$blk.endLine - 1
        if ($start -lt 0 -or $end -ge $lines.Count) { continue }
        $removedCount += ($end - $start + 1)
        $lines = @($lines[0..($start - 1)] + $lines[($end + 1)..($lines.Count - 1)])
    }
    $normalized = New-Object System.Collections.Generic.List[string]
    $prevBlank = $false
    foreach ($ln in $lines) {
        $isBlank = [string]::IsNullOrWhiteSpace($ln)
        if ($isBlank -and $prevBlank) { continue }
        $normalized.Add($ln)
        $prevBlank = $isBlank
    }
    Write-SourceLines $fullPath $normalized.ToArray() $encoding $usesCrLf
    $filesChanged += $rel
}

Write-Host "Removed $removedCount lines from $($filesChanged.Count) files"
$filesChanged | ForEach-Object { Write-Host "  $_" }
