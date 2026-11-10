---
applyTo: "api/**/Controllers/**/*.cs"
description: "ERS HttpApi Controller 薄層慣例"
---

# Controller 規則

- 路徑：`api/src/ERS.HttpApi/Controllers/`
- 命名：`{領域}Controller.cs`，繼承 `BaseController`
- Route：`[Route("api/[controller]")]` 為主
- 職責：參數驗證、委派 Service；**業務邏輯不放 Controller**
- 委派對象依同領域既有寫法：Application 層 `I*Service`（`ERS.Application.Contracts`）或 Domain 層 `I*Service`／`I*DomainService`（`ERS.Domain/IDomainServices`，Ar* 多為此類）；**新增程式**不在 Controller 直接注入 Repository（`Cash1`、`CashCarrydetail`、`MobileSign` 為既有例外）

端點索引：`.copilot/manifests/api-routes.json`

對照 Domain：`.copilot/manifests/crosswalk.json` 或 `guides/api.md`
