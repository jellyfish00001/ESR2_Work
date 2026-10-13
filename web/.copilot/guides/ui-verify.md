# 前端操作驗證（Agent）

目標：在**使用者同意**下，以 **Browser 快操作 + Playwright 快診斷 + 關鍵截圖** 驗證本機前端。不是完整 E2E 套件。

走通後若流程需**重複／階段回歸**（尤其線上繳款）：依 [playwright-scripts.md](./playwright-scripts.md) 先把案例寫進 `web/playwright/plans/` 群組計畫（審核通過再）落成細粒度腳本，再以專案 npm scripts 重跑。

有 **Scenario ID** 時：先讀 [test-context/](./test-context/) 對應 Scenario（AR 已申請：[ar-submitted-scenarios.md](./test-context/ar-submitted-scenarios.md) → personas／test-data），再依本檔工具流程執行。

## 判定 vs Evidence（雙軌）

### Functional Result（Screenshot 不參與判定）

Health → Network／API → DOM／a11y → assertion → DB → `PASS`｜`FAIL`｜`DATA_NOT_AVAILABLE`

（`DATA_NOT_AVAILABLE`＝Fixture 找不到資料；非功能 FAIL；不得因此 INSERT。）

### Evidence Status（分開記錄）

Screenshot checkpoints → verify-log → API／DB 摘要 → `COMPLETE`｜`INCOMPLETE`

**硬規則**：缺截圖 → 只標 `evidence_status: INCOMPLETE`，**不得**把 `functional_result` 改成或解讀成 `FAIL`。

正式 Scenario：至少 1 張 final-state（檔名含 `run_id` timestamp，見 test-context Scenario 檔）；FAIL 另留 failure-state。截圖仍限驗收節點（不每 click）。

---

## 工具分工（混合策略）

| 階段 | 工具 | 做什麼 | 不做什麼 |
|------|------|--------|----------|
| **0. 開測前** | Shell health check | 確認 UI／API 已就緒（<10 秒） | 服務未就緒時不開瀏覽器 |
| **1. 走流程** | Cursor **Browser**（`cursor-ide-browser`） | `browser_navigate`、**`browser_snapshot`** 定位、`browser_click`／`browser_type`／`browser_fill` | 每步截圖；長時間空等畫面變化 |
| **2. 卡住／異常** | **`ers-playwright`** | `browser_network_requests`、`browser_console_messages`、`browser_wait_for`（短 timeout） | 取代 Browser 做一般點擊（除非 Browser 不可用） |
| **3. 深層狀態** | Browser **`browser_cdp`** | `Runtime.evaluate`、DOM query（spinner、disabled、錯誤文案） | 用 CDP 做 click／type（改用專用 browser_* 工具） |
| **4. 視覺驗收** | Browser **`browser_take_screenshot`** | 劇本**開始前／結束後**各 1 張（必要時中間 1 張） | 每個欄位、每次點擊都截圖 |
| **5. SSO 持久化** | Playwright profile | `.copilot/temp/pw-profile` 重用登入 | 把帳密寫進 repo |

**原則**：Browser 負責**快與順**；Playwright 負責**錯誤訊號**（network／console）；截圖只在**驗收節點**。

---

## 何時驗證

1. 畫面／流程改完後：**先問使用者**是否要 Agent 驗證
2. **同意**才啟動；可附 2–5 步人工自測步驟供對方選擇
3. **未同意**：不開自動化；勿假裝已測
4. 使用者主動要求驗證、回歸、截圖時：直接依下方流程

## 前提

1. 前端：`start-ui.ps1` → `http://localhost:4200`；API：`start-api.ps1` → `http://localhost:5000`
2. Cursor **Browser Testing** 已啟用（`cursor-ide-browser`）
3. `ers-playwright` 建議一併啟用（診斷用；Node ≥ 20）
4. UI base URL 可設 `ERS_UI_BASE_URL` 覆寫

公司電腦擋自動化或 Node 不足 → 見 AGENTS「降級」，改列人工步驟。

---

## 步驟 0：開測前檢查（必做）

**在開啟任何瀏覽器分頁之前**，用 Shell 快速確認（單次 timeout ≤ 5 秒）：

```powershell
# UI（期望 HTTP 200）
Invoke-WebRequest http://localhost:4200 -UseBasicParsing -TimeoutSec 5
# API（期望 HTTP 200；swagger 或 health）
Invoke-WebRequest http://localhost:5000/swagger/index.html -UseBasicParsing -TimeoutSec 5
```

| 結果 | 動作 |
|------|------|
| 任一失敗 | **停止**；回報 `error_class: preflight`／`api_down`／`ui_down`；建議重啟 `start-api.ps1`／`start-ui.ps1`；**不進瀏覽器空等** |
| 本次改動含 `api/**` | 確認 Host 已重啟（見 `AGENTS.md` 工作流）後再測 |
| 有 `rno`／單據狀態爭議 | **先** `ers-db-readonly` 查庫，再開 UI |

---

## 步驟 1～4：標準驗證流程

```text
0. health check（UI + API）
1. [可選] 查庫確認單據／主檔狀態
2. Browser：navigate → lock → snapshot 走流程（操作間用 snapshot，不用截圖）
3. 流程結束：screenshot 1～2 張 → 圖片判讀驗收
4. unlock → verify-log → 請使用者確認
```

