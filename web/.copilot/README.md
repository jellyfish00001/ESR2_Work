# ERS VS Code Copilot 資產目錄

本目錄存放給 VS Code Copilot 使用的知識資產與工具腳本。

## 目錄用途

- `AGENTS.md`：Agent 任務入口與工作流。
- `MAP.md`：專案地圖與查找順序。
- `USER.md`：個人偏好（語言、驗證偏好、commit 習慣）。
- `scan-report.md`：掃描產生的總表。
- `manifests/`：機器可解析索引（crosswalk、api routes、god files 等）。
- `guides/`：短文指南（DB 唯讀、UI 驗證、領域名詞）。
- `tasks/`：需求或任務筆記。
- `scripts/mcp/`：VS Code MCP wrapper。
- `scripts/cursor-*`：原始掃描與 wrapper 參考腳本（保留鏡像）。
- `rules/`：Cursor 規則鏡像來源。
- `temp/`：執行產物暫存（可保留，不作為規範來源）。

## 規範生效位置

- 自動套用規則請維護在 `.github/instructions/*.instructions.md`。
- `.copilot/rules/*.mdc` 為來源鏡像，不是 VS Code Copilot 自動套用主入口。

## 維護建議

1. 先改 `.cursor/rules/*.mdc` 或直接改 `.github/instructions/*.instructions.md`。
2. 若來源改在 `.cursor/rules`，可執行 `scripts/sync-rules-to-instructions.ps1` 同步。
3. 變更路徑地圖後，重跑掃描腳本更新 `manifests/` 與 `scan-report.md`。
