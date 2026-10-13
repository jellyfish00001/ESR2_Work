# carry-visibility-by-role-stage（入賬顯示權限）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | carry-visibility-by-role-stage.spec.ts（**尚未建立**） |
| 原中文名稱 | 入賬顯示權限 |
| 說明 | canView／canEdit／canRegenerate：管理角色且簽核人；F1 pending 可編；同意後唯讀；Posted 受阻 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：4｜task：#26／#11

### 規格依據

- `ArCashCarryDomainService.ResolveAccessAsync`／`ResolveCarryAccess`；UI `ar-payment-carry-detail`；KG-13 文案

### 變因維度

- D7、D8；ST-S2-F1／ST-CARRY-UNPOSTED

### 前置狀態與測資

- Paid 單進 F1（`approve-to-finance1`）；F1 待簽人兼管理角色；申請人 Admin 對照
- Posted：SQL seed 或受阻

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| CRY-01 | `@ar @carry hidden before Finance1` | 區塊不顯示 | PASS |
| CRY-02 | `@ar @carry hidden for non-signer even Admin applicant` | canView false | PASS |
| CRY-03 | `@ar @carry hidden for signer without manage role` | canView false | PASS |
| CRY-04 | `@ar @carry F1 pending manage role can edit regenerate` | 按鈕可見 | PASS |
| CRY-05 | `@ar @carry after F1 approve read-only` | 無編輯／重產 | PASS |
| CRY-06 | `@ar @carry Posted hides edit` | — | **受阻 #23／seed** |
| CRY-07 | `@ar @carry empty state message` | 「入賬資料尚未產生」 | PASS |

### 產出狀態

- 不必然改狀態；切身分查詢

### 單據紀錄

- 前綴 `CRY-0x`；消費 ST-S2-F1；可重用給編輯／重產

### 可重用片段

- 既有：`query-carry-detail`（**先修 KG-15**）、`switch-user`
- 待增：`assert-carry-panel-flags`

### 待確認

- 錯誤訊息「或」vs 程式「且」（KG-13）
