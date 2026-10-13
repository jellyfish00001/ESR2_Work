# 註解死碼清理 — Push 前審查摘要

Generated: 2026-09-02（PR-A/B/C 合併至 Hold 邊界）

## 完成範圍

| 批次 | 指令 | 說明 |
|------|------|------|
| PR-A | `-Risk L1 -Scope src` | L1 低風險單行／小區塊 |
| PR-B | `-Risk L2 -Scope api` | API L2 註解死碼 |
| PR-C + 掃尾 | `-Risk All -Scope src` | **剩餘全部 eligible**（api/src + ui/src，至 Hold 邊界） |

**Cutoff**：註解區塊 `commentedSince` ≤ 2026-03-02（6 個月）

## Staged 變更統計（`git diff --cached`）

| 項目 | 數值 |
|------|------|
| 變更檔案 | **63**（API 34 + UI 29） |
| 行數 | **+40 / −584**（淨刪 544 行） |
| 分支 | `dev_johnny` |
| 狀態 | 已全部 **staged**（`M ` 第一欄） |

> Push 前請用 `--cached` 檢視：`git diff --cached --stat web/api/src web/ui/src`

## 建置驗證（本輪重跑）

| 項目 | 結果 | 備註 |
|------|------|------|
| `ng build --configuration=production` | **0 錯誤** | ~161s；既有 lodash CommonJS warning |
| `dotnet build` Application | **0 錯誤** | 既有 NU1902 / TFM warning |
| `dotnet build` HttpApi | **0 錯誤** | |
| `dotnet build` EntityFrameworkCore | **0 錯誤** | |
| 完整 `ERS.sln` | 未重跑 | API 常駐時 Host 可能鎖檔；核心專案已過 |

## Diff 審查重點

### 預期行為

- 刪除內容應為 `//` 註解行或整段註解死碼
- 現行 active 邏輯保留（如 interceptor 401 → `redirectToLogin`）

### 建議人工抽查（高影響）

| 檔案 | 刪除性質 |
|------|----------|
| `ui/.../code-http-interceptor.ts` | 舊 MSAL token 刷新／401 處理註解 |
| `ui/.../menu.component.ts` | lodashEach 舊選單展開邏輯 |
| `ui/.../bd003.component.ts` | 舊 ngOnInit／subscribe 註解 |
| `ui/.../msal-service.ts`、`aad-init.service.ts` | 舊 MSAL 初始化註解 |
| `api/.../PermissionService.cs`、`DemoJob.cs` | L2 註解方法／欄位 |
| `api/.../DTO/BDExp/*` | 註解 DTO 屬性 |
| `api/.../CashCarryStatusDto.cs` | L3 整段註解 DTO（現留 active class） |

### +40 新增行說明

部分 API 檔 diff 會出現 `+}`、`+using ...`（含 UTF-8 BOM 前綴 `\uFEFF`）。原因：刪除大段 `//` 區塊後還原原本被註解包住的結構／using。  
**建置已通過**；push 前可抽查 2～3 個 API 檔確認無重複 `}` 或異常 BOM（GBK 檔勿被改寫成亂碼）。

## 刻意未動（Hold 邊界）

| 類別 | 說明 |
|------|------|
| **hold-recent** | ~1135 區塊；檔案 6 個月內有 git 變動 |
| **external-hold-list.md** | MobileSign、Demo active、Uber/SAP jobs 等 |
| **api/test** | 未納入 `-Scope src` |
| **Phase 2 orphan** | 孤兒符號另批處理 |

## 盤點 CSV 備註

`.copilot/temp/code-cleanup/cleanup-inventory.csv` 仍顯示 ~120 `eligible` 列——**為清理前快照**（本輪 `export-inventory.ps1` 因 temp JSON 鎖檔失敗）。  
Push 後可重跑：

```powershell
powershell -ExecutionPolicy Bypass -File D:\ERS2.0\web\.copilot\scripts\code-cleanup\export-inventory.ps1
```

預期 api/src + ui/src 的 eligible 應接近 0。

## Push 前檢查清單

```powershell
# 1. 統計（注意已 staged，用 --cached）
git -C D:\ERS2.0 diff --cached --stat web/api/src web/ui/src

# 2. 高風險檔 diff
git -C D:\ERS2.0 diff --cached web/ui/src/app/core/interceptors/code-http-interceptor.ts
git -C D:\ERS2.0 diff --cached web/ui/src/app/ERS-Pages/bd003/bd003.component.ts
git -C D:\ERS2.0 diff --cached web/api/src/ERS.Application/Services/PermissionService.cs

# 3. 確認無 active 程式被刪、無亂碼
git -C D:\ERS2.0 diff --cached -- web/api/src web/ui/src | Select-String '^\-\s*[^-/]' | Select-Object -First 20
```

- [ ] diff 僅刪註解／死碼，無 business logic 誤刪
- [ ] GBK 中文檔內容正常（非 `???` 亂碼）
- [ ] 63 檔皆在預期清單內
- [ ] 建置 0 錯誤（見上表）

## 建議 Commit Message

```
chore(cleanup): remove stale commented dead code in api/ui src (Phase 1 to Hold)

Delete eligible // comment blocks older than 6 months across api/src and ui/src.
Build verified: ng build and dotnet build pass with no new errors.
```

## 後續（Hold 之外）

1. hold-recent 人工 review（god-files 優先）
2. api/test eligible 區塊
3. Phase 2 orphan symbols
4. 重跑 export-inventory 更新 CSV

## 腳本變更（若另 PR）

- `apply-inventory-blocks.ps1`：`-Risk All`、`-Scope src`
- `comment-cleanup-common.ps1`：編碼保留、區塊擴展 heuristics
