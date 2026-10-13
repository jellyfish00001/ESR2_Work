# =============================================================================
# build-unused-service-inventory.ps1
# Phase 2 (revised): evaluate Application/Domain SERVICE METHODS, not Controllers.
#
# A method is a delete-candidate only when:
#   1) No non-trivial callers (Job / other Service / Domain / Controller / tests
#      beyond its own interface + implementing file)
#   2) Method BODY has no non-comment code change in the last 12 months
#      (file-level touches do NOT count; comment-only edits do NOT count)
#
# Also reports controller-only callers (Swagger / HTTP facade) separately —
# those Services ARE used by Controllers, so they are NOT "unused service".
#
# Run from web/:
#   powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-service-inventory.ps1
# =============================================================================
$ErrorActionPreference = 'Stop'
$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
$GitRoot = Resolve-Path (Join-Path $WebRoot '..')
$OutDir = Join-Path $WebRoot '.copilot\temp\code-cleanup'
$ApiSrc = Join-Path $WebRoot 'api\src'
$AppSvcDir = Join-Path $ApiSrc 'ERS.Application\Services'
$DomainSvcDir = Join-Path $ApiSrc 'ERS.Domain\DomainServices'
$Cutoff = (Get-Date).AddMonths(-12).ToString('yyyy-MM-dd')
if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir -Force | Out-Null }

Write-Host ("Cutoff (12 months): {0}" -f $Cutoff)

function Get-MethodBlocks([string]$filePath) {
    $raw = Get-Content -LiteralPath $filePath -Raw -Encoding UTF8
    if (-not $raw) { return @() }
    $lines = $raw -split "`r?`n", -1
    $results = New-Object System.Collections.Generic.List[object]
    # Match public methods (skip properties with => or { get)
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $line = $lines[$i]
        if ($line -match '^\s*//') { continue }
        $m = [regex]::Match($line, '^\s*(?:public|internal)\s+(?:(?:static|async|virtual|override|new)\s+)*(?:[\w<>\[\]\?,\.\s]+)\s+(\w+)\s*\(')
        if (-not $m.Success) { continue }
        $name = $m.Groups[1].Value
        if ($name -in @('if','for','foreach','while','switch','using','catch','get','set')) { continue }
        # Skip constructors (same name as class)
        $classGuess = [IO.Path]::GetFileNameWithoutExtension($filePath)
        if ($name -eq $classGuess) { continue }
        # Skip obvious property-only lines ending with { get or =>
        if ($line -match '\{\s*get\s*;' -or $line -match '=>') { continue }

        # Find opening brace of method body (or ; for abstract/interface - skip)
        $start = $i
        $braceLine = -1
        $j = $i
        $foundSemi = $false
        while ($j -lt [Math]::Min($lines.Count, $i + 30)) {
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
        $results.Add([pscustomobject]@{
            name      = $name
            startLine = $start + 1
            endLine   = $end + 1
            file      = $filePath
        })
        $i = $end
    }
    return $results
}

function Test-IsCommentOrBlank([string]$s) {
    $t = $s.Trim()
    if ([string]::IsNullOrWhiteSpace($t)) { return $true }
    if ($t.StartsWith('//')) { return $true }
    if ($t.StartsWith('/*') -or $t.StartsWith('*') -or $t.EndsWith('*/')) { return $true }
    if ($t.StartsWith('#')) { return $true } # region / if
    return $false
}

