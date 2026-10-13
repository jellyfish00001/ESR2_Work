# issue-paid-statement-selection（Paid 對帳單選取）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | issue-paid-statement-selection.spec.ts（**尚未建立**） |
| 原中文名稱 | Paid 對帳單選取 |
| 說明 | Paid 金額停用、QR／REMIT 查詢、單選、未選提示、CASH 錯誤、KG-06／KG-07 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：1｜task：#5／#7

### 規格依據

- `ArBankStmtDomainService` QueryPaidDocuments；body Paid 金額 disabled；既有 `paid-select-statement-then-cancel`、`add-paid-statement-line`

### 變因維度

- D2、D3

### 前置狀態與測資

- QR：`ar_bank_stmt_qr` status=unposted（建議先 `upload-whq-qr-statement` 產 AGENT-TEST-QR）
- REMIT：ICBC／CCB／Unified unposted＋公司相符
- 無資料 → `DATA_NOT_AVAILABLE`
- **送出綁定後取消不會還原 unposted＝不可重用該對帳單（KG-07）**

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| ISS-50 | `@ar @issue Paid amount disabled needs statement` | 金額停用；按鈕可見 | PASS |
| ISS-51 | `@ar @issue QR modal filters by date and slip_code` | 查詢條件與勾選帶入金額／stmt_id | PASS |
| ISS-52 | `@ar @issue REMIT modal company exact match` | 公司過濾；付款人名 contains | PASS／skip |
| ISS-53 | `@ar @issue statement single select only` | 僅一筆可勾 | PASS |
| ISS-54 | `@ar @issue confirm without selection shows please-select` | 提示 | PASS |
| ISS-55 | `@ar @issue CASH Paid query returns error` | Invalid payment method | PASS |
| ISS-56 | `@ar @issue Paid confirm without statement allowed` | 金額空仍確認 | **KG-06** |
| ISS-57 | `@ar @issue switch Unpaid to Paid keeps lines without stmt` | 明細不清空 | 文件化 |
| ISS-58 | `@ar @issue two drafts can pick same unposted stmt` | 暫存不綁定 | 文件化 |
| ISS-59 | `@ar @issue cancel after bind leaves stmt posted` | 取消後對帳單不可再選 | **KG-07／不可重用** |

### 產出狀態

- 暫存：`ST-DRAFT` checkStatus=Paid  
- 送出：`ST-S1-PENDING`＋Stage2 future  
- 取消：`ST-CANCELED`；對帳單消耗

### 單據紀錄

- 前綴 `ISS-5x`；標記寫簽核／備註；**ISS-59 標 notes=statement-consumed 不可重用對帳單**
- ledger tags：`checkStatus=Paid`、`method=QR|REMIT`

### 可重用片段

- 既有：`add-paid-statement-line`、`upload-bank-statement`
- 待增：`open-paid-document-modal`、`assert-stmt-status-after-cancel`

### 待確認

- 綁定衝突「覆蓋 vs 拒絕」註解與程式不一致
