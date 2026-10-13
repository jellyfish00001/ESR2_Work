# 明細金額與收據

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `issue-detail-calculations-receipts.spec.ts` | 明細金額與收據 | ISS-40～44 幣別/未稅，ISS-60～62 收據控制與預覽 |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| ISS-40 | NTD amount rounds to integer | WHQ 明細輸入 12.6；本位幣 13 |
| ISS-41 | RMB amount rounds to two decimals | WZS 明細輸入 12.345；本位幣 12.35 |
| ISS-42 | VND amount rounds to integer | WVN 明細輸入 12.6；本位幣 13 |
| ISS-43 | TW before-tax amount reverses VAT | WHQ 金額 105；稅前本幣 100 |
| ISS-44 | non-TW before-tax amount is zero | WZS 金額 105；稅前本幣 0 |
| ISS-60 | receipt control only appears for WZS and WTZS | WHQ 無收據勾選；WZS 有收據勾選 |
| ISS-61 | removing receipt asks for confirmation | WZS 勾選後取消；顯示確認框 |
| ISS-62 | receipt preview opens in modal | WZS 填付款人與金額、勾選；預覽影像在 modal 顯示 |

執行：`npm run test:case -- ISS-40 ISS-41 ISS-42 ISS-43 ISS-44 ISS-60 ISS-61 ISS-62`