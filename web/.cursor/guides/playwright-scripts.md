# Playwright 可重用腳本（Agent）

目標：Agent 用 **Browser 探索＋Playwright 專案回歸** 驗證 ERS；每段可重複操作落成**細粒度、繁體中文命名**腳本，供繳款等功能**拼湊重測**。

工具分工與開測流程仍以 [ui-verify.md](./ui-verify.md) 為準。本檔只規範**腳本怎麼拆、怎麼命名、放哪裡**。

---

## 何時必須落腳本

| 情況 | 動作 |
|------|------|
| 使用者同意 UI 驗證，且流程之後還會再測 | Browser 走通後，寫／更新 `playwright/steps`＋`specs` |
| 僅一次性確認版面、無意回歸 | 可不建檔；仍寫 verify-log |
| 新邏輯只改某一欄／某一區 | **只新增或改對應片段**，再在劇本 spec 引用；勿複製整份舊巨檔 |

**禁止**：只在對話裡描述「已測過」、不留下可執行腳本，卻宣稱可重複回歸。

---

## 目錄約定（`web/playwright/`）

```text
playwright/
  steps/                    # 可 import 的操作片段（通常不是獨立 test）
    共用/
    繳款/
      開立/
      簽核/
      查詢/
      主檔/
  specs/                    # 可 `playwright test` 執行的案例
    共用/
    繳款/
      開立/
      簽核/
      劇本/                 # 串多個片段的端到端劇本
      主檔/
      半套/                 # 需 approved／入賬測資；預設可 skip
  auth.setup.ts             # 既有手動 MFA → .auth/user.json
  utils/                    # env、rno-ledger、nz-form
  fixtures/                 # rno-ledger.json（個人本機）
```

| 層級 | 放什麼 | 要不要同名 `.md` | 範例 |
|------|--------|------------------|------|
| **片段** `steps/` | 可 import 的操作函式；**不是** `playwright test` 入口 | **不要**一檔一 md（說明寫在 JSDoc／被哪個 spec 引用） | `填寫開立表頭.ts` |
| **單元／半套／劇本** `specs/**/*.spec.ts` | 真正會跑的測試案例 | **要**：同名 `.md` 寫清 test 標題、步驟、斷言、怎麼跑 | `開立繳款單並送出.spec.ts`＋`.md` |
| **基礎建設** | `utils/`、`*.config.ts`、`auth.setup.ts`、`index.ts` | **不要** | `nz-form.ts`、`playwright.config.ts` |

> 看到很多 `.ts` 沒有 `.md`：**多半是 `steps/` 或 `utils/`**，它們是給 spec 呼叫的積木／工具，本身不會被列成一條測試結果。要看「測了什麼」→ 開 `specs/` 的同名 `.md`。

若改了 `.spec.ts` 的步驟／標題，可重跑：`node playwright/scripts/refresh-spec-mds.mjs`（會依腳本重寫步驟清單；人工「預期／後續」請寫在 md 底部「人工補充」區塊並自行保留）。


舊有英文檔（如 `test_dashboard.spec.ts`）可保留；**新寫的繳款／回歸腳本一律走中文命名**。

Codegen／錄製草稿：先放 `.cursor/temp/playwright-codegen/`（可刪），整理補上 `test.step()`、穩定 locator、斷言後再移入 `steps/` 或 `specs/`。**禁止**把未整理的 codegen 直接當正式交付。

---

## 命名（必用繁體中文）

| 對象 | 規則 | 好例子 | 避免 |
|------|------|--------|------|
| 檔名 | 中文＋動作／區塊；`steps` 用 `.ts`，案例用 `.spec.ts` | `填寫開立表頭.spec.ts` | `test_ar_create.spec.ts`（新檔） |
| `test('…')` | 一句話說明驗證什麼 | `開立頁可填寫表頭並帶出客戶` | `should fill header` |
| `test.step('…')` | 步驟順序可讀 | `開啟開立頁`、`填入金額與幣別`、`断言表頭已帶值` | `step1`、`do stuff` |
| 同名說明 | **所有** `specs/**/*.spec.ts` 必有同名 `.md`（案例標題、步驟、斷言、執行指令）；`steps/`／`utils/` **不**配 md | `開立繳款單並送出.md` | 只寫在聊天、spec 缺 md、誤以為 steps 也要一對一 |

