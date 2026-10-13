# Shared helpers for commented-code cleanup scripts

$script:CodeLinePattern = '(public|private|protected|export|async|function|\[Http|Task<|Task |return |var |const |if\s*\(|await |\.subscribe\(|=>)'

function Test-IsExcludedCommentLine {
    param([string]$Line)
    $t = $Line.TrimStart()
    if ($t -match '^///(?!/)') { return $true }
    if ($t -match '^/\*\*') { return $true }
    if ($t -match '^//\s*(TODO|FIXME|NOTE|HACK|XXX)\b') { return $true }
    return $false
}

function Test-IsSingleSlashCommentLine {
    param([string]$Line)
    if ([string]::IsNullOrWhiteSpace($Line)) { return $false }
    if (Test-IsExcludedCommentLine $Line) { return $false }
    # // 程式註解（含 //// 區段標題），排除 /// XML doc
    return $Line -match '^\s*//(?:[^/]|/{2,})'
}

function Test-IsCommentedCodeLine {
    param([string]$Line)
    if (-not (Test-IsSingleSlashCommentLine $Line)) { return $false }
    $code = ($Line -replace '^\s*//+\s*', '').Trim()
    if ($code -match '^[A-Z]:\s') { return $false }
    if ($code -match '^Step\s+\d+[:.]?\s') { return $false }
    if ($code -match '^\d+\.\s') { return $false }
    # 註解掉的 attribute / decorator → doc
    if ($code -match '^\[(Comment|Column|StringLength|MaxLength|Required|Http|Route|Authorize|Permission|Table|Key|ForeignKey|NotMapped|JsonProperty|Obsolete|Display|Fact|Theory|MemberData|FromBody|FromQuery|ApiController|Swagger|Abp|WrapResult|UnitOfWork|Audited|RemoteService|BindProperty|NonAction|ActionName|Area|SuppressMessage|GeneratedCode|DebuggerHidden|Editable|ReadOnly|DefaultValue)\b') { return $false }
    # 區段標題（全大寫識別 + 括號說明）→ doc
    if ($code -match '^[A-Z][A-Z0-9_ ]+\s*(\(|$|--|//)') { return $false }
    # 中文開頭一律視為說明 doc（但若整行含明顯程式結構則仍算 code）
    if ($code -match '^[\u4e00-\u9fa5]' -and $code -notmatch '[;{}=]' -and $code -notmatch '\b(await|return|if|for|foreach|new|var|const)\b') { return $false }
    # 需有明確 code 特徵才判為註解程式
    if ($Line -match $script:CodeLinePattern) { return $true }
    if ($code -match '^(public|private|protected|internal|static|async|await|return|var|const|let|if|for|foreach|while|switch|try|catch|throw|new|using|import|export|class|interface|enum|namespace)\b') { return $true }
    if ($code -match '\bcatch\s*\(') { return $true }
    if ($code -match '(GetAsync|PostAsync|PutAsync|DeleteAsync|DeserializeObject|SerializeObject|\.Subscribe\(|\.Where\(|\.Select\(|\.FirstOrDefault|\.ToList|\.Add\(|\.Remove\(|\.Insert\(|\.Update\(|\.Delete\(|\.AsNoTracking\(|WithDetailsAsync)') { return $true }
    # Type name = ... / name = ...
    if ($code -match '^[a-zA-Z_]\w*(\s+[a-zA-Z_]\w*)?\s*=') { return $true }
    if ($code -match '^[a-zA-Z_]\w*\s*\(') { return $true }
    # LINQ / fluent 延續行
    if ($code -match '^\.') { return $true }
    if ($code -match '^[a-zA-Z_]\w*\.[a-zA-Z_]') { return $true }
    if ($code -match '^[\{\}]') { return $true }
    if ($code -match '[\{\}]\s*;?\s*$') { return $true }
    if ($code -match ';\s*$') { return $true }
    if ($code -match '^\)$' -or $code -match '^\),?$') { return $true }
    return $false
}

function Get-CommentLineKind {
    param([string]$Line)
    if (-not (Test-IsSingleSlashCommentLine $Line)) { return $null }
    if (Test-IsCommentedCodeLine $Line) { return 'code' }
    return 'doc'
}

function Get-CommentRangeKind {
    param(
        [string[]]$Lines,
        [int]$StartIndex,
        [int]$EndIndex
    )
    $hasCode = $false
    $hasDoc = $false
    for ($i = $StartIndex; $i -le $EndIndex; $i++) {
        $kind = Get-CommentLineKind $Lines[$i]
        if ($kind -eq 'code') { $hasCode = $true }
        elseif ($kind -eq 'doc') { $hasDoc = $true }
        else { return $null }
    }
    if ($hasCode) { return 'code' }
    if ($hasDoc) { return 'doc' }
    return $null
}

function Test-CommentBlockLinesMatch {
    param(
        [string[]]$Lines,
        [int]$StartIndex,
        [int]$EndIndex,
        [string]$ExpectedKind = 'code'
    )
    for ($i = $StartIndex; $i -le $EndIndex; $i++) {
        if (-not (Test-IsSingleSlashCommentLine $Lines[$i])) {
            return $false
        }
    }
    if ($ExpectedKind -eq 'all') { return $true }
    $rangeKind = Get-CommentRangeKind $Lines $StartIndex $EndIndex
    return $rangeKind -eq $ExpectedKind
}

