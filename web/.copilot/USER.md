# 個人偏好（ERS／本工作區）

專案負責人對 Agent 的偏好。保持簡短；勿複製其他指南全文。

- **語言**：以繁體中文（`zh-TW`）回覆。
- **進度來源**：僅以 Cursor Plan 檔為進度紀錄。**禁止**建立或維護外部 `web/tasks.md`（與 `.copilot/tasks/` 需求筆記不同；後者可保留 issue／規格 md）。
- **Personal Agent Run**：`.copilot/temp/agent-runs/current-run.md`（若存在）是**個人暫存工作記憶**（狀態／Human Feedback），不得取代 Cursor Plan、專案規格（含 `.copilot/tasks`）或公司任務系統（Jira 等）。**不負責** Agent orchestration；執行迴圈用 Cursor 原生 Agent／`/goal`／`/loop`。分層說明：`records/governance/cursor-agent-hitl-layers.md`。行為見 `rules/ers-agent-dev-cycle.mdc`。
- **手眼優先**：(1) 唯讀查庫（先 QAS，無資料再 PRD）→ (2) UI 改完**先問**再驗證；**health check → Browser 操作 + Playwright 診斷 + 關鍵截圖**（預設使用者自測）→ (3) 慣例／省 token。Plan／API 變更後重啟本機 API。Schema／Entity 變更須同步 DTO／model。證據寫入 `.copilot/temp/`。日誌**禁止**機密。
- **本機前後端啟動（要使用者測／看 log）**：
  - **優先**請使用者在自己的終端跑 `.copilot/scripts/local-dev/`（`start-all.ps1`／`start-ui.ps1`／`start-api.ps1`；**預設重啟**，沿用加 `-Keep`）。啟動腳本**只放這層**，勿放 `web/scripts/`。
  - 埠有 listen **不足以**代表「使用者終端看得到」；Agent 背景 shell 常不在目前空白分頁。
  - Agent 若必須代起：用**獨立長跑 shell**，並說明終端下拉可切 session；勿宣稱已啟動卻無輸出可見。
  - 埠被佔：先說明 PID／是否舊背景程序；本專案行程腳本預設會停再起，其他程式則拒絕誤殺。告知如何在終端下拉找 log。
- **範圍／token**：優先低 token、避免過度設計；只改需求所需。
- **Git**：版本控管用 git；**僅**在使用者要求時 commit／push。
- **公司環境工具**：MCP／npx／自動化被擋時誠實降級（`unavailable` + 錯誤類別）；禁止假裝驗證成功。
