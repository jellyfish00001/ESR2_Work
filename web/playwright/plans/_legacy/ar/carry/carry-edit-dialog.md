# carry-edit-dialog（入賬編輯彈窗）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | carry-edit-dialog.spec.ts（**尚未建立**） |
| 原中文名稱 | 入賬編輯彈窗 |
| 說明 | 7 欄 maxlength、trim、無異動、取消丟棄、42180000 紅框、history_update、白名單 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：4｜task：#26

### 規格依據

- `ar-payment-carry-detail`；`ERSConsts` 編輯白名單長度；`update-detail` API

### 變因維度

- 字數表；ST-CARRY-UNPOSTED

### 前置狀態與測資

- F1 待簽＋管理角色；已有 Unposted heads；會科 42180000 列（若無 skip 紅框案例）
- **勿**在 lineText 等欄寫 `[PW …]`

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| CRY-10 | `@ar @carry edit fields maxlength` | 7 欄上限 | PASS |
| CRY-11 | `@ar @carry edit trim on save` | 前後空白去除 | PASS |
| CRY-12 | `@ar @carry edit no changes shows message` | 無異動提示 | PASS |
| CRY-13 | `@ar @carry edit cancel discards` | 重開為舊值 | PASS |
| CRY-14 | `@ar @carry 42180000 missing custer highlights` | 紅框不擋存 | PASS／skip |
| CRY-15 | `@ar @carry edit writes history_update` | 格式含 user／欄位；≤200 | PASS |
| CRY-16 | `@ar @carry edit rejects non-whitelist fields` | API 忽略／錯 | PASS |

### 產出狀態

- 仍 ST-CARRY-UNPOSTED；ledger notes 可記 edited

### 單據紀錄

- 前綴 `CRY-1x`；可重用同一 Unposted 單

### 可重用片段

- 既有：`carry-actions` update-detail
- 待增：`open-carry-edit-dialog`、`assert-history-update`

### 待確認

- 無
