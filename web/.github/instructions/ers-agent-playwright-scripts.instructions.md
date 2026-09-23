---
applyTo: "**"
description: "Playwright／Browser 測試腳本—細粒度中文命名、可組裝重用；畫面驗證與繳款回歸時套用"
---

# Agent Playwright 腳本

- 詳規：`.copilot/guides/playwright-scripts.md`；工具流程仍依 `guides/ui-verify.md`
- **時機**：畫面／流程改完且使用者同意驗證後；探索用 Browser，**可重跑的流程必須落成** `playwright/` 腳本，勿只點測不留檔
- **粒度**：一個頁面區塊／表單區＝一個 `steps/` 片段；一個業務劇本＝`specs/` 組合多個片段。禁止把整條長流程寫成無法拆用的單一巨檔
- **命名**：新腳本的**檔名**、`test()`、`test.step()` 標題一律**繁體中文**（例：`填寫開立表頭.spec.ts`、`選擇繳款事項`）；方便人讀與 Agent 拼湊
- **目錄**：`playwright/steps/{領域}/` 片段、`playwright/specs/{領域}/` 可執行案例；繳款用 `繳款/開立`、`繳款/簽核` 等子目錄（見指南）
- **執行**：開測前 health check；登入用既有 `npm run auth`（人工 MFA）；回歸用 `playwright/` 的 npm scripts，勿把帳密寫進腳本
- **產物**：案例可附同名 `.md`；驗證摘要仍寫 `.copilot/temp/verify-log.md`；Codegen 草稿先放暫存再整理進 `steps`／`specs`
