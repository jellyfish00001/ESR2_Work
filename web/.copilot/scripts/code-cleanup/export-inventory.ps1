# =============================================================================
# export-inventory.ps1 — 合併盤點、產出 CSV 與 baseline JSON
# 執行（web/ 根）：powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/export-inventory.ps1
# =============================================================================
$ErrorActionPreference = 'Stop'
$ScriptDir = $PSScriptRoot

& (Join-Path $ScriptDir 'find-commented-blocks.ps1')
& (Join-Path $ScriptDir 'git-age-for-lines.ps1')

$WebRoot = Resolve-Path (Join-Path $ScriptDir '..\..\..')
$OutDir = Join-Path $WebRoot '.copilot\temp\code-cleanup'
$AgedPath = Join-Path $OutDir 'commented-blocks-aged.json'
$aged = Get-Content $AgedPath -Raw | ConvertFrom-Json
if ($aged -isnot [array]) { $aged = @($aged) }

# Risk classification
function Get-RiskLevel($item) {
    $f = $item.file
    if ($f -match 'ApprovalFlow|PaymentDomain|InvoiceDomain|CashCarry|AccountDomain') { return 'L3' }
    if ($item.lineCount -ge 5 -or $f -match 'Controller\.cs|Service\.cs|DomainService') { return 'L2' }
    return 'L1'
}

$inventory = foreach ($a in $aged) {
    $risk = Get-RiskLevel $a
    [PSCustomObject]@{
        id             = $a.id
        file           = $a.file
        startLine      = $a.startLine
        endLine        = $a.endLine
        lineCount      = $a.lineCount
        commentedSince = $a.commentedSince
        eligible       = $a.eligible
        status         = $a.status
        kind           = if ($a.kind) { $a.kind } else { 'code' }
        risk           = $risk
        sample         = $a.sample
    }
}

$csvPath = Join-Path $OutDir 'cleanup-inventory.csv'
$inventory | Export-Csv -Path $csvPath -NoTypeInformation -Encoding UTF8

$baselinePath = Join-Path $OutDir 'commented-code-baseline.json'
$manifestBaseline = Join-Path $WebRoot '.copilot\manifests\commented-code-baseline.json'
$summary = [ordered]@{
    generatedAt    = (Get-Date).ToString('yyyy-MM-ddTHH:mm:ss')
    cutoffDate     = '2026-03-02'
    totalBlocks    = $inventory.Count
    eligibleBlocks = ($inventory | Where-Object { $_.eligible }).Count
    byKind         = @{
        code = ($inventory | Where-Object { $_.kind -eq 'code' }).Count
        doc  = ($inventory | Where-Object { $_.kind -eq 'doc' }).Count
    }
    byRisk         = @{
        L1 = ($inventory | Where-Object { $_.risk -eq 'L1' -and $_.eligible }).Count
        L2 = ($inventory | Where-Object { $_.risk -eq 'L2' -and $_.eligible }).Count
        L3 = ($inventory | Where-Object { $_.risk -eq 'L3' -and $_.eligible }).Count
    }
    items          = @($inventory | Select-Object -First 500)
}
($summary | ConvertTo-Json -Depth 6) | Set-Content -Path $baselinePath -Encoding UTF8
Copy-Item -Path $baselinePath -Destination $manifestBaseline -Force

$summaryMd = @"
# Cleanup inventory summary

Generated: $($summary.generatedAt)

| Metric | Count |
|--------|-------|
| Total blocks | $($summary.totalBlocks) |
| Eligible (<= 2026-03-02) | $($summary.eligibleBlocks) |
| L1 eligible | $($summary.byRisk.L1) |
| L2 eligible | $($summary.byRisk.L2) |
| L3 eligible | $($summary.byRisk.L3) |

Full CSV: cleanup-inventory.csv
"@
Set-Content -Path (Join-Path $OutDir 'cleanup-inventory-summary.md') -Value $summaryMd -Encoding UTF8

Write-Host "Inventory: $csvPath"
Write-Host "Baseline: $manifestBaseline"
