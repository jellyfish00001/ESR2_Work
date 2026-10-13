# submit-then-reject（開立送出後駁回）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | submit-then-reject.spec.ts |
| 原中文名稱 | 開立送出後駁回 |
| 說明 | 開立送出後駁回 |
| 各 test 原中文標題 | `@ar @scenario submit then reject` → `開立送出後駁回` |


> 對應測試程式：`ar/scenario/submit-then-reject.spec.ts`

## 案例

- `@ar @scenario submit then reject`

## 步驟

1. 開立送出 → 切換待簽人 → 進開立
2. 填意見 → 駁回確認
3. 断言 head.status = rejected

## 執行

```powershell
cd web/playwright
npx playwright test --grep "@ar @scenario submit then reject"
```
