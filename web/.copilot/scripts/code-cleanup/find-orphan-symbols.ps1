# =============================================================================
# find-orphan-symbols.ps1 — Phase 2 孤兒符號掃描（repo 內引用計數 + git 歷史）
# =============================================================================
param(
    [string[]]$Symbols = @('PermissionAttributeBK', 'StatisticsDto')
)

$ErrorActionPreference = 'Stop'
$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
$GitRoot = Resolve-Path (Join-Path $WebRoot '..')
$OutDir = Join-Path $WebRoot '.copilot\temp\code-cleanup'
$Cutoff = '2026-03-02'
if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir -Force | Out-Null }

$results = @()
foreach ($sym in $Symbols) {
    $hits = @()
    Get-ChildItem -Path (Join-Path $WebRoot 'api'), (Join-Path $WebRoot 'ui\src') -Recurse -Include '*.cs', '*.ts' -File |
        Where-Object { $_.FullName -notmatch '\\(bin|obj|node_modules)\\' } |
        ForEach-Object {
            $filePath = $_.FullName
            $pattern = [regex]::Escape($sym)
            $m = Select-String -LiteralPath $filePath -Pattern $pattern -AllMatches -ErrorAction SilentlyContinue
            foreach ($x in $m) {
                $hits += [ordered]@{
                    file = $filePath.Replace($WebRoot.Path + '\', '').Replace('\', '/')
                    line = $x.LineNumber
                    text = $x.Line.Trim()
                }
            }
        }
    $prev = $ErrorActionPreference
    $ErrorActionPreference = 'SilentlyContinue'
    $recentGit = git -C $GitRoot log -1 --since=$Cutoff --format=%ci -S"$sym" -- web/ 2>$null
    $ErrorActionPreference = $prev
    $results += [ordered]@{
        symbol          = $sym
        refCount        = $hits.Count
        hits            = $hits
        recentGitActivity = [bool]$recentGit
        eligibleForRemoval = ($hits.Count -le 1 -and -not $recentGit)
    }
}

$outPath = Join-Path $OutDir 'orphan-symbols.json'
($results | ConvertTo-Json -Depth 6) | Set-Content -Path $outPath -Encoding UTF8
Write-Host "Written $outPath"
$results | ForEach-Object { Write-Host "$($_.symbol): refs=$($_.refCount) eligible=$($_.eligibleForRemoval)" }
