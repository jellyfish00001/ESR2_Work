# pending-list-and-allocation（待簽核列表與分攤）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | pending-list-and-allocation.spec.ts |
| 原中文名稱 | 待簽核列表與分攤 |
| 說明 | 待簽核列表出現送出單與分攤下載／上傳 |
| 各 test 原中文標題 | `@ar @scenario pending list shows submitted slip` → `待簽核列表出現送出單`<br>`@ar @scenario pending allocation download and upload` → `待簽核分攤下載與開啟上傳` |


> 對應測試程式：`ar/scenario/pending-list-and-allocation.spec.ts`

## 這是什麼

本檔說明 **可執行的 Playwright 案例**（`.spec.ts`）。`steps/` 底下的 `.ts` 是被本檔 import 的**操作片段**，本身不是 `playwright test` 入口，故不強制一對一同名 md。

## 案例（test 標題）

- `@ar @scenario pending list shows submitted slip`
- `@ar @scenario pending allocation download and upload`

## 步驟與斷言（由腳本組裝／呼叫）

1. 切換用戶
2. 讀取單據待簽核人
3. 切換至簽核人若可
4. 開啟待簽核頁
5. 待簽核依單號查詢
6. 断言列表有單並寫回 ledger
7. 待簽核下載分攤若可見
8. 待簽核開啟上傳分攤若可見
9. 断言分攤操作至少一項可用

## 執行

```powershell
cd web/playwright
npm run test:pending
```

## 缺測資

若出現 `DATA_NOT_AVAILABLE`／`test.skip`，屬缺測資略過，**不是**功能 FAIL。
