# Cursor MCP helpers (ERS)

Wrappers force **Node ≥ 20** (nvm) so MCP works even when the Angular toolchain stays on Node 18.

導航總圖：[`../../MAP.md`](../../MAP.md) · 設定：[`../../mcp.json`](../../mcp.json)

| Script | MCP id | 看什麼 | Requires |
|--------|--------|--------|----------|
| `run-db-readonly.ps1` | `ers-db-readonly` | **後端 DB 唯讀** | `ERS_DB_READONLY` **or** Host `appsettings` 註解 `*_read`；`ERS_DB_READONLY_TARGET=qas\|prd`（default `qas`） |
| `run-playwright.ps1` | `ers-playwright` | **前端畫面** | 本機 UI；profile `.copilot/temp/pw-profile`；optional `ERS_UI_BASE_URL` / `ERS_PLAYWRIGHT_*` |
| `run-angular-mcp.ps1` | `angular-cli` | Angular 文件／慣例 | Node ≥ 20；優先本地 CLI+mcp，否則 `npx @angular/cli@20.3.25`（勿浮點 `@20`） |
| `run-npx-node22.ps1` | `context7` 等 | 第三方 docs | 其餘需 npx 的 MCP；共用 `resolve-mcp-node.ps1` |
| `resolve-mcp-node.ps1` | （共用） | 解析 Node ≥ 20 目錄 | 被其他腳本 `. ` 引用，非獨立入口 |

各 `.ps1` **檔案頂部**有完整中文用途／環境變數說明，可單獨開啟查看。

操作細節：[`guides/db-readonly.md`](../../guides/db-readonly.md)、[`guides/ui-verify.md`](../../guides/ui-verify.md)、[`guides/environment-parameters.md`](../../guides/environment-parameters.md)。
