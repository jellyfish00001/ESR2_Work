# Paid 對帳單控制

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `paid-statement-controls.spec.ts` | Paid 對帳單控制 | ISS-50～55 的 Paid UI/query 行為；不送出、不綁定、不消耗 statement |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| ISS-50 | Paid amount is disabled and statement selector is visible | REMIT/Paid 新增明細時金額 disabled、選單按鈕可見 |
| ISS-51 | QR paid query sends payment date and slip code | QR query body 帶付款日期、公司與 slipCode；只查詢不選列 |
| ISS-52 | REMIT paid query sends company and payer filter | REMIT query body 帶公司與 payerName；只查詢不選列 |
| ISS-53 | paid statement selector is single-select | 至少兩列時依序選取；僅最後一列保持勾選，資料不足 skip |
| ISS-54 | confirming without a selected statement warns | 不選列確認時顯示警告，modal 保持開啟 |
| ISS-55 | CASH paid query returns invalid payment method | API 回傳 Invalid payment method，UI 顯示錯誤 |

執行：`npm run test:case -- ISS-50 ISS-51 ISS-52 ISS-53 ISS-54 ISS-55`