---
applyTo: "**"
description: "ERS Agent 導航—任務開始讀 AGENTS.md 與 manifest，避免全庫掃描"
---

# Agent 導航（ERS）

任務開始前：

1. 優先讀 `.copilot/MAP.md`（一頁地圖）或 `.copilot/AGENTS.md`
2. 需要最新頁／API 表：`scan-report.md` 或 `manifests/*`（索引：`manifests/README.md`）
3. 查庫／畫面驗證 → 見 `rules/ers-agent-hands-eyes.mdc` 指向的指南
4. 依任務讀 `manifests/crosswalk.json`、`god-files.json` 或 `guides/ui.md` / `guides/api.md`
5. 用 `@folder` / `@file` 定位，**避免**廣泛 `@Codebase`
6. `god-files.json` 所列檔案：**禁止**無故全文讀取；用 grep/符號搜尋 + 局部 read

維護索引：`pwsh -NoProfile -ExecutionPolicy Bypass -File .copilot/scripts/cursor-scan/scan.ps1`
