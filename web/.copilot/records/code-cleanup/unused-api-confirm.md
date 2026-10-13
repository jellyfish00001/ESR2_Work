# 待確認：可能無用 API 分類（後端優先刪）

Generated: 2026-09-07  
**長期保存位置：** `.copilot/records/code-cleanup/`（勿只寫在 temp）  
依據：[snapshots/unused-api-inventory.csv](./snapshots/unused-api-inventory.csv)＋人工覆核 url.const／呼叫方式  
**請勾選／回覆要刪的組別；確認前不刪程式。** 已刪索引見 [deleted-ledger.md](./deleted-ledger.md)。

## 關於準則 D 的修正

先前把 **D＝「整個 .cs 檔 6 個月內有 commit」** 當成阻擋刪除，**過嚴且不合理**：

| 情況 | 意義 |
|------|------|
| 檔案有改 | 可能只是同檔其他方法、註解清理、格式／合併 |
| 某個 action 沒用 | 仍可能是舊 API 殘留在沿用檔案裡 |

**改採方法層評估：**

1. **A** UI／`url.const`／字串拼接後路徑無命中；且非 app／MCP／Job 專用  
2. **B** 有「已重寫／測試用／明顯殘留」佐證更佳  
3. **C** 該 **方法符號** 近期無被加回使用（檔案被碰過不算）  
4. **刪除策略**：先刪 **後端 Controller action**（必要時再拆 Application）；**先不動 UI／Domain 共用邏輯**，用 `dotnet build` 看是否前後端脫節  

---

## 組別總覽（請回覆要動哪些）

| 組 | 信心 | 建議 | 筆數（約） |
|----|------|------|----------:|
| **G1 高信心可刪（後端）** | 高 | 你 OK 後先刪 Controller（整顆或 action） | 10 |
| **G2 路徑誤判／實際有在用** | — | **不可刪**；之後修正盤點腳本 | 12+ |
| **G3 路徑別名／疑義** | 中低 | 需你確認路由是否仍生效 | 6 |
| **G4 可能閒置、缺「已重寫」佐證** | 中 | 你標「可刪／保留／改 Hold」 | 其餘 |
| **G5 Hold** | — | MCP／Job／Demo／DEBUG／維運 | 見 Hold 清單 |

---

## G1 高信心可刪（建議後端先刪）— **已刪（2026-09-07）**

使用者決策：`G1 全刪` → HttpApi 門面；再確認後 **連鎖刪 App 層**。

### G1-a HttpApi 門面

| Id | Path / Action | 刪除結果 | 6m 備註 |
|----|---------------|----------|---------|
| API-0141～0149 | **`BDExpController` 整組** | **已刪檔** `BDExpController.cs` | 檔案近改多為註解清理；UI 已走 `bdexpensesenario` |
| API-0468 | **`POST /api/Upload`** | **已刪檔** `UploadController.cs` | 2026-05 僅 Minio `company` 簽名對齊；仍硬編 `testrno`；UI／app／ocr 無引用 |
| API-0414 | **`GET /api/Copy`** `CopyPjcode` | **已刪 action**（保留 `Pjcodes`／`pjcodes/check`） | 方法符號最後異動 2025-01 |

### G1-b App／Contracts 連鎖（確認真無用後刪）

| 項目 | 確認結果 | 刪除／保留 |
|------|----------|------------|
| `BDExpService` + `DTO/BDExp/IBDExpService` + 重複 `DTO/BDExpenseSenario/IBDExpService` + `BDExpServiceTest` | Controller 刪後無 UI／app／ocr 引用；**唯一殘存呼叫**為 `CashXController.ExpInfo` → `GetXZExp`（UI 無 `CashX/ExpInfo`；rq701／rq601 走 `bdexpensesenario`） | **已刪** App／Contracts／Test；並刪 `CashXController.ExpInfo`＋其 `IBDExpService` DI |
| `PmcsPjcodeService.CopyPjcode` + `IPmcsPjcodeService.CopyPjcode` | 門面刪後僅 App 自引用 | **已刪方法**（保留 `Pjcodes`／check） |
| `BDExpDomainService`／`IBDExpDomainService` | **仍被** `Cash6Service` → `GetReturnTaiwanExp`（舊 `BdExp` 表；與 Senario 同名方法過濾條件不同，不可改指） | **保留並瘦身** → 僅留 `GetReturnTaiwanExp` |
| 無關 DI 清理 | `Cash1Service`／`Cash5DomainService` 注入 `IBDExpDomainService` 未使用 | **已移除**未用 ctor 參數（`Cash1` 一併移除未使用的 `IApplicationDomainService` 參數） |

