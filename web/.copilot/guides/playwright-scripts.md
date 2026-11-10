# Playwright 可重用腳本（Agent）

目標：Agent 用 **Browser 探索＋Playwright 專案回歸** 驗證 ERS；每段可重複操作落成**細粒度、可組裝**腳本，供繳款等功能**拼湊重測**。

**先審文件、再寫腳本**：測試設計寫在 `playwright/plans/` 的群組計畫 MD（一份 = 一個流程 + 多個情境，一列 = 一個案例），人工審核通過（`approved`）的案例，Agent 才寫腳本。腳本檔名／目錄／test 標題用簡單英文（避免終端機中文亂碼），程式識別字與 JSDoc 可用中文。舊中文名稱查 [playwright/NAME-MAP.md](../../playwright/NAME-MAP.md)。

工具分工與開測流程仍以 [ui-verify.md](./ui-verify.md) 為準。本檔規範**計畫文件怎麼寫、腳本怎麼拆、怎麼命名、放哪裡**。

---

## 何時必須落腳本

| 情況 | 動作 |
|------|------|
| 使用者同意 UI 驗證，且流程之後還會再測 | Browser 走通後，先把案例寫進（或更新）群組計畫 MD；案例為 `approved` 才寫／更新 `playwright/steps`＋`specs` |
| 僅一次性確認版面、無意回歸 | 可不建檔；仍寫 verify-log |
| 新邏輯只改某一欄／某一區 | **只新增或改對應片段**，再在劇本 spec 引用；勿複製整份舊巨檔 |

**禁止**：只在對話裡描述「已測過」、不留下可執行腳本，卻宣稱可重複回歸。

---

## 目錄約定（`web/playwright/`）

```text
playwright/
  plans/                    # 測試計畫（先審文件，再寫腳本）；詳見 plans/README.md
    README.md               # 工作流程、狀態、指令
    _TEMPLATE.md            # 群組計畫範本（複製後填寫）
    ar/                     # 繳款領域
      README.md             # 群組清單、案例編號前綴、單據紀錄規範
      NN-<group>.md         # 群組計畫：一份一個流程，案例表一列一案例
      TEST-MATRIX.md        # 變因／狀態 ID／KG 矩陣
      INDEX.md              # 自動產生：覆蓋率、待開發、規格章節 → 案例
    _legacy/                # 改版前的逐 spec md（審完可刪，不再維護）
  steps/                    # 可 import 的操作片段（通常不是獨立 test）
    common/                 # 共用（切換用戶、ledger、缺測資略過）
    ar/{issue,approval,query,master,carry}/
  specs/                    # 可 `playwright test` 執行的案例
    ar/{issue,approval,carry,scenario,query,master,partial}/
  reporters/                # 自訂 reporter（結尾摘要、smoke 不可 skip）
  scripts/                  # plan-check、run-case、preflight、run-ordered（工具，不是測試）
  auth.setup.ts             # 既有手動 MFA → .auth/user.json
  utils/                    # env、rno-ledger、nz-form
  fixtures/                 # rno-ledger.json、RNO-RECORDS.md（個人本機）
  NAME-MAP.md               # 英文路徑 ↔ 原中文名稱總對照
```

| 層級 | 放什麼 | 說明文件 |
|------|--------|----------|
| **計畫** `plans/**/NN-*.md` | 案例表（編號、情境、步驟摘要、預期、規格出處、狀態、腳本、備註） | 這就是設計文件，人工審核對象 |
| **片段** `steps/` | 可 import 的操作函式；**不是** `playwright test` 入口 | 不配 md；第一行 JSDoc 寫原中文名稱與說明 |
| **案例腳本** `specs/**/*.spec.ts` | 真正會跑的測試 | **不再**一檔一 md；說明由計畫 MD 的案例列承擔，test 標題以 `[編號]` 開頭 |
| **基礎建設** | `utils/`、`*.config.ts`、`auth.setup.ts`、`index.ts` | 不配 md |

> 看到很多 `.ts` 沒有 `.md`：多半是 `steps/` 或 `utils/`。要看「測了什麼」→ 開 `plans/` 對應群組 MD；覆蓋率與待開發 → `plans/ar/INDEX.md`。

### 計畫先行（MD 優先）

1. **Agent 草擬**：在對應群組 MD 新增案例列，狀態 `draft`。新流程可複製 [_TEMPLATE.md](../../playwright/plans/_TEMPLATE.md) 開新群組檔；同流程不同情境一律放同一份，不要一情境一檔
2. **人工審核**：使用者改狀態為 `approved`（或 `dropped`）；**Agent 不得自行把 `draft` 升級為 `approved`**
3. **寫腳本**：只對 `approved` 案例動工；test 標題以 `[編號]` 開頭，`{ tag: ['@ar', '@領域'] }` 標分類；完成後把狀態改 `scripted`（舊腳本無編號者在「腳本」欄填 test 標題原文）
4. **驗證一致**：`npm run plan:check`（格式、重複編號、`scripted` 腳本是否存在、孤兒測試、待開發清單），再 `npm run plan:index` 重產 INDEX
5. **規格異動**：改群組 MD 的案例列與「規格出處」→ 使用者重新審核 → 再讓 Agent 調整腳本。要驗證受影響案例：`npm run test:case -- --spec <規格檔或章節關鍵字>`
6. 已知缺口（KG）：狀態 `known-gap`，腳本用 `test.fail()` 並在備註標 KG 編號，修好後會「意外通過」而報錯，提醒改回一般案例；受阻（如 #21、#23）用 `blocked`
7. 備註含 `SMOKE` 的案例是主鏈，**不可 skip**（skip 視為失敗），用 `npm run test:smoke`

