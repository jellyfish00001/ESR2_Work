---
description: "Playwright 測試計畫與腳本—先審計畫 MD、approved 才寫腳本；寫或改 playwright/ 時套用"
---

# Agent Playwright 計畫與腳本

- 詳規與**踩坑備忘**（auth、路徑、業務流程資料）：`.copilot/guides/playwright-scripts.md`；計畫流程與指令：`playwright/plans/README.md`；工具流程依 `guides/ui-verify.md`
- **計畫先行**：案例寫在 `playwright/plans/` 的群組計畫 MD（一份 = 一個流程，一列 = 一個案例，範本 `_TEMPLATE.md`）。Agent 只能新增 `draft` 案例；**只有使用者改為 `approved` 的案例才可寫腳本**，Agent 不得自行升級狀態，完成後改 `scripted`
- **不要**為每個 spec 另建同名 md，也不要新建「每情境一檔」的計畫；同流程的情境加進同一份群組 MD
- **時機**：畫面／流程改完且使用者同意驗證後；探索用 Browser，**可重跑的流程必須落成** `playwright/` 腳本，勿只點測不留檔
- **粒度**：一個頁面區塊／表單區＝一個 `steps/` 片段；一個業務劇本＝`specs/` 組合多個片段。禁止把整條長流程寫成無法拆用的單一巨檔
- **命名**：目錄、檔名、npm script、`test()`／`test.step()` 標題用簡單英文（小寫加連字號）；test 標題以 `[案例編號]` 開頭、分類用 `{ tag }`。函式與變數可用中文或英文（跟同檔風格），不需為統一而改名；`steps/` 第一行 JSDoc 寫中文說明，總對照 `playwright/NAME-MAP.md`（新增檔要補列）
- **執行**：開測前 `npm run preflight`；登入用既有 `npm run auth`（人工 MFA）；改完先 `npm run typecheck` 與 `npm run plan:check`；依案例重跑用 `npm run test:case -- <編號>`；勿把帳密寫進腳本
- **skip**：缺測資用 `缺測資則略過`（原因以 `DATA_NOT_AVAILABLE` 開頭）；備註 `SMOKE` 的案例不得 skip；已知缺口用 `test.fail()` 並標 KG 編號
- **產物**：驗證摘要寫 `.copilot/temp/verify-log.md`；`CLI-test-results/summary.md` 為每次執行的 skip 摘要
- **本機檔案**：`playwright/` 被 gitignore 只在本機；大改前先備份到 `.copilot/temp/playwright-backup/`