驗證：`dotnet build ERS.HttpApi` → **0 error**；repo 無 `BDExpService`／`CopyPjcode`／`CashX` `ExpInfo` 殘留。

**未動**：`Upload` 背後 Minio Domain（其他路徑仍用）；`Cash6/expscene` 與瘦身後 `BDExpDomainService`。

---

## G2 路徑誤判（實際有在用）— 不可當無用

盤點用「完整 template 路徑」比對，**漏掉 UI 用常數＋字串拼接**：

| Id | 盤點路徑 | 實際 UI 用法 | 結論 |
|----|----------|--------------|------|
| API-0240 | `/api/Cash3/OverdueUser/{user}` | `GetChargeAgainstData` + `/${emplid}` | **在用** |
| API-0233 | `/api/Cash3A/DeferredQuery/{...}` | `GetDefferredData` + `/${emplid}/${company}` | **在用** |
| API-0099～0101 | `/api/Auth/user/company/add\|edit\|remove` | `AuthuserCompany_CRUD` + `/remove` 或 `/${action}` | **在用** |
| API-0131 | `/api/BDCompanyCategory/findByArea/{area}` | `GetCategoryInfoByArea`（再拼 area） | **在用** |
| API-0173 | `/api/BDInvoiceFolder/getPreviewLink/{filePath}` | `GetPreviewLink` + `/${filePath}` | **在用** |
| API-0211 | `/api/BDVender/{vendorNo}` | `GetVendorDetailByNo: '/api/BDVender'`（再拼編號） | **多半在用** |
| API-0163 | `/api/BDExpenseSenario/{id}` | 另有 `options`／`GetSenarioByExpenseCode`；`{id}` 是否仍叫需再確認，**不應當整組舊版** | 暫保留 |

腳本後續應：比對「route 前綴」或允許 template 參數段。

---

## G3 路徑別名／大小寫疑義（請你確認）

| Id | 後端路徑 | UI url.const | 問題 |
|----|----------|--------------|------|
| API-0396～0397, 0400, 0404 | `/api/PaymentList/paylist/...` | `/api/payment/paylist/...` | `payment` ≠ `PaymentList`（ASP.NET 大小寫不敏感也對不到）。**要嘛 UI 錯、要嘛後端曾用別名**。請確認線上實際打哪條 |
| API-0281 | `/api/Cash/self/signs` | `SelfSignApi: '/api/ca\`sh/self/signs'` | url.const **疑似打字錯誤**；後端 action 可能仍被別處呼叫 |
| API-0284 | `/api/Cash/sign/isaccountant1` | `isisaccountant1: '/api/ApprovalFlow/isaccountant1'` | UI 已改 ApprovalFlow；**Cash 這支可能殘留** |

若你確認 PaymentList UI 實際打的是 `PaymentList`，則 G3 從「可疑無用」改回「在用」。  
若確認線上只打 `payment` 且 404／已廢 → 可進 G1 刪後端對應 action（或先改 UI 對齊再刪舊路徑）。

---

## G4 可能閒置（請逐項標：可刪／保留／Hold）

下列為 UI 靜態未命中、且**尚未**找到「已重寫到新 API」的硬佐證（可能是匯出／上傳／舊簽核／內部工具）：

