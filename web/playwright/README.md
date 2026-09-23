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

## 登入（僅首次或 session 過期）

```powershell
npm run auth
```

瀏覽器開啟後完成 SSO／MFA；成功後寫入 `.auth/user.json`。

## 跑劇本

```powershell
Invoke-WebRequest http://localhost:4200 -UseBasicParsing -TimeoutSec 5
Invoke-WebRequest http://localhost:5000/swagger/index.html -UseBasicParsing -TimeoutSec 5

npm run test:ui          # 編輯器 UI Mode（建議日常用）
npm run test:ordered     # 依 ledger 依賴順序跑全套（建議回歸；半套缺測資會 skip）
npm run test:開立暫存
npm run test:開立送出
npm run test:已申請
npm run test:待簽核
npm run test:詳情導頁
npm run test:主檔
npm run test:半套        # 預設多為缺測資 skip
npm run report           # 開啟 HTML 報告（playwright-report/）
```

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
steps/                   # 操作片段（給 specs import；不是獨立測試 → 不配同名 md）
specs/**/*.spec.ts       # 真正會跑的測試（每檔必有同名 .md：案例／步驟／怎麼跑）
utils/                   # env、nz-form、rno-ledger、i18n（基礎建設 → 不配 md）
fixtures/                # rno-ledger.json
```

要知道「測了什麼、有哪些步驟」→ 看 `specs/` 旁的**同名 `.md`**，不要到 `steps/` 找一對一說明。
改完 `.spec.ts` 後可重產步驟清單：`node scripts/refresh-spec-mds.mjs`（保留 md 內 `## 人工補充` 以下內容）。

**Locator**：優先 `formcontrolname`／穩定角色；可見文案用 `tRegex('i18n-key')`，勿只寫「查 詢」「切換用戶」等單一語系字串。

**踩坑／Agent 規範**：詳見 `.cursor/guides/playwright-scripts.md`「踩坑備忘」與 `.cursor/rules/ers-agent-playwright-scripts.mdc`（auth 分離、grep 中文、flows 切簽核人、證據目錄、改 API 必重啟等）。
