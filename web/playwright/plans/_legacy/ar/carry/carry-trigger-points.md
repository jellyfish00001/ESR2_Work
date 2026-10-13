# carry-trigger-points（入賬產製觸發點）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | carry-trigger-points.spec.ts（**尚未建立**） |
| 原中文名稱 | 入賬產製觸發點 |
| 說明 | /stage2 直進 F1；一般同意進 F1；邀簽 after；CASH 經 Fund |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P1｜波次：4｜task：#9／#26

### 規格依據

- Approval 於 F1 呼叫產製（GenerateStage2／Approve／invite after）

### 變因維度

- D2、D3

### 前置狀態與測資

- Paid／IncorrectAmount；CASH＋Fund 主檔；邀簽依賴 APV-21

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| CRY-40 | `@ar @carry generate when stage2 lands on Finance1` | /stage2 後有 heads | PASS |
| CRY-41 | `@ar @carry generate on approve into Finance1` | 同意推進後有 heads | PASS |
| CRY-42 | `@ar @carry generate on invite after into Finance1` | 邀簽 after 產製 | PASS／skip |
| CRY-43 | `@ar @carry CASH Fund then Finance1 generate` | Fund 後再 F1 才產 | PASS／skip |
| CRY-44 | `@ar @carry generate failure does not block approval` | 產製失敗僅 log | 難測／文件化 |

### 產出狀態

- ST-S2-F1＋ST-CARRY-UNPOSTED

### 單據紀錄

- 前綴 `CRY-4x`；notes 記觸發來源；可重用

### 可重用片段

- 既有：`stage2-via-api`、`approve-to-finance1`
- 待增：`assert-carry-exists-after-trigger`

### 待確認

- 第一階段零關卡邊界（TW 會擋）
