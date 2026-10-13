# ERS 後端導航（`api/`）

## ABP 分層

```
Controller (ERS.HttpApi)
  → Application Service (ERS.Application)
    → DomainService (ERS.Domain/DomainServices)
      → Repository (ERS.EntityFrameworkCore)
```

新增類別時對齊同層既有寫法；Controller 保持薄層。

## 關鍵目錄

| 路徑 | 用途 |
|------|------|
| `ERS.HttpApi/Controllers/` | REST、`[Route("api/[controller]")]` |
| `ERS.Domain/DomainServices/` | 業務邏輯（*DomainService.cs） |
| `ERS.Application.Contracts/DTO/` | 請求/回應 DTO |
| `ERS.Domain/Entities/` | EF 實體 |

## 頁面 ↔ Controller ↔ Domain 對照

由 `scan.ps1` 產生，**不在此手抄**：

- 單據主線（rq*／簽核／cashcarry）：`manifests/crosswalk.json`
- 全部 Controller 與 endpoints：`manifests/api-routes.json`
- 人看表格版：`scan-report.md`

命名慣例：Cash 報銷單為 `CashN` 系列（`Cash1Controller` → `Cash1DomainService`，A 版為 `Cash2a`／`Cash3a`），頁碼與 N 不一定相同，以 crosswalk 為準。CashCarry 流程見 `guides/flow-cashcarry-sign.md`

## BD 基礎資料

Controller 前綴 `BD*`（如 `BDExpenseSenarioController`、`BDAccountController`）。前端對應 `bd002`、`bd-expense-senario` 等目錄。

## 修改注意

- God-file：清單見 `manifests/god-files.json`（≥1500 行），只 grep＋局部修改
- Namespace：`ERS.*`
- 請求入參 **≤3 欄** 勿建薄殼 Request DTO（`.copilot/rules/ers-api-dotnet.mdc` §7）；回應／列表 DTO 可建