function Expand-CommentBlockRange {
    param(
        [string[]]$Lines,
        [int]$StartIndex,
        [int]$EndIndex,
        [switch]$SameKindOnly
    )
    $seedKind = $null
    if ($SameKindOnly) {
        $seedKind = Get-CommentLineKind $Lines[$StartIndex]
        if (-not $seedKind) { return $StartIndex, $EndIndex }
    }
    $start = $StartIndex
    while ($start -gt 0) {
        $prev = $Lines[$start - 1]
        if ([string]::IsNullOrWhiteSpace($prev)) { break }
        if (-not (Test-IsSingleSlashCommentLine $prev)) { break }
        if ($SameKindOnly -and (Get-CommentLineKind $prev) -ne $seedKind) { break }
        $start--
    }
    $end = $EndIndex
    while ($end + 1 -lt $Lines.Count) {
        $next = $Lines[$end + 1]
        if ([string]::IsNullOrWhiteSpace($next)) { break }
        if (-not (Test-IsSingleSlashCommentLine $next)) { break }
        if ($SameKindOnly -and (Get-CommentLineKind $next) -ne $seedKind) { break }
        $end++
    }
    return $start, $end
}

function Expand-ContiguousCommentRange {
    param(
        [string[]]$Lines,
        [int]$StartIndex,
        [int]$EndIndex
    )
    return Expand-CommentBlockRange $Lines $StartIndex $EndIndex
}

function Test-IsValidUtf8Bytes {
    param([byte[]]$Bytes)
    if ($Bytes.Length -eq 0) { return $true }
    $utf8Strict = New-Object System.Text.UTF8Encoding $false, $true
    try {
        $null = $utf8Strict.GetString($Bytes)
        return $true
    } catch {
        return $false
    }
}

function Get-FileTextEncoding {
    param([string]$FilePath)
    $bytes = [System.IO.File]::ReadAllBytes($FilePath)
    if ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF) {
        return [System.Text.UTF8Encoding]::new($true)
    }
    if (Test-IsValidUtf8Bytes $bytes) {
        return [System.Text.UTF8Encoding]::new($false)
    }
    return [System.Text.Encoding]::GetEncoding(54936)
}

function Read-SourceLines {
    param([string]$FilePath)
    $encoding = Get-FileTextEncoding $FilePath
    $bytes = [System.IO.File]::ReadAllBytes($FilePath)
    $text = $encoding.GetString($bytes)
    $usesCrLf = $text -match "`r`n"
    if ($text.Length -eq 0) { return @(), $encoding, $usesCrLf }
    $normalized = $text -replace "`r`n", "`n" -replace "`r", "`n"
    $lines = $normalized -split "`n", -1
    if ($lines.Count -gt 0 -and $lines[-1] -eq '') {
        $lines = $lines[0..($lines.Count - 2)]
    }
    if ($lines.Count -gt 0 -and $lines[0].Length -gt 0 -and [int][char]$lines[0][0] -eq 0xFEFF) {
        $lines[0] = $lines[0].Substring(1)
    }
    return $lines, $encoding, $usesCrLf
}

function Get-NormalizedCommentText {
    param([string]$Line)
    return (($Line -replace '^\s*//+\s*', '').Trim())
}

function Find-CommentBlockNearLine {
    param(
        [string[]]$Lines,
        [int]$ExpectedStartIndex,
        [string]$SampleText,
        [string]$ExpectedKind = 'code',
        [int]$SearchRadius = 40
    )
    $needle = (Get-NormalizedCommentText (($SampleText -split '\s*\|\s*')[0])).Trim()
    if ([string]::IsNullOrWhiteSpace($needle)) {
        $start = $ExpectedStartIndex
        $end = $ExpectedStartIndex
        $start, $end = Expand-ContiguousCommentRange $Lines $start $end
        if (Test-CommentBlockLinesMatch $Lines $start $end $ExpectedKind) {
            return $start, $end
        }
        return $null, $null
    }
    $from = [Math]::Max(0, $ExpectedStartIndex - $SearchRadius)
    $to = [Math]::Min($Lines.Count - 1, $ExpectedStartIndex + $SearchRadius)
    for ($i = $from; $i -le $to; $i++) {
        if (-not (Test-IsSingleSlashCommentLine $Lines[$i])) { continue }
        $lineText = Get-NormalizedCommentText $Lines[$i]
        if ($lineText -ne $needle -and -not $lineText.StartsWith($needle) -and -not $needle.StartsWith($lineText)) { continue }
        $start = $i
        $end = $i
        # 連續 // 若含 code，整段視為 code（含上方說明標題），避免瑞士起司殘片
        $start, $end = Expand-ContiguousCommentRange $Lines $start $end
        if (Test-CommentBlockLinesMatch $Lines $start $end $ExpectedKind) {
            return $start, $end
        }
    }
    return $null, $null
}

function Write-SourceLines {
    param(
        [string]$FilePath,
        [string[]]$Lines,
        [System.Text.Encoding]$Encoding,
        [bool]$UsesCrLf
    )
    $newline = if ($UsesCrLf) { "`r`n" } else { "`n" }
    $content = ($Lines -join $newline)
    if ($Lines.Count -gt 0) { $content += $newline }
    [System.IO.File]::WriteAllText($FilePath, $content, $Encoding)
}

function Remove-CommentedCodeBlocks {
    param([string[]]$Lines)
    $result = New-Object System.Collections.Generic.List[string]
    $removed = 0
    $i = 0
    while ($i -lt $Lines.Count) {
        if (Test-IsSingleSlashCommentLine $Lines[$i]) {
            $start = $i
            $end = $i
            $start, $end = Expand-ContiguousCommentRange $Lines $start $end
            $rangeKind = Get-CommentRangeKind $Lines $start $end
            if ($rangeKind -eq 'code') {
                $removed += ($end - $start + 1)
                $i = $end + 1
                continue
            }
        }
        $result.Add($Lines[$i])
        $i++
    }
    return $result.ToArray(), $removed
}
