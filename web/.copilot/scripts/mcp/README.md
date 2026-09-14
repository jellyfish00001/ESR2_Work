# VS Code Copilot MCP wrappers（ERS）

此目錄提供與 Cursor 同等的 MCP 啟動腳本，供 [`.vscode/mcp.json`](../../../.vscode/mcp.json) 使用。

| Script | MCP id | 用途 |
|--------|--------|------|
| `run-db-readonly.ps1` | `ers-db-readonly` | PostgreSQL 唯讀查詢（QAS/PRD） |
| `run-playwright.ps1` | `ers-playwright` | 前端 UI 操作、截圖與快照 |
| `run-angular-mcp.ps1` | `angular-cli` | Angular CLI MCP（read-only） |
| `run-npx-node22.ps1` | `context7` 等 | 以 Node >= 20 執行 npx MCP |
| `resolve-mcp-node.ps1` | 共用 | 解析 Node >= 20 安裝路徑 |

## 主要環境變數

- `ERS_MCP_NODE_DIR`
- `ERS_DB_READONLY`
- `ERS_DB_READONLY_TARGET` (`qas` / `prd`)
- `ERS_DB_SSLMODE` (`no-verify|require|verify-ca|verify-full|disable`)
- `ERS_UI_BASE_URL`
- `ERS_PLAYWRIGHT_HEADED`