案例表欄位只寫審核需要的資訊，步驟寫摘要即可，細節留給 `steps/`。

### 測試單據紀錄

- 凡產生或推進單據的腳本：寫 `rno-ledger.json`，並在簽核意見／明細備註寫入 `[PW <案例編號> <runId>] …`。
- 人工核對只看 **一個檔**：[fixtures/RNO-RECORDS.md](../../playwright/fixtures/RNO-RECORDS.md)（由 ledger 覆寫產生）。
- 認領前查庫核對；狀態不符標 stale。消耗對帳單等標「不可重用」。細節見 [plans/ar/README.md](../../playwright/plans/ar/README.md) §1。

Codegen／錄製草稿：先放 `.copilot/temp/playwright-codegen/`（可刪），整理補上 `test.step()`、穩定 locator、斷言後再移入 `steps/` 或 `specs/`。**禁止**把未整理的 codegen 直接當正式交付。

---

## 命名（檔名英文、識別字可中文）

| 對象 | 規則 | 好例子 | 避免 |
|------|------|--------|------|
| 目錄 | 小寫英文領域：`common`、`ar/issue`、`ar/approval`、`ar/query`、`ar/master`、`ar/scenario`、`ar/partial`、`ar/carry` | `specs/ar/approval/` | 中文目錄（終端機亂碼、CLI 找不到） |
| 檔名 | 小寫加連字號，動作＋對象；`steps` 用 `.ts`，案例用 `.spec.ts`；計畫 MD 為 `NN-英文群組名.md` | `issue-and-submit.spec.ts`、`04-issue-save-submit.md` | `開立繳款單並送出.spec.ts` |
| `test('…')` | 以 `[案例編號]` 開頭＋英文一句話；分類用 `{ tag: [...] }`（既有以 `@ar @領域` 開頭的標題不必改） | `[ISS-03] header non-TW hides carrier` | 無編號、`should work` |
| `test.step('…')` | 英文，步驟順序可讀 | `open issue page` | `step1`、`do stuff` |
| steps JSDoc | 第一行 `/** 原中文檔名：填寫開立表頭 — 說明 */` | 見 `steps/ar/issue/*.ts` | 無中文說明 |
| 程式識別字 | **函式、變數可用中文或英文**，跟同檔既有風格；中文函式名有助於讀劇本，不需改名 | `填寫開立表頭`、`assertCarrierRegion` | 為了統一而大規模改名 |

> 英文限制只針對**檔名、目錄、npm script 名、test 標題**（避免 cmd 碼頁亂碼、grep 困難），不含函式與變數名。

**標籤**：`@ar`（繳款）＋領域（`@issue`／`@scenario`／`@partial`／`@query`／`@master`／`@carry`）；`@smoke` 為主鏈。篩選用 `--grep @carry` 不受中文編碼影響。對照需求見 [tasks/01-線上繳款-索引.md](../tasks/01-線上繳款-索引.md)。

---

## Agent 標準節奏

```text
1. 先問是否驗證（ui-verify）
2. `npm run preflight`（環境白名單、UI :4200、API :5000、登入檔）；失敗即停
3. 先看 plans/ar/INDEX.md：該情境是否已有案例；已 scripted → `npm run test:case -- <編號>` 或 `-- --spec <規格關鍵字>` 直接跑，不要重走 Browser
4. 尚無案例：草擬 `draft` 案例列到群組 MD，**等使用者審核成 approved**；使用者要求時才用 Browser 探索
5. approved 案例：Browser 走通 → 卡住用 ers-playwright 查 network／console
6. 將可重用段落寫入 steps／specs（英文檔名、`[編號]` 標題、可組裝），NAME-MAP.md 補列
7. 在 playwright/ 先 `npm run typecheck`，再 `npm run plan:check` 與對應 `test:case` 確認可重跑；狀態改 `scripted`，重產 `plan:index`
8. 回寫 01-線上繳款-索引 對照表＋該 task 實作釐清 Playwright 一行
9. 附加 .copilot/temp/verify-log.md（可註明腳本路徑）
```

**回歸優先 UI Mode**：日常不要每次用 Agent Browser 重點全流程；僅寫腳本／除錯時才探索。

