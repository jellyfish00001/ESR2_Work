# invite-before-after（邀簽之前與之後）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | invite-before-after.spec.ts（**尚未建立**） |
| 原中文名稱 | 邀簽之前與之後 |
| 說明 | inviteMethod -1／1；回到原關或進下一關；invited 紀錄；已簽核可見 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P1｜波次：2｜task：#9｜NAME-MAP 註記簽核邀簽腳本曾遺失

### 規格依據

- `ProcessInviteOnApprove`；sign-off 邀簽參數檢核

### 變因維度

- D7（邀簽人／受邀人）

### 前置狀態與測資

- `ST-S1-PENDING`；另備有效受邀工號；查無員工→`InviteEmployeeNotFound`

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| APV-20 | `@ar @approval invite before returns to original step` | 受邀同意後原關 pending；邀簽人再簽；意見標記 | PASS |
| APV-21 | `@ar @approval invite after advances next` | 視同同意；受邀後進下一關 | PASS |
| APV-22 | `@ar @approval invited record on approved list` | 邀簽人已簽核列表可見 invited | PASS |
| APV-23 | `@ar @approval invite unknown employee fails` | InviteEmployeeNotFound | PASS |
| APV-24 | `@ar @approval invite after does not peer-approve others` | 同關其他人仍 pending | 文件化現況 |

### 產出狀態

- 依路徑 pending／approved；ledger notes=`invite-before|after`

### 單據紀錄

- 前綴 `APV-2x`；簽核意見 `[PW APV-2x …]`；可重用視最終狀態

### 可重用片段

- 待增：`invite-approver(before|after)`、`assert-invite-flow-shape`

### 待確認

- 邀簽之後同關其他人殘留 pending 是否規格允許
