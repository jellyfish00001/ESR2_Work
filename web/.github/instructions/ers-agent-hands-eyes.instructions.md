---
applyTo: "**"
description: "ERS Agent 手眼—查庫與前端驗證；工具不可用時降級，禁止假裝已驗證"
---

# Agent 手眼（極短）

1. **查資料（診斷必查）**：需依實際單據／狀態／入帳／錯誤內容調整時，**先**用 MCP `ers-db-readonly` 查庫再改碼（見 `guides/db-readonly.md`）。有 `rno` 或其他定位鍵必帶入。僅 SELECT。**先 QAS，0 列／查無目標再切 PRD**（見該指南）。不可用則改 Entity／API 或請使用者貼結果。
2. **驗 UI（先問再測）**：畫面／流程類改完後**先問**是否驗證。同意後依 `guides/ui-verify.md`：**開測前** Shell 確認 UI／API 就緒；**Browser** snapshot 走流程；異常用 **Playwright** 查 network／console；**關鍵節點截圖**驗收。Fail-fast（同一操作 ≤2 次、卡住 >15 秒改診斷）。登入／換身停等。未授權：附人工點測步驟，勿長跑自動化。流程之後還會重測（含繳款）時，依 `guides/playwright-scripts.md`／`ers-agent-playwright-scripts` 落成**中文命名、可組裝**的 `playwright/steps`＋`specs`，勿只點測不留腳本。
3. **禁止假裝**：不可宣稱「已查庫／已點測」若未實際呼叫工具或未取得結果（含截圖）。
4. **機密**：連線字串、密碼、正式個資不寫入 repo／commit。
5. **驗證紀錄**：查庫或 UI 驗證後，於 `.copilot/temp/verify-log.md` **附加**一筆摘要（時間、目標 qas/prd 或路由、工具 Browser/Playwright、ok/fail、錯誤類別）。**禁止**寫入密碼或連線字串。截圖／snapshot／console log **一律**落在 `.copilot/temp/screenshots/`，**禁止**寫到 repo 根（例如 `.playwright-mcp/`）。
6. **新功能建檔**：先讀 `guides/scaffold-new-feature.md` 並選定 reference 頁。
