# issue-detail-module-fields（模組明細欄位）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | issue-detail-module-fields.spec.ts（**尚未建立**） |
| 原中文名稱 | 模組明細欄位 |
| 說明 | A01～A09 顯示／必填（資料驅動）；A03 公告；A09＝KG-01 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：1｜task：#7／#11

### 規格依據

- 繳款單開立.md 模組欄；`payment-slip-body` `requiredByModule`（無 A09）；footer A03 notice

### 變因維度

- D4；公司見 MATRIX（WHQ 僅 A08；A01～A07／A09 用 WZS／WCD 等）

### 前置狀態與測資

```sql
SELECT company, payment_subject, payment_subject_module
FROM ar_sys_payment_item
WHERE isdeleted = false AND isenable = 'Y'
  AND payment_subject_module = :module
LIMIT 5;
```

- 無對應模組事項 → skip 該模組案例（`DATA_NOT_AVAILABLE`）
- CN 無承辦不影響「僅開明細彈窗」案例

### 案例清單

| 編號 | test 標題（規劃） | 模組 | 斷言 | 預期 |
| --- | --- | --- | --- | --- |
| ISS-20 | `@ar @issue module A01 fields required` | A01 | 三欄顯示；空確認失敗；填後可確認 | PASS |
| ISS-21 | `@ar @issue module A02 fields required` | A02 | 社保兩欄必填 | PASS |
| ISS-22 | `@ar @issue module A03 vendor and notice` | A03 | 廠商必填；footer 公告可見 | PASS |
| ISS-23 | `@ar @issue module A04 fields required` | A04 | 理賠兩欄 | PASS |
| ISS-24 | `@ar @issue module A05 fields required` | A05 | 培訓部門 | PASS |
| ISS-25 | `@ar @issue module A06 fields required` | A06 | 料號／報廢 | PASS |
| ISS-26 | `@ar @issue module A07 fields required` | A07 | 政府／補助 | PASS |
| ISS-27 | `@ar @issue module A08 fields required` | A08 | WHQ；訂單／產品 | PASS |
| ISS-28 | `@ar @issue module A09 payroll month not enforced` | A09 | 有星號但可不填確認 | **KG-01** |
| ISS-29 | `@ar @issue module A00 no extra fields` | A00 | 無 A01～A09 額外欄 | PASS |

### 產出狀態

- 可不送出；若暫存：`ST-DRAFT`＋tags `module=Axx`

### 單據紀錄

- 前綴 `ISS-2x`；明細備註 `[PW ISS-2x …]`；可重用 draft（標 module tag 供後續）

### 可重用片段

- 既有：`assert-detail-required-fails`、`add-detail-line`；`issue-scenario-matrix` 僅抽樣
- 待增：`assert-module-fields(module)` 資料驅動

### 待確認

- A09 修復後改 PASS 並驗 YYYYMM
