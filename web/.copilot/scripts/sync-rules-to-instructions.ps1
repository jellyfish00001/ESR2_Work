# Prefer: sync-cursor-to-copilot.ps1 (full mirror + instructions)
$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$srcDir = Join-Path $repoRoot ".cursor\rules"
$dstDir = Join-Path $repoRoot ".github\instructions"

$utf8NoBom = New-Object System.Text.UTF8Encoding($false)

Get-ChildItem $srcDir -Filter "*.mdc" | ForEach-Object {
    $raw = [System.IO.File]::ReadAllText($_.FullName, $utf8NoBom)
    $m = [System.Text.RegularExpressions.Regex]::Match(
        $raw,
        "(?s)^---\r?\n(.*?)\r?\n---\r?\n(.*)$"
    )

    if (-not $m.Success) {
        Write-Output "SKIP $($_.Name): no frontmatter"
        return
    }

    $meta = $m.Groups[1].Value
    $body = $m.Groups[2].Value.TrimStart()

    $desc = ""
    $globs = ""

    foreach ($line in ($meta -split "`r?`n")) {
        if ($line -match "^description:\s*(.*)$") {
            $desc = $Matches[1].Trim().Trim('"')
        }
        if ($line -match "^globs:\s*(.*)$") {
            $globs = $Matches[1].Trim().Trim('"')
        }
    }

    if ([string]::IsNullOrWhiteSpace($desc)) {
        $desc = $_.BaseName
    }

    if ([string]::IsNullOrWhiteSpace($globs)) {
        $applyTo = "**"
    }
    elseif ($globs.Contains(",")) {
        $applyTo = "**/*"
    }
    else {
        $applyTo = $globs
    }

    $yaml = @(
        "---",
        "applyTo: `"$applyTo`"",
        "description: `"$desc`"",
        "---",
        ""
    ) -join "`n"

    $newText = $yaml + "`n" + $body + "`n"

    $target = Join-Path $dstDir ($_.BaseName + ".instructions.md")
    [System.IO.File]::WriteAllText($target, $newText, $utf8NoBom)
    Write-Output "UPDATED $target"
}
