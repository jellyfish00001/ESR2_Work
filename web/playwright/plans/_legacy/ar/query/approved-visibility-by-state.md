# approved-visibility-by-state（已簽核可見性）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | approved-visibility-by-state.spec.ts（**尚未建立**） |
| 原中文名稱 | 已簽核可見性 |
| 說明 | rejected／returned／invited 可見；狀態標籤；管理改簽核人；下載；單號優先 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P1｜波次：3｜task：#15

### 規格依據

- 已簽核表單查詢.md；Approved Domain 非 pending／future 且 approveremplid 含查詢人；既有 approved-approver-and-reset、approved-list-and-qr

### 變因維度

- D7；消費已簽過的單

### 前置狀態與測資

- claim 曾同意／駁回／返回／邀簽的 rno；AR01 system 結案可能不掛使用者

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| QRY-20 | `@ar @query approved list shows rejected returned` | 簽過的人查得到 | PASS |
| QRY-21 | `@ar @query approved shows invited record` | 邀簽 before 紀錄 | PASS／依賴 APV-22 |
| QRY-22 | `@ar @query approved status label mapping` | 標籤或原文 | PASS |
| QRY-23 | `@ar @query approved admin can change approver filter` | 一般人鎖定；管理可改 | PASS |
| QRY-24 | `@ar @query approved rno priority` | 單號優先；公司權限略過 KG-11 | PASS |
| QRY-25 | `@ar @query approved download` | 下載 | PASS |
| QRY-26 | `@ar @query approved open detail same tab` | navigate 無 preUrl | PASS |

### 產出狀態

- 不改單據狀態

### 單據紀錄

- 前綴 `QRY-2x`；只讀消費；不強制新標記

### 可重用片段

- 既有：`approved-approver-and-reset`、`list-to-issue`
- 待增：`assert-approved-status-label`

### 待確認

- 舊期 count 紀錄是否仍出現在列表
