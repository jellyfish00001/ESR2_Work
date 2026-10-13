# =============================================================================
# build-unused-api-inventory.ps1 - Phase 2 unused API classification
# Tags: ui-used | job-related | mcp-app | debug-only | legacy-candidate
# Outputs under .copilot/temp/code-cleanup/
# Run from web/:
#   powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-api-inventory.ps1
# =============================================================================
$ErrorActionPreference = 'Stop'
$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
$GitRoot = Resolve-Path (Join-Path $WebRoot '..')
$OutDir = Join-Path $WebRoot '.copilot\temp\code-cleanup'
$ControllersDir = Join-Path $WebRoot 'api\src\ERS.HttpApi\Controllers'
$UrlConst = Join-Path $WebRoot 'ui\src\app\shared\const\url.const.ts'
$UiSrc = Join-Path $WebRoot 'ui\src'
$JobDir = Join-Path $WebRoot 'api\src\ERS.Job'
$AppUi = Join-Path $GitRoot 'app'
if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir -Force | Out-Null }

Write-Host 'Loading UI url.const + path literals...'
$urlConstText = Get-Content -LiteralPath $UrlConst -Raw -Encoding UTF8
$uiPaths = New-Object 'System.Collections.Generic.HashSet[string]' ([StringComparer]::OrdinalIgnoreCase)
foreach ($m in [regex]::Matches($urlConstText, "['\`"](/api/[^'\`"]+)['\`"]")) {
    [void]$uiPaths.Add($m.Groups[1].Value.TrimEnd('/'))
}
Get-ChildItem -Path $UiSrc -Recurse -Include '*.ts' -File |
    Where-Object { $_.FullName -notmatch '\\node_modules\\|\\dist\\' } |
    ForEach-Object {
        $t = Get-Content -LiteralPath $_.FullName -Raw -Encoding UTF8 -ErrorAction SilentlyContinue
        if (-not $t) { return }
        foreach ($m in [regex]::Matches($t, "['\`"](/api/[A-Za-z0-9_./\-]+)['\`"]")) {
            [void]$uiPaths.Add($m.Groups[1].Value.TrimEnd('/'))
        }
    }

Write-Host 'Loading app (legacy mobile web) API paths...'
$appPaths = New-Object 'System.Collections.Generic.HashSet[string]' ([StringComparer]::OrdinalIgnoreCase)
if (Test-Path $AppUi) {
    Get-ChildItem -Path $AppUi -Recurse -Include '*.ts','*.js' -File -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -notmatch '\\node_modules\\|\\dist\\|\\bin\\' } |
        ForEach-Object {
            $t = Get-Content -LiteralPath $_.FullName -Raw -ErrorAction SilentlyContinue
            if (-not $t) { return }
            foreach ($m in [regex]::Matches($t, '(?:ERS/)?api/([A-Za-z0-9_./\-]+)')) {
                $p = '/api/' + $m.Groups[1].Value.TrimEnd('/')
                [void]$appPaths.Add($p)
            }
            foreach ($m in [regex]::Matches($t, "['\`"](/api/[A-Za-z0-9_./\-]+)['\`"]")) {
                [void]$appPaths.Add($m.Groups[1].Value.TrimEnd('/'))
            }
        }
}

Write-Host 'Loading Job Domain service references...'
$jobText = ''
if (Test-Path $JobDir) {
    Get-ChildItem -Path $JobDir -Recurse -Filter '*.cs' -File |
        ForEach-Object { $jobText += (Get-Content -LiteralPath $_.FullName -Raw -Encoding UTF8) + "`n" }
}
$jobDomainHints = New-Object 'System.Collections.Generic.HashSet[string]' ([StringComparer]::OrdinalIgnoreCase)
foreach ($m in [regex]::Matches($jobText, '\bI([A-Z][A-Za-z0-9]+(?:DomainService|Service))\b')) {
    [void]$jobDomainHints.Add($m.Groups[1].Value)
    [void]$jobDomainHints.Add('I' + $m.Groups[1].Value)
}
$jobControllerHints = New-Object 'System.Collections.Generic.HashSet[string]' ([StringComparer]::OrdinalIgnoreCase)
$controllerDomainMap = @{
    'UberController' = @('UberDomainService')
    'MobileSignController' = @('MobileSignSyncDomainService', 'MobileSignService')
    'CashCarrydetailController' = @('CashCarryDetailDomainService')
    'ReportController' = @('ReportDomainService')
    'ApprovalFlowController' = @('ApprovalFlowDomainService')
    'CorporateRegistrationController' = @('TaxDataSyncService', 'CorporateRegistrationDomainService')
    'EmployeeInfoController' = @('EmployeeDomainService')
    'EmployeeController' = @('EmployeeDomainService')
    'ArSysVcfCustomerController' = @('VcfCustomerSyncDomainService')
    'ArSysAccountController' = @('BankCodeSyncDomainService', 'BankCodeSyncService')
}
foreach ($kv in $controllerDomainMap.GetEnumerator()) {
    foreach ($d in $kv.Value) {
        if ($jobDomainHints.Contains($d) -or $jobDomainHints.Contains('I' + $d)) {
            [void]$jobControllerHints.Add($kv.Key)
        }
    }
}

function Test-PathMatch([string]$apiPath, $set) {
    $p = $apiPath.TrimEnd('/')
    if ($set.Contains($p)) { return $true }
    foreach ($s in $set) {
        if ($s.Equals($p, [StringComparison]::OrdinalIgnoreCase)) { return $true }
        if ($p.EndsWith($s, [StringComparison]::OrdinalIgnoreCase)) { return $true }
        if ($s.EndsWith($p, [StringComparison]::OrdinalIgnoreCase) -and ($s.Length - $p.Length) -le 5) { return $true }
    }
    return $false
}

function Get-ActionNameAfterHttpAttr([string]$content, [int]$httpAttrIndex) {
    $slice = $content.Substring($httpAttrIndex)
    $m = [regex]::Match($slice, '(?s)\[Http(?:Get|Post|Put|Delete)[^\]]*\](?:\s*\[[^\]]+\])*[\s\r\n]*(?:public|private|protected|internal)\s+(?:async\s+)?[\w<>\[\],\.\s\?]+\s+(\w+)\s*\(')
    if ($m.Success) { return $m.Groups[1].Value }
    return ''
}

Write-Host 'Parsing Controllers...'
$rows = New-Object System.Collections.Generic.List[object]
$controllerFiles = Get-ChildItem -Path $ControllersDir -Filter '*Controller*.cs' -File
foreach ($file in $controllerFiles) {
    if ($file.Name -eq 'BaseController.cs') { continue }
    $content = Get-Content -LiteralPath $file.FullName -Raw -Encoding UTF8
    $classMatch = [regex]::Match($content, 'class\s+(\w+Controller)\b')
    if (-not $classMatch.Success) { continue }
    $controller = $classMatch.Groups[1].Value
    $ownRoute = [regex]::Match($content, '\[Route\("([^"]+)"\)\]')
    # Controllers without own Route inherit BaseController [Route("api")]
    $routeBase = if ($ownRoute.Success) {
        $rb = $ownRoute.Groups[1].Value -replace '\[controller\]', ($controller -replace 'Controller$', '')
        if (-not $rb.StartsWith('/')) { $rb = '/' + $rb }
        $rb
    } else {
        '/api'
    }
    $usesControllerSegment = $ownRoute.Success -and ($ownRoute.Groups[1].Value -match '\[controller\]')

    $entireFileDebug = ($file.Name -eq 'StringEncryptController.cs') -or ($content -match '(?ms)^#if\s+DEBUG\b.*class\s+\w+Controller\b.*#endif\s*\z')
    $isMobileSign = ($controller -eq 'MobileSignController')
    $isDemo = ($controller -eq 'DemoController')

    $injected = [regex]::Matches($content, '\bI([A-Z][A-Za-z0-9]+(?:DomainService|Service))\b') | ForEach-Object { $_.Groups[1].Value }
    $jobHit = $jobControllerHints.Contains($controller)
    if (-not $jobHit) {
        foreach ($inj in $injected) {
            if ($jobDomainHints.Contains($inj) -or $jobDomainHints.Contains('I' + $inj)) {
                $jobHit = $true
                break
            }
        }
    }

    $httpMatches = [regex]::Matches($content, '\[Http(Get|Post|Put|Delete)(?:\("([^"]*)"\))?\]')
    $seen = @{}
    foreach ($hm in $httpMatches) {
        $method = $hm.Groups[1].Value.ToUpper()
        $sub = $hm.Groups[2].Value
        $path = if ($sub) { "$routeBase/$sub" } else { $routeBase }
        $path = [regex]::Replace($path, '/+', '/')
        $action = Get-ActionNameAfterHttpAttr $content $hm.Index
        $key = "$method|$path|$action"
        if ($seen.ContainsKey($key)) { continue }
        $seen[$key] = $true

        $ctrlSeg = ($controller -replace 'Controller$', '')
        # For BaseController-inherited routes, path has no controller segment; match exact path only.
        $uiUsed = $false
        $pathNorm = $path.TrimEnd('/')
        if ($uiPaths.Contains($pathNorm)) { $uiUsed = $true }
        else {
            foreach ($u in $uiPaths) {
                if ($u.Equals($pathNorm, [StringComparison]::OrdinalIgnoreCase)) { $uiUsed = $true; break }
                if (-not $usesControllerSegment) { continue }
                $hasCtrl = ($u -match ('(?i)/api/' + [regex]::Escape($ctrlSeg) + '(/|$)'))
                if (-not $hasCtrl) { continue }
                if ($sub -and $u.EndsWith('/' + $sub, [StringComparison]::OrdinalIgnoreCase)) { $uiUsed = $true; break }
            }
        }
        $appUsed = $false
        if ($appPaths.Contains($pathNorm)) { $appUsed = $true }
        else {
            foreach ($a in $appPaths) {
                if ($a.Equals($pathNorm, [StringComparison]::OrdinalIgnoreCase)) { $appUsed = $true; break }
                if (-not $usesControllerSegment) { continue }
                $hasCtrl = ($a -match ('(?i)/api/' + [regex]::Escape($ctrlSeg) + '(/|$)')) -or ($a -match ('(?i)api/' + [regex]::Escape($ctrlSeg) + '(/|$)'))
                if (-not $hasCtrl) { continue }
                if ($sub -and $a.EndsWith('/' + $sub, [StringComparison]::OrdinalIgnoreCase)) { $appUsed = $true; break }
            }
        }

        $tag = 'legacy-candidate'
        $reason = 'No UI/app/Job/MCP evidence'
        if ($entireFileDebug) {
            $tag = 'debug-only'
            $reason = 'Controller wrapped in #if DEBUG'
        }
        elseif ($isMobileSign -or ($path -match 'MobileSign') -or ($action -match '^(MCP|callback|sendMobile|recalllForm)')) {
            $tag = 'mcp-app'
            $reason = 'MobileSign / MCP callback / mobile sign ops'
        }
        elseif ($uiUsed) {
            $tag = 'ui-used'
            $reason = 'url.const or UI literal path hit'
        }
        elseif ($appUsed) {
            $tag = 'mcp-app'
            $reason = 'Legacy app path hit'
        }
        elseif ($isDemo) {
            $tag = 'debug-only'
            $reason = 'DemoController manual test Hold'
        }
        elseif ($jobHit) {
            $tag = 'job-related'
            $reason = 'Controller Domain/Service used by ERS.Job'
        }
        else {
            $tag = 'legacy-candidate'
            $reason = 'No UI/app hit; not MobileSign; not Job-linked controller'
        }

        $rows.Add([pscustomobject]@{
            id         = ('API-{0:D4}' -f ($rows.Count + 1))
            tag        = $tag
            controller = $controller
            http       = $method
            path       = $path
            action     = $action
            uiUsed     = $uiUsed
            appUsed    = $appUsed
            jobRelated = $jobHit
            file       = ('api/src/ERS.HttpApi/Controllers/' + $file.Name)
            reason     = $reason
        })
    }
}

Write-Host ("Parsed {0} endpoints" -f $rows.Count)

$csvPath = Join-Path $OutDir 'unused-api-inventory.csv'
$rows | Export-Csv -Path $csvPath -NoTypeInformation -Encoding UTF8

$byTag = $rows | Group-Object tag | Sort-Object Name
$legacy = @($rows | Where-Object { $_.tag -eq 'legacy-candidate' })
$mcp = @($rows | Where-Object { $_.tag -eq 'mcp-app' })
$job = @($rows | Where-Object { $_.tag -eq 'job-related' })
$debug = @($rows | Where-Object { $_.tag -eq 'debug-only' })
$ui = @($rows | Where-Object { $_.tag -eq 'ui-used' })

$md = New-Object System.Collections.Generic.List[string]
[void]$md.Add('# Unused API Inventory (Phase 2)')
[void]$md.Add('')
[void]$md.Add(('Generated: {0}' -f (Get-Date -Format 'yyyy-MM-dd HH:mm:ss')))
[void]$md.Add(('WebRoot: {0}' -f $WebRoot))
[void]$md.Add(('Total endpoints: **{0}**' -f $rows.Count))
[void]$md.Add('')
[void]$md.Add('## Tag summary')
[void]$md.Add('')
[void]$md.Add('| Tag | Count | Disposition |')
[void]$md.Add('|-----|------:|-------------|')
foreach ($g in $byTag) {
    $disp = switch ($g.Name) {
        'ui-used' { 'Keep' }
        'job-related' { 'Hold (Job/Domain)' }
        'mcp-app' { 'Hold (MCP / legacy app)' }
        'debug-only' { 'Hold (DEBUG / Demo)' }
        'legacy-candidate' { 'A/B/C/D then delete only high-confidence' }
        default { '' }
    }
    [void]$md.Add(('| `{0}` | {1} | {2} |' -f $g.Name, $g.Count, $disp))
}
[void]$md.Add('')
[void]$md.Add('## Classification notes')
[void]$md.Add('')
[void]$md.Add('- Jobs do not call HTTP Controllers; `job-related` means Domain/Service injected by the controller is used by `ERS.Job`.')
[void]$md.Add('- `mcp-app`: `MobileSignController`, MCP callback/ops endpoints, or hits from `d:/ERS2.0/app`.')
[void]$md.Add('- `#if DEBUG` only around `[AllowAnonymous]` is NOT `debug-only`; whole-file DEBUG (e.g. `StringEncryptController`) is.')
[void]$md.Add('- Full CSV: `unused-api-inventory.csv`')

function Add-EndpointTable([string]$title, $items, [int]$limit = 80) {
    [void]$script:md.Add('')
    [void]$script:md.Add(('## {0} ({1})' -f $title, $items.Count))
    [void]$script:md.Add('')
    if ($items.Count -eq 0) {
        [void]$script:md.Add('_(none)_')
        return
    }
    [void]$script:md.Add('| Id | HTTP | Path | Action | Controller | Reason |')
    [void]$script:md.Add('|----|------|------|--------|------------|--------|')
    $n = 0
    foreach ($r in ($items | Sort-Object controller, path)) {
        $n++
        if ($n -gt $limit) {
            [void]$script:md.Add(('| ... | ... | _truncated {0} more; see CSV_ | ... | ... | ... |' -f ($items.Count - $limit)))
            break
        }
        [void]$script:md.Add(('| {0} | {1} | `{2}` | {3} | {4} | {5} |' -f $r.id, $r.http, $r.path, $r.action, $r.controller, $r.reason))
    }
}

Add-EndpointTable 'legacy-candidate' $legacy 120
Add-EndpointTable 'mcp-app (Hold)' $mcp 60
Add-EndpointTable 'job-related and UI unused (Hold)' (@($job | Where-Object { -not $_.uiUsed })) 60
Add-EndpointTable 'debug-only (Hold)' $debug 40

$ctrlGroups = $rows | Group-Object controller
$orphanCtrls = New-Object System.Collections.Generic.List[object]
foreach ($g in $ctrlGroups) {
    $used = @($g.Group | Where-Object { $_.tag -eq 'ui-used' }).Count
    if ($used -eq 0) {
        $tags = ($g.Group | Select-Object -ExpandProperty tag -Unique) -join ','
        $orphanCtrls.Add([pscustomobject]@{
            controller = $g.Name
            endpoints  = $g.Count
            tags       = $tags
            file       = $g.Group[0].file
        })
    }
}
[void]$md.Add('')
[void]$md.Add(('## Controllers with zero ui-used endpoints ({0})' -f $orphanCtrls.Count))
[void]$md.Add('')
[void]$md.Add('| Controller | Endpoints | Tags | File |')
[void]$md.Add('|------------|----------:|------|------|')
foreach ($c in ($orphanCtrls | Sort-Object controller)) {
    [void]$md.Add(('| {0} | {1} | {2} | `{3}` |' -f $c.controller, $c.endpoints, $c.tags, $c.file))
}

$mdPath = Join-Path $OutDir 'unused-api-inventory.md'
($md -join "`n") + "`n" | Set-Content -Path $mdPath -Encoding UTF8

$jsonPath = Join-Path $OutDir 'unused-api-inventory.json'
$summaryLines = @()
foreach ($g in $byTag) { $summaryLines += ('{{"tag":"{0}","count":{1}}}' -f $g.Name, $g.Count) }
$legacyLines = @()
foreach ($r in $legacy) {
    $legacyLines += ('{{"id":"{0}","http":"{1}","path":"{2}","action":"{3}","controller":"{4}"}}' -f $r.id, $r.http, ($r.path -replace '\\','/'), $r.action, $r.controller)
}
$orphanLines = @()
foreach ($c in $orphanCtrls) {
    $orphanLines += ('{{"controller":"{0}","endpoints":{1},"tags":"{2}"}}' -f $c.controller, $c.endpoints, $c.tags)
}
$json = @"
{
  "generatedAt": "$(Get-Date -Format 'yyyy-MM-ddTHH:mm:ss')",
  "total": $($rows.Count),
  "summary": [$(($summaryLines -join ','))],
  "legacyCandidate": [$(($legacyLines -join ','))],
  "controllersZeroUi": [$(($orphanLines -join ','))]
}
"@
Set-Content -Path $jsonPath -Value $json -Encoding UTF8

Write-Host 'Written:'
Write-Host "  $csvPath"
Write-Host "  $mdPath"
Write-Host "  $jsonPath"
Write-Host 'Summary:'
$byTag | ForEach-Object { Write-Host ("  {0}: {1}" -f $_.Name, $_.Count) }
Write-Host ("  Controllers with zero ui-used: {0}" -f $orphanCtrls.Count)
