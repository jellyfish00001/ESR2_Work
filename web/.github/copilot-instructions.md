# ERS 2.0 VS Code Copilot 規則入口

回覆語言預設使用繁體中文（zh-TW）。

開始任務時，先讀 [AGENTS.md](../AGENTS.md) 與對應 instruction 檔，避免全庫掃描。

## 核心原則

1. 有單據狀態、入帳、rno 爭議時，先查 `ers-db-readonly`（先 QAS，查無再 PRD）。
2. UI 改動完成後先詢問是否驗證；流程為 health check → Browser 操作 + Playwright 診斷 + 關鍵截圖。未同意則提供人工步驟。
3. 禁止宣稱已查庫或已點測，除非工具有實際結果。
4. 僅在使用者明確要求時才 commit/push。
5. 變更範圍以需求為限，避免無關大規模重構與格式化。

## 規則對應

請依檔案路徑自動套用 `.github/instructions/*.instructions.md`：

- 導航與工作流：`ers-agent-*`
- 共用規範：`ers-project-standards`
- 前端：`ers-ui-*`
- 後端：`ers-api-*`
- 領域：`ers-cash-carry`
- 文件／Office：`ers-markdown-images`、`ers-office-docs-edit`

## 放置規範（VS Code Copilot）

1. **可被 Copilot 自動套用的規則**：放在 `.github/instructions/*.instructions.md`。
2. **導航、地圖、個人偏好、任務索引、掃描報表**：放在 `.copilot/`（如 `MAP.md`、`AGENTS.md`、`USER.md`、`scan-report.md`、`manifests/`、`guides/`、`records/`）。
3. **MCP wrapper 腳本**：放在 `.copilot/scripts/mcp/`，由 `.vscode/mcp.json` 指向。
4. `.copilot/rules/*.mdc` 視為來源鏡像；實際生效以 `.github/instructions/*.instructions.md` 為準。

## 與 Cursor 同步

規範來源為 `.cursor/`（唯讀，勿在 Copilot 側手改正文）。更新後請執行：

```powershell
powershell -ExecutionPolicy Bypass -File .copilot/scripts/sync-cursor-to-copilot.ps1
```

腳本會鏡像 `.copilot` 知識庫並重生 `.github/instructions`。詳見 [.copilot/README.md](../.copilot/README.md)。
