# 邀簽無效員工

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `approval-invite-negative.spec.ts` | 邀簽無效員工 | APV-23 驗證邀簽不存在員工時拒絕，並以真實待簽人駁回清理 |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| APV-23 | invite rejects an unknown employee | 正常建立 pending 單 → API 指定唯一不存在工號 → 驗 InviteEmployeeNotFound 且無 invite flow → 真實待簽人駁回清理 |

執行：`npm run test:case -- APV-23`