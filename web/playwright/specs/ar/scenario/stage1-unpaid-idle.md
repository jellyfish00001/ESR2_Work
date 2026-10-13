# Unpaid 第一階段中間態

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `stage1-unpaid-idle.spec.ts` | Unpaid 第一階段中間態 | APV-01 驗證 TW Unpaid 單承辦同意後仍 pending，且無下一位待簽人 |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| APV-01 | TW Unpaid first stage approval remains idle | 正常建立 WHQ/AR03 單據 → 切 flows 指派人 → 加意見並同意 → head 仍 pending、無 pending flow |

簽核意見格式：`[PW APV-01 <runId>] ...`

執行：`npm run test:case -- APV-01`