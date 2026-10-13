# =============================================================================
# 腳本：scan.ps1（前後端專案地圖掃描）
# -----------------------------------------------------------------------------
# 用途：
#   掃描 web 工作區的 ERS-Pages、HttpApi Controllers、共用元件與大檔案，
#   重產 .copilot/manifests/*.json 與 .copilot/scan-report.md，供 Agent／人導航
# 執行（在 web/ 根目錄）：
#   pwsh -NoProfile -ExecutionPolicy Bypass -File .copilot/scripts/cursor-scan/scan.ps1
# 產物：
#   manifests/ui-pages.json、crosswalk.json、api-routes.json、
#   god-files.json、shared-components.json、scan-report.md
# 注意：
#   crosswalk 內簽核／命名例外（rq104、cashcarry 等）含腳本內 manual override，
#   改邏輯時勿整段刪除；本腳本不覆寫 MAP.md / AGENTS.md
# 相關：.copilot/MAP.md、scripts/cursor-scan/README.md
# =============================================================================

$ErrorActionPreference = 'Stop'
$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
$CursorDir = Join-Path $WebRoot '.cursor'
$ManifestDir = Join-Path $CursorDir 'manifests'

if (-not (Test-Path $ManifestDir)) {
    New-Item -ItemType Directory -Path $ManifestDir -Force | Out-Null
}