**程式識別字**（`export async function fillIssueHeader`）可用英文 camelCase，方便 import；**JSDoc／註解**用中文對應業務名。人讀與 Agent 拼湊以**檔名＋test／step 標題**為準。

目錄名亦用中文領域：`共用`、`繳款/開立`、`繳款/簽核`、`繳款/查詢`。對照需求見 [tasks/01-線上繳款-索引.md](../tasks/01-線上繳款-索引.md)。

---

## 粒度與組裝

1. **一個頁面填入區 ≈ 一個片段**：例如表頭、明細列、附件、簽核意見分開，不要「開立整頁」一個函式打全部。
2. **片段只做一件事**：進入頁／填某區／點某鈕／断言某狀態；回傳必要的 page 狀態或單號供下一片段使用。
3. **劇本只負責編排**：`test.step` 依序呼叫片段；不斷言細節複製貼上。
4. **資料與環境**：工號、測試客戶、金額等走 `.env`／fixture（見既有 `utils/env.ts` 與 [test-context/](./test-context/)）；禁止硬編碼真實密碼或正式個資。產出的繳款 `rno` 寫入個人本機 `web/playwright/fixtures/rno-ledger.json`（`recordRno`／`claimRno`／查庫 `reconcileRnoAgainstDb` 排除中途被人工動過的單）；細節見該目錄 README。
5. **登入**：沿用 `npm run auth` 與 `.auth/user.json`；片段假設已登入，不重複實作 MFA。
6. **多語言 locator**：畫面按鈕／標籤**禁止**只寫單一語系硬字串。一律用 `utils/i18n.ts` 的 `t`／`tAll`／`tRegex(i18nKey)` 讀 `ui/src/assets/i18n/*.json`（zh_TW／zh_CN／en…），避免繁簡／英文切換後腳本失效（例如 `switchTitle`、`query`、`save`）。

### 組裝示意

```typescript
// steps/繳款/開立/填寫開立表頭.ts — 片段
/** 填寫繳款單開立表頭（客戶、事項、金額等） */
export async function 填寫開立表頭(page: Page, data: IssueHeaderData): Promise<void> {
  await test.step('填寫開立表頭', async () => {
    // locator + fill + 基本可見性断言
  });
}

// specs/繳款/劇本/開立繳款單並送出.spec.ts — 劇本
test('開立繳款單並送出簽核', async ({ page }) => {
  await test.step('開啟開立頁', async () => { /* … */ });
  await 填寫開立表頭(page, data);
  await 新增一筆明細(page, line);
  await 送出開立(page);
});
```

（函式名可改英文；`test`／`test.step`／檔名保持中文。）

---

## Agent 標準節奏

```text
1. 先問是否驗證（ui-verify）
2. health check：UI :4200、API :5000/swagger
3. **優先**查 tasks 索引「Playwright 回歸」對照表 → 跑 `npm run test:ui` 或對應 script
4. 尚無腳本或腳本失敗：Browser 走通目標流程（snapshot；關鍵截圖）
5. 卡住 → ers-playwright 查 network／console
6. 將可重用段落寫入 steps／specs（中文命名、可組裝）
7. 在 playwright/ 執行對應 npm script／UI Mode 確認可重跑
8. 回寫 01-線上繳款-索引 對照表＋該 task 實作釐清 Playwright 一行
9. 附加 .cursor/temp/verify-log.md（可註明腳本路徑）
```

**回歸優先 UI Mode**：日常不要每次用 Agent Browser 重點全流程；僅寫腳本／除錯時才探索。

階段性回歸：只跑變更相關的 `specs/繳款/...`；大量重複則用劇本資料夾或 Playwright `--grep` 中文標題。

---

## 踩坑備忘（2026-09 繳款回歸實測）

Agent／人再跑 Playwright 或啟動本機時，**先對照本節**，避免重踩。

### 啟動／Auth

