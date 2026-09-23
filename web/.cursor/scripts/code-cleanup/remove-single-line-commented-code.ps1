# =============================================================================

# remove-single-line-commented-code.ps1 — 移除 // 註解程式區塊（安全模式）

# - 只處理 //（排除 /// XML doc、/** JSDoc）

# - 以連續 // 區塊為單位整段刪除

# - 保留原始檔案編碼

# =============================================================================

param([switch]$WhatIf)



$ErrorActionPreference = 'Stop'

. (Join-Path $PSScriptRoot 'comment-cleanup-common.ps1')



$WebRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')

$GitRoot = Resolve-Path (Join-Path $WebRoot '..')

$CutoffDate = [DateTime]'2026-03-02'



function Test-EligibleFile([string]$RelFile) {

    $gitPath = "web/$($RelFile -replace '\\', '/')"

    $prev = $ErrorActionPreference

    $ErrorActionPreference = 'SilentlyContinue'

    $ci = git -C $GitRoot log -1 --format=%ci -- $gitPath 2>$null

    $ErrorActionPreference = $prev

    if (-not $ci) { return $false }

    $dt = [DateTime]::Parse($ci.Substring(0, 19))

    return $dt -le $CutoffDate

}



$removedTotal = 0

$fileCount = 0

Get-ChildItem -Path (Join-Path $WebRoot 'api\src'), (Join-Path $WebRoot 'ui\src') -Recurse -Include '*.cs', '*.ts' -File |

    Where-Object { $_.FullName -notmatch '\\(bin|obj|node_modules|dist|Migrations|test|tests)\\' } |

    ForEach-Object {

        $rel = $_.FullName.Replace($WebRoot.Path + '\', '').Replace('\', '/')

        if (-not (Test-EligibleFile $rel)) { return }

        $lines, $encoding, $usesCrLf = Read-SourceLines $_.FullName

        $filtered, $removed = Remove-CommentedCodeBlocks $lines

        if ($removed -gt 0) {

            $fileCount++

            $removedTotal += $removed

            if (-not $WhatIf) {

                Write-SourceLines $_.FullName $filtered $encoding $usesCrLf

            }

            Write-Host "$rel : $removed lines (block)"

        }

    }

Write-Host "Total: $removedTotal lines from $fileCount files"


