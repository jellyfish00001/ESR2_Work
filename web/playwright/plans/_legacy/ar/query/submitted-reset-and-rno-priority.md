# submitted-reset-and-rno-priority（已申請重設與單號優先）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | submitted-reset-and-rno-priority.spec.ts |
| 原中文名稱 | 已申請重設與單號優先 |
| 說明 | 查詢條件：已申請重設與單號優先 |
| 各 test 原中文標題 | `@ar @query filters: submitted reset and rno priority` → `查詢條件：已申請重設與單號優先` |


> 對應：`ar/query/submitted-reset-and-rno-priority.spec.ts`

## 案例

- `@ar @query filters: submitted reset and rno priority`

## 執行

```powershell
npx playwright test --project=chromium --grep "已申請重設"
```
