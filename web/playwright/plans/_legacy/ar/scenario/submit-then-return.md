# submit-then-return（開立送出後返回）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | submit-then-return.spec.ts |
| 原中文名稱 | 開立送出後返回 |
| 說明 | 開立送出後返回 |
| 各 test 原中文標題 | `@ar @scenario submit then return` → `開立送出後返回` |


> 對應測試程式：`ar/scenario/submit-then-return.spec.ts`

## 案例

- `@ar @scenario submit then return`

## 步驟

1. 開立送出 → 切換待簽人 → 進開立
2. 填意見 → 返回確認
3. 断言 head.status = returned，且頁面出現暫存鈕（可再編輯）

## 執行

```powershell
cd web/playwright
npx playwright test --grep "@ar @scenario submit then return"
```
