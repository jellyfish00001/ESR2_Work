# comment-length（開立簽核意見長度）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | comment-length.spec.ts |
| 原中文名稱 | 開立簽核意見長度 |
| 說明 | 開立校驗：簽核意見長度上限 |
| 各 test 原中文標題 | `@ar @issue validation: comment max length` → `開立校驗：簽核意見長度上限` |


> 對應：`ar/issue/comment-length.spec.ts`

## 案例

- `@ar @issue validation: comment max length`

## 執行

```powershell
npx playwright test --project=chromium --grep "開立校驗：簽核意見"
```
