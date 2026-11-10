# ERS Playwright（個人本機驗證；整目錄已 gitignore）

繳款等流程的細粒度腳本：`steps/` 片段 + `specs/` 案例。詳規見 `.cursor/guides/playwright-scripts.md`。

**注意**：`web/playwright/` 整目錄在 repo `.gitignore` 內，僅供個人本機驗證，不進 Git。tasks 索引有對照表：`.cursor/tasks/01-線上繳款-索引.md` →「Playwright 回歸」。

## 驗證優先順序

1. **本目錄 `npm run test:ui`**（Playwright 編輯器 UI Mode）：日常回歸、點選案例／watch
2. Cursor 編輯器內 Browser：僅寫新腳本或腳本失敗時探索
3. 卡住時再用 Playwright MCP 查 network／console

劇本預設：登入後右上角切換至 **`ERS_SWITCH_USER`（預設 Wiwi）**；公司別走 `.env` `ERS_AR_COMPANY`。Wiwi 無權限／無選項 → `DATA_NOT_AVAILABLE` skip（非 FAIL）。

**單號控管**：產出寫入 [`fixtures/rno-ledger.json`](./fixtures/rno-ledger.json)；`claimRno`＋查庫 `reconcileRnoAgainstDb`；人工改單 → **`stale`（＝廢棄）** 可再開新單。見 [`fixtures/README.md`](./fixtures/README.md)。

## 開立是否「完整」？

| 範圍 | 狀態 |
|------|------|
| 新單暫存／送出、Stage1、Paid stmt、QR 預覽、報表導頁 | **主流程可用** |
| 列表勾選批次刪、`ar_payment_receipt` 完整收據、待簽核專用檢視頁 | **規格尚未對齊** |

## 安裝

```powershell
cd web/playwright
npm install
npx playwright install chromium
copy .env.example .env   # 可選
```

## 登入（每日一次或 session 過期）

```powershell
npm run auth
```

會開啟**本機 Google Chrome**（非 Playwright 內建 Chromium；Azure AD／MSAL 較穩），並使用 `.auth/chrome-profile` 持久 profile。完成 SSO／MFA 後寫入 `.auth/user.json`。
若 `user.json` 仍有效會直接刷新時間戳、**不再開登入窗**。Playwright CLI／UI Mode 共用這份 state；重開機後檔案仍在。超過 24 小時時 `preflight` 會 fail-fast，再執行一次 `npm run auth`。

**注意**：預設 `npx playwright test` **只跑 chromium 專案**，不會再開登入窗。只有 `npm run auth` 才會觸發人工 MFA。本機需已安裝 Google Chrome。

UI/API 固定使用 `http://localhost:4200` 與 `http://localhost:5000`（可由 `.env` 覆寫，但僅允許 localhost）；編輯器內 Browser 是獨立 session，不會自動替 Playwright CLI 登入。

本機 CLI 預設開可見外部 Chromium（CI 仍 headless），讓使用者觀看測試過程；也可用 `npm run test:ui` 看 UI Mode。共用既有登入 state，不需各案重登；可見模式設定已 typecheck，但尚未重新實跑驗證。

## 跑劇本

```powershell
Invoke-WebRequest http://localhost:4200 -UseBasicParsing -TimeoutSec 5
Invoke-WebRequest http://localhost:5000/swagger/index.html -UseBasicParsing -TimeoutSec 5

npm run test:ui          # 編輯器 UI Mode（建議日常用）
npm run test:ordered     # 依 ledger 依賴順序跑全套（建議回歸；半套缺測資會 skip）
npm run test:issue-draft
npm run test:issue-submit
npm run test:submitted
npm run test:pending
npm run test:detail-nav
npm run test:master
npm run test:partial        # 預設多為缺測資 skip
npm run report           # 開啟 HTML 報告（playwright-report/）
```

## 安全並行

