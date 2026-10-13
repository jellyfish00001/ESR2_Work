---
applyTo: "api/**/*.cs"
description: "ERS 後端（api）— C# / ABP 命名、XML 註解與結構慣例"
---

# ERS 後端規則（`api/`）

僅在編輯 `api/**/*.cs` 時與共用規則一併套用。與既有程式風格衝突時，**以同目錄／同專案現況為準**，不要為了對齊規則而大範圍重排。

---

## 1. 檔名（`$fileName`）

- 使用 **PascalCase**。
- 建議後綴語意一致：`Controller`、`Service`、`DomainService`、`Dto`、`Repository` 等（依類型擇一，與現有檔名一致即可）。

## 2. 介面（`$interface`）

- 名稱 **PascalCase**，介面前綴 **`I`**（例如 `IUserRepository`）。
- 可搭配後綴：`Service`、`Repository` 等，與團隊既有命名一致。

## 3. 類別（`$class`）

- **XML 文件註解**（`///`），公開與複雜邏輯寫 **`summary` 即可**；不要寫 `param`、`returns`。
- 基底類型依 ABP／專案慣例（例如 Controller 繼承 `BaseController`、Application 層 `ApplicationService` 等），**新增類別時對齊同層既有寫法**。

## 4. 方法（`$method`）

- 使用 **PascalCase**（C# 慣例）。
- 非必要不強制 `Async` 後綴（與現有 async 命名一致即可）。
- **公開方法**應有 **XML doc**（僅 `summary`）。
- **私有方法**（`private`／`private static`，含 DomainService 輔助邏輯）亦應有 **`/// <summary>`**（一句話說明用途；不加句號）。

## 5. 屬性（`$property`）

- 使用 **PascalCase**（含公開屬性）。

## 6. 命名空間（`$namespace`）

- 使用 **`ERS.*`** 階層，與現有專案結構一致。

## 7. DTO / Repository / 實體

- **DTO**：類別名 **PascalCase**，後綴 **`Dto`**（如 `UserInputDto`）。
- **DTO 檔案**：**一檔一 public class**（檔名與類別名一致，例 `ArFinancePendingAccountQueryDto.cs`）；**禁止**把多個 DTO 類別塞進同一 `.cs`（歷史檔如 `ArPaymentPendingDto.cs` 暫不強制拆，**新增／重構則一檔一類**）。
- **請求參數 ≤3**：Action／Domain 入參若有效欄位 **≤3**，**不要**為此新建請求 DTO；優先 `[FromQuery]`、`[FromBody] List<T>`／單一簡單型別等直接綁定（例：`List<string> rnoList` + `[FromQuery] string approveRemark`）。無法或不便用單一 body 表達時，拆成 FromBody + FromQuery，**仍不建**薄殼 DTO。回應／列表列 DTO、以及包在 `Request<T>` 的查詢條件（篩選欄位常超過 3）不在此限。
- **Repository**：介面 **`I`** 前綴 + **PascalCase** + 後綴 **`Repository`**。
- **Entity**：**PascalCase**，避免無意義縮寫（`$entity`）。

### 7.1 Schema／Entity 變更必同步契約

變更 **DB 資料表結構**、**Entity** 欄位／對應，或表語意會進 API 契約時，**同一任務內**一併檢查並更新：

1. **Entity**（`ERS.Domain`／EF 對應）
2. **DTO**（`ERS.Application.Contracts/DTO/` 及實際被 API／Domain 使用的 Input／Output）
3. **映射與組裝**（Application／DomainService 內 DTO↔Entity、投影、欄位賦值）
4. 若契約變更會影響前端：同步有使用的 **TS model／interface／表單欄位**（勿只改後端）；字串長度變更時一併核對 UI `maxlength`／`Validators.maxLength`（見 `ers-ui-angular` §6.1）

禁止只改表／Entity 而留下過期 DTO／前端 model（靜默缺欄、序列化名不符等）。無對應 DTO 時在回覆中簡短註明「已搜尋、無契約檔」。

## 8. 格式（`$formatting`）

- **縮排**：C# 專案常見 **4 spaces**；與本 repo 既有 `.cs` 一致即可。
- **大括號風格**：新程式跟隨同檔／同資料夾慣例，不要混用兩種風格。

## 9. DomainService 與分層

- 路徑 `api/src/ERS.Domain/DomainServices/`，命名 `{領域}DomainService.cs`，介面於 `IDomainServices/`
- Application Service 委派 DomainService；資料存取經 Repository
- 超大檔只做局部修改，清單見 `manifests/god-files.json`；Cash 對照見 `manifests/crosswalk.json`

## 10. 與共用規則的關係

- **非業務邏輯避免巢狀／連續三元** 等說明見 `ers-project-standards.mdc`。
- 前後端邊界：`api` 內不硬編前端路由或機密設定值。
