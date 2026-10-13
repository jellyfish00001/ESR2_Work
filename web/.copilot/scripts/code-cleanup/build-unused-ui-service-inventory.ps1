# =============================================================================
# build-unused-ui-service-inventory.ps1
# Phase 3-B: CommonService (and optional shared services) public methods with
# zero external callers in ui/src
#
# Run from web/:
#   powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-ui-service-inventory.ps1
# =============================================================================
$ErrorActionPreference = 'Stop'
$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
$GitRoot = Resolve-Path (Join-Path $WebRoot '..')
$OutDir = Join-Path $WebRoot '.copilot\temp\code-cleanup'
$UiSrc = Join-Path $WebRoot 'ui\src'
$Cutoff = (Get-Date).AddMonths(-12)
if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir -Force | Out-Null }

$targets = @(
    @{ Name = 'CommonService'; File = (Join-Path $WebRoot 'ui\src\app\shared\service\common.service.ts'); Rel = 'web/ui/src/app/shared/service/common.service.ts' }
)

Write-Host ("Cutoff (12 months): {0:yyyy-MM-dd}" -f $Cutoff)

# Preload ui sources excluding each target when counting
$allFiles = Get-ChildItem -Path $UiSrc -Recurse -Include *.ts,*.html
$fileTexts = @{}
foreach ($f in $allFiles) {
    $fileTexts[$f.FullName] = Get-Content -LiteralPath $f.FullName -Raw -Encoding UTF8
}

function Get-PublicMethods([string]$filePath) {
    $raw = Get-Content -LiteralPath $filePath -Raw -Encoding UTF8
    $lines = $raw -split "`r?`n", -1
    $list = New-Object System.Collections.Generic.List[object]
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $line = $lines[$i]
        if ($line -match '^\s*//') { continue }
        # public method OR class method without modifier (Angular style)
        $m = [regex]::Match($line, '^\s+(?:public\s+)?(?:async\s+)?([A-Za-z_][\w]*)\s*\(')
        if (-not $m.Success) { continue }
        $name = $m.Groups[1].Value
        if ($name -in @('if', 'for', 'foreach', 'while', 'switch', 'catch', 'constructor', 'get', 'set')) { continue }
        if ($line -match '^\s+(if|for|while|switch|catch)\b') { continue }
        # skip private
        if ($line -match '^\s+private\s+') { continue }
        # find body end roughly
        $start = $i + 1
        $braceLine = -1
        $j = $i
        $foundSemi = $false
        while ($j -lt [Math]::Min($lines.Count, $i + 40)) {
            if ($lines[$j] -match '\{') { $braceLine = $j; break }
            if ($lines[$j] -match ';\s*$' -and $lines[$j] -notmatch '\{') { $foundSemi = $true; break }
            $j++
        }
        if ($foundSemi -or $braceLine -lt 0) { continue }
        $depth = 0
        $end = $braceLine
        for ($k = $braceLine; $k -lt $lines.Count; $k++) {
            $depth += ([regex]::Matches($lines[$k], '\{')).Count
            $depth -= ([regex]::Matches($lines[$k], '\}')).Count
            if ($depth -le 0 -and $k -gt $braceLine) { $end = $k; break }
        }
        $list.Add([pscustomobject]@{ name = $name; startLine = $start; endLine = ($end + 1) })
        $i = $end
    }
    return $list
}

function Get-MethodAge([string]$rel, [int]$start, [int]$end) {
    $prev = $ErrorActionPreference
    $ErrorActionPreference = 'SilentlyContinue'
    $blame = git -C $GitRoot blame -l --line-porcelain -L "${start},${end}" -- $rel 2>$null
    $ErrorActionPreference = $prev
    if (-not $blame) { return [pscustomobject]@{ date = $null; eligible = $false } }
    $latest = [datetime]::MinValue
    $cur = $null
    $pending = $false
    foreach ($line in $blame) {
        if ($line -match '^author-time (\d+)$') {
            $cur = [DateTimeOffset]::FromUnixTimeSeconds([int64]$Matches[1]).LocalDateTime
            $pending = $true
            continue
        }
        if ($pending -and $line.StartsWith("`t")) {
            $pending = $false
            $content = $line.Substring(1).Trim()
            if ([string]::IsNullOrWhiteSpace($content) -or $content.StartsWith('//')) { continue }
            if ($cur -gt $latest) { $latest = $cur }
        }
    }
    if ($latest -eq [datetime]::MinValue) {
        return [pscustomobject]@{ date = $null; eligible = $false }
    }
    return [pscustomobject]@{
        date     = $latest.ToString('yyyy-MM-dd')
        eligible = ($latest -lt $Cutoff)
    }
}

