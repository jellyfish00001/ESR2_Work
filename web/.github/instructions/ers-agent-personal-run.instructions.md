---
applyTo: "**"
description: "存在 .copilot/temp/agent-runs/current-run.md 時套用—Personal Agent Run 跨 session 工作記憶與人工控制點"
---

# Personal Agent Run

僅當 `.copilot/temp/agent-runs/current-run.md` **存在**時適用；否則略過本規則。  
**定位**：保存跨 cycle／session 的 execution state 與人工控制點；**不**自造 Loop／Plan 佇列。執行迴圈交給 Cursor Agent／`/goal`／`/loop`（僅在已批准 scope 內迭代；不得自行開新重大 Plan）。分層：`records/governance/cursor-agent-hitl-layers.md`。

1. 任務開始／續跑先讀取該檔（含 Approved Scope、Open Issues、Human Feedback、Questions）。
2. 重要執行問題記入 Open Issues（含簡短 hypothesis）；影響後續才寫，禁止逐步操作流水帳。
3. 使用者修正記入 Human Feedback（NEW → 套用後 APPLIED）；下一輪開始前先處理 NEW。
4. 不可自決且影響 scope／architecture／依賴時記 Question（PENDING）；可只凍結相關工作，其餘繼續。
5. 主要 verification cycle 後更新 Current State 與 Verification（長證據只 reference `temp/verify-log.md`／screenshots；有 Test Context 時可引用 Scenario／Persona／Fixture ID）。
6. 完工前做 Review Step：重讀 Task／Plan 名／current-run／`git diff`，更新 Final Review（Expected／Unexpected／High-risk／Recommended human review）；軟提示，不自行 BLOCK 除非使用者要求。
7. Context Budget：resolved 壓縮進 Resolved History；常態保持短文；不得當成第二個 verify-log、scheduler，或專案正式規格／團隊進度。
