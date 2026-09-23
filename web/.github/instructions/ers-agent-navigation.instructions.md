---
applyTo: "**"
description: "ERS Agent 導航—任務開始讀 AGENTS.md 與 manifest，避免全庫掃描"
---

# Agent 導航（ERS）

任務開始前：

1. 優先讀 `.copilot/MAP.md`（一頁地圖）或 `.copilot/AGENTS.md`
2. 需要最新頁／API 表：`scan-report.md` 或 `manifests/*`（索引：`manifests/README.md`）
3. 查庫 → `ers-db-readonly`；畫面驗證 → **先問** → health check → Browser 操作 + Playwright 診斷（見 `guides/ui-verify.md`、MAP §3）
4. 依任務讀 `manifests/crosswalk.json`、`god-files.json` 或 `guides/ui.md` / `guides/api.md`
5. 用 `@folder` / `@file` 定位，**避免**廣泛 `@Codebase`
6. `god-files.json` 所列檔案：**禁止**無故全文讀取；用 grep/符號搜尋 + 局部 read

維護索引：`powershell -ExecutionPolicy Bypass -File .copilot/scripts/cursor-scan/scan.ps1`
