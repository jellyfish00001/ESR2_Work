# edit-draft-and-resave（已申請暫存單編輯再暫存）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | edit-draft-and-resave.spec.ts |
| 原中文名稱 | 已申請暫存單編輯再暫存 |
| 說明 | 已申請暫存單編輯再暫存 |
| 各 test 原中文標題 | `@ar @scenario edit draft and resave` → `已申請暫存單編輯再暫存` |


> 對應：`ar/scenario/edit-draft-and-resave.spec.ts`

## 步驟／斷言

1. 申請人開立暫存取得 rno
2. 已申請依單號查詢 → 同頁 `已申請點編輯`（data query）
3. 再開立頁再暫存成功

## 執行

```powershell
cd web/playwright
npx playwright test --project=chromium --grep 已申請暫存單編輯再暫存
```
