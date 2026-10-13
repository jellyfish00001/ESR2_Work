# =============================================================================
# build-unused-url-const-inventory.ps1
# Phase 3-B/D: URLConst keys with zero static refs in ui/src
#
# Run from web/:
#   powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-url-const-inventory.ps1
# =============================================================================
$ErrorActionPreference = 'Stop'
$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
$GitRoot = Resolve-Path (Join-Path $WebRoot '..')
$OutDir = Join-Path $WebRoot '.copilot\temp\code-cleanup'
$UrlConst = Join-Path $WebRoot 'ui\src\app\shared\const\url.const.ts'
$UiSrc = Join-Path $WebRoot 'ui\src'
$ApiRoutes = Join-Path $WebRoot '.copilot\manifests\api-routes.json'
$Cutoff = (Get-Date).AddMonths(-12)
if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir -Force | Out-Null }

Write-Host ("Cutoff (12 months): {0:yyyy-MM-dd}" -f $Cutoff)

$urlText = Get-Content -LiteralPath $UrlConst -Raw -Encoding UTF8
$keys = New-Object System.Collections.Generic.List[object]
$lineNo = 0
foreach ($line in ($urlText -split "`r?`n")) {
    $lineNo++
    $m = [regex]::Match($line, '^\s*([A-Za-z_][\w]*)\s*:\s*[''"]([^''"]+)[''"]')
    if (-not $m.Success) { continue }
    $keys.Add([pscustomobject]@{
        Key   = $m.Groups[1].Value
        Path  = $m.Groups[2].Value
        Line  = $lineNo
    })
}

# Load api route templates (optional)
$routeSet = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
if (Test-Path $ApiRoutes) {
    try {
        $ar = Get-Content -LiteralPath $ApiRoutes -Raw -Encoding UTF8 | ConvertFrom-Json
        $items = @()
        if ($ar -is [System.Array]) { $items = $ar }
        elseif ($ar.routes) { $items = $ar.routes }
        elseif ($ar.PSObject.Properties.Name -contains 'value') { $items = $ar }
        foreach ($it in $items) {
            $p = $null
            if ($it.path) { $p = [string]$it.path }
            elseif ($it.Path) { $p = [string]$it.Path }
            elseif ($it.template) { $p = [string]$it.template }
            if ($p) {
                $norm = ($p -replace '\{[^}]+\}', '').TrimEnd('/')
                [void]$routeSet.Add($norm)
                [void]$routeSet.Add($p)
            }
        }
    } catch {
        Write-Host "api-routes.json parse skipped: $_"
    }
}

# Index all ui ts/html text once for speed
$files = Get-ChildItem -Path $UiSrc -Recurse -Include *.ts,*.html | Where-Object { $_.FullName -notmatch '\\url\.const\.ts$' }
$fileTexts = @{}
foreach ($f in $files) {
    $fileTexts[$f.FullName] = Get-Content -LiteralPath $f.FullName -Raw -Encoding UTF8
}

function Get-LineAge([int]$line) {
    $rel = 'web/ui/src/app/shared/const/url.const.ts'
    $prev = $ErrorActionPreference
    $ErrorActionPreference = 'SilentlyContinue'
    $blame = git -C $GitRoot blame -l --line-porcelain -L "${line},${line}" -- $rel 2>$null
    $ErrorActionPreference = $prev
    if (-not $blame) { return $null }
    foreach ($b in $blame) {
        if ($b -match '^author-time (\d+)$') {
            return [DateTimeOffset]::FromUnixTimeSeconds([int64]$Matches[1]).LocalDateTime
        }
    }
    return $null
}

