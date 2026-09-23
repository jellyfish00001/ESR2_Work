# 待確認：無用 SERVICE 方法（非 Controller）

Cutoff：**方法本體**最後一次「非註解」程式異動早於 **2025-09-07**（12 個月）  
註解／空白變更不算；**整個檔案有 commit 不算**。

## 為何不能只看 Controller

1. Service 可能被 **Job／Domain／其他 Service** 呼叫，即使 UI 從不打該 Controller。
2. Controller 可能只為 **Swagger 測試**；此時 Service **仍被 Controller 使用** → 標成 `controller-only`，**不是** unused-service。
3. 真正可評估刪除的是：**沒有任何非契約呼叫**（含沒有 Controller）的 Service／Domain 方法，且方法本體超過 12 個月無程式異動。

本輪掃描：`1104` 方法 → `svc-used 704`／`controller-only 340`／`unused-service 60`／**eligibleDelete 38**。

產物快照：[snapshots/unused-service-inventory.md](./snapshots/unused-service-inventory.md)、[`.csv`](./snapshots/unused-service-inventory.csv)  
腳本：[`build-unused-service-inventory.ps1`](../../scripts/code-cleanup/build-unused-service-inventory.ps1)（重跑輸出到 **temp**；決策請回寫本檔）  
已刪索引：[deleted-ledger.md](./deleted-ledger.md)

---

## 執行決策（2026-09-07）

```text
G1: 全刪
G2: 可刪= 除 SVC-0198 外全部；保留= SVC-0198 PaperService.queryPaper
G3: 全刪（Domain + Interface；無 App／Controller 門面）
Hold: MobileSign／MCP 全保留
刪除層級: 完整鏈
```

---

## G-Hold：先不要刪（MCP／手機簽核）— **仍保留**

| Id | Type.Method | Last code |
|----|-------------|-----------|
| SVC-0329 | `MobileSignService.ConvertFileInfoToBinaryString` | 2024-11-25 |
| SVC-0333 | `MobileSignService.getFileInfoList` | 2025-09-01 |
| SVC-0352 | `MobileSignService.GetFileStreamAsync` | 2024-11-25 |
| SVC-0958 | `MobileSignSyncDomainService.ConvertFileInfoToBinaryString` | 2025-07-21 |
| SVC-0962 | `MobileSignSyncDomainService.getFileInfoList` | 2025-09-01 |
| SVC-0988 | `MobileSignSyncDomainService.GetFileStreamAsync` | 2025-07-21 |

---

## G1：已刪

| Id | Type.Method | 刪除範圍 |
|----|-------------|----------|
| SVC-0303 | `AppConfigService.GetValueByKey` | App 方法 + Interface + 單元測試；**保留** `AppConfigController`／`AppConfigNewService` 現行路徑 |
| SVC-0304 | `CashDataSyncService.testSync` | App／Contracts／Domain／Interface 整鏈刪除 |

---

## G2：已刪（保留 SVC-0198）

`Last code` 為刪除前盤點的方法本體最後非註解異動日，保留作參考。

| Id | Type.Method | Last code | 狀態 | 備註 |
|----|-------------|-----------|------|------|
| SVC-0006 | `ApprovalFlowService.ForwardApprovalFlow` | 2025-05-09 | 已刪 | App + Domain + Interface；原：Controller 無對應 action |
| SVC-0007 | `ApprovalFlowService.DeleteApprovalFlow` | 2025-05-09 | 已刪 | App + Domain + Interface；原：同上 |
| SVC-0017 | `ApprovalFlowService.AddApprover` | 2025-08-07 | 已刪 | App + Domain + Interface；原：Domain.AddApprover 可能仍在（已一併刪） |
| SVC-0142 | `BDTicketRailService.GetBDTicketRailsByUserCompany` | 2025-01-24 | 已刪 | App + Domain + Interface |
| SVC-0234 | `Cash2AService.add` | 2024-11-25 | 已刪 | App + Contracts |
| SVC-0302 | `CompanyService.GetCompanyBySite` | 2025-02-10 | 已刪 | App + Interface + Controller action；Domain 於 G3 一併刪 |
| SVC-0167 | `EmpChsService.UploadBankAccountName` | 2024-11-25 | 已刪 | App／Domain／Interface 檔案刪除 |
| SVC-0308 | `EmployeeService.GetCompanyCodeAsync` | 2024-11-25 | 已刪 | App + Interface；**Domain `GetCompanyCodeAsync` 保留**（內部仍用） |
| SVC-0170 | `InvoiceService.invoiceStat` | 2024-11-25 | 已刪 | App + Contracts |
| SVC-0173 | `InvoiceService.UpdatePaInvoiceStat` | 2024-11-25 | 已刪 | App + Contracts；Domain 僅刪公開 `(string,string,string)` 多載 |
| SVC-0176 | `InvoiceService.getInvoiceTax` | 2024-11-25 | 已刪 | App + Contracts |
| **SVC-0198** | **`PaperService.queryPaper`** | **2025-08-05** | **保留** | 依決策不刪 |

