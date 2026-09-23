---
applyTo: "api/**/Controllers/**/*.cs"
description: "ERS HttpApi Controller 薄層慣例"
---

# Controller 規則

- 路徑：`api/src/ERS.HttpApi/Controllers/`
- 命名：`{領域}Controller.cs`，繼承 `BaseController`
- Route：`[Route("api/[controller]")]` 為主
- 職責：參數驗證、委派 Application Service；**業務邏輯不放 Controller**

端點索引：`.copilot/manifests/api-routes.json`

對照 Domain：`.copilot/manifests/crosswalk.json` 或 `guides/api.md`
