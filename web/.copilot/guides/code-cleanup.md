# ERS 無用程式清理指南

兩階段死碼清理：`web/ui` + `web/api`。任務追蹤見 [tasks/無用程式清理.md](../tasks/無用程式清理.md)。

---

## 快速參考

| 項目 | 值 |
|------|-----|
| Git 根 | `D:/ERS2.0`（`web/` 為子目錄） |
| 6 個月 cutoff | **2026-03-02**（執行日回推） |
| 索引 | [manifests/api-routes.json](../manifests/api-routes.json)、[crosswalk.json](../manifests/crosswalk.json)、[god-files.json](../manifests/god-files.json) |
| **決策／已刪紀錄（長期）** | [records/code-cleanup/](../records/code-cleanup/)（復原看 [deleted-ledger.md](../records/code-cleanup/deleted-ledger.md)） |
| 盤點產物（可清） | [temp/code-cleanup/](../temp/code-cleanup/)（腳本重產；**勿只把決策寫在這裡**） |
| 腳本 | [scripts/code-cleanup/](../scripts/code-cleanup/) |

---

## Phase 1：註解超過 6 個月的程式 — **已完成**（2026-09-03，`dev_johnny`）

後續以 **Phase 2 無用 API／方法評估刪除**為主；本節規則保留供重跑／補漏。

**要刪（kind=code）**：整段註解方法、`// public`/`// [Http`/`//result = await` 等可執行程式、constructor 註解 DI

**說明註解（kind=doc）**：流程步驟（`//A:`、`// Step 6`）、業務規則中文說明；**預設不刪**，需 `-Kind doc` 才套用

**不刪**：`///` XML doc、JSDoc（`/**`）、`// TODO` 純文字、`#if DEBUG`、條件編譯

**腳本規則**：只掃描 `//`；**連續 `//` 整段視為一區塊**。區內只要有任一 code 行 → 整段標 `kind=code` 並整段刪除（含上方 `////`／中文標題說明），避免「刪 if 留 catch」的碎片。純說明連續段仍為 `kind=doc`，預設不刪。寫回時保留原檔編碼

**品質門檻**：`analyze-git-diff.ps1` 的 **Standalone doc share &lt; 10%**（附在 code 區塊上的說明算 `attachedDoc`，不計入誤差）；`Suspect fragment hunks` 應為 0

**apply 預設**：`-Kind code`（只刪註解程式）；刪說明註解請明確加 `-Kind doc` 或 `-Kind all`。**禁止對同一 CSV 連跑兩次 apply**（行號 stale）；調腳本後須先 `checkout` 還原再 `export` → `apply`

**編碼注意**：repo 內部分 `.cs`（尤其 `api/test`）為 **GBK/GB18030 無 BOM**，腳本讀寫時需自動偵測；**僅有被修改的檔案**才會重寫，故亂碼看似「不定時」出現。自動清理範圍限 `api/src` + `ui/src`，不含 test

**風險分級**：L1 低（DI 單行）→ L2 中（全鏈 endpoint）→ L3 高（god-file）→ Hold（6 個月內 blame 變動）

**全鏈一致**：Controller → Application → DomainService → Interface → DTO → `url.const.ts` 同批處理

---

## Phase 2：未使用 API／方法（**以 Service 方法為準**）

**不要只依 Controller／UI 判斷。** Controller 可能僅 Swagger；Service 可能被 Job／Domain／其他 Service 使用。

刪除候選條件（建議同時满足）：

1. **Service／Domain 方法**在 `api/src` 無非契約呼叫（無 Controller／Job／其他 Service 的 `.Method(`／同檔呼叫）
2. 該 **方法本體** 超過 **12 個月** 無「非註解」程式異動（檔案其他地方有改、或只改 `//` 註解 → **不擋**）
3. 不在 Hold（MobileSign／MCP／Job 關鍵路徑）

`controller-only`＝只有 HttpApi 呼叫 → Service **仍在使用**，另案評估是否廢 Swagger 入口，**不可**當成 unused-service。

**盤點腳本：**

```powershell
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-service-inventory.ps1
```

產物：
- 腳本輸出（可清，跑腳本才產生）：`temp/code-cleanup/unused-service-inventory.md`；長期快照見 [records/code-cleanup/snapshots/](../records/code-cleanup/snapshots/unused-service-inventory.md)
- **人工確認稿（長期）**：[records/code-cleanup/unused-service-confirm.md](../records/code-cleanup/unused-service-confirm.md)

（舊 Controller 差集腳本仍可參考，但**不作為刪除依據**：`build-unused-api-inventory.ps1`）

**Hold 清單**：[external-hold-list.md](../records/code-cleanup/external-hold-list.md)

刪除順序：先後端 Service／必要時 Domain → `dotnet build` → 再決定 UI／契約。

注意：無自身 `[Route]` 的 Controller 繼承 `BaseController` 的 `[Route("api")]`；Jobs 不經 HTTP、改打 Domain。

---

## Phase 3：前端 UI 無用程式（A～D）

**確認稿：** [records/code-cleanup/unused-ui-confirm.md](../records/code-cleanup/unused-ui-confirm.md)  
**API 確認稿：** [records/code-cleanup/unused-api-confirm.md](../records/code-cleanup/unused-api-confirm.md)  
**已刪總帳：** [records/code-cleanup/deleted-ledger.md](../records/code-cleanup/deleted-ledger.md)

| 層 | 腳本 | 產物 |
|----|------|------|
| A 頁／選單／legacy | `build-unused-ui-page-inventory.ps1` | `unused-ui-page-inventory.*` |
| B／D `URLConst` | `build-unused-url-const-inventory.ps1` | `unused-url-const-inventory.*` |
| B service | `build-unused-ui-service-inventory.ps1` | `unused-ui-service-inventory.*` |

**門檻：** 靜態 `refCount=0`；另標 `EligibleAge`（>12 個月）。**Hold：** MobileSign／MCP、AR 幽靈選單。

**刪除前必：** 人工勾選 → grep 0 → `ui` `npm run build`。勿刪 `routed-no-menu` 簽核頁（程式導航）。

```powershell
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-ui-page-inventory.ps1
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-url-const-inventory.ps1
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-ui-service-inventory.ps1
```

---

## 每 PR Checklist

- [ ] inventory 項目 id 與 PR 描述連結
- [ ] `commentedSince` / `lastUsed` ≤ 2026-03-02
- [ ] repo 引用搜尋 0 hits（附命令）
- [ ] `dotnet build web/api/ERS.sln` + test + `ng build`（Phase 3 UI 必跑）
- [ ] 未刪 Hold 清單項目（含 MobileSign／AR 幽靈選單）
- [ ] god-file 刪除已標領域 reviewer
- [ ] Phase 3：`unused-ui-confirm.md` 組別與 PR 描述連結

---

## 執行腳本

```powershell
# 在 web/ 根目錄
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/export-inventory.ps1
pwsh -NoProfile -ExecutionPolicy Bypass -File .copilot/scripts/cursor-scan/scan.ps1
```

API 變更後重啟：[scripts/local-dev/start-api.ps1](../scripts/local-dev/start-api.ps1)
