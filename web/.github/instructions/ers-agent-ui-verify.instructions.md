---
applyTo: "**"
description: "前端驗證／點測／畫面回歸—Browser 操作 + Playwright 診斷 + 關鍵截圖"
---

# UI 驗證

- 指南：`.copilot/guides/ui-verify.md`；可重跑腳本：`.copilot/guides/playwright-scripts.md`
- **分工**：Browser（`cursor-ide-browser`）走流程 + snapshot；Playwright（`ers-playwright`）診斷 network／console；截圖僅驗收節點（≤3 張／劇本）
- **開測前必做**：Shell 確認 `localhost:4200` 與 `localhost:5000`（swagger）HTTP 就緒；失敗則 `error_class: preflight`，不開瀏覽器
- **Fail-fast**：同一 ref 最多 2 次；卡住 >15 秒改 Playwright 診斷；見 login／全頁 error 立刻停等
- **觸發**：畫面改完**先問使用者**；未同意不自動開瀏覽器
- **登入／換身**：停等使用者手動 SSO
- **可重跑流程**：同意驗證且之後還會測時，落成 `playwright/steps`＋`specs`（中文命名、細粒度）；見 `ers-agent-playwright-scripts`
- 禁止假裝已測；驗證後附加 `.copilot/temp/verify-log.md`（標 `tool`、`error_class`；無帳密）