$rows = New-Object System.Collections.Generic.List[object]
$id = 0
foreach ($t in $targets) {
    $methods = Get-PublicMethods $t.File
    Write-Host ("{0}: {1} methods" -f $t.Name, $methods.Count)
    foreach ($m in $methods) {
        $extRefs = 0
        $selfRefs = 0
        $rx = [regex]::new(('\.{0}\s*\(' -f [regex]::Escape($m.name)))
        foreach ($kv in $fileTexts.GetEnumerator()) {
            if ([string]::IsNullOrEmpty($kv.Value)) { continue }
            $c = $rx.Matches($kv.Value).Count
            if ($kv.Key -eq $t.File) { $selfRefs += $c }
            else { $extRefs += $c }
        }
        $tag = 'used'
        $notes = ''
        if ($extRefs -eq 0) {
            $tag = 'dead-candidate'
            if ($m.name -match 'MobileSign|SendMobileSign|recalllForm') {
                $tag = 'hold-mobilesign'
                $notes = 'MCP/MobileSign Hold'
            }
        }
        $age = Get-MethodAge $t.Rel $m.startLine $m.endLine
        $id++
        $rows.Add([pscustomobject]@{
            Id           = ('UIS-{0:D4}' -f $id)
            Service      = $t.Name
            Method       = $m.name
            StartLine    = $m.startLine
            EndLine      = $m.endLine
            ExtRefs      = $extRefs
            SelfRefs     = $selfRefs
            Tag          = $tag
            EligibleAge  = $age.eligible
            LastCodeDate = $age.date
            Notes        = $notes
        })
    }
}

$cands = @($rows | Where-Object { $_.Tag -ne 'used' })
$csv = Join-Path $OutDir 'unused-ui-service-inventory.csv'
$json = Join-Path $OutDir 'unused-ui-service-inventory.json'
$md = Join-Path $OutDir 'unused-ui-service-inventory.md'
$rows | Export-Csv -LiteralPath $csv -NoTypeInformation -Encoding UTF8
$rows | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $json -Encoding UTF8

$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine('# Unused UI service inventory')
[void]$sb.AppendLine('')
[void]$sb.AppendLine(('Generated: {0}' -f (Get-Date -Format 'yyyy-MM-dd HH:mm')))
[void]$sb.AppendLine(('Methods: {0}; Candidates: {1}' -f $rows.Count, $cands.Count))
[void]$sb.AppendLine('')
[void]$sb.AppendLine('| Id | Service.Method | Ext | Self | Tag | EligibleAge | LastCode | Notes |')
[void]$sb.AppendLine('|----|----------------|----:|-----:|-----|-------------|----------|-------|')
foreach ($r in ($cands | Sort-Object Tag, Method)) {
    [void]$sb.AppendLine(('| {0} | `{1}.{2}` | {3} | {4} | {5} | {6} | {7} | {8} |' -f $r.Id, $r.Service, $r.Method, $r.ExtRefs, $r.SelfRefs, $r.Tag, $r.EligibleAge, $r.LastCodeDate, $r.Notes))
}
Set-Content -LiteralPath $md -Value $sb.ToString() -Encoding UTF8

Write-Host ("Wrote methods={0} candidates={1} -> {2}" -f $rows.Count, $cands.Count, $OutDir)
$cands | Group-Object Tag | ForEach-Object { Write-Host ("  {0}: {1}" -f $_.Name, $_.Count) }
