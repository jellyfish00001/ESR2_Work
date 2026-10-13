# 同關承辦互簽

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `stage1-peer-auto-approve.spec.ts` | 同關承辦互簽 | APV-04 驗證多人承辦同關一人同意後自動通過 |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| APV-04 | same-step assignees auto approve together | 從 DEV 現存多人承辦事項正常建立單據；一位承辦同意後同關 approved 且無待簽人 |

簽核意見格式：`[PW APV-04 <runId>] ...`

執行：`npm run test:case -- APV-04`