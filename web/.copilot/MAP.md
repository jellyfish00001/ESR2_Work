# ERS `.cursor` 地圖（人／Agent 共用）

工作區根：`web/`。**先讀本檔 → 再 `@` 目標檔**，避免全庫掃碼。  
自動產生的數據表：[scan-report.md](scan-report.md)（跑 scan 後更新）。

---

## 1. 一分鐘：該開哪裡

```text
需要「真實資料 / 單據狀態」 ──► MCP ers-db-readonly  + guides/db-readonly.md
需要「實際畫面 / 驗證」   ──► 先問 ──同意──► health check → Browser 操作 + Playwright 診斷 + 關鍵截圖（guides/ui-verify.md）
需要「可重用 E2E 腳本」   ──► guides/playwright-scripts.md → `web/playwright/plans/`（群組計畫 MD，審核通過才寫腳本）＋`steps`／`specs`（細粒度組裝；繳款優先）
需要「可重用測資／身分／劇本」──► guides/test-context/（AR：ar-submitted-scenarios → ar-personas／ar-test-data；需時才讀）
需要「改碼要從哪跳」     ──► manifests/crosswalk.json 或 scan-report 交叉表
需要「找路由／Controller」──► manifests/ui-pages.json / api-routes.json
需要「超大檔」           ──► manifests/god-files.json（禁止無故全文讀）
需要「本機起前後端」     ──► scripts/local-dev/（start-ui／start-api／start-all）
新頁／新 API             ──► guides/scaffold-new-feature.md + 選 reference 頁
編輯器 C# 擴充分工       ──► 本檔 §8（Cursor≠VS Code）
需要「死碼清理／盤點」   ──► guides/code-cleanup.md → records/code-cleanup/（決策）+ temp/code-cleanup/（可重產）
需要「讀／轉／看／驗文件」──► scripts/document/doc.ps1（read／convert／render／validate；Skill document-layer）
```

---

## 2. 目錄一覽（`.copilot/`）

| 路徑 | 什麼人看 | 內容 |
|------|----------|------|
| [AGENTS.md](AGENTS.md) | Agent 必看 | 任務入口、手眼、工作流 |
| **本檔 MAP.md** | 人 + Agent | 空間地圖、MCP、查表順序 |
| [USER.md](USER.md) | Agent | 個人偏好（語言、commit 時機） |
| [scan-report.md](scan-report.md) | 雙方 | **最新** 頁／API／god／crosswalk **表** |
| [mcp.json](mcp.json) | 本機 | MCP 啟動設定（勿塞機密） |
| [manifests/](manifests/README.md) | Agent | JSON 索引（機器讀優先） |
| [guides/](guides/) | 雙方 | 領域短文、DB／UI／scaffold |
| [rules/](rules/) | Agent（auto） | 開發規範、路徑 globs |
| [tasks/](tasks/) | 人 + Agent | 收到的 issue／需求筆記（md）；線上繳款見 [tasks/01-線上繳款-索引.md](tasks/01-線上繳款-索引.md) |
| [image/](image/) | 雙方 | tasks／規格參考截圖（md 插入見 `rules/ers-markdown-images.mdc`） |
| [scripts/cursor-scan/](scripts/cursor-scan/README.md) | 維護 | 重產 manifests |
| [scripts/cursor-mcp/](scripts/cursor-mcp/README.md) | 維護 | DB／Playwright／Angular wrapper |
| [scripts/local-dev/](scripts/local-dev/README.md) | 人 | 本機啟動 UI／API（勿放 `web/scripts/`） |
| [scripts/code-cleanup/](scripts/code-cleanup/) | Agent | 死碼盤點腳本 |
| [scripts/document/](scripts/document/README.md) | Agent | Document Layer CLI（Word／Excel／PPT／PDF 讀轉渲染驗證；輸出 `temp/document/`） |
| [skills/](skills/) | Agent | 專案 Skill（`document-layer`） |
| [guides/code-cleanup.md](guides/code-cleanup.md) | 雙方 | 無用程式清理流程 |
| [records/code-cleanup/](records/code-cleanup/) | 雙方 | **長期**：已刪總帳、confirm、Hold、盤點快照（復原／續刪） |
| [temp/code-cleanup/](temp/code-cleanup/) | Agent | 腳本執行期產物（可清、可重產） |
| [temp/agent-runs/](temp/agent-runs/README.md) | 個人 | Personal Run 工作記憶（`current-run.md` 本機；非規格／非進度） |
| [temp/](temp/README.md) | 雙方 | verify-log、截圖、pw-profile、office-work、DEV 測資（`test-data`／`db-write`）、降級查庫 `db-query`（清理前看 README 必留清單） |

---

## 3. 手眼 MCP（前端畫面 × 後端資料）

