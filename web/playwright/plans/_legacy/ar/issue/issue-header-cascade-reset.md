# issue-header-cascade-reset（表頭連動清空）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | issue-header-cascade-reset.spec.ts（**尚未建立**） |
| 原中文名稱 | 表頭連動清空 |
| 說明 | 改公司／類別清空明細與下游欄位；有明細時事項鎖定；SOP；無模組預設 A01 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：1｜task：#7

### 規格依據

- 繳款單開立.md；`ar-payment-slip.component.ts` 改公司清空明細（無確認框）、改類別清空事項／客戶；`hasDetails` 鎖事項

### 變因維度

- D1、D4

### 前置狀態與測資

- 兩間以上授權公司；事項含 `sop_path` 至少一筆（無則 skip SOP 案例）

### 案例清單

| 編號 | test 標題（規劃） | 步驟摘要 | 斷言 | 預期 |
| --- | --- | --- | --- | --- |
| ISS-10 | `@ar @issue change company clears details` | 填表頭＋一筆明細→改公司 | 明細清空；類別／事項／客戶清空 | PASS |
| ISS-11 | `@ar @issue change type clears subject and customer` | 選類別事項後改類別 | 事項／客戶清空 | PASS |
| ISS-12 | `@ar @issue subject locked when has details` | 有明細時開事項下拉 | 事項 disabled | PASS |
| ISS-13 | `@ar @issue SOP link when sop_path` | 選有 SOP 事項 | 顯示 SOP 連結可開 | PASS／skip |
| ISS-14 | `@ar @issue empty module defaults A01 fields` | 選無 module 事項（若有） | 出現 A01 欄且必填 | PASS／skip |

### 產出狀態

- 可不留 rno；若暫存為驗證清空後重填：`ST-DRAFT`

### 單據紀錄

- 前綴 `ISS-1x`；可重用：清空類不強制留單；暫存則可重用為 draft

### 可重用片段

- 既有：`fill-issue-header`、`add-detail-line`
- 待增：`change-company-expect-clear`、`assert-subject-locked`

### 待確認

- 改繳款方式不清空明細是否符合規格
