# Regenerate ERS Cursor manifests

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File .copilot/scripts/cursor-scan/scan.ps1
```

`scan.ps1` 檔案**頂部有中文說明**（用途、產物、注意事項），可單獨開啟查看。

## Outputs

| Path | Content |
|------|---------|
| `.copilot/manifests/ui-pages.json` | ERS-Pages inventory |
| `.copilot/manifests/crosswalk.json` | rq ↔ API ↔ Domain |
| `.copilot/manifests/api-routes.json` | Controllers + sample endpoints |
| `.copilot/manifests/god-files.json` | ≥1500 line files |
| `.copilot/manifests/shared-components.json` | shared UI components |
| `.copilot/scan-report.md` | Human tables (categories, all pages, all controllers, MCP pointers) |

Navigation (not overwritten by scan):

- `.copilot/MAP.md` — entry map
- `.copilot/manifests/README.md` — JSON field guide
- `.copilot/AGENTS.md` — agent workflow
- `.copilot/guides/*.md` — hand-written how-to; point to manifests instead of copying page／controller tables

After adding pages or controllers, re-run and review `crosswalk.json` manual overrides (e.g. `rq104`, `cashcarry`).
