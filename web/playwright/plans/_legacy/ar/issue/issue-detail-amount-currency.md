# issue-detail-amount-currency（明細金額與幣別）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | issue-detail-amount-currency.spec.ts（**尚未建立**） |
| 原中文名稱 | 明細金額與幣別 |
| 說明 | 匯率、LC 捨入（NTD／VND 取整、CNY 兩位）、TW 未稅、QR slip_code |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P1｜波次：1｜task：#7

### 規格依據

- `ar-payment.ts` 匯率／LC；`format.service` 捨入；body QR `slip_code` 僅 UI

### 變因維度

- D1、D2

### 前置狀態與測資

- 需匯率主檔有外幣→本位幣；無匯率時現況默認 1（可單列案例）
- VND：WVN；NTD：WHQ；RMB：WZS

### 案例清單

| 編號 | test 標題（規劃） | 變因 | 斷言 | 預期 |
| --- | --- | --- | --- | --- |
| ISS-40 | `@ar @issue NTD amount_lc rounds integer` | WHQ＋外幣或整數 | LC 顯示取整 | PASS |
| ISS-41 | `@ar @issue RMB amount_lc two decimals` | WZS | LC 兩位 | PASS |
| ISS-42 | `@ar @issue VND amount_lc rounds integer` | WVN | 取整同 NTD | PASS／skip |
| ISS-43 | `@ar @issue TW untaxed equals LC over 1.05` | WHQ | 未稅＝round(LC/1.05) | PASS |
| ISS-44 | `@ar @issue non-TW untaxed is zero` | WZS | 未稅顯示 0 | PASS |
| ISS-45 | `@ar @issue QR requires slip_code` | method=QR | 無支付編碼確認失敗 | PASS |
| ISS-46 | `@ar @issue missing rate falls back to 1` | 無匯率幣別 | LC≈金額 | 文件化現況 |

### 產出狀態

- 暫存可選：`ST-DRAFT`＋tags currency／method

### 單據紀錄

- 前綴 `ISS-4x`；備註可帶標記；可重用 draft

### 可重用片段

- 待增：`assert-amount-lc`、`assert-untaxed`、`select-payment-method-qr`

### 待確認

- 明細 `amount` 依本位幣捨入是否符合規格
