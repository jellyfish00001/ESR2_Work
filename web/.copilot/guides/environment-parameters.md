# 環境與參數來源（前端／後端／Agent DB）

三條管道分開，**勿混用**。總覽地圖：[`../MAP.md`](../MAP.md)。細節連線步驟見 `db-readonly.md` / `ui-verify.md`。

## 1. 前端驗證（Playwright MCP）

| 變數 | 用途 | 預設 |
|------|------|------|
| `ERS_UI_BASE_URL` | 本機 UI base | `http://localhost:4200` |
| `ERS_PLAYWRIGHT_HEADED` | `1` = 有頭瀏覽器（首次 SSO） | 無（headless） |
| `ERS_PLAYWRIGHT_PROFILE_DIR` | 持久化 browser profile | `.cursor/temp/pw-profile` |
| `ERS_PLAYWRIGHT_OUTPUT_DIR` | snapshot／截圖／console log | `.cursor/temp/screenshots` |
| `ERS_PLAYWRIGHT_BROWSER` | `chrome`｜`msedge`｜`chromium` | `chrome` |
| `ERS_MCP_NODE_DIR` | Node ≥ 20 目錄（含 `node.exe`） | nvm 最新 `v20+` |

- **實測（2026-07-30）**：UI `http://localhost:4200`；API `http://localhost:5000`（前端 console：`ersUrl loaded: http://localhost:5000`）。
- UI 程式與前端驗證 **不放** DB 密碼／連線字串；SSO 帳密僅在瀏覽器手動輸入，profile **不進 git**。
- Wrapper：`.cursor/scripts/cursor-mcp/run-playwright.ps1`

## 2. 後端執行期（應用程式）

- 設定檔：`api/src/ERS.Host/appsettings.json`（及 `appsettings.*.json`）；可用環境變數覆寫（ABP／ASP.NET 慣例）。
- 作用中的 `ConnectionStrings:Default` = **應用程式執行帳**（與 Agent 唯讀帳分離）。
- Agent 用的 `// AgentReadOnly QAS|PRD` 註解行 **必須保持註解**，不可當成應用程式 Default 啟用。

### 本機前後端啟動（Agent／人工）

| 服務 | 工作目錄 | 指令 | 位址 |
|------|----------|------|------|
| API | `api/src/ERS.Host` | `dotnet run --launch-profile ERS.Host` | `http://localhost:5000` |
| UI | `ui/` | `npm start` | `http://localhost:4200` |

- **埠 listen ≠ 使用者終端看得到 log**：Agent 長跑常在**另一個終端 session**；回覆時應說明可從終端下拉切 session，勿只說「已在跑」卻留使用者在空白 `PS` 分頁。
- 幫使用者測功能時：用獨立 shell 起 API／UI；埠被佔則先說明再處理（停舊程序或沿用並指到對應 session）。

## 3. Agent 唯讀 DB（MCP `ers-db-readonly`）

| 來源 | 說明 |
|------|------|
| **優先** `ERS_DB_READONLY` | `postgresql://...`（唯讀角色；勿提交）；缺 `sslmode` 時 wrapper 會補上 |
| **Fallback** | Host `appsettings` 註解的 `*_read` Default；`ERS_DB_READONLY_TARGET=qas\|prd`（預設 `qas`）。查無資料時改 `prd` 並**重啟** MCP（見 `db-readonly.md`） |
| `ERS_DB_SSLMODE` | `no-verify`（預設）\| `require`（+`uselibpqcompat`）\| `verify-ca`\| `verify-full`\| `disable` |
| Node | 同上，需 ≥ 20（`ERS_MCP_NODE_DIR` / nvm 最新 ≥20） |

- **僅 SELECT**；禁止寫入／DDL。日誌與 `verify-log.md` **禁止**寫入密碼或連線字串（stderr 只記 SSL mode）。
- Wrapper：`.cursor/scripts/cursor-mcp/run-db-readonly.ps1`

## 對照一句話

`ERS_UI_*`／`ERS_PLAYWRIGHT_*`＝畫面驗證；Host `Default`＝後端 runtime；`ERS_DB_READONLY`／註解 `*_read`＝Agent 查庫。
