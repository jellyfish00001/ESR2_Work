# 已刪／已瘦身總帳（復原用）

Cutoff 參考：刪除內容本身宜 **>6 個月**無異動；細節見各 confirm。  
復原方式：通常 `git log`／`git show <commit>:<path>` 或整檔 `git checkout <commit> -- <path>`。

---

## Phase 2 API — G1（2026-09-07）

### 整檔刪除

| 路徑 | 備註 |
|------|------|
| `api/src/ERS.HttpApi/Controllers/BDExpController.cs` | UI 已走 `bdexpensesenario` |
| `api/src/ERS.HttpApi/Controllers/UploadController.cs` | 測試用上傳；Minio Domain **未刪** |
| `api/src/ERS.Application/Services/BDExpService.cs` | G1-b 連鎖 |
| `api/src/ERS.Application.Contracts/DTO/BDExp/IBDExpService.cs` | |
| `api/src/ERS.Application.Contracts/DTO/BDExpenseSenario/IBDExpService.cs` | 重複契約 |
| `api/src/ERS.Application.Tests/Services/BDExpServiceTest.cs` | |

### 方法／action 刪除（檔案仍在）

| 位置 | 符號 | 備註 |
|------|------|------|
| `PmcsPjCodeController` | `CopyPjcode`（`GET /api/Copy`） | 保留 `Pjcodes`／`pjcodes/check` |
| `PmcsPjcodeService`／`IPmcsPjcodeService` | `CopyPjcode` | |
| `CashXController` | `ExpInfo`／`GetXZExp` 門面 | UI 無 `CashX/ExpInfo` |

### Domain 瘦身（勿整刪）

| 位置 | 狀態 |
|------|------|
| `BDExpDomainService`／`IBDExpDomainService` | **僅留** `GetReturnTaiwanExp`（`Cash6/expscene` 舊 `BdExp` 表） |
| `Cash1Service` ctor | 移除未用 `IBDExpDomainService`、`IApplicationDomainService` |
| `Cash5DomainService` ctor | 移除未用 `IBDExpDomainService` |

**後續可評估（勿盲目）：** `Cash6/expscene` 是否改走 Senario（過濾條件不同）。

詳見 [unused-api-confirm.md](./unused-api-confirm.md) G1-a／G1-b。

---

## Phase 2 Service — G1／G2／G3（2026-09-07）

完整表格見 [unused-service-confirm.md](./unused-service-confirm.md)。

| 組 | 摘要 |
|----|------|
| G1 | `AppConfigService.GetValueByKey`；`CashDataSyncService.testSync` 整鏈 |
| G2 | 多支 ApprovalFlow／Invoice／Company／EmpChs／Cash2A／BDTicketRail 等；**保留** `PaperService.queryPaper` |
| G3 | Domain+Interface：Account／Approval*／BDExp.GetGeneralCostExp／BPM*／Company／Employee／Invoice 等 |
| BPM API | 非 MCP 部分已清；MCP 相關曾誤刪後 **已復原** |
| Hold | MobileSign／MCP 全組見 [external-hold-list.md](./external-hold-list.md) |

---

## Phase 3 UI（2026-09-07）

詳見 [unused-ui-confirm.md](./unused-ui-confirm.md)。

| 決策 | 內容 |
|------|------|
| 已刪 | `info-search*`、`token-info`；dead `URLConst`；CommonService 7 方法；BPM UI 設定／死欄位 |
| 已還原／保留 | `page-not-found`、`sendmail`、`login`；`GetEmplidClock`；UG3 AR 幽靈選單＋對應 i18n；UG5 簽核頁；`TransformSignApi`；`not-complete-upload` |

---

## 待繼續（尚未刪）

| 來源 | 項目 |
|------|------|
| API G3 | PaymentList vs `payment`；Cash `self/signs`；Cash `isaccountant1` |
| API G4 | 匯出／上傳／舊簽核等（見 confirm 表，逐項標可刪／保留／Hold） |
| Domain | `BDExpDomainService.GetReturnTaiwanExp` 是否可遷移 Senario |

快照盤點：`snapshots/unused-*-inventory.*`