function Get-RelativePath([string]$FullPath) {
    return $FullPath.Replace($WebRoot.Path + [IO.Path]::DirectorySeparatorChar, '').Replace('\', '/')
}

function Get-LineCount([string]$FilePath) {
    if (-not (Test-Path $FilePath)) { return 0 }
    return (Get-Content -LiteralPath $FilePath -ErrorAction SilentlyContinue | Measure-Object -Line).Lines
}

function Test-ExtendsBaseComponent([string]$FilePath) {
    $content = Get-Content -LiteralPath $FilePath -Raw -ErrorAction SilentlyContinue
    return ($content -match 'extends\s+BaseComponent')
}

# --- UI pages (top-level ERS-Pages route components) ---
$routingFile = Join-Path $WebRoot 'ui/src/app/ERS-Pages/ERSPages-routing.module.ts'
$routingContent = Get-Content -LiteralPath $routingFile -Raw
$routeMatches = [regex]::Matches($routingContent, "path:\s*'([^']+)',\s*component:\s*(\w+)")
$routes = @{}
foreach ($m in $routeMatches) {
    $routes[$m.Groups[1].Value] = $m.Groups[2].Value
}

$uiPages = @()
$ersPagesRoot = Join-Path $WebRoot 'ui/src/app/ERS-Pages'
Get-ChildItem -Path $ersPagesRoot -Directory | ForEach-Object {
    $dirName = $_.Name
    if ($dirName -eq '_components' -or $dirName -eq 'classes') { return }
    $compFile = Join-Path $_.FullName "$dirName.component.ts"
    if (-not (Test-Path $compFile)) {
        $alt = Get-ChildItem -Path $_.FullName -Filter '*.component.ts' -File | Select-Object -First 1
        if ($alt) { $compFile = $alt.FullName }
        else { return }
    }
    $relPath = Get-RelativePath $compFile
    $lines = Get-LineCount $compFile
    $category = 'other'
    if ($dirName -match '^(rq|form)\d') { $category = 'requisition' }
    elseif ($dirName -match '^bd') { $category = 'base-data' }
    elseif ($dirName -match 'finance|account|payment|advance') { $category = 'finance' }
    elseif ($dirName -match 'report') { $category = 'report' }

    $uiPages += [ordered]@{
        pageId     = $dirName
        route      = if ($routes.ContainsKey($dirName)) { $dirName } else { $null }
        component  = [IO.Path]::GetFileNameWithoutExtension($compFile)
        path       = $relPath
        lines      = $lines
        category   = $category
        baseComponent = (Test-ExtendsBaseComponent $compFile)
    }
}
$uiPages = $uiPages | Sort-Object pageId

# --- url.const.ts crosswalk (SaveRq/SubmitRq) ---
$urlConstFile = Join-Path $WebRoot 'ui/src/app/shared/const/url.const.ts'
$urlContent = Get-Content -LiteralPath $urlConstFile -Raw
$urlMatches = [regex]::Matches($urlContent, '(SaveRq\w+|SubmitRq\w+):\s*''(/api/[^'']+)''')

$cashToRq = @{}
$urlEntries = @{}
foreach ($m in $urlMatches) {
    $key = $m.Groups[1].Value
    $url = $m.Groups[2].Value
    $urlEntries[$key] = $url
    if ($key -match '^Save(Rq\w+)$') {
        $rqId = $Matches[1].ToLower()
        if (-not $cashToRq.ContainsKey($rqId)) {
            $cashToRq[$rqId] = @{ urls = @(); controller = $null; domain = $null }
        }
        $cashToRq[$rqId].urls += $key
        if ($url -match '/api/(\w+)/') {
            $ctrlBase = $Matches[1]
            $ctrlName = if ($ctrlBase -match '^[a-z]') {
                ($ctrlBase.Substring(0,1).ToUpper() + $ctrlBase.Substring(1)) + 'Controller'
            } else { $ctrlBase + 'Controller' }
            $cashToRq[$rqId].controller = $ctrlName
            $domainBase = $ctrlBase -replace 'Controller$',''
            if ($domainBase -match '^Cash(\d|[X])') {
                $cashToRq[$rqId].domain = ($domainBase.Substring(0,1).ToUpper() + $domainBase.Substring(1)) + 'DomainService'
            } elseif ($domainBase -ieq 'CashX') {
                $cashToRq[$rqId].domain = 'CashXDomainService'
            } elseif ($domainBase -imatch '^cash(\d)a?$') {
                $norm = $domainBase.Substring(0,1).ToUpper() + $domainBase.Substring(1)
                $cashToRq[$rqId].domain = $norm + 'DomainService'
            }
        }
    }
}

# Manual overrides for sign-only / special pages
$manualCrosswalk = @{
    rq104 = @{
        note       = 'Sign/review page; uses Cash + ApprovalFlow + Application partial update'
        controller = @('CashController', 'ApprovalFlowController', 'ApplicationController')
        domain     = @('ApplicationDomainService', 'ApprovalFlowDomainService', 'CashCarryDetailDomainService')
        urls       = @('GetFormData', 'SignApi', 'RejectApi', 'UpdateCashDetailData')
    }
    rq204 = @{
        note       = 'Sign page; ApprovalFlow centric'
        controller = @('ApprovalFlowController', 'CashController')
        domain     = @('ApprovalFlowDomainService')
        urls       = @('SignApi', 'GetFormData')
    }
    rq501 = @{
        note       = 'SaveRq501 in url.const maps to cash4 (naming legacy)'
        controller = 'Cash4Controller'
        domain     = 'Cash4DomainService'
        urls       = @('SaveRq501', 'SubmitRq501')
    }
    rq801 = @{
        controller = 'Cash5Controller'
        domain     = 'Cash5DomainService'
        urls       = @('SaveRq801', 'SubmitRq801')
    }
    bd002 = @{
        note       = 'BD fin approver maintenance'
        controller = 'FinReviewController'
        domain     = 'FinApproverDomainService'
        urls       = @('QueryBd002', 'MaintainBd002', 'EditBd002')
    }
    cashcarry = @{
        note       = 'Shared carry table component + backend detail services'
        controller = 'CashCarrydetailController'
        domain     = @('CashCarryDetailDomainService', 'CashCarryHeadDetailDomainService')
        urls       = @('GetCashCarryDetailData', 'SaveCashCarryHeadAndDetail', 'UpdateCashCarrydetailData')
    }
}

$crosswalk = @{}
foreach ($entry in $cashToRq.GetEnumerator() | Sort-Object Name) {
    $rqId = $entry.Key
    $page = $uiPages | Where-Object { $_.pageId -eq $rqId } | Select-Object -First 1
    $crosswalk[$rqId] = [ordered]@{
        ui         = if ($page) { $page.path } else { $null }
        lines      = if ($page) { $page.lines } else { $null }
        controller = $entry.Value.controller
        domain     = $entry.Value.domain
        urls       = ($entry.Value.urls | Sort-Object -Unique)
    }
}
# Merge manual overrides (sign pages, BD, CashCarry)
foreach ($entry in $manualCrosswalk.GetEnumerator() | Sort-Object Name) {
    $rqId = $entry.Key
    $page = $uiPages | Where-Object { $_.pageId -eq $rqId } | Select-Object -First 1
    $item = [ordered]@{
        controller = $entry.Value.controller
        domain     = $entry.Value.domain
        urls       = $entry.Value.urls
    }
    if ($entry.Value.note) { $item.note = $entry.Value.note }
    if ($page) {
        $item.ui = $page.path
        $item.lines = $page.lines
    } elseif ($rqId -eq 'cashcarry') {
        $ccPath = 'ui/src/app/shared/components/common/CashCarrytable/CashCarrytable.component.ts'
        $item.ui = $ccPath
        $item.lines = (Get-LineCount (Join-Path $WebRoot $ccPath))
    }
    $crosswalk[$rqId] = $item
}

# --- API controllers ---
$controllersDir = Join-Path $WebRoot 'api/src/ERS.HttpApi/Controllers'
$apiRoutes = @()
Get-ChildItem -Path $controllersDir -Filter '*Controller.cs' | ForEach-Object {
    $content = Get-Content -LiteralPath $_.FullName -Raw
    $className = $_.BaseName
    $routeBase = $null
    if ($content -match '\[Route\("api/\[controller\]"\)\]') {
        $routeBase = '/api/' + ($className -replace 'Controller$','')
    } elseif ($content -match '\[Route\("([^"]+)"\)\]') {
        $routeBase = $Matches[1]
    }
    $endpoints = @()
    $httpMatches = [regex]::Matches($content, '\[Http(Get|Post|Put|Delete)(?:\("([^"]*)"\))?\]')
    foreach ($hm in $httpMatches) {
        $method = $hm.Groups[1].Value.ToUpper()
        $sub = $hm.Groups[2].Value
        $path = if ($routeBase) {
            if ($sub) { "$routeBase/$sub" } else { $routeBase }
        } else { $sub }
        if ($endpoints.Count -lt 12) {
            $endpoints += @{ method = $method; path = $path }
        }
    }
    $domainGuess = ($className -replace 'Controller$','') + 'DomainService'
    $domainFile = Join-Path $WebRoot "api/src/ERS.Domain/DomainServices/$domainGuess.cs"
    $apiRoutes += [ordered]@{
        controller = $className
        file       = Get-RelativePath $_.FullName
        routeBase  = $routeBase
        domain     = if (Test-Path $domainFile) { $domainGuess } else { $null }
        endpoints  = $endpoints
    }
}
$apiRoutes = $apiRoutes | Sort-Object controller

# --- God files ---
$godThreshold = 1500
$godFiles = @()
@(
    (Join-Path $WebRoot 'ui/src'),
    (Join-Path $WebRoot 'api/src')
) | ForEach-Object {
    Get-ChildItem -Path $_ -Recurse -Include '*.ts','*.cs' -File |
        Where-Object {
            $_.FullName -notmatch '\\node_modules\\|\\dist\\|\\bin\\|\\obj\\|\\Migrations\\'
        } |
        ForEach-Object {
            $lines = Get-LineCount $_.FullName
            if ($lines -ge $godThreshold) {
                $godFiles += [ordered]@{
                    path  = Get-RelativePath $_.FullName
                    lines = $lines
                }
            }
        }
}
$godFiles = $godFiles | Sort-Object { -$_.lines }

# --- Shared components ---
$sharedRoot = Join-Path $WebRoot 'ui/src/app/shared/components'
$sharedComponents = @()
Get-ChildItem -Path $sharedRoot -Recurse -Filter '*.component.ts' | ForEach-Object {
    $rel = Get-RelativePath $_.FullName
    $layer = 'common'
    if ($rel -match '/atoms/') { $layer = 'atoms' }
    elseif ($rel -match '/molecules/') { $layer = 'molecules' }
    elseif ($rel -match '/common/') { $layer = 'common' }
    $sharedComponents += [ordered]@{
        name  = $_.BaseName -replace '\.component$',''
        path  = $rel
        layer = $layer
        lines = (Get-LineCount $_.FullName)
    }
}
$sharedComponents = $sharedComponents | Sort-Object name

# --- Write JSON manifests ---
$meta = @{ generatedAt = (Get-Date -Format 'yyyy-MM-ddTHH:mm:ss'); webRoot = 'web' }

@{
    meta  = $meta
    pages = $uiPages
} | ConvertTo-Json -Depth 6 | Set-Content -Path (Join-Path $ManifestDir 'ui-pages.json') -Encoding UTF8

@{
    meta        = $meta
    crosswalk   = $crosswalk
} | ConvertTo-Json -Depth 8 | Set-Content -Path (Join-Path $ManifestDir 'crosswalk.json') -Encoding UTF8

@{
    meta        = $meta
    controllers = $apiRoutes
} | ConvertTo-Json -Depth 8 | Set-Content -Path (Join-Path $ManifestDir 'api-routes.json') -Encoding UTF8

@{
    meta       = $meta
    threshold  = $godThreshold
    files      = $godFiles
} | ConvertTo-Json -Depth 6 | Set-Content -Path (Join-Path $ManifestDir 'god-files.json') -Encoding UTF8

@{
    meta       = $meta
    components = $sharedComponents
} | ConvertTo-Json -Depth 6 | Set-Content -Path (Join-Path $ManifestDir 'shared-components.json') -Encoding UTF8

# --- Category rollups ---
# OrderedDictionary items need indexer access for Group-Object
$categoryCounts = $uiPages | Group-Object { $_['category'] } | Sort-Object Name | ForEach-Object {
    [ordered]@{ category = $_.Name; count = $_.Count }
}
$controllersWithDomain = @($apiRoutes | Where-Object { $_['domain'] }).Count
$sharedByLayer = $sharedComponents | Group-Object { $_['layer'] } | Sort-Object Name | ForEach-Object {
    [ordered]@{ layer = $_.Name; count = $_.Count }
}

# UI pages one-liners for human map (sorted by category then pageId)
$uiPageRows = ($uiPages | Sort-Object { $_['category'] }, { $_['pageId'] } | ForEach-Object {
    $route = if ($_['route']) { $_['route'] } else { '-' }
    $bc = if ($_['baseComponent']) { 'Y' } else { 'N' }
    '| {0} | {1} | {2} | {3} | {4} | {5} |' -f $_['pageId'], $route, $_['category'], $_['lines'], $bc, $_['path']
}) -join "`n"

$ctrlRows = ($apiRoutes | ForEach-Object {
    $dom = if ($_['domain']) { $_['domain'] } else { '-' }
    $rb = if ($_['routeBase']) { $_['routeBase'] } else { '-' }
    '| {0} | {1} | {2} |' -f $_['controller'], $rb, $dom
}) -join "`n"

$catRows = ($categoryCounts | ForEach-Object {
    '| {0} | {1} |' -f $_['category'], $_['count']
}) -join "`n"
$layerRows = ($sharedByLayer | ForEach-Object {
    '| {0} | {1} |' -f $_['layer'], $_['count']
}) -join "`n"

# Precompute dynamic tables (avoid fragile nested quoting in report template)
$godRows = ($godFiles | Select-Object -First 15 | ForEach-Object {
    '| {0} | {1} |' -f $_.lines, $_.path
}) -join "`n"

$crosswalkRows = ($crosswalk.GetEnumerator() | Sort-Object Name | ForEach-Object {
    $c = $_.Value.controller
    $cStr = if ($c -is [array]) { ($c -join ', ') } else { $c }
    $d = $_.Value.domain
    $dStr = if ($d -is [array]) { ($d -join ', ') } else { $d }
    '| {0} | {1} | {2} | {3} |' -f $_.Key, $_.Value.ui, $cStr, $dStr
}) -join "`n"

$generatedAt = Get-Date -Format 'yyyy-MM-dd HH:mm:ss'
$uiCount = $uiPages.Count
$cwCount = $crosswalk.Count
$apiCount = $apiRoutes.Count
$godCount = $godFiles.Count
$sharedCount = $sharedComponents.Count
$godThresholdShow = $godThreshold

# --- scan-report.md (string builder; UTF-8 file write) ---
$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine('# ERS Cursor Scan Report')
[void]$sb.AppendLine('')
[void]$sb.AppendLine("Generated: $generatedAt")
[void]$sb.AppendLine('')
[void]$sb.AppendLine('Human map: [MAP.md](MAP.md) | Agent entry: [AGENTS.md](AGENTS.md) | Manifests: [manifests/README.md](manifests/README.md)')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('## Summary')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('| Item | Count |')
[void]$sb.AppendLine('|------|-------|')
[void]$sb.AppendLine("| UI pages (ERS-Pages dirs) | $uiCount |")
[void]$sb.AppendLine("| Crosswalk entries | $cwCount |")
[void]$sb.AppendLine("| API controllers | $apiCount |")
[void]$sb.AppendLine("| Controllers with DomainService file | $controllersWithDomain |")
[void]$sb.AppendLine("| God files (>= $godThresholdShow lines) | $godCount |")
[void]$sb.AppendLine("| Shared components | $sharedCount |")
[void]$sb.AppendLine('')
[void]$sb.AppendLine('## UI pages by category')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('| Category | Count |')
[void]$sb.AppendLine('|----------|-------|')
[void]$sb.AppendLine($catRows)
[void]$sb.AppendLine('')
[void]$sb.AppendLine('## Shared components by layer')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('| Layer | Count |')
[void]$sb.AppendLine('|-------|-------|')
[void]$sb.AppendLine($layerRows)
[void]$sb.AppendLine('')
[void]$sb.AppendLine('## Hands / eyes (MCP)')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('| Need | MCP id | Guide |')
[void]$sb.AppendLine('|------|--------|-------|')
[void]$sb.AppendLine('| DB / rno check | `ers-db-readonly` | [guides/db-readonly.md](guides/db-readonly.md) |')
[void]$sb.AppendLine('| UI screenshot / verify | health check → `cursor-ide-browser` + `ers-playwright` | [guides/ui-verify.md](guides/ui-verify.md) |')
[void]$sb.AppendLine('| Angular CLI docs | `angular-cli` | scripts/cursor-mcp |')
[void]$sb.AppendLine('| Library docs | `context7` | - |')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('Env split: [guides/environment-parameters.md](guides/environment-parameters.md)')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('## God Files (top 15)')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('| Lines | Path |')
[void]$sb.AppendLine('|-------|------|')
[void]$sb.AppendLine($godRows)
[void]$sb.AppendLine('')
[void]$sb.AppendLine('## Crosswalk (rq / sign / cashcarry)')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('| Page | UI | Controller | Domain |')
[void]$sb.AppendLine('|------|-----|------------|--------|')
[void]$sb.AppendLine($crosswalkRows)
[void]$sb.AppendLine('')
[void]$sb.AppendLine('## UI pages (all ERS-Pages)')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('| pageId | route | category | lines | BaseComponent | path |')
[void]$sb.AppendLine('|--------|-------|----------|-------|---------------|------|')
[void]$sb.AppendLine($uiPageRows)
[void]$sb.AppendLine('')
[void]$sb.AppendLine('## API controllers')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('| Controller | Route base | Domain (if file exists) |')
[void]$sb.AppendLine('|------------|------------|-------------------------|')
[void]$sb.AppendLine($ctrlRows)
[void]$sb.AppendLine('')
[void]$sb.AppendLine('## Suggested .cursorignore')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('```')
[void]$sb.AppendLine('ui/dist/')
[void]$sb.AppendLine('ui/node_modules/')
[void]$sb.AppendLine('api/**/bin/')
[void]$sb.AppendLine('api/**/obj/')
[void]$sb.AppendLine('api/**/Migrations/')
[void]$sb.AppendLine('**/*.min.js')
[void]$sb.AppendLine('ui/src/**/*.spec.ts')
[void]$sb.AppendLine('```')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('## Regenerate')
[void]$sb.AppendLine('')
[void]$sb.AppendLine('```powershell')
[void]$sb.AppendLine('pwsh -NoProfile -ExecutionPolicy Bypass -File .copilot/scripts/cursor-scan/scan.ps1')
[void]$sb.AppendLine('```')
[void]$sb.AppendLine('')

$reportPath = Join-Path $CursorDir 'scan-report.md'
[System.IO.File]::WriteAllText($reportPath, $sb.ToString(), [System.Text.UTF8Encoding]::new($false))

Write-Host "Scan complete. Manifests written to $ManifestDir"
Write-Host "Report: $reportPath"
