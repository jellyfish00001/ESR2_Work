$csv = Import-Csv (Join-Path $PSScriptRoot '..\..\temp\code-cleanup\cleanup-inventory.csv')
Write-Host "=== Inventory $(Get-Date -Format 'yyyy-MM-dd HH:mm') ==="
Write-Host "Total blocks: $($csv.Count)"
foreach ($g in ($csv | Group-Object eligible)) {
    Write-Host "  eligible=$($g.Name): $($g.Count)"
}
foreach ($g in ($csv | Group-Object status)) {
    Write-Host "  status=$($g.Name): $($g.Count)"
}
foreach ($g in ($csv | Group-Object risk)) {
    Write-Host "  risk=$($g.Name): $($g.Count)"
}
$api = @($csv | Where-Object { $_.file -like 'api/*' })
$ui = @($csv | Where-Object { $_.file -like 'ui/*' })
Write-Host "api blocks: $($api.Count), ui blocks: $($ui.Count)"
$elig = @($csv | Where-Object { $_.eligible -eq 'True' })
Write-Host "Eligible total: $($elig.Count) (api: $(@($elig | Where-Object { $_.file -like 'api/*' }).Count), ui: $(@($elig | Where-Object { $_.file -like 'ui/*' }).Count))"
Write-Host "--- Eligible L1/L2 sample files ---"
$elig | Group-Object file | Sort-Object Count -Descending | Select-Object -First 15 | ForEach-Object {
    Write-Host "  $($_.Name): $($_.Count) blocks"
}
