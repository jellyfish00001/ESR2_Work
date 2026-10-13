# ERS VS Code Copilot 資產目錄

本目錄是給 VS Code Copilot 使用的知識庫與工具腳本鏡像。**規範來源唯讀為 `.cursor/`**，請勿在此手改正文。

## 目錄用途

- `AGENTS.md`：Agent 任務入口與工作流
- `MAP.md`：專案地圖與查找指引
- `USER.md`：個人偏好（語言、驗證習慣、commit 習慣）
- `scan-report.md`：掃描產生的總表
- `manifests/`：機器可索引表（crosswalk、api routes、god files 等）
- `guides/`：短指南（DB 唯讀、UI 驗證、領域詞等）
- `records/`：治理／清理等紀錄（自 `.cursor` 鏡像）
- `tasks/`：需求與任務筆記
- `image/`：任務／規格參考圖
- `rules/`：Cursor 規則鏡像（`.mdc`）；VS Code 自動套用以 `.github/instructions` 為準
- `scripts/mcp/`：VS Code MCP wrapper（由 `.vscode/mcp.json` 指向）
- `scripts/` 來源子目錄：同步掃描、文件、清理與本機啟動工具
- `skills/`：來源技能副本；自動探索版本同步至 `.github/skills/`
- `scripts/sync-cursor-to-copilot.ps1`：從 `.cursor` 同步到 `.copilot` + `.github/instructions`
- `temp/`：執行產物暫存（不屬規範來源）

## 規則生效位置

| 編輯器 | 自動套用規則 | 導航／地圖／manifests |
|--------|--------------|------------------------|
| Cursor | `.cursor/rules/*.mdc` | `.cursor/` |
| VS Code Copilot | `.github/instructions/*.instructions.md` | `.copilot/` |

## 維護方式（定期同步）

1. **只改** `.cursor/` 內規範（rules、guides、manifests、records、入口 md 等）
2. 改完執行：

```powershell
powershell -ExecutionPolicy Bypass -File .copilot/scripts/sync-cursor-to-copilot.ps1
```

3. 腳本會：
   - 更新 `rules` / `guides` / `manifests` / `records` / `tasks` / `image` / `skills`、來源腳本與入口 md
   - 將副本內 `.cursor/` 路徑改寫為 `.copilot/`
   - 重生來源對應的 `.github/instructions/*.instructions.md`，保留原始 globs；無 globs 的非全域規則依描述按需載入
   - 移除來源已刪除且仍有 rules 副本的舊規則；保留 Copilot 補充規則
   - 同步技能至 `.github/skills/`
   - 由 `.cursorignore` 重建 `.copilotignore`（略過 `.copilot/` 自身，加入 `.cursor/`）
   - 不複製來源 `temp`、不覆寫 MCP 設定；不清除其他知識資產的本機額外檔案
4. **勿**在 `.github/instructions` 或 `.copilot/rules` 手改正文（下次同步會被覆寫）
5. 同步不修改 `.cursor/` 或 `.cursorignore`；VS Code 用語對應見 `.github/copilot-instructions.md`

## 與舊腳本

- `scripts/sync-rules-to-instructions.ps1`：僅轉 instructions（舊流程）
- 建議改用 `sync-cursor-to-copilot.ps1` 做完整同步
