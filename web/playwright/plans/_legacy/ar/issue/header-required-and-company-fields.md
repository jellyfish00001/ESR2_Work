# header-required-and-company-fields（開立表頭必填與公司別欄位）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | header-required-and-company-fields.spec.ts |
| 原中文名稱 | 開立表頭必填與公司別欄位 |
| 說明 | 開立規格：表頭必填與公司別欄位 |
| 各 test 原中文標題 | `@ar @issue spec: header required marks and empty save fails` → `開立規格：表頭必填標示與未填暫存失敗`<br>`@ar @issue spec: TW carrier and target locked` → `開立規格：TW載具區與對象鎖定`<br>`@ar @issue spec: non-TW hides carrier` → `開立規格：非TW隱藏載具` |


> 對應測試程式：`ar/issue/header-required-and-company-fields.spec.ts`

## 這是什麼

本檔說明 **可執行的 Playwright 案例**（`.spec.ts`）。
`steps/` 的 `.ts` 是被 import 的**操作片段**，不是測試入口，因此**不**強制同名 md。

## 案例（test 標題）

- `@ar @issue spec: header required marks and empty save fails`
- `@ar @issue spec: TW carrier and target locked`
- `@ar @issue spec: non-TW hides carrier`

## 步驟與斷言（腳本組裝／呼叫）

1. 切換用戶
2. 開啟開立頁
3. 斷言開立表頭必填標示
4. 斷言未填表頭暫存應失敗
5. 斷言載具區域可見
6. 斷言繳款對象可編輯
7. 列出非 WHQ 公司選項

## 執行

```powershell
cd web/playwright
npm run test:issue-spec
```

## 缺測資

若出現 `DATA_NOT_AVAILABLE`／`test.skip`，屬缺測資略過，**不是**功能 FAIL。

## 人工補充

### 預期

| 案例 | 預期 |
|------|------|
| 必填＋暫存失敗 | 公司／方式／類別／事項／對象有必填標；空表暫存 → 錯誤 toast |
| TW 載具 | WHQ 顯示行動條碼／捐贈／列印；繳款對象不可編輯 |
| 非 TW | 有非 TW area 公司時載具隱藏且對象可編輯；否則 skip |
