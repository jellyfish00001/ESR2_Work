# issue-receipt-wzs-wtzs（中山開立收據）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | issue-receipt-wzs-wtzs.spec.ts（**尚未建立**） |
| 原中文名稱 | 中山開立收據 |
| 說明 | 僅 WZS／WTZS 顯示開立收據；取消勾選確認；預覽 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P2｜波次：1｜task：#7

### 規格依據

- body `issue_receipt`；Slip 產 PDF 失敗不擋；不同底稿 WZS／WTZS

### 變因維度

- D1（WZS／WTZS）

### 前置狀態與測資

- 登入者可選 WZS 或 WTZS；無權限 → skip

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| ISS-60 | `@ar @issue receipt checkbox only WZS WTZS` | WHQ 無勾選；WZS 有 | PASS |
| ISS-61 | `@ar @issue uncheck receipt shows confirm` | 取消勾選跳確認 | PASS |
| ISS-62 | `@ar @issue receipt preview button when checked` | 預覽鈕可見／可開 | PASS |
| ISS-63 | `@ar @issue save with receipt does not block on PDF fail` | 暫存成功（PDF 失敗僅 log） | PASS（難模擬失敗可文件化） |

### 產出狀態

- `ST-DRAFT` tags `company=WZS|WTZS` `receipt=Y`

### 單據紀錄

- 前綴 `ISS-6x`；可重用 draft

### 可重用片段

- 待增：`assert-receipt-checkbox-visible`、`toggle-receipt-with-confirm`

### 待確認

- 收據未寫 `ar_payment_receipt`（本期不做）是否要斷言「無列」
