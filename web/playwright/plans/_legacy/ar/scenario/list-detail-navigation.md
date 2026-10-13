# list-detail-navigation（列表詳情導頁）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | list-detail-navigation.spec.ts |
| 原中文名稱 | 列表詳情導頁 |
| 說明 | 各列表點單號導到詳情頁 |
| 各 test 原中文標題 | `@ar @scenario list detail nav: ${c.title}` → `列表詳情導頁：${c.title}`<br>`@ar @scenario list detail nav: carry report` → `列表詳情導頁：入賬報表`<br>`@ar @scenario list detail nav: pending carry` → `列表詳情導頁：待簽核入賬`<br>`@ar @scenario list detail nav: pending reverse` → `列表詳情導頁：待簽核Reverse` |


> 對應測試程式：`ar/scenario/list-detail-navigation.spec.ts`

## 這是什麼

本檔說明 **可執行的 Playwright 案例**（`.spec.ts`）。`steps/` 底下的 `.ts` 是被本檔 import 的**操作片段**，本身不是 `playwright test` 入口，故不強制一對一同名 md。

## 案例（test 標題）

- `@ar @scenario list detail nav: ${c.title}`
- `@ar @scenario list detail nav: carry report`
- `@ar @scenario list detail nav: pending carry`
- `@ar @scenario list detail nav: pending reverse`

## 步驟與斷言（由腳本組裝／呼叫）

1. 切換用戶
2. 切換至簽核人若可
3. 列表依單號查詢並點進開立

## 執行

```powershell
cd web/playwright
npm run test:detail-nav
```

## 缺測資

若出現 `DATA_NOT_AVAILABLE`／`test.skip`，屬缺測資略過，**不是**功能 FAIL。