| 問題 | 正確做法 |
|------|----------|
| Cursor IDE Browser 已登入，Playwright 仍「未登入」 | **兩套 session**：IDE Browser ≠ Playwright Chromium。需 `npm run auth` 或把 IDE MSAL／localStorage 同步到 `playwright/.auth/user.json` |
| 改了 `api/**` 後行為仍舊 | 依 `ers-agent-dev-cycle`：**重啟** `.cursor/scripts/local-dev/start-api.ps1`；編譯完等 Swagger `200` 再測（啟動 log 可能很長，以 HTTP 探測為準） |
| ers-db-readonly MCP 失敗／needsAuth | 先修 MCP 再查庫；不可假裝已查。可暫以 API（如 `/api/ArPaymentApproval/flows`）核對 |

### 執行指令（Windows／PowerShell）

| 問題 | 正確做法 |
|------|----------|
| `npx playwright test specs/繳款/...` → No tests found | 路徑含中文時 PowerShell／CLI 易壞；改用 **`--grep "中文標題片段"`** 或 `npm run test:ordered`／`node scripts/run-ordered.mjs` |
| `run-ordered` 只傳 `--reporter=list` | 會蓋掉 config 的 html／json；**勿覆寫 reporter**，沿用 `playwright.config.ts` |
| 以為沒測／results 空 | 無 `results/` 目錄。看 **`fixtures/rno-ledger.json`**、`CLI-test-results/results.json`、`playwright-report/`（`npm run report`）。通過案例預設**不留截圖**屬正常 |

### 繳款／簽核業務

| 問題 | 正確做法 |
|------|----------|
| 申請人（Wiwi）查待簽核列表查無單 | 待簽核依 **`ar_approval_flow.aassignedemplid`（指派人）** 過濾，不是申請人。先 `GET /api/ArPaymentApproval/flows?rno=`，再 `切換至簽核人若可(page, { rno })` |
| 送出成功但 flows 為空 | Stage1 需繳款事項有 **`person_in_charge`**（及／或部級主管關）。開立用 `挑選含承辦之開立表頭`；勿選無承辦事項還期望待簽核列表有資料 |
| 下拉用 code（如 `AR02`）選不到 | 畫面顯示 **名稱**（如「Project…」），不是 code。先打 types API 解析顯示名再 `selectNzOption` |
| 多位承辦 `10004032;10005237` 列表仍空 | 後端比對須「工號在分號清單內」，不可只 `aassignedemplid == userId`（已修 `ArPaymentPendingDomainService`；新查詢同理） |
| 切換用戶第二次失敗（搜尋框找不到） | 搜尋 input 可能在 **modal 內**而非 overlay；`切換用戶` 應先找 `modal` 內 `.ant-select-selection-search-input`，再 fallback overlay；搜尋優先 **工號** |

### Import／路徑

| 問題 | 正確做法 |
|------|----------|
| `Cannot find module '../../utils/env'` | 自 `steps/繳款/開立/` 到 `utils/` 是 **`../../../utils`**（三層），勿少一層 |

### Skip vs Fail

- `DATA_NOT_AVAILABLE`／`缺測資則略過` → **skip，不算 FAIL**
- 半套（已簽核／入賬／QR／Reverse）缺 `approved`／`posted` 測資 → skip 屬預期
- 全套回歸目標：**0 unexpected（failed）**；skip 數可 >0

---

## 與現有專案的關係

- 安裝、auth、browser channel、報告：見 [playwright/README.md](../../playwright/README.md)
- 不修改 `ui/.gitlab-ci.yml`、不自動繞過 MFA（與既有決策一致）
- Locator：優先穩定角色／翻譯文案／既有慣例；新 UI 需要時可加 `data-testid`（只加屬性、不改行為）
- 產物 `.auth/`、`CLI-test-results/`、`UI-test-results/`、`playwright-report/` 不進 Git、不外傳

---

## 驗收清單（寫完腳本自查）

- [ ] 檔名與 `test`／`test.step` 為繁體中文且一看就懂
- [ ] 單一片段不超過一個明確表單區或動作
- [ ] 劇本以 import 片段組裝，無大段複製；**每個 `specs/**/*.spec.ts` 有同名 `.md`（含步驟清單）**
- [ ] 無帳密／OTP／storage state 寫死在 repo
- [ ] 本機能以既有 auth＋`npx playwright test <路徑>` 重跑
- [ ] verify-log 有記錄；若同意過 UI 驗證則有關鍵截圖路徑