| Id | Path | Action | 初步原因（待你說明） |
|----|------|--------|----------------------|
| API-0008 | `/api/Account/accountlist/exportdata` | GetCarryDetailExcelData | 匯出；同領域有 generate 等仍在用 → **可能僅 export 閒置** |
| API-0009 | `/api/Account/SaveAccountInfo` | SaveAccountInfo | 無 url.const；Demo／Account 服務鏈仍有 → **可能內部／舊頁** |
| API-0056 | `/api/ArBankStmt/exportdata` | GetExcelData | 匯出；upload 有 UI |
| API-0092 | `/api/Auth/getIDMToken` | GetIDMToken | 無前端常數；可能登入／整合用 → **建議 Hold 除非你確認廢** |
| API-0111 | `/api/BDAccount/exportdata` | GetBDExcelData | 匯出 |
| API-0112 | `/api/BDAccount/upload` | BatchUploadBDAccount | 批次上傳；其他 BD* upload 有 UI，這支沒掛到？ |
| API-0140 | `/api/Nickname/BatchUpload` | BatchUploadNickName | Nickname CRUD 有 UI；**僅 batch upload 未見** |
| API-0172 | `/api/BDInvoiceFolder/unpaid/{user}` | GetUnpaidInvInfoByUser | 無 url.const |
| API-0176 | `/api/BDInvoiceRail/delete` | DeleteTicketRails | 有 upload；delete 路徑是否改名？ |
| API-0187 | `/api/BDMealArea/batchupload` | BatchUploadBDMealArea | **僅此一 HTTP**；Domain 仍被 Cash1／4 用 → **只可能刪 Controller，不可刪 Domain** |
| API-0247 | `/api/Cash3/ischangeapplicant` | IsChangeApplicant | 無 UI |
| API-0276 | `/api/Cash/approval` | Approval | 舊簽核？現多走 ApprovalFlow |
| API-0277 | `/api/Cash/reject` | Reject | 同上 |
| API-0285 | `/api/Cash/SendMail` | SendMail | 可能維運／舊流程 |
| API-0318 | `/api/permission/companys` | GetPermissionComapnyAsync | 公司別 API 多已改 Auth／BDCompanyCategory |
| API-0324 | `/api/site/companys` | GetComapnyBySite | 同上 |
| API-0350 | `/api/orgs` | GetPartDeptidList | 無 url.const |
| API-0360 | `/api/querPAInvoice` | querPAInvoice | 命名像舊 API |
| API-0361 | `/api/queryExpcode` | queryExpcode | 同上 |
| API-0368 | `/api/invoice/url/response` | GetResponse | 無 UI |
| API-0374 | `/api/invoice/updateInvoice` | UpdateInvoice | 無 UI（upload 有） |
| API-0376 | `/api/invoice/batchRecognition` | BatchRecognizeInvoice | 無 UI |
| API-0418 | `/api/Print/storeFormDetails` | StoreFormDetails | 無 UI |
| API-0447 | `/api/TransportationCorp/view` | Search | UI 有 `list`；**view 可能舊查詢** |

---

## G5 Hold（不要刪）

見 [external-hold-list.md](./external-hold-list.md)：

- **MCP／MobileSign** 全組（含 callback、test、recall）
- **Job 相關維運**：CashCarry `SendToSap`／`HandleSapData` 等
- **Demo／StringEncrypt**
- ApprovalFlow／Uber／Employee* 等標 job-related 且可能給排程／對賬用的 HTTP

---

## 建議你回覆的格式

```text
G1: 全刪 | 或列出 Id
G3: PaymentList=在用/可刪；Cash self/signs=…；Cash isaccountant1=可刪/保留
G4: 可刪= API-xxxx, … ；保留= … ；Hold= …
刪除方式: 僅 Controller action（預設）| 含 Application
```

確認後我會：**只改後端** → `dotnet build web/api` → 若 UI 仍呼叫會在整合／執行期暴露（或你再跑前端），再決定是否補刪或還原。
