---
applyTo: "**"
description: "查庫／核對 rno 狀態／入帳列時套用—唯讀 DB 邊界"
---

# 唯讀 DB

- 指南：`.copilot/guides/db-readonly.md`
- MCP：`ers-db-readonly`；優先 env：`ERS_DB_READONLY=postgresql://...`；fallback：Host `appsettings` 註解 `*_read`（`ERS_DB_READONLY_TARGET`）
- 只允許讀取；禁止寫入與 DDL
- **診斷順序**：依 `rno`／狀態／入帳等定位時先查庫再改碼
- **環境順序**：**先 QAS**（`ERS_DB_READONLY_TARGET=qas` 或預設）。目標 0 列／查無該單號（或同等定位鍵）→ **改查 PRD**（設 `=prd` 後**重啟** MCP `ers-db-readonly` 再查）。verify-log 註明實際 qas／prd
- PRD 含敏感資料時：結果精簡摘要、勿把個資與連線寫進 repo
- 不可用時：Entity、既有 API、請使用者提供查詢結果
- 驗證後附加 `.copilot/temp/verify-log.md`（無密碼／連線字串）
