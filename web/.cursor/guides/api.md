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

## Cash 領域對照

| 前端頁面 | Controller | DomainService |
|----------|------------|---------------|
| rq101 | Cash1Controller | Cash1DomainService |
| rq201 / rq201a | Cash2 / Cash2A | Cash2 / Cash2ADomainService |
| rq401 / rq401a | Cash3 / Cash3A | Cash3 / Cash3ADomainService |
| rq501 | Cash4Controller | Cash4DomainService |
| rq801 | Cash5Controller | Cash5DomainService |
| rq601 | Cash6Controller | Cash6DomainService |
| rq701 | CashXController | CashXDomainService |

完整對照：`manifests/crosswalk.json`

## CashCarry

- Controller：`CashCarrydetailController`
- Domain：`CashCarryDetailDomainService`、`CashCarryHeadDetailDomainService`

## BD 基礎資料

Controller 前綴 `BD*`（如 `BDExpenseSenarioController`、`BDAccountController`）。前端對應 `bd002`、`bd-expense-senario` 等目錄。

## 修改注意

- God-file：`ApprovalFlowDomainService.cs`、`CashCarryHeadDetailDomainService.cs` — 局部修改
- Namespace：`ERS.*`
- 請求入參 **≤3 欄** 勿建薄殼 Request DTO（`.cursor/rules/ers-api-dotnet.mdc` §7）；回應／列表 DTO 可建