階段性回歸：用 `npm run test:case -- ...` 依案例／群組／規格章節挑選；大量重複則用 `npm run test:smoke` 或 `test:ordered`。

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
// steps/ar/issue/fill-issue-header.ts — 片段
/** 原中文檔名：填寫開立表頭 — 填寫開立表頭 */
export async function 填寫開立表頭(page: Page, data: IssueHeaderData): Promise<void> {
  await test.step('fill issue header', async () => {
    // locator + fill + 基本可見性断言
  });
}

// specs/ar/scenario/issue-and-submit.spec.ts — 劇本（同名 issue-and-submit.md 寫原中文名「開立繳款單並送出」）
test('@ar @scenario issue slip and submit for approval', async ({ page }) => {
  await test.step('open issue page', async () => { /* … */ });
  await 填寫開立表頭(page, data);
  await 新增一筆明細(page, line);
  await 送出開立(page);
});
```

（檔名／`test`／`test.step` 用英文；中文名稱寫在同名 md 與 JSDoc。）

---

## 踩坑備忘（2026-09 繳款回歸實測）

Agent／人再跑 Playwright 或啟動本機時，**先對照本節**，避免重踩。

### 啟動／Auth

| 問題 | 正確做法 |
|------|----------|
| Cursor IDE Browser 已登入，Playwright 仍「未登入」 | **兩套 session**：IDE Browser ≠ Playwright。需 `npm run auth`（系統 Chrome＋`.auth/chrome-profile`）寫入 `.auth/user.json` |
| `npm run auth` 每次都要 MFA／#code 迴圈停在 Microsoft | 舊腳本用空 context 驗 session（永遠判失效）＋內建 Chromium 對 AAD 不穩。現行 `auth.setup.ts`：先用 `storageState` 重用；失效才開 Chrome persistent profile；勿並行開多個 auth |
| 改了 `api/**` 後行為仍舊 | 依 `AGENTS.md` 工作流：**重啟** `.copilot/scripts/local-dev/start-api.ps1`；編譯完等 Swagger `200` 再測（啟動 log 可能很長，以 HTTP 探測為準） |
| ers-db-readonly MCP 失敗／needsAuth | 先修 MCP 再查庫；不可假裝已查。可暫以 API（如 `/api/ArPaymentApproval/flows`）核對 |

### 執行指令（Windows／PowerShell）

| 問題 | 正確做法 |
|------|----------|
| `npx playwright test specs/繳款/...` → No tests found | 2026-10 起已改英文路徑（`specs/ar/...`）；仍可用 ASCII 標籤（`--grep @carry`）或 `npm run test:ordered`。新增腳本**勿**再用中文路徑／中文 npm script 名（cmd 碼頁會亂碼） |
| `JSON.parse` 報 `Unexpected token` 讀 i18n | `ui/src/assets/i18n/*.json` 可能帶 BOM；`utils/i18n.ts` 已先去 BOM 再 parse |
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
| `Cannot find module '../../utils/env'` | 自 `steps/ar/issue/` 到 `utils/` 是 **`../../../utils`**（三層），勿少一層 |
| 本機 `playwright/` 檔案遺失 | 目錄被 gitignore，只存在本機；可由個人 mirror 還原（2026-10 曾發生，見 NAME-MAP.md 來源說明）。重要變更後自行備份 |

### Skip vs Fail

- `DATA_NOT_AVAILABLE`／`缺測資則略過` → **skip，不算 FAIL**，但每次執行結尾的摘要（`CLI-test-results/summary.md`）會列出每個 skip 的案例與原因，分類為缺測資／前置失敗／已知缺口／其他
- **備註 `SMOKE` 或標 `@smoke` 的案例不允許 skip**，被 skip 時整體視為失敗
- 沒有任何案例實際通過（全部 skip）時摘要會警告，不可視為「全綠」
- 全套回歸目標：**0 unexpected（failed）**；非 smoke 的 skip 數可 >0，但需能對照缺測資原因

---

## 與現有專案的關係

- 安裝、auth、browser channel、報告：見 [playwright/README.md](../../playwright/README.md)
- 不修改 `ui/.gitlab-ci.yml`、不自動繞過 MFA（與既有決策一致）
- Locator：優先穩定角色／翻譯文案／既有慣例；新 UI 需要時可加 `data-testid`（只加屬性、不改行為）
- 產物 `.auth/`、`CLI-test-results/`、`UI-test-results/`、`playwright-report/` 不進 Git、不外傳

---

## 驗收清單（寫完腳本自查）

- [ ] 案例在群組計畫 MD 中為 `approved`（或原本就是 `scripted` 的維護），完成後改為 `scripted`
- [ ] 檔名、`test`／`test.step` 為簡單英文，test 標題以 `[編號]` 開頭（舊腳本在計畫 MD「腳本」欄填標題原文），NAME-MAP.md 已補列
- [ ] 單一片段不超過一個明確表單區或動作
- [ ] 劇本以 import 片段組裝，無大段複製
- [ ] 無帳密／OTP／storage state 寫死在 repo
- [ ] `npm run typecheck`、`npm run plan:check` 通過；`npm run test:case -- <編號>` 能重跑
- [ ] verify-log 有記錄；若同意過 UI 驗證則有關鍵截圖路徑
