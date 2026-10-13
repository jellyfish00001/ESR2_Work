# 新功能建檔（scaffold）

接到「新頁／新 API／新單據」時：**先選定 reference，再複製骨架，再改差量**。勿從零發明分層。

## 開做前（必要時問使用者）

1. 對齊哪張既有單／頁當 **reference**？（必填）
2. 只前端／只後端／全棧？
3. 是否碰 CashCarry、簽核、BD？
4. 新 API 還是擴充既有 `SaveRq*`／`SubmitRq*`？
5. 驗收：DB 核對？UI 點測？兩者？（見手眼 guides）

## Reference 選擇

- 優先：**中等複雜度**頁（如 `rq201`、`rq601`、`rq801`）
- **禁止**把 `rq101`／超大 god-file 整檔當模板貼上
- 步驟：列出 reference 目錄檔案 → 複製骨架 → 改名／刪無關邏輯 → 實作需求差量
- reference 用來對齊**架構、API、分層、業務流程**；寫法與規範衝突時以規範為準（如表格與映射見 `ers-ui-pages`「列表表格與資料映射」），不照搬
- 多個 reference 組合時，同一頁寫法須統一

| 用途 | 頁面 | 備註 |
|---|---|---|
| 列表表格範本 | `finance-pending-account-list` | 欄位迴圈 + `ngSwitch` |
| 僅參考流程 | `ar-payment-report-pending-approval`、`ar-finance-pending-reverse-list` | 表格硬寫 `<td>`、映射逐欄複製，勿照抄 |

## 前端清單（申請頁典型）

- `ui/src/app/ERS-Pages/{name}/`：`.component.ts` / `.html` / `.scss`
- 需要時：`classes/data-item.ts`、`table-column.ts`、`_components/`
- 繼承 `ERS-Pages/base.component.ts`
- 註冊 `ERS-Pages/ERSPages-routing.module.ts`
- API 常數：`shared/const/url.const.ts`（禁止硬編 URL 字串）

## 後端清單（ABP）

- `ERS.HttpApi/Controllers/*Controller.cs`（薄層）
- Application + `ERS.Application.Contracts/DTO/`
- `ERS.Domain/DomainServices/*DomainService.cs`（業務）
- 需要時 Entity／EF——跟 reference，不擅自新架構
- **請求參數 ≤3 不建新請求 DTO**（見 `ers-api-dotnet.mdc` §7）：用 `[FromQuery]`／多參數直接綁定；**回應** DTO 不受此限

## 收尾

- 新增頁／Controller 後跑：`pwsh -NoProfile -ExecutionPolicy Bypass -File .copilot/scripts/cursor-scan/scan.ps1`
- 必要時手補 `manifests/crosswalk.json` 的 note
- 歷史命名（`rq101`、`CashCarrytable`）與同目錄一致，勿「糾正」舊名

## 對照

前後端頁碼對照：`manifests/crosswalk.json`。領域詞：`guides/domain-glossary.md`。
