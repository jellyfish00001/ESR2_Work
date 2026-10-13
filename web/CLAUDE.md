# ERS — Claude Code 入口

規範唯一來源是 `.cursor/`；本檔只做匯入，勿在此複製或改寫規則內容。`.mdc` 的 frontmatter（`alwaysApply`、`globs`）在 Claude Code 不生效，一律依本檔載入規則

## 忽略 `.copilot/`

**勿讀取 `.copilot/`**（含 `.copilotignore`、`.github/instructions/` 內對應內容）：其內容幾乎完整複製自 `.cursor/`，供另一個 Agent 使用；規範一律以 `.cursor/` 為準，搜尋時也應排除

## 常駐規則

@.cursor/AGENTS.md
@.cursor/rules/ers-project-standards.mdc
@.cursor/rules/ers-agent-navigation.mdc
@.cursor/rules/ers-agent-hands-eyes.mdc
@.cursor/rules/ers-agent-dev-cycle.mdc

## 依情境再讀（不預先載入；修改對應檔案前必讀）

| 情境 | 讀取 |
|------|------|
| `ui/**` 前端（Angular） | `.cursor/rules/ers-ui-angular.mdc` |
| `ui/src/app/ERS-Pages/**` 業務頁面 | 上列＋`.cursor/rules/ers-ui-pages.mdc` |
| `ui/src/app/shared/**` 共用元件與服務 | 上列＋`.cursor/rules/ers-ui-shared.mdc` |
| `api/**/*.cs` 後端（C#／ABP） | `.cursor/rules/ers-api-dotnet.mdc` |
| `api/**/Controllers/**` | 上列＋`.cursor/rules/ers-api-controllers.mdc` |
| 查庫／核對 rno 狀態／入帳列 | `.cursor/guides/db-readonly.md` |
| 前端驗證／點測／畫面回歸 | `.cursor/guides/ui-verify.md` |
| Playwright 測試腳本 | `.cursor/rules/ers-agent-playwright-scripts.mdc` |
| Cash／CashCarry 相關檔案 | `.cursor/guides/flow-cashcarry-sign.md` |
| Markdown 插入參考圖 | `.cursor/rules/ers-markdown-images.mdc` |
| Word／Excel／PowerPoint／PDF | `.cursor/skills/document-layer/SKILL.md` |
| 存在 `.cursor/temp/agent-runs/current-run.md` | `.cursor/guides/personal-agent-run.md` |

## Cursor 用語對照

- `cursor-ide-browser`／「Browser 操作」→ MCP `ers-playwright`
- 「Cursor Plan 檔」→ Claude Code 的 plan mode／todo；同樣禁建 `tasks.md` 類進度檔
- `@Codebase`／`@folder`／`@file` → Grep／Glob／Read；`ReadLints` → `getDiagnostics`
- MCP（`ers-db-readonly`、`ers-playwright`、`angular-cli`、`context7`）設定於 `~/.claude.json` 的 `D:/ERS2.0` local scope，啟動腳本在 `.cursor/scripts/cursor-mcp/`；`github` MCP 未啟用
- `.cursorignore` 對 Claude Code 無效；`god-files.json` 所列檔案仍依規則只做 grep＋局部讀取
