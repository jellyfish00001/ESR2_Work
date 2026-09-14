# `.cursor/temp` — Agent 驗證暫存

| 路徑 | 用途 |
|------|------|
| `verify-log.md` | 查庫／UI 驗證摘要（可進 git） |
| `screenshots/` | 臨場截圖／snapshot／console log（內容被 `.gitignore` 忽略；保留 `.gitkeep`） |
| `pw-profile/` | Playwright 持久化 Chrome profile（含 SSO cookie；**永不提交**） |
| `dotnet-editor-plan.md` | **C# 編輯器分工**（Cursor＝Anysphere；VS Code＝公司插件）與 **ReSharper Trial 到期** 提醒／切換清單 |

導航總圖（含 MCP）：[../MAP.md](../MAP.md)

**禁止**在本目錄寫入密碼、連線字串、正式個資；**勿**提交 `pw-profile/`。

## 清理慣例

- 可刪：`screenshots/*` 舊產物、臨時 `*.txt` smoke／port 偵錯檔、profile 內 Cache、`web/.tmp` 一次性腳本
- 必留：`pw-profile` 登入相關（Cookies / Login Data 等）、`verify-log.md`、`dotnet-editor-plan.md`
