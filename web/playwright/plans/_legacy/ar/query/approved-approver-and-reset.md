# approved-approver-and-reset（已簽核簽核人與重設）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | approved-approver-and-reset.spec.ts |
| 原中文名稱 | 已簽核簽核人與重設 |
| 說明 | 查詢條件：已簽核簽核人與重設 |
| 各 test 原中文標題 | `@ar @query filters: approved approver and reset` → `查詢條件：已簽核簽核人與重設` |


> 對應：`ar/query/approved-approver-and-reset.spec.ts`

## 案例

- `@ar @query filters: approved approver and reset`

## 執行

```powershell
npx playwright test --project=chromium --grep "已簽核簽核人"
```
