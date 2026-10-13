# analyze-git-diff.ps1 — 分析 api/ui diff 刪除行性質
param(
    [string]$GitRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..\..')).Path,
    [string[]]$PathFilter = @('web/api', 'web/ui/src')
)

. (Join-Path $PSScriptRoot 'comment-cleanup-common.ps1')

$prev = Get-Location
Set-Location $GitRoot
# 含 staged 變更；僅 git diff 會漏掉已 stage 的 apply 結果
$diff = git diff HEAD -- $PathFilter
Set-Location $prev

$stats = [ordered]@{
    commentLines         = 0
    commentCodeLines     = 0
    commentDocLines      = 0
    attachedDocLines     = 0
    standaloneDocLines   = 0
    blankLines           = 0
    bomOnlyUsing         = 0
    activeCodeLines      = 0
    activeCodeSamples    = @()
    standaloneDocSamples = @()
    fragmentHunks        = 0
}

# 以連續刪除的 // hunk 判斷：含任一 code 行 → 整段算 code 清理（含附帶說明）
# 純 doc hunk → standalone doc（誤差）
$hunk = New-Object System.Collections.Generic.List[string]
function Complete-CommentHunk {
    param($HunkLines, $Stats)
    if ($HunkLines.Count -eq 0) { return }
    $hasCode = $false
    foreach ($c in $HunkLines) {
        if ((Get-CommentLineKind $c) -eq 'code') { $hasCode = $true; break }
    }
    foreach ($c in $HunkLines) {
        $Stats.commentLines++
        $kind = Get-CommentLineKind $c
        if ($hasCode) {
            if ($kind -eq 'code') { $Stats.commentCodeLines++ }
            else {
                $Stats.attachedDocLines++
            }
        }
        else {
            $Stats.commentDocLines++
            $Stats.standaloneDocLines++
            if ($Stats.standaloneDocSamples.Count -lt 15) {
                $Stats.standaloneDocSamples += $c.Trim()
            }
        }
    }
    # 殘片啟發式：hunk 內 code 行過少且含孤立 catch/{/} 結構
    if ($hasCode -and $HunkLines.Count -le 3) {
        $joined = ($HunkLines -join ' ')
        if ($joined -match 'catch\s*\(|^\s*//\s*[\{\}]') {
            $Stats.fragmentHunks++
        }
    }
    $HunkLines.Clear()
}

foreach ($line in ($diff -split "`n")) {
    if ($line -match '^diff --git' -or $line -match '^@@') {
        Complete-CommentHunk $hunk $stats
        continue
    }
    if ($line -notmatch '^-(?!---)') {
        Complete-CommentHunk $hunk $stats
        continue
    }
    if ($line -match '^--- ') { continue }
    $content = $line.Substring(1)
    if ($content -match '^\s*$') {
        Complete-CommentHunk $hunk $stats
        $stats.blankLines++
        continue
    }
    if ($content -match '^\s*//') {
        $hunk.Add($content)
        continue
    }
    Complete-CommentHunk $hunk $stats
    if ($content -match '^\uFEFF+using\s') {
        $stats.bomOnlyUsing++
        continue
    }
    $stats.activeCodeLines++
    if ($stats.activeCodeSamples.Count -lt 25) {
        $stats.activeCodeSamples += $content.Trim()
    }
}
Complete-CommentHunk $hunk $stats

Write-Host "=== git diff HEAD deletion analysis ($PathFilter) ==="
Write-Host "Comment lines (//): $($stats.commentLines)  (code=$($stats.commentCodeLines) attachedDoc=$($stats.attachedDocLines) standaloneDoc=$($stats.standaloneDocLines))"
Write-Host "Blank lines: $($stats.blankLines)"
Write-Host "BOM-only using churn: $($stats.bomOnlyUsing)"
Write-Host "ACTIVE code lines (review required): $($stats.activeCodeLines)"
Write-Host "Suspect fragment hunks: $($stats.fragmentHunks)"
$totalDel = $stats.commentLines + $stats.blankLines + $stats.bomOnlyUsing + $stats.activeCodeLines
if ($totalDel -gt 0) {
    $standalonePct = [Math]::Round(100.0 * $stats.standaloneDocLines / $totalDel, 1)
    Write-Host "Standalone doc share of all deletions: $standalonePct% ($($stats.standaloneDocLines)/$totalDel) [target <10%]"
    Write-Host "(attachedDoc=$($stats.attachedDocLines) are intentional with contiguous code blocks)"
}
if ($stats.standaloneDocSamples.Count -gt 0) {
    Write-Host "`nStandalone doc samples (should be rare):"
    $stats.standaloneDocSamples | ForEach-Object { Write-Host "  $_" }
}
if ($stats.activeCodeSamples.Count -gt 0) {
    Write-Host "`nActive code samples (MUST restore):"
    $stats.activeCodeSamples | ForEach-Object { Write-Host "  $_" }
}
