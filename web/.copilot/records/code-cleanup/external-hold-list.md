# External Hold List

以下項目 **repo 內零引用／UI 未用仍不刪**，待外部確認或未通過 Phase 2 A/B/C/D 前保留。

盤點快照：[snapshots/unused-api-inventory.md](./snapshots/unused-api-inventory.md) / [`.csv`](./snapshots/unused-api-inventory.csv)（2026-09-07）。

| 項目 | 路徑 | 原因 | 確認狀態 |
|------|------|------|----------|
| MobileSign API（MCP） | `api/src/ERS.HttpApi/Controllers/MobileSignController.cs` | 手機簽核平台 portalapp callback／拋抽單；Job `MobileReconciliationJob`／`MobileSignSyncJob` 走 Domain | Hold |
| Demo endpoints | `api/src/ERS.HttpApi/Controllers/DemoController.cs` | 手動測試 | Hold |
| StringEncrypt（整檔 DEBUG） | `api/src/ERS.HttpApi/Controllers/StringEncryptController.cs` | 僅 `#if DEBUG` 編譯；設定加密工具 | Hold |
| Uber Job／Domain | `api/src/ERS.Job/Jobs/DataSyncJobs/Uber_*`、`UberDomainService` | Hangfire 排程／外部整合（不經 HTTP） | Hold |
| SAP Jobs | `SendToSapJob`、`HandleSapDataJob`、`ToSapLogMailJob`、`ReminderSapErrorToAcctJob` | 排程／外部整合（Domain in-process） | Hold |
| MCP／MobileSign Jobs | `MobileReconciliationJob`、`MobileSignSyncJob`、`MinioConnectionTestJob` | MCP 對賬／拋單 | Hold |
| CashCarry SAP 維運 API | `CashCarrydetailController`：`SendToSap`／`HandleSapData`／`ProcessSingleRnoAsync` | Job 同 Domain；手動補拋用 | Hold |
| `#if DEBUG` `[AllowAnonymous]` | 多數 Controller | **不是**整檔 DEBUG；僅本機匿名。**勿**當可刪依據 | 保留（非 Hold 刪除對象） |

## 分類提醒

- **Jobs 不呼叫 HttpApi Controller**；判斷 Job 相關請對 Domain／Application，不是 URL。
- **MCP**＝緯創 `portalapp*.wistron.com` 手機簽核，不是 Cursor MCP。
- **舊 app**：`d:/ERS2.0/app` 仍可能呼叫部分 `/api/...`（盤點標 `mcp-app`）。
- 無自身 `[Route]` 的 Controller 繼承 `BaseController` 的 `[Route("api")]`（例如 `/api/currencys`、`/api/Nickname/query`），不是 `/api/{ControllerName}/...`。

確認後在 PR 描述註明「已移出 Hold」並刪除對應列。