function Get-MethodCodeAge([string]$relGitPath, [int]$startLine, [int]$endLine) {
    # Blame lines; ignore comment/blank. Return latest author-time among code lines, or $null.
    $prev = $ErrorActionPreference
    $ErrorActionPreference = 'SilentlyContinue'
    $blame = git -C $GitRoot blame -l --line-porcelain -L "${startLine},${endLine}" -- $relGitPath 2>$null
    $ErrorActionPreference = $prev
    if (-not $blame) { return [pscustomobject]@{ lastCodeDate = $null; recentCodeChange = $false; detail = 'no-blame' } }

    $latest = [datetime]::MinValue
    $curTime = $null
    $pending = $false
    foreach ($line in $blame) {
        if ($line -match '^author-time (\d+)$') {
            $curTime = [DateTimeOffset]::FromUnixTimeSeconds([int64]$Matches[1]).LocalDateTime
            $pending = $true
            continue
        }
        if ($pending -and $line.StartsWith("`t")) {
            $content = $line.Substring(1)
            $pending = $false
            if (Test-IsCommentOrBlank $content) { continue }
            if ($curTime -gt $latest) { $latest = $curTime }
        }
    }
    if ($latest -eq [datetime]::MinValue) {
        return [pscustomobject]@{ lastCodeDate = $null; recentCodeChange = $false; detail = 'only-comments' }
    }
    $cutoffDt = [datetime]::Parse($Cutoff)
    return [pscustomobject]@{
        lastCodeDate      = $latest.ToString('yyyy-MM-dd')
        recentCodeChange  = ($latest -ge $cutoffDt)
        detail            = 'ok'
    }
}

