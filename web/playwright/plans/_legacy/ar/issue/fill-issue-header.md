# fill-issue-header（填寫開立表頭）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | fill-issue-header.spec.ts |
| 原中文名稱 | 填寫開立表頭 |
| 說明 | 開立頁可填寫表頭 |
| 各 test 原中文標題 | `@ar @issue issue page can fill header` → `開立頁可填寫表頭` |


> 對應測試程式：`ar/issue/fill-issue-header.spec.ts`

## 這是什麼

本檔說明 **可執行的 Playwright 案例**（`.spec.ts`）。`steps/` 底下的 `.ts` 是被本檔 import 的**操作片段**，本身不是 `playwright test` 入口，故不強制一對一同名 md。

## 案例（test 標題）

- `@ar @issue issue page can fill header`

## 步驟與斷言（由腳本組裝／呼叫）

1. 開啟開立頁
2. 填寫開立表頭
3. 断言表頭下拉已有值

## 執行

```powershell
cd web/playwright
npx playwright test --project=chromium --grep "@ar @issue issue page can fill header"
```

## 缺測資

若出現 `DATA_NOT_AVAILABLE`／`test.skip`，屬缺測資略過，**不是**功能 FAIL。
