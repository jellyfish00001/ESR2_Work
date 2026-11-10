---
applyTo: "**"
description: "開發週期通用習慣（探索、lint、commit 時機）"
---

# 開發週期習慣（短）

1. 新頁或新 API：先讀 `guides/scaffold-new-feature.md`，**選定 reference** 再動手。
2. 探索用 grep／局部 read／git log；god-file 禁止全文讀取（見 `manifests/god-files.json`）。
3. 改完相關檔用 linter；需要時看 `git diff`。
4. **commit／push 僅在使用者明確要求時**。commit、merge 訊息都不要加入 `Co-authored-by: Cursor <cursoragent@cursor.com>`。腳本裡不要寫出 `git commit` 這兩個連續字，改把子命令放進變數再呼叫（例如 `$c = 'commit'; git $c -F <訊息檔>`），避免執行環境自動補上 `--trailer`。提交後用 `git log -1 --format=%B` 確認訊息裡沒有這行。commit／push 訊息提及國家時用英文大寫簡寫（例如 TW、CN），不要用中文說明地區，避免「大陸」「中國」
5. 領域短文（glossary／flow）只在本次需求碰到時微調，與功能同 PR。
6. 進度來源與禁建 `tasks.md` 見 `USER.md`；本機後端重啟時機與腳本見 `AGENTS.md` 工作流與 `guides/environment-parameters.md`；Personal Agent Run 見 `AGENTS.md` 工作流。
