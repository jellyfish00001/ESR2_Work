# 環境與參數來源（前端／後端／Agent DB）

三條管道分開，**勿混用**。總覽地圖：[`../MAP.md`](../MAP.md)。細節連線步驟見 `db-readonly.md` / `ui-verify.md`。

## 1. 前端驗證

### 主要：Cursor Browser（`cursor-ide-browser`）

| 項目 | 說明 |
|------|------|
| Base URL | `http://localhost:4200`（`ERS_UI_BASE_URL`） |
| 操作 | snapshot 定位與互動；關鍵節點截圖驗收 |
| 截圖目錄 | `.copilot/temp/screenshots/` |

### 輔助：Playwright MCP（`ers-playwright`）

| 用途 | 說明 |
|------|------|
| 診斷 | `browser_network_requests`、`browser_console_messages`、`browser_wait_for` |
| SSO | 持久化 profile `.copilot/temp/pw-profile` |
| 降級 | Browser MCP 不可用時代跑流程 |

| 變數 | 用途 | 預設 |
|------|------|------|
| `ERS_UI_BASE_URL` | 本機 UI base | `http://localhost:4200` |
| `ERS_PLAYWRIGHT_HEADED` | `1` = 有頭（首次 SSO） | headless |
| `ERS_PLAYWRIGHT_PROFILE_DIR` | SSO profile | `.copilot/temp/pw-profile` |
| `ERS_PLAYWRIGHT_OUTPUT_DIR` | 截圖／log | `.copilot/temp/screenshots` |
| `ERS_MCP_NODE_DIR` | Node ≥ 20 | nvm `v20+` |

Wrapper：`.copilot/scripts/cursor-mcp/run-playwright.ps1`

### 開測前 health check（必做，Shell）

```powershell
Invoke-WebRequest http://localhost:4200 -UseBasicParsing -TimeoutSec 5
Invoke-WebRequest http://localhost:5000/swagger/index.html -UseBasicParsing -TimeoutSec 5
```

失敗則不開瀏覽器；見 [ui-verify.md](./ui-verify.md)

## 2. 後端執行期（應用程式）

- 設定檔：`api/src/ERS.Host/appsettings.json`（及 `appsettings.*.json`）；可用環境變數覆寫（ABP／ASP.NET 慣例）。
- 作用中的 `ConnectionStrings:Default` = **應用程式執行帳**（與 Agent 唯讀帳分離）。
- Agent 用的 `// AgentReadOnly QAS|PRD` 註解行 **必須保持註解**，不可當成應用程式 Default 啟用。

### 本機前後端啟動（Agent／人工）

啟動腳本在 **`.copilot/scripts/local-dev/`**（勿放 `web/scripts/`）。Cursor 終端（已在 `web/`）請跑 `.ps1`，不要貼 `.cmd` 內容：

```powershell
.\.copilot\scripts\local-dev\start-all.ps1
.\.copilot\scripts\local-dev\start-all.ps1 -Keep
```

| 腳本 | 作用 | 位址 |
|------|------|------|
| `start-ui.ps1` | 前端（`npm start`） | `http://localhost:4200` |
| `start-api.ps1` | 後端（`dotnet run --launch-profile ERS.Host`） | `http://localhost:5000` |
| `start-all.ps1` | 兩邊各開新視窗 | 同上 |

- 預設重啟本專案行程；`-Keep` 才沿用已在跑的服務。細節見 [`../scripts/local-dev/README.md`](../scripts/local-dev/README.md)。
- **埠 listen ≠ 使用者終端看得到 log**：Agent 長跑常在**另一個終端 session**；回覆時應說明可從終端下拉切 session，勿只說「已在跑」卻留使用者在空白 `PS` 分頁。
- 幫使用者測功能時：優先請對方跑上述腳本；Agent 代起則用獨立 shell。

## 3. Agent 唯讀 DB（MCP `ers-db-readonly`）

| 來源 | 說明 |
|------|------|
| **優先** `ERS_DB_READONLY` | `postgresql://...`（唯讀角色；勿提交）；缺 `sslmode` 時 wrapper 會補上 |
| **Fallback** | Host `appsettings` 註解的 `*_read` Default；`ERS_DB_READONLY_TARGET=qas\|prd\|dev`（預設 `qas`）。`dev` 取 `erswwdev` Default（啟用中或註解皆可；無獨立 *_read）。查無資料時改 `prd` 並**重啟** MCP（見 `db-readonly.md`） |
| `ERS_DB_SSLMODE` | `no-verify`（預設）\| `require`（+`uselibpqcompat`）\| `verify-ca`\| `verify-full`\| `disable` |
| Node | 同上，需 ≥ 20（`ERS_MCP_NODE_DIR` / nvm 最新 ≥20） |

- **僅 SELECT**；禁止寫入／DDL。日誌與 `verify-log.md` **禁止**寫入密碼或連線字串（stderr 只記 SSL mode）。
- Wrapper：`.copilot/scripts/cursor-mcp/run-db-readonly.ps1`

## 對照一句話

`ERS_UI_*`／`ERS_PLAYWRIGHT_*`＝畫面驗證；Host `Default`＝後端 runtime；`ERS_DB_READONLY`／註解 `*_read`＝Agent 查庫。
