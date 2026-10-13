---
applyTo: "**"
description: "ERS Agent 手眼—查庫與前端驗證的常駐底線；細節以 guides 為唯一權威"
---

# Agent 手眼（常駐底線）

細節（QAS→PRD、先問再測、health check、fail-fast、截圖、降級）**只以指南為準，本檔不重述**：

- 查庫（rno／狀態／入帳）→ `guides/db-readonly.md`
- 前端驗證／點測 → `guides/ui-verify.md`；可重跑腳本 → `guides/playwright-scripts.md`

底線：

1. **診斷單據類問題先查庫再改碼**；畫面類改完**先問**再驗證。
2. **禁止假裝**：未實際呼叫工具或未取得結果（含截圖），不可宣稱已查庫／已點測；工具不可用時降級並說明。
3. **機密**：連線字串、密碼、正式個資不寫入 repo／commit／日誌。
4. **證據**：驗證後附加 `.copilot/temp/verify-log.md`；截圖／console log 只落在 `.copilot/temp/screenshots/`，不寫到 repo 根。
