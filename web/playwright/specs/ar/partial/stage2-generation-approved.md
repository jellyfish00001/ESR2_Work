# Stage2 generation approved cases

## 名稱對照

| 項目 | 英文名稱 | 中文名稱／說明 |
|---|---|---|
| 檔案 | `stage2-generation-approved.spec.ts` | 第二階段產生與冪等性已批准案例 |
| APV-13 | `[APV-13] @ar @partial IncorrectAmount generates Stage2 future preserving pending Stage1` | 金額不符可產生第二階段，保留第一階段待簽 |
| APV-15 | `[APV-15] @ar @partial repeat Stage2 is idempotent for full flow identities and shape` | 重複產生第二階段保留完整關卡識別與內容 |

## 人工補充

### 範圍與前置

- 僅實作 Stage7 計畫 `06-approval-stage2-va.md` 已批准的 APV-13、APV-15
- 每案使用 `seedPendingApproval`，以 WHQ、AR03、`requireFinance1: true` 建立自己的 Unpaid 單，走真實 save/submit
- 需要既有承辦及 Finance1 主檔、有效登入與 UI 換身權限；主檔缺少時沿用 seed helper 的 DATA_NOT_AVAILABLE 行為
- 需要本機 DEBUG 的 check-status stub 與既有 stage2 API；不依賴真實銀行 Job
- 不直接造 rno、不呼叫 stage1 API、不認領共用 fixture、不綁定或消耗對帳單

### APV-13 步驟與斷言

1. 真實 save/submit 建立第一階段待簽單，登錄 `[PW APV-13 <runId>]` stub 路徑
2. raw GET flows 使用 `apiSessionHeaders`，保留全部 API 欄位及 ID
3. stub 設為 IncorrectAmount，再透過既有 helper 呼叫 stage2，檢查 HTTP 與業務成功碼
4. 第一階段原有 ID、step、stepname、order、status、指派人保留；原待簽 ID 集合不變
5. 新增第二階段包含 Finance 1；stepname 為既有 Fund／Treasury／Person In Charge 2nd／Finance 1／Finance 2
6. 第二階段 step、order 為數值，order 位於第一階段之後，全部為 future_approval；head 仍 pending_approval
7. finally 讀取當前實際待簽人，UI 依工號換身後 API 駁回；確認 head rejected，ledger 記錄 `[PW APV-13 <runId>]`，無 pending／future 關卡

### APV-15 步驟與斷言

1. 獨立真實 save/submit 建立 Unpaid 單，登錄 `[PW APV-15 <runId>]` stub 路徑
2. stub Paid，第一次 stage2 後先驗證第一階段待簽與第二階段 future 前置
3. raw GET 取得全部 flows，確認每列具有非空、非零且唯一的持久 ID，按 ID 排序保留完整快照
4. 第二次 stage2 仍須 HTTP 與業務成功碼；再次讀取全部 flows
5. 總列數相同、ID 唯一、完整列深度相等，涵蓋指派、順序、狀態、連結等所有 API 回傳欄位，不只比較 stepname 數量
6. 新增 Stage2 的 step／order／stepname／指派組合不得重複；head 仍 pending_approval
7. finally 使用當前待簽人 UI 換身後 API 駁回，確認 rejected 並登錄 `[PW APV-15 <runId>]`

### 清理與失敗邊界

- seed 成功回傳後的讀取、stub、產生、ledger 登錄及斷言皆受 try/finally 保護
- 清理只作用於本案新建單；找不到待簽人、換身或駁回失敗會明確失敗，不假稱已清理
- seed helper 回傳前若 save/submit 自身失敗或 skip，其暫存單處理沿用既有 helper；本 spec 尚無回傳 rno 可清理
- 完整快照採嚴格比較，若重複 stage2 改寫時間戳或其他欄位也會失敗；不忽略欄位掩蓋非冪等行為
- 其他 shell／背景作業若修改本案單據，可能導致快照或清理失敗；案例不宣稱跨程序鎖定

### 執行與驗證

在 health check 與既有登入就緒後執行：

```powershell
npm --prefix playwright test -- --project=chromium specs/ar/partial/stage2-generation-approved.spec.ts
```

2026-10-12：typecheck 與 VS Code 診斷通過；兩案串行實跑 2 passed／0 failed／0 skipped（41.4 秒）。
每案正式建單後走 DEBUG stub／Stage2 API，最後換身駁回清理；未消耗 statement、未執行 SQL 或 DB MCP。