```powershell
npm run test:parallel                     # 三份唯讀 UI 劇本，預設兩 worker
npm run test:parallel -- --workers=3      # 三 worker；要求至少 4 GiB 可用 RAM
npm run test:parallel -- --list           # 僅列出白名單案例，不開瀏覽器
```

入口只允許表頭、明細計算／收據預覽、QR 明細編修／刪除三份劇本，不接受任意 spec。
每個 worker 用獨立 browser context，唯讀共用 `.auth/user.json`，不需每個 worker 再登入。
一個 runner 同時跑不同檔案，合併產生既有 HTML／JSON／摘要報告；同一檔案內仍依序執行。

預設兩 worker 要求至少 2 GiB 可用 RAM，三 worker 要求至少 4 GiB；不足時停止，不強制啟動。
這是保守的開測門檻，非效能保證。不要同時啟動第二個 CLI runner 或更新登入檔，以免報告目錄被覆蓋。
簽核、ledger 認領／寫入、對帳單消耗、上傳及主檔 CRUD 維持單 worker；全域設定仍為 `workers: 1`。
腳本編寫可由子 Agent 分工，每個 Agent 擁有不同檔案，主流程統一 typecheck、實跑與同步計畫。

## 測試證據在哪

| 位置 | 內容 |
|------|------|
| `fixtures/rno-ledger.json` | 開立產出的單號、狀態、notes（**主證據**） |
| `playwright-report/` | HTML 報告；`npm run report` |
| `CLI-test-results/results.json` | JSON 結果摘要 |
| `CLI-test-results/` | 失敗時的截圖／trace（通過案例預設不留截圖） |

沒有名為 `results/` 的資料夾；通過時 `test-results` 常幾乎是空的屬正常。

**待簽核**：劇本會呼叫 `GET /api/ArPaymentApproval/flows?rno=`，取 `pending_approval` 關的 **`aassignedemplid`（指派人）** 再切換帳號；不必手填 `ERS_APPROVER_*`（僅作後備）。

## 目錄

```text
plans/                   # 測試計畫（先審文件，再寫腳本）：群組 MD、案例編號、INDEX
steps/                   # 操作片段（給 specs import；不是獨立測試 → 不配 md）
specs/**/*.spec.ts       # 真正會跑的測試（標題以 [案例編號] 開頭；說明在 plans/ 對應群組 MD）
reporters/、scripts/     # 結尾摘要 reporter、plan-check／run-case／preflight／run-ordered
utils/                   # env、nz-form、rno-ledger、i18n（基礎建設 → 不配 md）
fixtures/                # rno-ledger.json
```

要知道「測了什麼、預期什麼、依據哪份規格」→ 看 `plans/ar/` 的群組計畫 MD；覆蓋率與待開發 → `plans/ar/INDEX.md`。流程見 [plans/README.md](./plans/README.md)。

```powershell
npm run preflight                          # 開測前檢查（環境白名單、UI／API、登入檔）
npm run plan:check                         # 檢查計畫 MD 與實際測試是否一致
npm run plan:index                         # 重產 plans/ar/INDEX.md
npm run test:case -- ISS-03 APV-07         # 依案例編號跑（也支援 --group、--spec 規格關鍵字）
npm run test:smoke                         # 主鏈（備註含 SMOKE，不可 skip）
```

每次執行結尾會輸出 pass／fail／skip 摘要（`CLI-test-results/summary.md`）。`ERS_UI_BASE_URL` 預設只允許 localhost，其他環境需設 `ERS_ALLOWED_HOSTS`（PRD 禁止）。

**Locator**：優先 `formcontrolname`／穩定角色；可見文案用 `tRegex('i18n-key')`，勿只寫「查 詢」「切換用戶」等單一語系字串。

**踩坑／Agent 規範**：詳見 `.cursor/guides/playwright-scripts.md`「踩坑備忘」與 `.cursor/rules/ers-agent-playwright-scripts.mdc`（auth 分離、grep 中文、flows 切簽核人、證據目錄、改 API 必重啟等）。