### Browser：lock／navigate 順序

- 尚無分頁：`browser_navigate` → `browser_lock` → 操作 → unlock
- 已有分頁：`browser_tabs` 確認 → `browser_lock` → 操作 → unlock
- **禁止**在 `browser_navigate` 之前 lock

### Browser：操作要點

- **互動一律用 `browser_snapshot` 取 ref**，再 click／type／fill
- **截圖僅用於驗收**（見上方分工表）；snapshot 失敗時先重抓 ref，不要立刻截圖重試
- Angular／ng-zorro：元素未出現 → 先 `browser_cdp` 查 loading／modal，或切 Playwright 診斷

### 登入／換身

1. snapshot 見 login 頁、SSO、權限不足 → **立即停等**（`error_class: auth`），說明需哪個身分、目標路由
2. 使用者手動完成 SSO／換身後告知
3. Agent resume：snapshot 確認已登入 → 繼續流程 → 驗收截圖

---

## 步驟 2 觸發：Playwright 快診斷

以下任一情況，**不要**在 Browser 裡空等超過 **15 秒**；改開或並用 Playwright：

| 症狀 | Playwright 動作 | 常見 `error_class` |
|------|-----------------|-------------------|
| 按鈕無反應、資料不出來 | `browser_network_requests` → 找失敗的 API（4xx／5xx／failed） | `network` |
| 畫面空白、toast 一閃 | `browser_console_messages` | `parse`／`network` |
| 等某文案／消失 loading | `browser_wait_for`（**text 模式，勿設長時間 sleep**） | `timeout` |
| 需看 response body | `browser_network_request`（帶序號） | `network` |
| Browser MCP 不可用 | Playwright 代跑流程 + 截圖 | `node` |

診斷後：

- **API 掛掉** → 停測，回報 status／URL；修 API 或重啟 Host
- **前端檢核** → 記錄畫面錯誤文案，對照程式
- **auth** → 停等使用者登入

Console log 可存 `.copilot/temp/screenshots/console-*.log`。

---

## Fail-fast（禁止空轉）

1. **同一 ref 操作最多 2 次**；仍失敗 → 停測並報告（附最後 snapshot 摘要或截圖）
2. **禁止**「等 30 秒 → snapshot → 再等」循環；改 Playwright network／console 或 `browser_cdp`
3. 見 **login 頁、全頁 error、持續 spinner >15 秒** → 立刻診斷或停等，不繼續業務點擊
4. 單次驗證劇本：**截圖 ≤ 3 張**（開始／關鍵節點／結束）
5. health check 已失敗 → **零**瀏覽器操作

---

## Playwright 環境（輔助）

| 變數 | 用途 | 預設 |
|------|------|------|
| `ERS_UI_BASE_URL` | 本機 UI base | `http://localhost:4200` |
| `ERS_PLAYWRIGHT_HEADED` | `1` = 有頭（首次 SSO） | headless |
| `ERS_PLAYWRIGHT_PROFILE_DIR` | SSO profile | `.copilot/temp/pw-profile` |
| `ERS_PLAYWRIGHT_OUTPUT_DIR` | 截圖／log | `.copilot/temp/screenshots` |
| `ERS_PLAYWRIGHT_BROWSER` | `chrome`｜`msedge`｜`chromium` | `chrome` |

Wrapper：`.copilot/scripts/cursor-mcp/run-playwright.ps1`  
環境分界：[environment-parameters.md](./environment-parameters.md)

首次 SSO：`ERS_PLAYWRIGHT_HEADED=1` → 有頭瀏覽器手動登入 → 之後 headless 重用 profile。profile **不進 git**。

---

## 驗證劇本模板

1. **Preflight**：UI + API health check  
2. （可選）讀 Scenario／Persona／Fixture ID；DEV lookup  
3. Browser navigate 目標路由  
4. snapshot → 關鍵操作；異常 → Playwright network／console（≤15 秒內決策）  
5. **判定**：API／DOM／DB assertion → `functional_result`  
6. **Evidence**：驗收節點截圖（含 `run_id`）→ `evidence_status`  
7. verify-log + 請使用者確認  

---

## Agent 規則

- 畫面／流程類：**先問再測**；未授權不長跑自動化
- **必做**開測前 health check；**必用** Browser snapshot 操作、Playwright 診斷異常
- **禁止**假裝已測；無工具結果（含截圖／network／console）不可宣稱通過
- 無 MCP：輸出「人工點測清單」
- 驗證後於 [`.copilot/temp/verify-log.md`](../temp/verify-log.md) **附加**一筆：

```md
- kind: ui
- time: <execution timestamp>
- environment: DEV|qas|prd|local
- target: route/...
- tool: browser | playwright | browser+playwright
- scenario: SC-…（若有）
- persona: TP-…（若有）
- fixture: FIX-…（若有）
- functional_result: PASS|FAIL|DATA_NOT_AVAILABLE
- evidence_status: COMPLETE|INCOMPLETE
- evidence: <screenshot paths with run_id>
- note: 含失敗 API URL／status（若有）；無帳密
```

截圖／console log → `.copilot/temp/screenshots/`。**禁止**寫入帳密。
