# issue-submit-negative（送出負向）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | issue-submit-negative.spec.ts（**尚未建立**） |
| 原中文名稱 | 送出負向 |
| 說明 | TwPersonInChargeRequired、DeptManagerRequired、Finance1Required、凍結客戶、FlowOngoing、失敗回 temporary、API NotEditable |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：1｜task：#7／#9

### 規格依據

- `GenerateStage1` 錯誤碼；Slip Persist 失敗回 temporary；`IsEditableStatus`／`NotEditable`

### 變因維度

- D1、D3、D6

### 前置狀態與測資

| 案例 | 測資 |
| --- | --- |
| TW 無承辦 | WHQ 事項 `person_in_charge` 空（少見；無則 skip 或主檔暫時清空——**禁止腳本改主檔**，改 skip） |
| 非 TW 無主管 | WZS／WVN 現況無承辦；組織無部級→`DeptManagerRequired` |
| Paid 無 F1 | 事項 `finance1_pic` 空（DEV 多有值；空則測） |
| 凍結客戶 | `is_block=X`（#18 後；現多空→skip） |
| FlowOngoing | 同 rno 已有進行中流程 |

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| ISS-70 | `@ar @issue submit TW without PIC fails` | 訊息 TwPersonInChargeRequired；head=temporary | PASS／skip |
| ISS-71 | `@ar @issue submit non-TW without dept manager fails` | DeptManagerRequired；temporary | PASS／skip |
| ISS-72 | `@ar @issue submit Paid without Finance1 fails` | Finance1Required／AssigneesNotFound | PASS／skip |
| ISS-73 | `@ar @issue submit blocked customer fails` | 客戶凍結錯誤 | PASS／skip（#18） |
| ISS-74 | `@ar @issue resubmit while flow ongoing fails` | FlowOngoing | PASS |
| ISS-75 | `@ar @issue submit fail reloads as temporary` | UI 重載暫存可編 | PASS |
| ISS-76 | `@ar @issue API save pending_approval returns NotEditable` | API 錯碼 | PASS |

### 產出狀態

- 失敗後：`ST-DRAFT`（temporary）；成功負向不進簽核
- ledger notes 記錯誤碼

### 單據紀錄

- 前綴 `ISS-7x`；標記可寫備註；**可重用** temporary 供再送出測
- 勿用 stub/seed-head 覆寫共用事項主檔（見簽核 stub 風險）

### 可重用片段

- 既有：`submit-issue`、`click-save-should-fail`
- 待增：`assert-submit-error-code`、`api-save-expect-not-editable`

### 待確認

- 非 TW 有主管時正向路徑是否另開 approval 檔覆蓋
