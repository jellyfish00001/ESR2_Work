# ERS 2.0 VS Code Copilot 規則入口

回覆語言預設使用繁體中文（zh-TW）。

開始任務時，先讀 [.copilot/AGENTS.md](../.copilot/AGENTS.md) 或 [.copilot/MAP.md](../.copilot/MAP.md) 與對應 instruction 檔，避免全庫掃描。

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
- 文件：`ers-markdown-images`；Office 讀轉驗見 skill `document-layer`

## 放置規範（VS Code Copilot）

1. **可被 Copilot 自動套用的規則**：放在 `.github/instructions/*.instructions.md`。
2. **導航、地圖、個人偏好、任務索引、掃描報表**：放在 `.copilot/`（如 `MAP.md`、`AGENTS.md`、`USER.md`、`scan-report.md`、`manifests/`、`guides/`、`records/`）。
3. **MCP wrapper 腳本**：放在 `.copilot/scripts/mcp/`，由 `.vscode/mcp.json` 指向。
4. `.copilot/rules/*.mdc` 視為來源鏡像；實際生效以 `.github/instructions/*.instructions.md` 為準。
5. 可探索的技能放在 `.github/skills/<name>/SKILL.md`；`.copilot/skills/` 保留知識庫副本。

## Cursor 用語對應

知識庫保留來源規範語意；涉及編輯器功能時依下列方式執行，不假設 Cursor 工具在 VS Code 可用。

- `cursor-ide-browser`／Browser：使用本次工作階段提供的瀏覽器工具；沒有時使用 `ers-playwright` 或依指南降級。
- `ReadLints`：使用 VS Code 診斷或專案既有 lint 命令。
- Cursor Plan／`/goal`／`/loop`：使用 Copilot 的對話計畫與待辦工具；不得另建 `tasks.md` 作進度紀錄，也不得擴大已批准範圍。
- `@file`／`@folder`：使用明確檔案、資料夾附件或局部搜尋與讀取。
- MCP 實際啟動設定以 `.vscode/mcp.json` 為準；不因同步規範而覆寫連線或憑證設定。

## 與 Cursor 同步

規範來源為 `.cursor/`（唯讀，勿在 Copilot 側手改正文）。更新後請執行：

```powershell
powershell -ExecutionPolicy Bypass -File .copilot/scripts/sync-cursor-to-copilot.ps1
```

腳本會鏡像 `.copilot` 知識庫並重生 `.github/instructions`。詳見 [.copilot/README.md](../.copilot/README.md)。
