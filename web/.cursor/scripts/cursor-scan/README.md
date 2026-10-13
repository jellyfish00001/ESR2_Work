# Regenerate ERS Cursor manifests

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File .cursor/scripts/cursor-scan/scan.ps1
```

`scan.ps1` 檔案**頂部有中文說明**（用途、產物、注意事項），可單獨開啟查看。

## Outputs

| Path | Content |
|------|---------|
| `.cursor/manifests/ui-pages.json` | ERS-Pages inventory |
| `.cursor/manifests/crosswalk.json` | rq ↔ API ↔ Domain |
| `.cursor/manifests/api-routes.json` | Controllers + sample endpoints |
| `.cursor/manifests/god-files.json` | ≥1500 line files |
| `.cursor/manifests/shared-components.json` | shared UI components |
| `.cursor/scan-report.md` | Human tables (categories, all pages, all controllers, MCP pointers) |

Navigation (not overwritten by scan):

- `.cursor/MAP.md` — entry map
- `.cursor/manifests/README.md` — JSON field guide
- `.cursor/AGENTS.md` — agent workflow
- `.cursor/guides/*.md` — hand-written how-to; point to manifests instead of copying page／controller tables

After adding pages or controllers, re-run and review `crosswalk.json` manual overrides (e.g. `rq104`, `cashcarry`).
