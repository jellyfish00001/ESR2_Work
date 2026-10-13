---
applyTo: "**"
description: "開發週期通用習慣（探索、lint、commit 時機）"
---

# 開發週期習慣（短）

1. 新頁或新 API：先讀 `guides/scaffold-new-feature.md`，**選定 reference** 再動手。
2. 探索用 grep／局部 read／git log；god-file 禁止全文讀取（見 `manifests/god-files.json`）。
3. 改完相關檔用 linter；需要時看 `git diff`。
4. **commit／push 僅在使用者明確要求時**。
5. 領域短文（glossary／flow）只在本次需求碰到時微調，與功能同 PR。
6. 進度來源與禁建 `tasks.md` 見 `USER.md`；本機後端重啟時機與腳本見 `AGENTS.md` 工作流與 `guides/environment-parameters.md`；Personal Agent Run 見 `AGENTS.md` 工作流。
