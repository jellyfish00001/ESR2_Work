# issue-scenario-matrix（開立情境矩陣）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | issue-scenario-matrix.spec.ts |
| 原中文名稱 | 開立情境矩陣 |
| 說明 | 開立情境／矩陣：TW 與非 TW、對象、模組抽樣 |
| 各 test 原中文標題 | `@ar @issue scenario: TW vs non-TW carrier and target` → `開立情境：TW與非TW載具及對象`<br>`@ar @issue scenario: Employee and Vendor customer field` → `開立情境：對象Employee與Vendor客戶欄`<br>`@ar @issue matrix: module A01 or A04 sample` → `開立矩陣：模組欄A01或A04抽樣` |


> 對應：`ar/issue/issue-scenario-matrix.spec.ts`

## 案例

- `@ar @issue scenario: TW vs non-TW carrier and target`
- `@ar @issue scenario: Employee and Vendor customer field`
- `@ar @issue matrix: module A01 or A04 sample`

## 依賴

事項主檔需有對應 module／Vendor；否則 `DATA_NOT_AVAILABLE` skip。

## 執行

```powershell
npx playwright test --project=chromium --grep "開立情境|開立矩陣"
```
