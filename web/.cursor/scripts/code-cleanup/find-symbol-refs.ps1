# =============================================================================
# find-symbol-refs.ps1 — repo 內符號引用計數（Phase 2）
# 用法：powershell -File find-symbol-refs.ps1 -Symbol "GetStatisticsData"
# =============================================================================
param(
    [Parameter(Mandatory = $true)]
    [string]$Symbol,
    [string[]]$SearchPaths = @('api', 'ui/src')
)

$ErrorActionPreference = 'Stop'
$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')

$hits = @()
foreach ($sp in $SearchPaths) {
    $root = Join-Path $WebRoot $sp
    if (-not (Test-Path $root)) { continue }
    Get-ChildItem -Path $root -Recurse -Include '*.cs', '*.ts', '*.html' -File |
        Where-Object { $_.FullName -notmatch '\\(bin|obj|node_modules|dist)\\' } |
        ForEach-Object {
            $matches = Select-String -LiteralPath $_.FullName -Pattern [regex]::Escape($Symbol) -AllMatches -ErrorAction SilentlyContinue
            foreach ($m in $matches) {
                $rel = $_.FullName.Replace($WebRoot.Path + '\', '').Replace('\', '/')
                $hits += [ordered]@{
                    file = $rel
                    line = $m.LineNumber
                    text = $m.Line.Trim()
                }
            }
        }
}

$result = [ordered]@{
    symbol    = $Symbol
    refCount  = $hits.Count
    hits      = $hits
}
$result | ConvertTo-Json -Depth 5
