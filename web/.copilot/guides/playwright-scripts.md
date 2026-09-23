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
  specs/                    # 可 `playwright test` 執行的案例
    共用/
    繳款/
      開立/
      簽核/
      劇本/                 # 串多個片段的端到端劇本（可選）
  auth.setup.ts             # 既有手動 MFA → .auth/user.json
  utils/                    # env、i18n、語言等共用工具
```

| 層級 | 放什麼 | 範例 |
|------|--------|------|
| **片段** `steps/` | 單一頁面區、單一表單區塊、單一可重用動作 | `填寫開立表頭.ts`、`選擇客戶代碼.ts`、`送出簽核意見.ts` |
| **單元案例** `specs/` | 驗證「一個片段或一小段流程」是否正確 | `填寫開立表頭.spec.ts` |
| **劇本** `specs/.../劇本/` | 串多個片段的業務路徑 | `開立繳款單並送出.spec.ts` |

舊有英文檔（如 `test_dashboard.spec.ts`）可保留；**新寫的繳款／回歸腳本一律走中文命名**。

Codegen／錄製草稿：先放 `.copilot/temp/playwright-codegen/`（可刪），整理補上 `test.step()`、穩定 locator、斷言後再移入 `steps/` 或 `specs/`。**禁止**把未整理的 codegen 直接當正式交付。

---

## 命名（必用繁體中文）

| 對象 | 規則 | 好例子 | 避免 |
|------|------|--------|------|
| 檔名 | 中文＋動作／區塊；`steps` 用 `.ts`，案例用 `.spec.ts` | `填寫開立表頭.spec.ts` | `test_ar_create.spec.ts`（新檔） |
| `test('…')` | 一句話說明驗證什麼 | `開立頁可填寫表頭並帶出客戶` | `should fill header` |
| `test.step('…')` | 步驟順序可讀 | `開啟開立頁`、`填入金額與幣別`、`断言表頭已帶值` | `step1`、`do stuff` |
| 同名說明 | 可選 `同名.md`：前置條件、環境變數、預期、MFA／非 PRD 限制 | `填寫開立表頭.md` | 只寫在聊天紀錄 |

**程式識別字**（`export async function fillIssueHeader`）可用英文 camelCase，方便 import；**JSDoc／註解**用中文對應業務名。人讀與 Agent 拼湊以**檔名＋test／step 標題**為準。

目錄名亦用中文領域：`共用`、`繳款/開立`、`繳款/簽核`、`繳款/查詢`。對照需求見 [tasks/01-線上繳款-索引.md](../tasks/01-線上繳款-索引.md)。

---

## 粒度與組裝

1. **一個頁面填入區 ≈ 一個片段**：例如表頭、明細列、附件、簽核意見分開，不要「開立整頁」一個函式打全部。
2. **片段只做一件事**：進入頁／填某區／點某鈕／断言某狀態；回傳必要的 page 狀態或單號供下一片段使用。
3. **劇本只負責編排**：`test.step` 依序呼叫片段；不斷言細節複製貼上。
4. **資料與環境**：工號、測試客戶、金額等走 `.env`／fixture（見既有 `utils/env.ts` 與 [test-context/](./test-context/)）；禁止硬編碼真實密碼或正式個資。
5. **登入**：沿用 `npm run auth` 與 `.auth/user.json`；片段假設已登入，不重複實作 MFA。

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
3. Browser 走通目標流程（snapshot；關鍵截圖）
4. 卡住 → ers-playwright 查 network／console
5. 將可重用段落寫入 steps／specs（中文命名、可組裝）
6. 在 playwright/ 執行對應 npm script 確認可重跑
7. 附加 .copilot/temp/verify-log.md（可註明腳本路徑）
```

階段性回歸：只跑變更相關的 `specs/繳款/...`；大量重複則用劇本資料夾或 Playwright `--grep` 中文標題。

---

## 與現有專案的關係

- 安裝、auth、browser channel、報告：見 [playwright/README.md](../../playwright/README.md)
- 不修改 `ui/.gitlab-ci.yml`、不自動繞過 MFA（與既有決策一致）
- Locator：優先穩定角色／翻譯文案／既有慣例；新 UI 需要時可加 `data-testid`（只加屬性、不改行為）
- 產物 `.auth/`、`test-results/`、`playwright-report/` 不進 Git、不外傳

---

## 驗收清單（寫完腳本自查）

- [ ] 檔名與 `test`／`test.step` 為繁體中文且一看就懂
- [ ] 單一片段不超過一個明確表單區或動作
- [ ] 劇本以 import 片段組裝，無大段複製
- [ ] 無帳密／OTP／storage state 寫死在 repo
- [ ] 本機能以既有 auth＋`npx playwright test <路徑>` 重跑
- [ ] verify-log 有記錄；若同意過 UI 驗證則有關鍵截圖路徑
