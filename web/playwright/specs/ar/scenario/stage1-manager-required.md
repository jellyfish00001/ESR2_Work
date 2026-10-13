# 遺失賠償主管簽核

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `stage1-manager-required.spec.ts` | 遺失賠償主管簽核 | APV-02 驗證 WHQ 遺失賠償需承辦與部級主管依序同意 |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| APV-02 | loss compensation requires manager approval | 從可用 options 選 WHQ 遺失賠償事項，正常建單；承辦同意後主管待簽，主管同意後 Unpaid 停於中間態 |
| APV-03 | non TW stage1 includes department manager approval | 主檔唯讀選非 TW 且有承辦事項 → 正常 save/submit → 驗主管關 → 逐關同意 → Stage1 完成 Unpaid 中間態；失敗駁回清理 |

簽核意見格式：`[PW APV-02 <runId>] ...`

APV-03 可由 `ERS_AR_NON_TW_COMPANY` 限定公司；查無符合條件的事項時在建單前 skip。
只有送出明確回覆「找不到申請部門主管」才以缺測資 skip，其暫存單會保留 ledger 紀錄；其他送出錯誤不隱藏。

執行：`npm run test:case -- APV-02 APV-03`