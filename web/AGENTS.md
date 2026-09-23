# ERS Agent 入口

| 文件 | 用途 |
|------|------|
| [.cursor/MAP.md](.cursor/MAP.md) | Cursor 一頁式地圖（MCP 查庫／畫面、目錄、任務索引） |
| [.cursor/AGENTS.md](.cursor/AGENTS.md) | Cursor Agent 工作流與手眼規則 |
| [.cursor/scan-report.md](.cursor/scan-report.md) | Cursor 掃描產生的前後端表 |

## VS Code Copilot 對應規則

| 文件 | 用途 |
|------|------|
| [.github/copilot-instructions.md](.github/copilot-instructions.md) | Copilot 全域規則入口 |
| [.github/instructions/](.github/instructions/) | Copilot 分領域規則（對應 `.cursor/rules/*.mdc`） |
| [.vscode/mcp.json](.vscode/mcp.json) | VS Code Copilot MCP 伺服器設定 |
| [.copilot/scripts/mcp/README.md](.copilot/scripts/mcp/README.md) | VS Code MCP wrapper 說明 |
| [.copilotignore](.copilotignore) | Copilot 忽略規則（對應 `.cursorignore`） |
## Cursor ↔ Copilot 同步

規範只改 `.cursor/`。同步到 VS Code：

```powershell
powershell -ExecutionPolicy Bypass -File .copilot/scripts/sync-cursor-to-copilot.ps1
```

