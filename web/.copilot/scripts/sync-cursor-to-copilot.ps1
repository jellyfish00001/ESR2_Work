# Sync .cursor norms to .copilot mirror and .github/instructions
# Source of truth: .cursor (read-only). Do not write under .cursor
$ErrorActionPreference = "Stop"
$utf8NoBom = New-Object System.Text.UTF8Encoding($false)

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$cursorRoot = Join-Path $repoRoot ".cursor"
$copilotRoot = Join-Path $repoRoot ".copilot"
$githubInstrDir = Join-Path $repoRoot ".github\instructions"
$cursorIgnorePath = Join-Path $repoRoot ".cursorignore"
$copilotIgnorePath = Join-Path $repoRoot ".copilotignore"

function Write-Utf8NoBom([string]$Path, [string]$Text) {
    $dir = Split-Path -Parent $Path
    if (-not (Test-Path $dir)) {
        New-Item -ItemType Directory -Path $dir -Force | Out-Null
    }
    [System.IO.File]::WriteAllText($Path, $Text, $utf8NoBom)
}

function Copy-MirrorTree([string]$RelDir) {
    $src = Join-Path $cursorRoot $RelDir
    $dst = Join-Path $copilotRoot $RelDir
    if (-not (Test-Path $src)) {
        Write-Output "SKIP-MISSING $RelDir"
        return
    }
    if (-not (Test-Path $dst)) {
        New-Item -ItemType Directory -Path $dst -Force | Out-Null
    }
    & robocopy $src $dst /E /R:0 /W:0 /NFL /NDL /NJH /NJS /NC /NS /NP | Out-Null
    $code = $LASTEXITCODE
    if ($code -ge 8) {
        throw "robocopy failed for $RelDir exit=$code"
    }
    Write-Output "MIRRORED $RelDir"
}

function Update-CursorPathsInFile([string]$Path) {
    $ext = [System.IO.Path]::GetExtension($Path).ToLowerInvariant()
    $textExts = @(".md", ".mdc", ".json", ".ps1", ".txt", ".yml", ".yaml")
    if ($textExts -notcontains $ext) {
        return
    }
    $raw = [System.IO.File]::ReadAllText($Path, $utf8NoBom)
    $new = $raw.Replace(".cursor/", ".copilot/").Replace(".cursor\", ".copilot\")
    if ($new -ne $raw) {
        Write-Utf8NoBom $Path $new
    }
}

function Sync-InstructionsFromMdc {
    if (-not (Test-Path $githubInstrDir)) {
        New-Item -ItemType Directory -Path $githubInstrDir -Force | Out-Null
    }
    $srcDir = Join-Path $cursorRoot "rules"
    $count = 0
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
        # Body may mention .cursor; keep as-is for instructions (paths refer to project layout)
        # Optionally rewrite for VS Code readers browsing instructions alone
        $body = $body.Replace(".cursor/", ".copilot/").Replace(".cursor\", ".copilot\")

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
        else {
            $applyTo = $globs.Replace('.cursor/', '.copilot/')
        }
        $alwaysApply = $meta -match '(?m)^alwaysApply:\s*true\s*$'
        $yamlFields = @('---')
        if ($alwaysApply -or -not [string]::IsNullOrWhiteSpace($globs)) {
            $yamlFields += 'applyTo: ' + (ConvertTo-Json -InputObject $applyTo -Compress)
        }
        $yamlFields += 'description: ' + (ConvertTo-Json -InputObject $desc -Compress)
        $yamlFields += @('---', '')
        $yaml = $yamlFields -join "`n"
        $newText = $yaml + "`n" + $body
        if (-not $newText.EndsWith("`n")) {
            $newText += "`n"
        }
        $target = Join-Path $githubInstrDir ($_.BaseName + ".instructions.md")
        Write-Utf8NoBom $target $newText
        $count++
        Write-Output "INSTRUCTION $target"
    }
    Write-Output "INSTRUCTIONS_COUNT $count"
}

function Sync-CopilotIgnore {
    if (-not (Test-Path $cursorIgnorePath)) {
        Write-Output "SKIP .copilotignore: no .cursorignore"
        return
    }
    $lines = Get-Content $cursorIgnorePath -Encoding UTF8
    $out = New-Object System.Collections.Generic.List[string]
    foreach ($line in $lines) {
        $trim = $line.Trim()
        if ($trim -eq ".copilot/" -or $trim -eq ".copilot") {
            continue
        }
        $out.Add($line)
    }
    if (-not ($out.Contains('.cursor/') -or $out.Contains('.cursor'))) {
        $out.Add('.cursor/')
    }
    $text = ($out -join "`n") + "`n"
    Write-Utf8NoBom $copilotIgnorePath $text
    Write-Output "WROTE $copilotIgnorePath"
}

Write-Output "REPO $repoRoot"
Write-Output "==== mirror trees ===="
foreach ($d in @("rules", "guides", "manifests", "records", "tasks", "image", "skills")) {
    Copy-MirrorTree $d
}
foreach ($sourceDirectory in (Get-ChildItem (Join-Path $cursorRoot 'scripts') -Directory)) {
    Copy-MirrorTree ('scripts/' + $sourceDirectory.Name)
}
Get-ChildItem (Join-Path $cursorRoot 'scripts') -File | ForEach-Object {
    Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $copilotRoot ('scripts/' + $_.Name)) -Force
}
Get-ChildItem (Join-Path $copilotRoot 'rules') -Filter '*.mdc' | Where-Object {
    -not (Test-Path (Join-Path $cursorRoot ('rules/' + $_.Name)))
} | ForEach-Object {
    $oldInstruction = Join-Path $githubInstrDir ($_.BaseName + '.instructions.md')
    if (Test-Path $oldInstruction) { Remove-Item -LiteralPath $oldInstruction }
    Remove-Item -LiteralPath $_.FullName
}

Write-Output "==== entry files ===="
foreach ($f in @("AGENTS.md", "MAP.md", "USER.md", "scan-report.md")) {
    $src = Join-Path $cursorRoot $f
    $dst = Join-Path $copilotRoot $f
    if (-not (Test-Path $src)) {
        Write-Output "SKIP-MISSING $f"
        continue
    }
    Copy-Item -Force $src $dst
    Update-CursorPathsInFile $dst
    Write-Output "COPIED $f"
}

Write-Output "==== rewrite paths under mirrored trees ===="
$rewriteRoots = @("rules", "guides", "manifests", "records", "tasks", "skills")
foreach ($d in $rewriteRoots) {
    $root = Join-Path $copilotRoot $d
    if (-not (Test-Path $root)) { continue }
    Get-ChildItem $root -Recurse -File | ForEach-Object {
        Update-CursorPathsInFile $_.FullName
    }
}
Get-ChildItem (Join-Path $cursorRoot 'scripts') -Recurse -File | ForEach-Object {
    $relativePath = $_.FullName.Substring($cursorRoot.Length + 1)
    Update-CursorPathsInFile (Join-Path $copilotRoot $relativePath)
}
if (Test-Path (Join-Path $cursorRoot 'skills')) {
    & robocopy (Join-Path $copilotRoot 'skills') (Join-Path $repoRoot '.github/skills') /E /R:0 /W:0 /NFL /NDL /NJH /NJS /NC /NS /NP | Out-Null
    if ($LASTEXITCODE -ge 8) { throw 'Skill copy failed' }
}

Write-Output "==== instructions ===="
Sync-InstructionsFromMdc

Write-Output "==== copilotignore ===="
Sync-CopilotIgnore

Write-Output "DONE"