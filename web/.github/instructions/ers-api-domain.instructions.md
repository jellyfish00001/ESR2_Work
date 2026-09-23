---
applyTo: "api/**/DomainServices/**/*.cs"
description: "ERS DomainService 業務邏輯層慣例"
---

# DomainService 規則

- 路徑：`api/src/ERS.Domain/DomainServices/`
- 命名：`{領域}DomainService.cs`，介面於 `IDomainServices/`
- 公開方法使用 XML doc（`///`）

## 分層

Application Service 委派 DomainService；資料存取經 Repository。

## God-file 警示

`ApprovalFlowDomainService`、`CashCarryHeadDetailDomainService`、`CashCarryDetailDomainService` 等—局部修改，見 `manifests/god-files.json`。

Cash 對照：`manifests/crosswalk.json`
