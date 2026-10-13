# Code cleanup scripts

```powershell
# 在 web/ 根目錄
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/export-inventory.ps1
```

| Script | Purpose |
|--------|---------|
| `find-commented-blocks.ps1` | Scan `*.cs` / `*.ts` for commented code blocks |
| `git-age-for-lines.ps1` | Git blame dates, mark eligible (<= 2026-03-02) |
| `find-symbol-refs.ps1` | Symbol reference count for Phase 2 |
| `export-inventory.ps1` | Run all, output to `temp/code-cleanup/` |
| `build-unused-*-inventory.ps1` | 盤點輸出 **temp**；人工決策請寫入 [`records/code-cleanup/`](../../records/code-cleanup/) |
| `remove-single-line-commented-code.ps1` | **Phase 1 推薦**：刪除 `//` 註解程式**整段區塊**（排除 `///`；保留原編碼） |
| `apply-eligible-removals.ps1` | 區塊刪除（需人工 review，易誤刪，不建議批量） |
| `find-orphan-symbols.ps1` | Phase 2 孤兒符號掃描 |
| `build-unused-api-inventory.ps1` | （參考）Controller／UI 差集；**不作為刪除依據** |
| `build-unused-service-inventory.ps1` | **Phase 2 主腳本**：Service／Domain 方法呼叫點 + 方法本體 12 個月非註解異動 |
| `build-unused-ui-page-inventory.ps1` | **Phase 3-A**：orphan 頁／ghost-menu／legacy `app/pages` |
| `build-unused-url-const-inventory.ps1` | **Phase 3-B/D**：`URLConst` 靜態零引用 |
| `build-unused-ui-service-inventory.ps1` | **Phase 3-B**：`CommonService` 等方法外部零引用 |

```powershell
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-service-inventory.ps1
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-ui-page-inventory.ps1
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-url-const-inventory.ps1
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-ui-service-inventory.ps1
```

Guide: [guides/code-cleanup.md](../../guides/code-cleanup.md)  
Durable decisions / deleted ledger: [records/code-cleanup/](../../records/code-cleanup/)

