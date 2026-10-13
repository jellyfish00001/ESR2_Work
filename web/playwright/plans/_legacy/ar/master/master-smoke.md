# master-smoke（主檔煙霧）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | master-smoke.spec.ts |
| 原中文名稱 | 主檔煙霧 |
| 說明 | 主檔煙霧：四個主檔頁可開啟並查詢 |
| 各 test 原中文標題 | `@ar @master master smoke: ${m.title}` → `主檔煙霧：${m.title}` |


> 對應測試程式：`ar/master/master-smoke.spec.ts`

## 這是什麼

本檔說明 **可執行的 Playwright 案例**（`.spec.ts`）。`steps/` 底下的 `.ts` 是被本檔 import 的**操作片段**，本身不是 `playwright test` 入口，故不強制一對一同名 md。

## 案例（test 標題）

- `@ar @master master smoke: ${m.title}`

## 步驟與斷言（由腳本組裝／呼叫）

1. 切換用戶
2. 主檔煙霧查詢

## 執行

```powershell
cd web/playwright
npm run test:master
```

## 缺測資

若出現 `DATA_NOT_AVAILABLE`／`test.skip`，屬缺測資略過，**不是**功能 FAIL。
