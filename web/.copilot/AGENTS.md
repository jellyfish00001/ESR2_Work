# ERS 2.0 Agent 導航（`web/`）

費用報銷：**Angular 20** 前端 + **ABP / .NET 6** 後端。

| 先開 | 用途 |
|------|------|
| **[MAP.md](MAP.md)** | **一頁式地圖**（MCP 手眼、目錄、任務→檔案） |
| **[scan-report.md](scan-report.md)** | 最新前後端表（頁／Controller／crosswalk／god） |
| **本檔** | Agent 工作流短表（給規則／自動載入） |

細節 JSON：`manifests/`（索引見 [manifests/README.md](manifests/README.md)）。**勿**全庫 `@Codebase`。

---

## 手眼（優先）

| 能力 | MCP | 狀態與啟用 | 指南 |
|------|-----|------------|------|
| **唯讀查 DB** | `ers-db-readonly` | 優先 `ERS_DB_READONLY=postgresql://...`；未設則 Host `appsettings` 註解 `*_read`（`ERS_DB_READONLY_TARGET=qas|prd`，預設 qas）。**先 QAS，0 列／查無再切 PRD 並重啟 MCP**。SSL 預設 `ERS_DB_SSLMODE=no-verify`。Node ≥ 20。連不上 → **unavailable**，改 Entity／API 或請使用者貼結果 | [guides/db-readonly.md](guides/db-readonly.md) |
| **前端操作／畫面** | `cursor-ide-browser` + `ers-playwright` | **混合**：開測前 health check → Browser snapshot 走流程 → Playwright 診斷 network／console → 關鍵截圖驗收。Fail-fast（≤2 次重試、卡住 >15s 改診斷）。UI `http://localhost:4200`；**先問**再測。可重跑流程落成中文腳本 | [guides/ui-verify.md](guides/ui-verify.md)、[guides/playwright-scripts.md](guides/playwright-scripts.md) |
| git／讀碼／lint | Shell、GitLens、ReadLints | commit／push 僅使用者要求時 | — |
| angular-cli / context7 / github | 見 `mcp.json` | angular：`run-angular-mcp.ps1`；token／npx 被擋則略過 | [scripts/cursor-mcp/README.md](scripts/cursor-mcp/README.md) |

**禁止假裝**已查庫或已點測 → `rules/ers-agent-hands-eyes.mdc`。  
參數三線：`guides/environment-parameters.md`（含**本機前後端啟動**）。偏好：`USER.md`。

### 查證決策（速查）

1. 有 rno／狀態／金額／入帳爭議 → **DB 先**（QAS→PRD）  
2. 版面／流程／按鈕異常 → 改碼 → **問是否驗證**（health check → Browser + Playwright 診斷）  
3. 兩者都要時：庫結果對齊畫面，verify-log 各寫一筆  

產物：`temp/verify-log.md`、`temp/screenshots/`（無密碼）

---

## 目錄地圖（repo）

| 路徑 | 用途 |
|------|------|
| `ui/src/app/ERS-Pages/` | 業務頁（rq/form/bd/finance/report） |
| `ui/src/app/shared/` | 共用元件、服務、`url.const.ts` |
| `api/src/ERS.HttpApi/Controllers/` | REST |
| `api/src/ERS.Domain/DomainServices/` | 核心業務 |
| `api/src/ERS.Application.Contracts/DTO/` | 契約 |
| `.copilot/MAP.md` | 導航總圖 |
| `.copilot/manifests/` | 掃描 JSON |

完整對照表 → [scan-report.md](scan-report.md)

---

## 任務開始：先讀哪裡

| 任務類型 | 先 `@` 或讀取 |
|----------|----------------|
| 總覽／迷路 | [MAP.md](MAP.md) |
| 查庫／核對資料 | `guides/db-readonly.md` → MCP `ers-db-readonly` |
| UI 驗證／點測 | `guides/ui-verify.md` → health check → Browser + Playwright |
| 可重用 E2E 腳本 | `guides/playwright-scripts.md` → `playwright/steps`＋`specs`（中文、細粒度） |
| Test Context（Persona／Fixture／Scenario） | `guides/test-context/`（AR：`ar-submitted-scenarios` → `ar-personas`／`ar-test-data`；需時才讀） |
| 新頁／新 API | `guides/scaffold-new-feature.md` |
| 修改 rq/form | `manifests/crosswalk.json` → 對應 `.component.ts` |
| 簽核 rq104、rq204 | crosswalk；`guides/flow-cashcarry-sign.md` |
| Cash／報銷單 | crosswalk；`Cash*DomainService`；`guides/domain-glossary.md` |
| CashCarry 表 | `shared-components.json`；flow-cashcarry-sign |
| BD 基礎資料 | `guides/api.md`；`BD*Controller` / Domain |
| API URL | `ui/src/app/shared/const/url.const.ts` |
| C# 擴充 Trial／編輯器 | `temp/dotnet-editor-plan.md` |
| 死碼清理／移除註解程式 | `guides/code-cleanup.md` → `records/code-cleanup/`（決策／復原）+ `temp/code-cleanup/`（腳本產物） |

領域：`guides/ui.md`、`api.md`、`domain-glossary.md`

---

## 前後端邊界

`url.const.ts`（`SaveRq*`/`SubmitRq*`）→ Controller → Application → DomainService → DTO

**命名例外（勿大改）**：`rq101`、`CashCarrytable`、`invoiceUpload` 等。

---

## God-file（≥ 1500 行）

見 `manifests/god-files.json`／[scan-report.md](scan-report.md)。符號搜尋 + 局部 read。

---

## Agent 工作流

1. 讀 [MAP.md](MAP.md) 或本檔 + 相關 `manifests/*.json`  
2. 若存在 `.copilot/temp/agent-runs/current-run.md`：依 `rules/ers-agent-dev-cycle.mdc`「Personal Agent Run」處理（否則略過）  
3. 資料／畫面證據走手眼 MCP，否則降級；單據先庫；畫面完工先問驗證（health check → Browser + Playwright）  
4. Plan 完成或改 `api/**`：重啟本機後端（`rules/ers-agent-dev-cycle.mdc`）  
5. Entity 變更：同步 DTO／前端 model  
6. `@` 目標路徑，避免廣泛 Codebase  
7. God-file 只讀方法區段  
8. 變更以需求為限  

---

## 維護

```powershell
powershell -ExecutionPolicy Bypass -File .copilot/scripts/cursor-scan/scan.ps1
```

- 報表：`scan-report.md`  
- JSON：`manifests/*`  
- MCP wrapper：`scripts/cursor-mcp/run-db-readonly.ps1`、`run-playwright.ps1`