$rows = New-Object System.Collections.Generic.List[object]
$id = 0
foreach ($k in $keys) {
    $refCount = 0
    $pat = [regex]::Escape('URLConst.' + $k.Key)
    $rx = [regex]::new("\b$pat\b")
    foreach ($kv in $fileTexts.GetEnumerator()) {
        if ([string]::IsNullOrEmpty($kv.Value)) { continue }
        $refCount += $rx.Matches($kv.Value).Count
    }
    $tag = if ($refCount -eq 0) { 'dead' } else { 'used' }
    # typo / payment alias hints
    $notes = ''
    if ($k.Path -match 'ca`sh|/api/payment/') { $notes = 'suspect-typo-or-alias'; if ($tag -eq 'dead') { $tag = 'dead-high' } }
    if ($k.Key -eq 'GetPaymentList' -and $tag -eq 'dead') { $tag = 'dead-high'; $notes = 'pages use QueryDataDictionary' }
    if ($k.Key -match 'SignRecords|SignProcess|SignLogs' -and $tag -eq 'dead') { $tag = 'dead-high'; $notes = 'old Cash sign const' }

    $backendMissing = $false
    if ($routeSet.Count -gt 0 -and $k.Path -match '^/api/') {
        $prefix = ($k.Path -replace '/\{[^}]+\}', '').TrimEnd('/')
        $hit = $false
        foreach ($r in $routeSet) {
            if ($r -and ($prefix.StartsWith($r, [StringComparison]::OrdinalIgnoreCase) -or $r.StartsWith($prefix, [StringComparison]::OrdinalIgnoreCase) -or $prefix -eq $r)) {
                $hit = $true; break
            }
            # controller prefix match /api/Xxx
            if ($prefix -match '^(/api/[^/]+)' ) {
                $ctrl = $Matches[1]
                if ($r.StartsWith($ctrl, [StringComparison]::OrdinalIgnoreCase)) { $hit = $true; break }
            }
        }
        # loose: many routes case-insensitive; mark missing only for obvious dead payment path
        if (-not $hit -and ($k.Path -match '/api/payment/' -or $k.Path -match 'ca`sh')) {
            $backendMissing = $true
        }
    }

    $age = $null
    $eligibleAge = $false
    if ($refCount -eq 0) {
        $ageDt = Get-LineAge $k.Line
        if ($ageDt) {
            $age = $ageDt.ToString('yyyy-MM-dd')
            $eligibleAge = ($ageDt -lt $Cutoff)
        }
    }

    $id++
    $rows.Add([pscustomobject]@{
        Id             = ('UIC-{0:D4}' -f $id)
        Key            = $k.Key
        Path           = $k.Path
        Line           = $k.Line
        RefCount       = $refCount
        Tag            = $tag
        EligibleAge    = $eligibleAge
        LastCodeDate   = $age
        BackendMissing = $backendMissing
        Notes          = $notes
    })
}

$dead = @($rows | Where-Object { $_.RefCount -eq 0 })
$csv = Join-Path $OutDir 'unused-url-const-inventory.csv'
$json = Join-Path $OutDir 'unused-url-const-inventory.json'
$md = Join-Path $OutDir 'unused-url-const-inventory.md'
$rows | Export-Csv -LiteralPath $csv -NoTypeInformation -Encoding UTF8
($rows | Select-Object Id, Key, Path, Line, RefCount, Tag, EligibleAge, LastCodeDate, BackendMissing, Notes) | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $json -Encoding UTF8

$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine('# Unused URLConst inventory')
[void]$sb.AppendLine('')
[void]$sb.AppendLine(('Generated: {0}' -f (Get-Date -Format 'yyyy-MM-dd HH:mm')))
[void]$sb.AppendLine(('Keys: {0}; Dead(ref=0): {1}' -f $rows.Count, $dead.Count))
[void]$sb.AppendLine('')
[void]$sb.AppendLine('| Id | Key | Path | Refs | Tag | EligibleAge | LastCode | Notes |')
[void]$sb.AppendLine('|----|-----|------|-----:|-----|-------------|----------|-------|')
foreach ($r in ($dead | Sort-Object Tag, Key)) {
    [void]$sb.AppendLine(('| {0} | `{1}` | `{2}` | {3} | {4} | {5} | {6} | {7} |' -f $r.Id, $r.Key, $r.Path, $r.RefCount, $r.Tag, $r.EligibleAge, $r.LastCodeDate, $r.Notes))
}
Set-Content -LiteralPath $md -Value $sb.ToString() -Encoding UTF8

Write-Host ("Wrote keys={0} dead={1} -> {2}" -f $rows.Count, $dead.Count, $OutDir)
$dead | Group-Object Tag | ForEach-Object { Write-Host ("  {0}: {1}" -f $_.Name, $_.Count) }
