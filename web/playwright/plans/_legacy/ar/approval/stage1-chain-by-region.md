# stage1-chain-by-region（第一階段依地區）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | stage1-chain-by-region.spec.ts（**尚未建立**） |
| 原中文名稱 | 第一階段依地區 |
| 說明 | TW 承辦／遺失賠償＋主管；非 TW 主管必填；多人 peer 同意；Unpaid 中間態 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：2｜task：#9／#10

### 規格依據

- 簽核流程.md；`GenerateStage1`／`NeedDeptManagerStep`／`Approve` peer；MATRIX ST-S1-*

### 變因維度

- D1、D5、D3=Unpaid

### 前置狀態與測資

- 消費：開立送出→`ST-S1-PENDING`（ledger claim `pending_approval`＋Unpaid）
- WHQ 事項有 `person_in_charge`；遺失賠償類型名稱含該字
- 非 TW：DEV 事項無承辦→多為主管關或送出失敗（見 ISS-71）；有主管才跑正向
- 多人承辦：`person_in_charge` 含 `;`

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| APV-01 | `@ar @approval TW stage1 PIC only then unpaid idle` | 僅承辦關；同意後 head 仍 pending；待簽核無人；已申請關卡空白仍可取消 | PASS（KG-12） |
| APV-02 | `@ar @approval TW lost-compensation needs dept manager` | 兩關；主管同意後才進下一關 | PASS／skip |
| APV-03 | `@ar @approval non-TW stage1 includes dept manager` | 有主管關；同意鏈 | PASS／skip |
| APV-04 | `@ar @approval multi assignee peer auto-approve` | 一人同意後同關其他人 approved；待簽核消失 | PASS |
| APV-05 | `@ar @approval reject sets head rejected` | 意見 `[PW APV-05 …]`；其餘關 rejected | PASS |
| APV-06 | `@ar @approval return via API only` | UI 無返回鈕；API return→returned | PASS |

### 產出狀態

| 案例 | expectedStatus | nextStage |
| --- | --- | --- |
| APV-01 | pending_approval（中間態） | any（等 #21） |
| APV-05 | rejected | reopen |
| APV-06 | returned | reopen |
| 同意中途 | pending_approval | approval |

### 單據紀錄

- 前綴 `APV-0x`；**簽核意見必寫** `[PW APV-xx <runId>] …`
- 結束關卡寫入 history；中間態 notes=`ST-S1-DONE-UNPAID`
- 可重用：rejected／returned 可再開；中間態勿當 approved 測資

### 可重用片段

- 既有：`approval-chain`、`approval-actions`、`read-pending-approvers`、`switch-user`
- 待增：`assert-unpaid-idle-after-stage1`、`assert-peer-auto-approve`

### 待確認

- TW 找不到主管僅 log 略過是否要案例
