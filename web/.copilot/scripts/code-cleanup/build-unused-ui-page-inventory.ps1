# =============================================================================
# build-unused-ui-page-inventory.ps1
# Phase 3-A: orphan pages / ghost menus / legacy app/pages modules
#
# Run from web/:
#   powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-ui-page-inventory.ps1
# =============================================================================
$ErrorActionPreference = 'Stop'
$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
$OutDir = Join-Path $WebRoot '.copilot\temp\code-cleanup'
$UiSrc = Join-Path $WebRoot 'ui\src\app'
$RoutingFile = Join-Path $UiSrc 'ERS-Pages\ERSPages-routing.module.ts'
$MenuFile = Join-Path $UiSrc 'shared\constants\menu-config.const.ts'
$PagesRoot = Join-Path $UiSrc 'ERS-Pages'
$LegacyPages = Join-Path $UiSrc 'pages'
$AppRouting = Join-Path $UiSrc 'app-routing.module.ts'
if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir -Force | Out-Null }

function Get-Utf8Text([string]$path) {
    return Get-Content -LiteralPath $path -Raw -Encoding UTF8
}

$routingText = Get-Utf8Text $RoutingFile
$menuText = Get-Utf8Text $MenuFile
$appRoutingText = Get-Utf8Text $AppRouting

# Route paths from ERSPages-routing
$routePaths = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
[regex]::Matches($routingText, "path:\s*'([^']+)'") | ForEach-Object {
    $p = $_.Groups[1].Value
    if ($p) { [void]$routePaths.Add($p) }
}

# Import folder hints: from './folder/...'
$routedFolders = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
[regex]::Matches($routingText, "from\s+'(\./[^']+)'") | ForEach-Object {
    $imp = $_.Groups[1].Value.TrimStart('./')
    $folder = ($imp -split '/')[0]
    if ($folder -and $folder -notmatch '\.ts$') { [void]$routedFolders.Add($folder) }
}

# Menu urls: 'ers/xxx'
$menuPaths = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
[regex]::Matches($menuText, "url:\s*'ers/([^']+)'") | ForEach-Object {
    [void]$menuPaths.Add($_.Groups[1].Value)
}