---

## G3：已刪（Domain + Interface）

`Last code` 為刪除前盤點日，保留作參考。  
未刪：`ApprovalDomainService` 內 private `BPMTransform`（非 G3 清單／非 IBPM 契約）。  
未刪 Repository：`UpdateNextFlowIdById`（仍可能被其他簽核路徑使用）。

| Id | Type.Method | Last code | 狀態 | 備註 |
|----|-------------|-----------|------|------|
| SVC-0428 | `AccountDomainService.f_getrno` | 2024-11-25 | 已刪 | Domain static；無 Interface |
| SVC-0435 | `AccountDomainService.SaveCashXAccInfo` | 2025-06-17 | 已刪 | Domain + Interface |
| SVC-0497 | `ApprovalFlowDomainService.UpdateNextFlowId` | 2025-07-17 | 已刪 | Domain internal；Repo `UpdateNextFlowIdById` 保留 |
| SVC-0546 | `ApprovalPaperDomainService.UpdatePaper` | 2025-08-05 | 已刪 | Domain + Interface |
| SVC-0631 | `BDExpDomainService.GetGeneralCostExp` | 2025-08-07 | 已刪 | Domain + Interface |
| SVC-0654 | `BDExpenseSenarioDomainService.GetGeneralCostExp` | 2025-08-07 | 已刪 | Domain + Interface |
| SVC-0729 | `BPMDomainService.BPMTransform` | 2024-11-25 | 已刪 | Domain + Interface |
| SVC-0730 | `BPMDomainService.BPMCancel` | 2024-11-25 | 已刪 | Domain + Interface |
| SVC-0732 | `BPMDomainService.BPMCreateSign` | 2024-11-25 | 已刪 | Domain + Interface |
| SVC-0735 | `BPMDomainService.BPMQueryHaveSign` | 2024-11-25 | 已刪 | Domain + Interface |
| SVC-0819 | `CompanyDomainService.GetCompanybySite` | 2025-06-17 | 已刪 | Domain + Interface |
| SVC-0820 | `CompanyDomainService.GetConpanyCodeBySite` | 2025-06-17 | 已刪 | Domain + Interface |
| SVC-0825 | `CompanyDomainService.GetCompanyBySite` | 2025-08-07 | 已刪 | Domain + Interface |
| SVC-0844 | `EmployeeDomainService.deptIdEmployees` | 2025-07-24 | 已刪 | Domain + Interface |
| SVC-0845 | `EmployeeDomainService.GetDefaultCompanyAsync` | 2025-06-17 | 已刪 | Domain + Interface |
| SVC-0851 | `EmployeeDomainService.GetCashProxy` | 2024-11-25 | 已刪 | Domain + Interface |
| SVC-0868 | `InvoiceDomainService.UpdateInvoiceToRequested` | 2024-11-25 | 已刪 | Domain + Interface；`UpdateInvStatToRequested` 保留 |
| SVC-0873 | `InvoiceDomainService.UpdateInvPayInfo` | 2025-07-28 | 已刪 | Domain + Interface |

---

