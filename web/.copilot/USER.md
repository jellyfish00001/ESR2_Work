# 個人偏好（ERS／本工作區）

專案負責人對 Agent 的偏好。保持簡短；勿複製其他指南全文。

- **語言**：以繁體中文（`zh-TW`）回覆。
- **進度來源**：僅以 Cursor Plan 檔為進度紀錄。**禁止**建立或維護外部 `web/tasks.md`。
- **手眼優先**：(1) 唯讀查庫（先 QAS，無資料再 PRD）→ (2) UI 改完後**先問**再 Playwright（預設使用者自測；Agent 點測慢且易踩登入）→ (3) 慣例／省 token。Plan／API 變更後重啟本機 API。Schema／Entity 變更須同步 DTO／model。證據寫入 `.cursor/temp/`（如 `verify-log.md`）。日誌**禁止**機密。
- **本機前後端啟動（要使用者測／看 log）**：
  - 埠有 listen **不足以**代表「使用者終端看得到」；Agent 背景 shell 常不在目前空白分頁。
  - 起前後端用**獨立長跑 shell**，並說明終端下拉可切 session；勿宣稱已啟動卻無輸出可見。
  - 後端：`api/src/ERS.Host` → `dotnet run --launch-profile ERS.Host`（`http://localhost:5000`）。
  - 前端：`ui/` → `npm start`（`http://localhost:4200`）。
  - 埠被佔：先說明 PID／是否舊背景程序，必要時停再起；告知如何在終端下拉找 log。
- **範圍／token**：優先低 token、避免過度設計；只改需求所需。
- **Git**：版本控管用 git；**僅**在使用者要求時 commit／push。
- **公司環境工具**：MCP／npx／自動化被擋時誠實降級（`unavailable` + 錯誤類別）；禁止假裝驗證成功。
