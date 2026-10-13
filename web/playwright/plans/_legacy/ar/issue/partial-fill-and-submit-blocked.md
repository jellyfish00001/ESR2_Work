# partial-fill-and-submit-blocked（開立半填與送出阻擋）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | partial-fill-and-submit-blocked.spec.ts |
| 原中文名稱 | 開立半填與送出阻擋 |
| 說明 | 開立校驗：半填暫存與送出無明細阻擋 |
| 各 test 原中文標題 | `@ar @issue validation: partial save and submit without detail blocked` → `開立校驗：半填暫存與送出無明細阻擋` |


> 對應：`ar/issue/partial-fill-and-submit-blocked.spec.ts`

## 案例

- `@ar @issue validation: partial save and submit without detail blocked`

## 步驟

1. 切換用戶 → 開啟開立頁
2. 逐步必填暫存阻擋
3. 填寫開立表頭
4. 斷言送出無明細應阻擋

## 執行

```powershell
npx playwright test --project=chromium --grep "開立校驗"
```
