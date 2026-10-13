# carry-finance1-approve-validation（Finance1 同意檢核）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | carry-finance1-approve-validation.spec.ts（**尚未建立**） |
| 原中文名稱 | Finance1 同意檢核 |
| 說明 | 未平衡／42180000 缺欄／欄寬超限擋同意；同意後 acctant 回壓 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：5｜task：#9／#26

### 規格依據

- `ValidateForFinance1Async`；sign-off message.error；acctant 回壓

### 變因維度

- —；ST-S2-F1

### 前置狀態與測資

- 可編輯入賬製造不平衡或清 custerCode；欄寬超限用編輯 API
- 正向同意需完整合法明細

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| CRY-50 | `@ar @carry F1 approve blocked when unbalanced` | UI error；狀態仍 pending | PASS |
| CRY-51 | `@ar @carry F1 approve blocked when 42180000 missing codes` | 擋同意 | PASS／skip |
| CRY-52 | `@ar @carry F1 approve blocked when field overwidth` | 擋同意 | PASS |
| CRY-53 | `@ar @carry F1 approve writes acctant` | head／detail acctant＝同意人 | PASS |

### 產出狀態

- 擋下：仍 ST-S2-F1；成功：可能進下一關或 approved

### 單據紀錄

- 前綴 `CRY-5x`；同意意見 `[PW CRY-5x …]`；可重用擋下單（修好後再同意）

### 可重用片段

- 既有：`carry-actions` validate；`同意簽核`
- 待增：`break-carry-balance`、`assert-acctant`

### 待確認

- 無