| MCP id（`mcp.json`） | 看什麼 | 常用時機 | 指南 |
|---------------------|--------|----------|------|
| **`ers-db-readonly`** | PostgreSQL **唯讀**（QAS→PRD） | 有 rno／狀態／入帳列／錯誤對庫 | [guides/db-readonly.md](guides/db-readonly.md) |
| **`cursor-ide-browser`**（Cursor Browser） | 本機 UI（常 `http://localhost:4200`） | **使用者同意**後走流程；snapshot 操作；關鍵截圖驗收 | [guides/ui-verify.md](guides/ui-verify.md) |
| **`ers-playwright`** | 本機 UI（常 `http://localhost:4200`） | **network／console 診斷**、SSO profile、卡住 >15s 時；Browser 不可用降級 | [guides/ui-verify.md](guides/ui-verify.md) |
| （正式回歸腳本） | `web/playwright/` | `plans/` 計畫 MD → `steps`／`specs`；`plan:check`／`test:case` 依案例編號重測 | [guides/playwright-scripts.md](guides/playwright-scripts.md) |
| `angular-cli` | Angular CLI 文件／實務 | 寫 Angular 時 | scripts/cursor-mcp |
| `context7` | 第三方庫 docs | 框架 API 不確定時 | — |
| `github` / **OfficeMCP** | 遠端／本機 Office COM | 任務觸及時；文件讀轉驗先用 `scripts/document/doc.ps1` | [guides/office-docs-edit.md](guides/office-docs-edit.md) |

**規則摘要**：流程與順序以 [db-readonly.md](guides/db-readonly.md)、[ui-verify.md](guides/ui-verify.md) 為準；證據寫 [temp/verify-log.md](temp/verify-log.md)；三線分離（`ERS_UI_*` ≠ Host `ConnectionStrings:Default` ≠ Agent `*_read`／`ERS_DB_READONLY`）見 [guides/environment-parameters.md](guides/environment-parameters.md)。

詳細工具行為表見 [AGENTS.md § 手眼](AGENTS.md)。

---

## 4. 程式碼空間地圖（repo）

| 要找… | 路徑 |
|--------|------|
| 業務畫面 | `ui/src/app/ERS-Pages/{pageId}/` |
| 路由表 | `ui/src/app/ERS-Pages/ERSPages-routing.module.ts` |
| API URL 常數 | `ui/src/app/shared/const/url.const.ts` |
| 共用表／元件 | `ui/src/app/shared/components/` |
| HTTP 端點 | `api/src/ERS.HttpApi/Controllers/` |
| 業務邏輯 | `api/src/ERS.Domain/DomainServices/` |
| DTO 契約 | `api/src/ERS.Application.Contracts/DTO/` |
| Solution | `api/ERS.sln` |
| 本機 Host 設定 | `api/src/ERS.Host/appsettings.json` |

**請求鏈**：`url.const.ts` → Controller → Application → DomainService → DTO／EF

---

## 5. 依任務找 manifest

| 任務 | 開哪個 |
|------|--------|
| rq／form 對後端 | `manifests/crosswalk.json` |
| 全頁清單（pageId／行數／分類） | `manifests/ui-pages.json` 或 scan-report「UI pages」 |
| 全 Controller／端點抽樣 | `manifests/api-routes.json` 或 scan-report「API controllers」 |
| 勿全文讀的大檔 | `manifests/god-files.json` |
| 共用 component 名 | `manifests/shared-components.json` |

文字總表（含分類統計）：**[scan-report.md](scan-report.md)**

---

## 6. 領域短文（guides）

| 檔 | 用途 |
|----|------|
| `guides/ui.md` / `api.md` | 前後堆疊習慣 |
| `guides/domain-glossary.md` | 業務名詞 |
| `guides/flow-cashcarry-sign.md` | 簽核／攜款入帳 |
| `guides/scaffold-new-feature.md` | 新頁／API 建檔順序 |
| `guides/db-readonly.md` / `ui-verify.md` | 手眼操作細節 |
| `guides/test-context/`（`ar-personas`／`ar-test-data`／`ar-submitted-scenarios`） | Test Context（需時讀；Persona＝AR Domain；Scenario＝feature） |
| `guides/environment-parameters.md` | 環境參數三線（UI／Host／Agent DB）與本機啟動 |
| `guides/office-docs-edit.md` | Office 文件讀轉驗（Document CLI）與編輯（鎖檔／`temp/office-work`） |

---

## 7. 重產地圖

新增／刪頁面、Controller、共用元件後：

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File .copilot/scripts/cursor-scan/scan.ps1
```

會覆寫 `manifests/*.json` 與 `scan-report.md`（本 MAP 手寫部份不覆寫）。

---

## 8. 編輯器分界（非 MCP）

| 編輯器 | C# 擴充 | 備註 |
|--------|---------|------|
| **Cursor** | **`anysphere.csharp`**（目標態） | MS C# Dev Kit 在 Cursor 授權會失敗；ReSharper trial 粗估已於 **2026-08-20** 前後到期，勿再當長期方案 |
| **VS Code** | 公司原版 Microsoft C# / Dev Kit | 與 Cursor 擴充目錄分離 |

Cursor 勿裝 MS `C#`／`C# Dev Kit`／ReSharper；`.vscode/extensions.json` 已列 recommend／unwanted；`launch.json` 用 `coreclr` 兩邊共用
