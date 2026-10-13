# stage2-to-approved（第二階段至核准）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | stage2-to-approved.spec.ts（**尚未建立**） |
| 原中文名稱 | 第二階段至核准 |
| 說明 | PIC2→F1→F2；CASH＋Fund；IncorrectAmount；AR01 NoNeedPost；stub＋/stage2（#21 真實鏈受阻） |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：2｜task：#9｜受阻真實收款：#21

### 規格依據

- `GenerateStage2`／`BuildStage2Candidates`／`CloseStage2BySystem`；既有 `stage1-paid-generates-stage2`、`stage2-via-api`

### 變因維度

- D2、D3、D5

### 前置狀態與測資

- Paid 送出即有 Stage2 future；或 Unpaid 簽完後 stub `check-status`＋`POST stage2`
- 事項需 `finance1_pic`；AR01 類型；CASH 需 Fund／Treasury 主檔
- **禁止依賴真實 Job #21** 直到註冊完成；案例標「stub 路徑」

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| APV-10 | `@ar @approval Paid submit creates stage2 future` | flows 含 F1 future | PASS（已有 partial） |
| APV-11 | `@ar @approval stage2 chain PIC2 Finance1 Finance2 to approved` | 依序同意→approved；意見 `[PW APV-11 …]` | PASS |
| APV-12 | `@ar @approval CASH stage2 includes Fund` | Fund 關存在並可同意 | PASS／skip |
| APV-13 | `@ar @approval IncorrectAmount allows stage2` | stub IncorrectAmount＋stage2 | PASS |
| APV-14 | `@ar @approval AR01 system close NoNeedPost` | approved；無 carry head | PASS |
| APV-15 | `@ar @approval stage2 already exists is idempotent` | 再呼叫成功訊息 | PASS |
| APV-16 | `@ar @approval real fubon job to stage2` | Job 觸發 | **受阻 #21** |

### 產出狀態

- APV-11：`ST-APPROVED` nextStage=approved_report／carry（若停 F1 則 ST-S2-F1）
- APV-14：`ST-AR01-CLOSED`
- tags：`checkStatus`、`method`、`paymentType`

### 單據紀錄

- 前綴 `APV-1x`；每關同意意見帶標記；history 記 step 名稱
- 可重用：approved 供已簽核／報表；F1 待簽供 carry；**stub 單 notes 註明 stub**

### 可重用片段

- 既有：`stage2-via-api`、`approve-to-finance1`、`approval-chain`
- 待增：`approve-stage2-to-approved`、`assert-ar01-no-carry`

### 待確認

- Paid 送出後第一階段簽完是否自動 Activate Stage2（vs 需手動 /stage2）
