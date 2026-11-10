# 現金需資金關人員

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `cash-fund-approver-required.spec.ts` | 現金需資金關人員 | CASH 單查無 Fund／Treasury／Treasure 簽核人時，送出與第二階段皆回錯且不產流程 |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| APV-09 | CASH unpaid submit blocked without fund approver | 開立頁選 CASH＋Unpaid → 暫存 → 確認送出；回「付款方式為現金，需要資金簽核，請聯繫財務維護」、畫面顯示錯誤、單據仍暫存且無 flow |
| APV-17 | CASH paid submit blocked without fund approver | API 暫存 CASH＋Paid → 送出（明細帶不存在的 `stmt_id` 過必填檢核）；回同上訊息、仍暫存且無 flow |
| APV-18 | stage2 returns error when CASH fund approver is missing | 暫加 AGENT-TEST Treasure 簽核人 → CASH Unpaid 送出成功（不含資金關）→ 刪除暫加簽核人 → stub Paid → `POST stage2` 回同上訊息；flow 與待簽人不變；finally 駁回清理 |

公司預設 `WCD`（DEV 的 WHQ 已停用 CASH），可用 `ERS_AR_CASH_COMPANY` 換；事項優先沿用 APV-03 的 `AGENT-TEST APV03 non-TW PIC`。
公司已設真實資金關人員時以 `DATA_NOT_AVAILABLE` skip，不刪真實主檔；只清理本檔建立的 `AGENT-TEST APV-18` 簽核人。
Job 呼叫 `GenerateStage2` 失敗寫 `error_log` 無 DEV 觸發點，見 JOB-07（blocked）。

執行：`npm run test:case -- APV-09 APV-17 APV-18`
