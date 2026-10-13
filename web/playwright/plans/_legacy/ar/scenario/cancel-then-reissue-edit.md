# cancel-then-reissue-edit（已申請取消後再開立編輯）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | cancel-then-reissue-edit.spec.ts |
| 原中文名稱 | 已申請取消後再開立編輯 |
| 說明 | 已申請取消後再開立編輯 |
| 各 test 原中文標題 | `@ar @scenario cancel then reissue edit` → `已申請取消後再開立編輯` |


> 對應：`ar/scenario/cancel-then-reissue-edit.spec.ts`

## 步驟／斷言

1. 自建暫存 → 已申請取消 → head=`canceled`
2. 同頁再開編輯（canceled 可編）→ 再暫存回 `temporary`

## 執行

```powershell
cd web/playwright
npx playwright test --project=chromium --grep 已申請取消後再開立編輯
```
