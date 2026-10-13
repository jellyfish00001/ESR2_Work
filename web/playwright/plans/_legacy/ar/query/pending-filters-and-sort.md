# pending-filters-and-sort（待簽核篩選與排序）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | pending-filters-and-sort.spec.ts（**尚未建立**） |
| 原中文名稱 | 待簽核篩選與排序 |
| 說明 | 公司／申請人／日期／類型／主旨；待簽天數排序；peer 後消失；AR04 分配 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P1｜波次：3｜task：#10

### 規格依據

- 待簽核表單.md；`ArPaymentPendingDomainService`；既有 `pending-by-filters` 僅單號

### 變因維度

- D7；消費 ST-S1-PENDING／ST-S2-*

### 前置狀態與測資

- ledger claim 待簽單；切換至 `aassignedemplid`；AR04＋PIC2 才有分配鈕
- 無單 → `DATA_NOT_AVAILABLE`

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| QRY-01 | `@ar @query pending filter by rno exact` | 精確命中（擴充既有） | PASS |
| QRY-02 | `@ar @query pending filter company applicant date type subject` | 各條件縮小結果 | PASS |
| QRY-03 | `@ar @query pending sort by waiting days desc` | 待簽天數降序 | PASS |
| QRY-04 | `@ar @query peer approve removes from pending` | 同關第二人列表無單 | PASS |
| QRY-05 | `@ar @query AR04 allocation button on PIC2` | 分配鈕條件 | PASS／skip |

### 產出狀態

- 查詢不改狀態；peer 案例會推進簽核→更新 ledger

### 單據紀錄

- 前綴 `QRY-0x`；消費既有 rno；若同意需意見標記；可重用剩餘 pending

### 可重用片段

- 既有：`pending`、`query-filters`、`pending-by-filters`
- 待增：`fill-pending-filters`、`assert-pending-sort`

### 待確認

- 待簽天數起算＝關卡建立時間（非申請日）