## app／ocr 交叉核對（2026-09-07）

範圍：`D:\ERS2.0\app`（`ui`／`ui-aad`／`api`／`api-aad`）、`D:\ERS2.0\ocr`（`ocr_di_ui`／`azure_ocr_api`）  
關鍵字：G1／G2／G3 方法名與相關 HTTP path（含 `GetCompanyBySite`、`invoiceStat`、`CashDataSync`、`GetGeneralCostExp`、BPM*、`UpdatePaper` 等）。

| 來源 | 與 G1/G2/G3 關係 | 結論 |
|------|------------------|------|
| **手機 app** | 經 `ERSController` 轉發 ERS；實際 path 見 `apiRequest.service.ts`（如 `MobileSign/sendMobileSign`、`ApprovalFlow/getCurrentFlowList`、`AppConfig/checkcCmpanyValue`、`Employee`／`EmployeeInfo`、`cash1/*`、`bdexpensesenario/options`、`invoice/recognition`） | **未命中**任一已刪 G1/G2 或待刪 G3 |
| **app DIService** | 固定呼叫 ERS `/api/invoice/read` | **非** G1/G2（該 endpoint 仍在） |
| **ocr** | 自有 API／DB；關鍵字掃描 **0** 命中 ERS G1–G3 方法／path | **未使用**；**無需加回** |
| 唯一關鍵字命中 | `AppConfig/checkcCmpanyValue` | **未刪**（現行 AppConfig 活路） |

→ **已刪 G1／G2／G3 無需加回**（app／ocr 未引用）。

---

## 驗證結果

| 項目 | 結果 |
|------|------|
| `ERS.Application` / `HttpApi` / `Application.Tests` / `Domain` / `Job` | **建置成功**（含 G3 刪除後） |
| `ERS.Host` | **建置成功**（需先停掉執行中的 `ERS.Host` 避免 DLL 鎖定） |
| 前端 `ui` `npm run build` | **建置成功**（G1/G2 後；G3 無 UI／HTTP 門面） |
| `D:\ERS2.0\app`／`D:\ERS2.0\ocr` | **未使用** G1/G2/G3 候選；已刪項 **不必加回** |
| 保留活路 | `AppConfigNewService` + `/api/AppConfig/GetValueByKey`／`checkcCmpanyValue`；`PaperService.queryPaper`；`EmployeeDomainService.GetCompanyCodeAsync`；簽核／待簽走 **ApprovalFlow**；手機拋單走 **MobileSignSync**（已不呼叫 BPM） |

---

## BPM API 清除（2026-09-07）與 MCP 復原

使用者確認：**BPM 簽核 API 可清**；**MCP／手機簽核不可清**。

| 項目 | 處理 |
|------|------|
| 誤傷：`MobileSignService` MCP 拋單／召回／附件 | **已從 git 復原** |
| MCP 舊路徑依賴：`BPMQuerySign`／`SignForm`／`BPMDomainService`／`IBPM`／`BPMResult`／`BPMException`／`Signs`／AutoMapper／TestBase `BPM` | **一併復原**（否則 MCP 舊 Service 無法編譯） |
| Live MCP | **`MobileSignSyncDomainService` + ApprovalFlow**（本來就未刪） |
| 使用者要求復原：`ApprovalDomainService`／`IApprovalDomainService`／`DirectorSign` | **已從 git 整檔復原**（Domain 建置通過） |
| 仍刪（非 MCP）：Cash3 `bpm/attachment`（`BPM:Fee`）、未使用 IBPM 注入於 Paper／Payment | **維持刪除** |
| app／ocr | **無 MCP／BPM 誤刪問題** |

---

## 不要當成 unused-service

| Tag | Count | 意義 |
|-----|------:|------|
| `controller-only` | 340 | **僅**被 HttpApi 呼叫（含 Swagger 門面）→ Service **有被用** |
| `svc-used` | 704 | Job／Domain／Application／同檔呼叫等 |

舊的 Controller／UI 盤點（[unused-api-confirm.md](./unused-api-confirm.md)）僅供對照，**不再當刪除依據**。
