# detail-required（開立明細必填）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | detail-required.spec.ts |
| 原中文名稱 | 開立明細必填 |
| 說明 | 開立校驗：明細必填 |
| 各 test 原中文標題 | `@ar @issue validation: detail required` → `開立校驗：明細必填` |


> 對應：`ar/issue/detail-required.spec.ts`

## 案例

- `@ar @issue validation: detail required`

## 步驟

1. 切換用戶 → 開立 → 填表頭
2. 開新增明細不填必填 → 確認失敗
3. 新增一筆明細成功

## 執行

```powershell
npx playwright test --project=chromium --grep "@ar @issue validation: detail required"
```
