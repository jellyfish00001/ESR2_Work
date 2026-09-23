---
applyTo: "**"
description: "新功能／新頁／新 API 開發週期習慣（偏新專案建檔）"
---

# 開發週期習慣（短）

1. 新頁或新 API：先讀 `guides/scaffold-new-feature.md`，**選定 reference** 再動手。
2. 探索用 grep／局部 read／git log；god-file 禁止全文讀取（見 `manifests/god-files.json`）。
3. 改完相關檔用 linter；需要時看 `git diff`。
4. **commit／push 僅在使用者明確要求時**。
5. 領域短文（glossary／flow）只在本次需求碰到時微調，與功能同 PR。
6. **進度只記於 Cursor Plan 檔**；禁建立／維護外部 `tasks.md` 或類似進度清單檔（見 `USER.md`）。
7. **Plan 完工或動到 `api/**` 後重啟本機後端**：Plan 標記完成、或本次變更含後端可執行程式時，若本機 API 應在跑（常見 `http://localhost:5000`），**主動重啟**用 `.copilot/scripts/local-dev/start-api.ps1`（兩邊一起則 `start-all.ps1`；腳本預設會停再起）。純 `ui/**` 且未動 API 可不重啟後端。重啟失敗則如實回報，勿假裝服務已更新。啟動腳本只放 `.copilot/scripts/local-dev/`，勿放 `web/scripts/`。

## Personal Agent Run

僅當 `.copilot/temp/agent-runs/current-run.md` **存在**時適用；否則略過本節。  
**定位**：保存跨 cycle／session 的 execution state 與人工控制點；**不**自造 Loop／Plan 佇列。執行迴圈交給 Cursor Agent／`/goal`／`/loop`（僅在已批准 scope 內迭代；不得自行開新重大 Plan）。分層：`records/governance/cursor-agent-hitl-layers.md`。

1. 任務開始／續跑先讀取該檔（含 Approved Scope、Open Issues、Human Feedback、Questions）。
2. 重要執行問題記入 Open Issues（含簡短 hypothesis）；影響後續才寫，禁止逐步操作流水帳。
3. 使用者修正記入 Human Feedback（NEW → 套用後 APPLIED）；下一輪開始前先處理 NEW。
4. 不可自決且影響 scope／architecture／依賴時記 Question（PENDING）；可只凍結相關工作，其餘繼續。
5. 主要 verification cycle 後更新 Current State 與 Verification（長證據只 reference `temp/verify-log.md`／screenshots；有 Test Context 時可引用 Scenario／Persona／Fixture ID）。
6. 完工前做 Review Step：重讀 Task／Plan 名／current-run／`git diff`，更新 Final Review（Expected／Unexpected／High-risk／Recommended human review）；軟提示，不自行 BLOCK 除非使用者要求。
7. Context Budget：resolved 壓縮進 Resolved History；常態保持短文；不得當成第二個 verify-log、scheduler，或專案正式規格／團隊進度。
