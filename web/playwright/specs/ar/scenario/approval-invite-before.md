# 邀簽流程與紀錄

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `approval-invite-before.spec.ts` | 邀簽流程與紀錄 | APV-20／21／22 驗證 before／after 與邀簽人已簽核紀錄 |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| APV-20 | before invite returns to original approval step | 正常建 pending 單 → 原承辦邀請申請人 before → 申請人以受邀身分同意 → 原承辦關回到 pending → 駁回清理 |
| APV-21 | after invite advances to the next approval step | 正式建 AR03 Paid 單 → 原關 after 邀簽視同同意 → 受邀同意 → 原 future 下一關待簽 → 駁回清理 |
| APV-22 | before/after invitation appears in inviter approved list | 分別邀簽 before／after → flows invited 歸屬邀簽人 → 同身分已簽核列表可見該單 → 截圖 → 駁回清理 |

簽核意見格式：`[PW APV-20 <runId>] ...`

流程名稱支援 `Invite(Before)[Invite By ...]`；所有 seed 後的步驟均由 finally 保護，以當前待簽人駁回清理。歷史清理僅限已知 APV-20 單號 `202610120000324`，不掃描其他測試單。

APV-21 使用 AR03 避免 AR01 的 NoNeedPost system 自動結案影響人工下一關斷言；不驗 APV-24 draft。
APV-22 截圖位於 `.copilot/temp/screenshots/APV-22-<before|after>-<runId>.png`。

執行：`npm run test:case -- APV-20 APV-21 APV-22`