Write-Host 'Collecting service methods...'
$methods = New-Object System.Collections.Generic.List[object]
$svcFiles = @()
$svcFiles += Get-ChildItem -Path $AppSvcDir -Recurse -Filter '*.cs' -File -ErrorAction SilentlyContinue
$svcFiles += Get-ChildItem -Path $DomainSvcDir -Recurse -Filter '*.cs' -File -ErrorAction SilentlyContinue
foreach ($f in $svcFiles) {
    foreach ($b in (Get-MethodBlocks $f.FullName)) {
        $rel = $f.FullName.Substring($WebRoot.Path.Length + 1).Replace('\', '/')
        $layer = if ($rel -match 'ERS\.Application') { 'Application' } else { 'Domain' }
        $methods.Add([pscustomobject]@{
            layer     = $layer
            typeName  = [IO.Path]::GetFileNameWithoutExtension($f.Name)
            method    = $b.name
            startLine = $b.startLine
            endLine   = $b.endLine
            file      = $rel
            fullPath  = $f.FullName
        })
    }
}
Write-Host ("Methods found: {0}" -f $methods.Count)

# Preload all cs text paths for ripgrep-like scan via Select-String is slow; use one combined index of files.
Write-Host 'Resolving call sites via rg (cached by method name)...'
$rg = Get-Command rg -ErrorAction SilentlyContinue
if (-not $rg) { throw 'rg (ripgrep) is required on PATH' }

function ConvertTo-RelApiPath([string]$full, [string]$webRootPath) {
    $rel = $full.Replace('\', '/')
    $root = $webRootPath.Replace('\', '/')
    if ($rel.StartsWith($root)) {
        return $rel.Substring($root.Length).TrimStart('/')
    }
    $marker = 'api/src/'
    $p = $rel.IndexOf($marker)
    if ($p -ge 0) { return $rel.Substring($p) }
    return $rel
}

# Cache global .Method( hits once per unique method name
$dotHitCache = @{}
$uniqueNames = @($methods | Select-Object -ExpandProperty method -Unique)
Write-Host ("Unique method names for cache: {0}" -f $uniqueNames.Count)
$ui = 0
$prevEa = $ErrorActionPreference
$ErrorActionPreference = 'Continue'
foreach ($name in $uniqueNames) {
    $ui++
    if (($ui % 100) -eq 0) { Write-Host ("  cached {0}/{1}" -f $ui, $uniqueNames.Count) }
    $patternDot = '\.' + [regex]::Escape($name) + '\s*\('
    $dotHitCache[$name] = @(& rg -n --glob '*.cs' --glob '!**/bin/**' --glob '!**/obj/**' -e $patternDot $ApiSrc 2>$null)
}
$ErrorActionPreference = $prevEa

$rows = New-Object System.Collections.Generic.List[object]
$idx = 0
foreach ($m in $methods) {
    $idx++
    if (($idx % 100) -eq 0) { Write-Host ("  classified {0}/{1}" -f $idx, $methods.Count) }

    $callers = New-Object System.Collections.Generic.List[object]
    $seen = @{}
    $hitLines = @()
    if ($dotHitCache.ContainsKey($m.method)) { $hitLines += $dotHitCache[$m.method] }

    $ErrorActionPreference = 'Continue'
    $patternLocal = '\b' + [regex]::Escape($m.method) + '\s*\('
    $hitLines += @(& rg -n -H -e $patternLocal $m.fullPath 2>$null)
    $ErrorActionPreference = $prevEa

    foreach ($line in $hitLines) {
        if (-not $line) { continue }
        if ($line -notmatch '^((?:[A-Za-z]:)?[^:]+):(\d+):(.*)$') { continue }
        $full = $Matches[1]; $ln = [int]$Matches[2]; $text = $Matches[3]
        if ($text.TrimStart().StartsWith('//')) { continue }
        $rel = ConvertTo-RelApiPath $full $WebRoot.Path
        if ($rel -eq $m.file -and $ln -ge $m.startLine -and $ln -le $m.endLine) { continue }
        $key = "$rel|$ln"
        if ($seen.ContainsKey($key)) { continue }
        $seen[$key] = $true
        $kind = 'other'
        if ($rel -match '/Controllers/') { $kind = 'controller' }
        elseif ($rel -match '/ERS\.Job/') { $kind = 'job' }
        elseif ($rel -match '/DomainServices/') { $kind = 'domain' }
        elseif ($rel -match 'ERS\.Application/') { $kind = 'application' }
        elseif ($rel -match 'IDomainServices/|Application\.Contracts/|IRepositories/') { $kind = 'contract' }
        elseif ($rel -match 'Tests|[/\\]test[/\\]') { $kind = 'test' }
        $callers.Add([pscustomobject]@{ kind = $kind; file = $rel; line = $ln; text = $text.Trim() })
    }

    $nonContract = @($callers | Where-Object { $_.kind -ne 'contract' })
    $ctrl = @($nonContract | Where-Object { $_.kind -eq 'controller' })
    $job = @($nonContract | Where-Object { $_.kind -eq 'job' })
    $dom = @($nonContract | Where-Object { $_.kind -eq 'domain' })
    $app = @($nonContract | Where-Object { $_.kind -eq 'application' })
    $test = @($nonContract | Where-Object { $_.kind -eq 'test' })
    $other = @($nonContract | Where-Object { $_.kind -eq 'other' })

    # Same-class calls appear as application/domain on same file outside body — treat as used
    $tag = 'unused-service'
    $reason = 'No non-contract callers'
    if ($job.Count -gt 0 -or $dom.Count -gt 0 -or $app.Count -gt 0 -or $other.Count -gt 0) {
        $tag = 'svc-used'
        $reason = 'Called from Job/Domain/Application/other (incl. same assembly)'
    }
    elseif ($ctrl.Count -gt 0) {
        $tag = 'controller-only'
        $reason = 'Only HttpApi Controllers call this (may be Swagger facade); Service IS used by Controller'
    }
    elseif ($test.Count -gt 0) {
        $tag = 'test-only'
        $reason = 'Only tests reference method'
    }
    else {
        $tag = 'unused-service'
        $reason = 'No callers outside interface/definition (.Method( not found)'
    }

    $age = $null
    $eligible = $false
    if ($tag -in @('unused-service', 'test-only')) {
        $gitRel = ('web/' + $m.file)
        $age = Get-MethodCodeAge $gitRel $m.startLine $m.endLine
        $eligible = (-not $age.recentCodeChange)
        if ($tag -eq 'test-only') {
            # tests alone do not keep production API; still eligible if aged
            $reason = 'Only tests; aged method body => candidate'
        }
    }

    $rows.Add([pscustomobject]@{
        id                = ('SVC-{0:D4}' -f $rows.Count)
        tag               = $tag
        eligibleDelete    = $eligible
        layer             = $m.layer
        typeName          = $m.typeName
        method            = $m.method
        file              = $m.file
        startLine         = $m.startLine
        endLine           = $m.endLine
        callerTotal       = $nonContract.Count
        callerController  = $ctrl.Count
        callerJob         = $job.Count
        callerDomain      = $dom.Count
        callerApplication = $app.Count
        callerTest        = $test.Count
        lastCodeDate      = $(if ($age) { $age.lastCodeDate } else { '' })
        recentCodeChange  = $(if ($age) { $age.recentCodeChange } else { '' })
        reason            = $reason
    })
}

$csv = Join-Path $OutDir 'unused-service-inventory.csv'
$rows | Export-Csv -Path $csv -NoTypeInformation -Encoding UTF8

$byTag = $rows | Group-Object tag | Sort-Object Name
$eligible = @($rows | Where-Object { $_.eligibleDelete -eq $true })
$unused = @($rows | Where-Object { $_.tag -eq 'unused-service' })
$ctrlOnly = @($rows | Where-Object { $_.tag -eq 'controller-only' })

$md = New-Object System.Collections.Generic.List[string]
[void]$md.Add('# Unused SERVICE method inventory (Phase 2 revised)')
[void]$md.Add('')
[void]$md.Add(('Generated: {0}' -f (Get-Date -Format 'yyyy-MM-dd HH:mm:ss')))
[void]$md.Add(('Method-body cutoff (12 months): **{0}** (comment-only changes ignored; file-level touches ignored)' -f $Cutoff))
[void]$md.Add(('Total methods scanned: **{0}**' -f $rows.Count))
[void]$md.Add('')
[void]$md.Add('## Rules')
[void]$md.Add('')
[void]$md.Add('- Do **not** judge unused from Controller/UI alone.')
[void]$md.Add('- Controllers may exist only for Swagger; if Service is called elsewhere, keep Service.')
[void]$md.Add('- Delete-candidate = `unused-service` (or test-only) **and** method body has no non-comment code change since cutoff.')
[void]$md.Add('- `controller-only` = Service still used by HttpApi (HTTP/Swagger facade) — separate review, not auto unused.')
[void]$md.Add('')
[void]$md.Add('## Tag summary')
[void]$md.Add('')
[void]$md.Add('| Tag | Count | Meaning |')
[void]$md.Add('|-----|------:|---------|')
foreach ($g in $byTag) {
    [void]$md.Add(('| `{0}` | {1} | |' -f $g.Name, $g.Count))
}
[void]$md.Add('')
[void]$md.Add(('## Eligible delete candidates (unused + aged 12mo): {0}' -f $eligible.Count))
[void]$md.Add('')
[void]$md.Add('| Id | Layer | Type | Method | Last code date | File |')
[void]$md.Add('|----|-------|------|--------|----------------|------|')
foreach ($r in ($eligible | Sort-Object layer, typeName, method | Select-Object -First 150)) {
    [void]$md.Add(('| {0} | {1} | {2} | `{3}` | {4} | `{5}:{6}-{7}` |' -f $r.id, $r.layer, $r.typeName, $r.method, $r.lastCodeDate, $r.file, $r.startLine, $r.endLine))
}
if ($eligible.Count -gt 150) {
    [void]$md.Add(('| ... | ... | _+{0} more in CSV_ | ... | ... | ... |' -f ($eligible.Count - 150)))
}

[void]$md.Add('')
[void]$md.Add(('## unused-service but RECENT code change (do not delete yet): {0}' -f @($unused | Where-Object { $_.eligibleDelete -ne $true }).Count))
[void]$md.Add('')
[void]$md.Add('| Id | Type | Method | Last code date | Reason |')
[void]$md.Add('|----|------|--------|----------------|--------|')
foreach ($r in ($unused | Where-Object { $_.eligibleDelete -ne $true } | Sort-Object typeName, method | Select-Object -First 80)) {
    [void]$md.Add(('| {0} | {1} | `{2}` | {3} | recent body change |' -f $r.id, $r.typeName, $r.method, $r.lastCodeDate))
}

[void]$md.Add('')
[void]$md.Add(('## controller-only (Service used by Controller/Swagger; NOT unused-service): {0}' -f $ctrlOnly.Count))
[void]$md.Add('')
[void]$md.Add('These need UI/Swagger judgment separately. Deleting Controller may be OK only if you accept losing Swagger entry **and** no other caller exists (already true for this tag).')
[void]$md.Add('')
[void]$md.Add('| Id | Type | Method | Controller hits | File |')
[void]$md.Add('|----|------|--------|----------------:|------|')
foreach ($r in ($ctrlOnly | Sort-Object typeName, method | Select-Object -First 100)) {
    [void]$md.Add(('| {0} | {1} | `{2}` | {3} | `{4}` |' -f $r.id, $r.typeName, $r.method, $r.callerController, $r.file))
}

$mdPath = Join-Path $OutDir 'unused-service-inventory.md'
($md -join "`n") + "`n" | Set-Content -Path $mdPath -Encoding UTF8

# Compact confirm doc for humans
$confirm = New-Object System.Collections.Generic.List[string]
[void]$confirm.Add('# Confirm: unused SERVICE methods (not Controllers)')
[void]$confirm.Add('')
[void]$confirm.Add(('Cutoff: method body last **non-comment** code change before **{0}**' -f $Cutoff))
[void]$confirm.Add('')
[void]$confirm.Add('## Why Controller-based inventory was wrong')
[void]$confirm.Add('')
[void]$confirm.Add('1. Service may be called by Jobs / Domain / other Services even when UI never hits the Controller.')
[void]$confirm.Add('2. Controller may exist only for Swagger; that still means the Service method is referenced — classify as `controller-only`, not unused.')
[void]$confirm.Add('3. File mtime/commits are irrelevant; only the **method body** code (excluding `//` / `///` / blank) matters for the 12-month rule.')
[void]$confirm.Add('')
[void]$confirm.Add(('## Proposed delete list (`eligibleDelete`): **{0}** methods' -f $eligible.Count))
[void]$confirm.Add('')
[void]$confirm.Add('Reply with Ids to delete (backend Application/Domain method first). Full table: `unused-service-inventory.md`.')
[void]$confirm.Add('')
[void]$confirm.Add('| Id | Layer | Type.Method | Last code |')
[void]$confirm.Add('|----|-------|-------------|-----------|')
foreach ($r in ($eligible | Sort-Object layer, typeName, method)) {
    [void]$confirm.Add(('| {0} | {1} | `{2}.{3}` | {4} |' -f $r.id, $r.layer, $r.typeName, $r.method, $r.lastCodeDate))
}
[void]$confirm.Add('')
[void]$confirm.Add('## Do not treat as unused service')
[void]$confirm.Add('')
[void]$confirm.Add(('- `controller-only`: **{0}** (HTTP/Swagger still calls Service)' -f $ctrlOnly.Count))
[void]$confirm.Add(('- `svc-used`: see CSV tag summary' -f ''))
[void]$confirm.Add('')
[void]$confirm.Add('Hold (MobileSign/MCP/Job facades): still apply — even aged unused should be reviewed if name matches MobileSign/Uber/SAP.')

$confirmPath = Join-Path $OutDir 'unused-service-confirm.md'
($confirm -join "`n") + "`n" | Set-Content -Path $confirmPath -Encoding UTF8

Write-Host 'Written:'
Write-Host "  $csv"
Write-Host "  $mdPath"
Write-Host "  $confirmPath"
Write-Host 'Summary:'
$byTag | ForEach-Object { Write-Host ("  {0}: {1}" -f $_.Name, $_.Count) }
Write-Host ("  eligibleDelete: {0}" -f $eligible.Count)
