# carry-report-filters（入賬報表篩選）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | carry-report-filters.spec.ts（**尚未建立**） |
| 原中文名稱 | 入賬報表篩選 |
| 說明 | 預設入賬會計；貸方金額加總；展開欄；下載；Reverse／傳票號按鈕；Posted 受阻 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P1｜波次：5｜task：#16

### 規格依據

- 入賬清單明細報表.md；`ArAccountReportDomainService`；既有 `carry-report-query`（永遠 skip posted）

### 變因維度

- —；需 acctant 有值的單（F1 已同意）

### 前置狀態與測資

- claim 已過 F1、acctant＝登入者；未過 F1 的單預設查不到
- Posted／Reverse：受阻 #23 或 SQL seed

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| CRY-60 | `@ar @carry report default accountant hides pre-F1` | 預設查無未回壓單 | PASS |
| CRY-61 | `@ar @carry report filters rno company status dates` | 組合篩選 | PASS |
| CRY-62 | `@ar @carry report amount sums credit only` | 僅貸方 actamt1 | PASS |
| CRY-63 | `@ar @carry report expand detail columns` | 展開可見關鍵欄 | PASS |
| CRY-64 | `@ar @carry report download page and all` | xlsx | PASS |
| CRY-65 | `@ar @carry report open slip new tab` | 點 rno | PASS |
| CRY-66 | `@ar @carry Reverse button only Posted accountant` | disabled 條件 | **受阻**／seed |
| CRY-67 | `@ar @carry update reverse docno ApprovedReversed` | — | **受阻** |

### 產出狀態

- 查詢不改；Reverse 受阻案例不跑

### 單據紀錄

- 前綴 `CRY-6x`；消費已同意單；可重用唯讀

### 可重用片段

- 既有：`carry-report-query`（改認領條件：勿要求 head.status=posted）
- 待增：`assert-report-credit-sum`、`download-account-report`

### 待確認

- Failed／Pending 與 enum 對應
