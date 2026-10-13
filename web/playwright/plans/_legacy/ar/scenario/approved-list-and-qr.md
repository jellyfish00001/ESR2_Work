# approved-list-and-qr（同意後已簽核與QR）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | approved-list-and-qr.spec.ts |
| 原中文名稱 | 同意後已簽核與QR |
| 說明 | 同意後已簽核查詢唯讀與開立頁 QR 預覽 |
| 各 test 原中文標題 | `@ar @scenario after approve approved query read-only` → `同意後已簽核查詢與唯讀`<br>`@ar @scenario after approve issue page QR preview` → `同意後開立頁QR預覽` |


> 對應：`ar/scenario/approved-list-and-qr.spec.ts`（半套升級為正式主鏈）

## 案例

- `@ar @scenario after approve approved query read-only` — `連續同意至核准` → 已簽核列表有列 → 同頁開立暫存隱藏
- `@ar @scenario after approve issue page QR preview` — approved 後 detail 有 VA；開立頁可見 QR／虛擬帳號文案

## 步驟／斷言

1. WHQ 開立送出並切簽核人
2. `連續同意至核准`（同頁 data query 同意，避開待簽核列表初始查詢競態）
3. 已簽核：列表依 rno 可見；`open existing issue page` 後無暫存鈕
4. QR：`斷言明細虛擬帳號`＋`assert issue page shows VA or QR`

## 執行

```powershell
cd web/playwright
npx playwright test --project=chromium --grep "同意後已簽核|同意後開立頁QR"
```

## 相關

舊半套 `已簽核查詢與點詳情`／`開立QR預覽` 仍可認領 ledger；正式路徑以此檔為準。
