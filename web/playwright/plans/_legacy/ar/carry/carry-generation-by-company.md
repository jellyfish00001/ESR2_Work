# carry-generation-by-company（入賬產製依公司）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | carry-generation-by-company.spec.ts（**尚未建立**） |
| 原中文名稱 | 入賬產製依公司 |
| 說明 | TW／CN 欄位對照；DR／SA；多帳號 30000；稅金尾差；VN 不支援；A09；遺失賠償 project_code |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：4｜task：#26｜對照既有 E1～E12／N1～N6

### 規格依據

- 入賬明細轉換邏輯.md；`ArCashCarryHeadDetailDomainService`；flow-cashcarry-sign.md

### 變因維度

- D1、D4、D5

### 前置狀態與測資

- WHQ／WZS／WCD／WVN Paid→F1；跨月明細做 SA；多帳號明細；A09 事項（WCD）
- API＋DB 斷言為主；先修 `query-carry-detail`（KG-15）

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| CRY-30 | `@ar @carry TW DR fields postkey 01 dates null` | 對照 E 系列 | PASS |
| CRY-31 | `@ar @carry WZS dates null vs WCD cdate` | CN 差異 | PASS／skip |
| CRY-32 | `@ar @carry SA cross-month no debit` | 僅 50；N2 | PASS |
| CRY-33 | `@ar @carry same slip DR and SA mix` | 兩 head | PASS／skip |
| CRY-34 | `@ar @carry multi account split 30000` | 多貸方行 | PASS |
| CRY-35 | `@ar @carry tax line and remainder` | 稅行／尾差最後筆 | PASS／skip |
| CRY-36 | `@ar @carry foreign currency rate` | rate／actamt2 | PASS／skip |
| CRY-37 | `@ar @carry VN CompanyNotSupported` | 錯誤碼 | PASS |
| CRY-38 | `@ar @carry A09 asinmnt XINZI pattern` | SA asinmnt | PASS／skip |
| CRY-39 | `@ar @carry lost-compensation order project_code` | order 欄 | PASS／skip |

### 產出狀態

- `ST-CARRY-UNPOSTED`；tags company／docType=DR|SA

### 單據紀錄

- 前綴 `CRY-3x`；history 記 carryno；可重用 Unposted（注意重產會刪）

### 可重用片段

- 既有：`generate-carry-on-finance1`、`assert-carry-balanced`、`carry-negative-cases`（修後）
- 待增：`assert-carry-head-fields(company)`

### 待確認

- SA `ch.bank`、稅金 Assignment；pstitem／stat／excelline 預設
