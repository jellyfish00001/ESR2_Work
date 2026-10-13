# =============================================================================
# find-commented-blocks.ps1 — 掃描 *.cs / *.ts 候選 // 區塊（分 kind: code / doc）
# 執行（web/ 根）：powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/find-commented-blocks.ps1
# =============================================================================
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'comment-cleanup-common.ps1')

$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
$OutDir = Join-Path $WebRoot '.copilot\temp\code-cleanup'
if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir -Force | Out-Null }

function Get-CommentBlocks([string]$FilePath) {
    $lines, $null, $null = Read-SourceLines $FilePath
    $blocks = @()
    $i = 0
    while ($i -lt $lines.Count) {
        if (Test-IsSingleSlashCommentLine $lines[$i]) {
            $startIdx = $i
            $endIdx = $i
            # 連續 // 整段掃描；區內只要有 code 行就整段標 code（附帶說明標題）
            $startIdx, $endIdx = Expand-ContiguousCommentRange $lines $startIdx $endIdx
            $kind = Get-CommentRangeKind $lines $startIdx $endIdx
            $start = $startIdx + 1
            $endLine = $endIdx + 1
            if ($kind -and $endLine -ge $start) {
                $sampleLines = $lines[($start - 1)..([Math]::Min($endLine - 1, $start + 2))]
                $sampleText = ($sampleLines -join ' | ')
                if ($sampleText.Length -gt 120) { $sampleText = $sampleText.Substring(0, 120) }
                $blocks += [ordered]@{
                    file       = $FilePath.Replace($WebRoot.Path + '\', '').Replace('\', '/')
                    startLine  = $start
                    endLine    = $endLine
                    lineCount  = $endLine - $start + 1
                    kind       = $kind
                    sample     = $sampleText
                }
            }
            $i = $endIdx + 1
            continue
        }
        $i++
    }
    return $blocks
}

$extensions = @('*.cs', '*.ts')
$allBlocks = @()
foreach ($ext in $extensions) {
    Get-ChildItem -Path (Join-Path $WebRoot 'api'), (Join-Path $WebRoot 'ui\src') -Recurse -Filter $ext -File -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -notmatch '\\(bin|obj|node_modules|dist|Migrations)\\' } |
        ForEach-Object {
            $allBlocks += Get-CommentBlocks $_.FullName
        }
}

$jsonPath = Join-Path $OutDir 'commented-blocks-raw.json'
$allBlocks | ConvertTo-Json -Depth 5 | Set-Content -Path $jsonPath -Encoding UTF8
$codeCount = @($allBlocks | Where-Object { $_.kind -eq 'code' }).Count
$docCount = @($allBlocks | Where-Object { $_.kind -eq 'doc' }).Count
Write-Host "Found $($allBlocks.Count) blocks (code=$codeCount doc=$docCount) -> $jsonPath"
