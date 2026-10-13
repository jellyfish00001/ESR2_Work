# cancel-pending-slip（已申請取消審核中單）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | cancel-pending-slip.spec.ts |
| 原中文名稱 | 已申請取消審核中單 |
| 說明 | 已申請頁取消審核中單 |
| 各 test 原中文標題 | `@ar @scenario cancel pending-approval slip` → `已申請取消審核中單` |


> 對應測試程式：`ar/scenario/cancel-pending-slip.spec.ts`

## 這是什麼

本檔說明 **可執行的 Playwright 案例**（`.spec.ts`）。`steps/` 底下的 `.ts` 是被本檔 import 的**操作片段**，本身不是 `playwright test` 入口，故不強制一對一同名 md。

## 案例（test 標題）

- `@ar @scenario cancel pending-approval slip`

## 步驟與斷言（由腳本組裝／呼叫）

1. 切換用戶
2. 開啟已申請頁
3. 已申請依單號查詢
4. 已申請點取消
5. 更新 ledger 為 canceled

## 執行

```powershell
cd web/playwright
npx playwright test --project=chromium --grep "@ar @scenario cancel pending-approval slip"
```

## 缺測資

若出現 `DATA_NOT_AVAILABLE`／`test.skip`，屬缺測資略過，**不是**功能 FAIL。
