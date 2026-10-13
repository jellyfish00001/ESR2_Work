# issue-header-by-region（表頭依地區差異）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | issue-header-by-region.spec.ts（**尚未建立**） |
| 原中文名稱 | 表頭依地區差異 |
| 說明 | TW／非 TW 載具區、繳款對象、客戶代碼連動 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：1｜task：#7

### 規格依據

- `.cursor/tasks/繳款單開立.md` 表頭／載具
- UI：`payment-slip-head`（`isTwCompany`、載具 `*ngIf`）；`ar-payment-slip.component.ts` 預設對象 Employee

### 變因維度

- D1、D6（MATRIX）

### 前置狀態與測資

- 無需既有 rno；需帳號可開 WHQ 與至少一間非 TW（WZS／WCD／WVN）
- 非 TW 切 Vendor：若客戶搜尋無資料 → `DATA_NOT_AVAILABLE`

### 案例清單

| 編號 | test 標題（規劃） | 變因 | 步驟摘要 | 斷言 | 預期 |
| --- | --- | --- | --- | --- | --- |
| ISS-01 | `@ar @issue header TW shows carrier and locks payee` | WHQ | 開立→選 WHQ | 載具區可見；對象鎖定 Employee；捐贈／列印預設 N | PASS |
| ISS-02 | `@ar @issue header non-TW hides carrier and allows Vendor` | WZS／WCD | 開立→選 CN | 載具隱藏；對象可改 | PASS |
| ISS-03 | `@ar @issue Vendor enables customer code` | 非 TW＋Vendor | Employee→Vendor | 客戶代碼應啟用並可搜尋 | **KG-03**（現況可能不連動） |
| ISS-04 | `@ar @issue Employee customer auto-fill when item has code` | 事項有 customer_code | 選事項 | 客戶代碼帶入且停用 | PASS |
| ISS-05 | `@ar @issue mobile barcode star but not required` | TW | 清空條碼暫存／送出 | 現況可過 | **KG-04** |

### 產出狀態

- 本檔以 UI 斷言為主；若暫存：`ST-DRAFT`，`nextStage=submit`，tags：`region`／`company`

### 單據紀錄

- 案例前綴 `ISS-`；暫存時 `recordRno`＋明細備註可寫 `[PW ISS-xx …]`（可選）
- 結束：temporary；可重用：可（給後續開立編輯）

### 可重用片段

- 既有：`open-issue-page`、`fill-issue-header`、`assert-issue-spec-fields`
- 待增：`assert-carrier-region`、`assert-payee-type-locked`

### 待確認

- KG-03 是否列 bug 修復優先
