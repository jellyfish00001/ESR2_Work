# master-light-crud（主檔輕量CRUD）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | master-light-crud.spec.ts |
| 原中文名稱 | 主檔輕量CRUD |
| 說明 | 主檔輕量 CRUD：開啟編輯後取消，不落資料 |
| 各 test 原中文標題 | `@ar @master master light CRUD: ${m.title}` → `主檔輕量CRUD：${m.title}` |


> 對應：`ar/master/master-light-crud.spec.ts`

## 案例

- `主檔輕量CRUD：繳款事項|繳款會科|手機條碼|客戶代碼`

原則：查一筆 → 開編輯看必填／長度 → 取消不存。

## 執行

```powershell
npx playwright test --project=chromium --grep "主檔輕量"
```