# Programmatic navigation across ui/src
$navPaths = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
Get-ChildItem -Path (Join-Path $WebRoot 'ui\src') -Recurse -Include *.ts,*.html | ForEach-Object {
    $t = Get-Content -LiteralPath $_.FullName -Raw -Encoding UTF8
    if (-not $t) { return }
    [regex]::Matches($t, "navigateByUrl\(\s*['`"]ers/([^'`"\?\#]+)") | ForEach-Object {
        $seg = ($_.Groups[1].Value -split '/')[0]
        if ($seg) { [void]$navPaths.Add($seg) }
    }
    [regex]::Matches($t, "routerLink\s*=\s*['`"]/?ers/([^'`"\?\#]+)") | ForEach-Object {
        $seg = ($_.Groups[1].Value -split '/')[0]
        if ($seg) { [void]$navPaths.Add($seg) }
    }
    [regex]::Matches($t, "['`"]ers/'?\s*\+\s*") | ForEach-Object { } # dynamic; ignore
}

$rows = New-Object System.Collections.Generic.List[object]
$id = 0

# ERS-Pages folders with component
Get-ChildItem -LiteralPath $PagesRoot -Directory | ForEach-Object {
    if ($_.Name -eq '_components') { return }
    $hasComp = @(Get-ChildItem -LiteralPath $_.FullName -Filter '*.component.ts' -File -ErrorAction SilentlyContinue).Count -gt 0
    if (-not $hasComp) { return }
    $folder = $_.Name
    $inRouteFolder = $routedFolders.Contains($folder)
    # Also match if any route path equals folder name
    $inRoutePath = $routePaths.Contains($folder)
    $inMenu = $menuPaths.Contains($folder)
    $inNav = $navPaths.Contains($folder)
    $tag = 'ok'
    if (-not $inRouteFolder -and -not $inRoutePath) { $tag = 'folder-orphan' }
    elseif (($inRouteFolder -or $inRoutePath) -and -not $inMenu) { $tag = 'routed-no-menu' }
    $id++
    $rows.Add([pscustomobject]@{
        Id           = ('UIP-{0:D4}' -f $id)
        Kind         = 'ers-page'
        Name         = $folder
        InRouting    = ($inRouteFolder -or $inRoutePath)
        InMenu       = $inMenu
        InNavHint    = $inNav
        Tag          = $tag
        Suggested    = $(if ($tag -eq 'folder-orphan') { 'review-delete' } elseif ($tag -eq 'routed-no-menu') { 'keep' } else { 'keep' })
        Notes        = ''
    })
}

# Ghost menus: menu path not in routes
foreach ($m in ($menuPaths | Sort-Object)) {
    if ($routePaths.Contains($m)) { continue }
    $id++
    $rows.Add([pscustomobject]@{
        Id           = ('UIP-{0:D4}' -f $id)
        Kind         = 'ghost-menu'
        Name         = $m
        InRouting    = $false
        InMenu       = $true
        InNavHint    = $navPaths.Contains($m)
        Tag          = 'ghost-menu'
        Suggested    = 'hold-or-product'
        Notes        = 'menu url without ERSPages route'
    })
}

# Legacy app/pages/*
Get-ChildItem -LiteralPath $LegacyPages -Directory -ErrorAction SilentlyContinue | ForEach-Object {
    $name = $_.Name
    $mounted = $appRoutingText -match [regex]::Escape($name) -or $name -eq 'login'
    # login is imported via LoginModule in app.module, not always path name in app-routing
    if ($name -eq 'login') { $mounted = $true }
    $id++
    $rows.Add([pscustomobject]@{
        Id           = ('UIP-{0:D4}' -f $id)
        Kind         = 'legacy-pages-module'
        Name         = $name
        InRouting    = $mounted
        InMenu       = $false
        InNavHint    = $false
        Tag          = $(if ($mounted) { 'live-legacy' } else { 'legacy-pages-module' })
        Suggested    = $(if ($mounted) { 'keep' } else { 'delete-package' })
        Notes        = $(if ($mounted) { 'kept (login)' } else { 'not loaded in app-routing' })
    })
}

# routed paths with no menu (extra from path list)
foreach ($p in ($routePaths | Sort-Object)) {
    if ($menuPaths.Contains($p)) { continue }
    $exists = $rows | Where-Object { $_.Kind -eq 'ers-page' -and $_.Name -eq $p }
    if ($exists) { continue }
    $id++
    $rows.Add([pscustomobject]@{
        Id           = ('UIP-{0:D4}' -f $id)
        Kind         = 'route-only'
        Name         = $p
        InRouting    = $true
        InMenu       = $false
        InNavHint    = $navPaths.Contains($p)
        Tag          = 'routed-no-menu'
        Suggested    = 'keep'
        Notes        = 'route path without menu leaf'
    })
}

$csv = Join-Path $OutDir 'unused-ui-page-inventory.csv'
$json = Join-Path $OutDir 'unused-ui-page-inventory.json'
$md = Join-Path $OutDir 'unused-ui-page-inventory.md'
$rows | Export-Csv -LiteralPath $csv -NoTypeInformation -Encoding UTF8
$rows | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $json -Encoding UTF8

$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine('# Unused UI page inventory')
[void]$sb.AppendLine('')
[void]$sb.AppendLine(('Generated: {0}' -f (Get-Date -Format 'yyyy-MM-dd HH:mm')))
[void]$sb.AppendLine(('Routes: {0}; Menu leaves: {1}; Rows: {2}' -f $routePaths.Count, $menuPaths.Count, $rows.Count))
[void]$sb.AppendLine('')
[void]$sb.AppendLine('| Id | Kind | Name | Tag | Suggested | Notes |')
[void]$sb.AppendLine('|----|------|------|-----|-----------|-------|')
foreach ($r in $rows) {
    if ($r.Tag -eq 'ok') { continue }
    [void]$sb.AppendLine(('| {0} | {1} | `{2}` | {3} | {4} | {5} |' -f $r.Id, $r.Kind, $r.Name, $r.Tag, $r.Suggested, $r.Notes))
}
Set-Content -LiteralPath $md -Value $sb.ToString() -Encoding UTF8

Write-Host ("Wrote {0} rows -> {1}" -f $rows.Count, $OutDir)
$rows | Group-Object Tag | ForEach-Object { Write-Host ("  {0}: {1}" -f $_.Name, $_.Count) }
