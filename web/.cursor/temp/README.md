# `.cursor/temp` — Agent 驗證暫存

| 路徑 | 用途 |
|------|------|
| `verify-log.md` | 查庫／UI 驗證摘要（可進 git） |
| `screenshots/` | Browser／Playwright 臨場截圖、snapshot、console log（內容被 `.gitignore` 忽略；保留 `.gitkeep`） |
| `pw-profile/` | Playwright 持久化 Chrome profile（含 SSO cookie；**永不提交**） |
| `office-work/` | Office（xlsx／docx／pptx）鎖檔時的工作副本；見 [guides/office-docs-edit.md](../guides/office-docs-edit.md) |
| `dotnet-editor-plan.md` | **C# 編輯器分工**（Cursor＝Anysphere；VS Code＝公司插件）與 **ReSharper Trial 到期** 提醒／切換清單；**與本機前後端啟動無關** |
| `code-cleanup/` | 死碼盤點腳本**執行期產物**（可清）；決策／已刪見 [records/code-cleanup/](../records/code-cleanup/) |

導航總圖（含 MCP）：[../MAP.md](../MAP.md)

**禁止**在本目錄寫入密碼、連線字串、正式個資；**勿**提交 `pw-profile/`。

## 清理慣例

- 可刪：`screenshots/*` 舊產物、臨時 `*.txt`／`*.log`／一次性 `*.py`／xlsx 樣本、`office-work` 內工作檔（留 README）、`node_modules`／本目錄 `package.json`、`pw-profile` 內 Cache、`code-cleanup/` 腳本產物（留 README）、`db-*-spec*.json` 等重產快照
- 必留：`README.md`、`.gitignore`、`pw-profile` 登入相關（Cookies / Login Data 等）、`verify-log.md`、`office-work/README.md`、`dotnet-editor-plan.md`、`screenshots/.gitkeep`、`code-cleanup/README.md`
- **勿當 temp 清掉：** [records/code-cleanup/](../records/code-cleanup/)（無用程式刪除／評估長期紀錄）
