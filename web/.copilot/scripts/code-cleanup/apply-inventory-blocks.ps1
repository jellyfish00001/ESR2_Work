# apply-inventory-blocks.ps1 — 依 cleanup-inventory.csv 指定 risk 刪除註解區塊
param(
    [ValidateSet('L1', 'L2', 'L3', 'All')]
    [string]$Risk = 'L1',
    [ValidateSet('all', 'api', 'ui', 'src', 'test', 'full')]
    [string]$Scope = 'all',
    [ValidateSet('eligible', 'hold-recent', 'all')]
    [string]$Status = 'eligible',
    [ValidateSet('code', 'doc', 'all')]
    [string]$Kind = 'code',
    [switch]$WhatIf
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'comment-cleanup-common.ps1')

$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
$CsvPath = Join-Path $WebRoot '.copilot\temp\code-cleanup\cleanup-inventory.csv'
$allRows = @(Import-Csv $CsvPath)
if ($Status -eq 'eligible') {
    $blocks = @($allRows | Where-Object { $_.eligible -eq 'True' })
} elseif ($Status -eq 'hold-recent') {
    $blocks = @($allRows | Where-Object { $_.status -eq 'hold-recent' })
} else {
    $blocks = @($allRows | Where-Object { $_.eligible -eq 'True' -or $_.status -eq 'hold-recent' })
}
if ($Risk -ne 'All') {
    $blocks = @($blocks | Where-Object { $_.risk -eq $Risk })
}
if ($Kind -eq 'code') {
    $blocks = @($blocks | Where-Object { -not $_.kind -or $_.kind -eq 'code' })
} elseif ($Kind -eq 'doc') {
    $blocks = @($blocks | Where-Object { $_.kind -eq 'doc' })
}
if ($Scope -eq 'api') {
    $blocks = @($blocks | Where-Object { $_.file -like 'api/src/*' })
} elseif ($Scope -eq 'ui') {
    $blocks = @($blocks | Where-Object { $_.file -like 'ui/src/*' })
} elseif ($Scope -eq 'src') {
    $blocks = @($blocks | Where-Object { $_.file -like 'api/src/*' -or $_.file -like 'ui/src/*' })
} elseif ($Scope -eq 'test') {
    $blocks = @($blocks | Where-Object { $_.file -like 'api/test/*' })
} elseif ($Scope -eq 'full') {
    $blocks = @($blocks | Where-Object { $_.file -like 'api/*' -or $_.file -like 'ui/src/*' })
} elseif ($Scope -eq 'all') {
    $blocks = @($blocks | Where-Object { $_.file -like 'api/src/*' -or $_.file -like 'ui/src/*' })
}

if ($blocks.Count -eq 0) {
    Write-Host "No blocks (risk=$Risk status=$Status scope=$Scope kind=$Kind)"
    exit 0
}

$byFile = @{}
foreach ($b in $blocks) {
    $f = $b.file
    if (-not $byFile.ContainsKey($f)) { $byFile[$f] = @() }
    $byFile[$f] += $b
}

$removedTotal = 0
foreach ($rel in $byFile.Keys) {
    $fullPath = Join-Path $WebRoot ($rel -replace '/', '\')
    if (-not (Test-Path $fullPath)) {
        Write-Warning "Missing: $rel"
        continue
    }
    $lines, $encoding, $usesCrLf = Read-SourceLines $fullPath
    # 合併同檔重疊／相鄰區塊，避免同一連續註解被切碎刪除
    $rawBlocks = @($byFile[$rel] | Sort-Object { [int]$_.startLine })
    $merged = @()
    foreach ($blk in $rawBlocks) {
        $s = [int]$blk.startLine
        $e = [int]$blk.endLine
        if ($merged.Count -gt 0 -and $s -le ([int]$merged[-1].endLine + 1)) {
            if ($e -gt [int]$merged[-1].endLine) { $merged[-1].endLine = $e }
            if ([int]$blk.lineCount -gt [int]$merged[-1].lineCount) {
                $merged[-1].sample = $blk.sample
                $merged[-1].id = $blk.id
            }
        } else {
            $merged += [pscustomobject]@{
                id        = $blk.id
                startLine = $s
                endLine   = $e
                lineCount = $blk.lineCount
                kind      = $blk.kind
                sample    = $blk.sample
            }
        }
    }
    $fileBlocks = @($merged | Sort-Object { [int]$_.startLine } -Descending)
    foreach ($blk in $fileBlocks) {
        $expectedKind = if ($Kind -eq 'all') { 'all' } elseif ($blk.kind) { $blk.kind } else { 'code' }
        $start = [int]$blk.startLine - 1
        $end = [int]$blk.endLine - 1
        $locatedStart, $locatedEnd = Find-CommentBlockNearLine $lines $start $blk.sample $expectedKind
        if ($null -eq $locatedStart) {
            Write-Warning "Skip not found $($blk.id) $rel sample near $($blk.startLine)"
            continue
        }
        $start = $locatedStart
        $end = $locatedEnd
        if ($start -lt 0 -or $end -ge $lines.Count) {
            Write-Warning "Skip out of range $($blk.id) $rel $($blk.startLine)-$($blk.endLine)"
            continue
        }
        if (-not (Test-CommentBlockLinesMatch $lines $start $end $expectedKind)) {
            Write-Warning "Skip non-comment or kind mismatch $($blk.id) $rel lines $($start + 1)-$($end + 1)"
            continue
        }
        $count = $end - $start + 1
        $removedTotal += $count
        if ($WhatIf) {
            Write-Host "[WhatIf] $($blk.id): $rel lines $($start + 1)-$($end + 1) ($count)"
            continue
        }
        if ($start -eq 0) {
            $lines = @($lines[($end + 1)..($lines.Count - 1)])
        } elseif ($end -ge $lines.Count - 1) {
            $lines = @($lines[0..($start - 1)])
        } else {
            $lines = @($lines[0..($start - 1)] + $lines[($end + 1)..($lines.Count - 1)])
        }
    }
    if (-not $WhatIf) {
        Write-SourceLines $fullPath $lines $encoding $usesCrLf
        Write-Host "$rel : $($fileBlocks.Count) block(s)"
    }
}

Write-Host "Total: $removedTotal lines from $($byFile.Keys.Count) files (risk=$Risk status=$Status scope=$Scope kind=$Kind)"
