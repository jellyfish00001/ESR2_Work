# pending-carry-and-reverse（待簽核入賬與Reverse）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | pending-carry-and-reverse.spec.ts |
| 原中文名稱 | 待簽核入賬與Reverse |
| 說明 | 半套：待簽核入賬與 Reverse 列表 |
| 各 test 原中文標題 | `@ar @partial pending carry list and detail` → `半套：待簽核入賬列表與點詳情`<br>`@ar @partial pending reverse list and detail` → `半套：待簽核Reverse列表與點詳情`<br>`@ar @partial pending carry page opens` → `半套：待簽核入賬頁可開啟` |


> 對應測試程式：`ar/partial/pending-carry-and-reverse.spec.ts`

## 這是什麼

本檔說明 **可執行的 Playwright 案例**（`.spec.ts`）。`steps/` 底下的 `.ts` 是被本檔 import 的**操作片段**，本身不是 `playwright test` 入口，故不強制一對一同名 md。

## 案例（test 標題）

- `@ar @partial pending carry list and detail`
- `@ar @partial pending reverse list and detail`
- `@ar @partial pending carry page opens`

## 步驟與斷言（由腳本組裝／呼叫）

1. 切換用戶
2. 列表依單號查詢並點進開立
3. 開啟繳款列表頁

## 執行

```powershell
cd web/playwright
npm run test:partial
```

## 缺測資

若出現 `DATA_NOT_AVAILABLE`／`test.skip`，屬缺測資略過，**不是**功能 FAIL。
