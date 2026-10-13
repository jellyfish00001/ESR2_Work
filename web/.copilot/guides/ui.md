# ERS 前端導航（`ui/`）

## 頁面結構（ERS-Pages）

每個功能目錄通常含：

- `{name}.component.ts` / `.html` / `.scss`
- `classes/data-item.ts`、`classes/table-column.ts`（若有表格）

路由定義：`ui/src/app/ERS-Pages/ERSPages-routing.module.ts`

頁面清單（route、行數、分類、是否繼承 BaseComponent）：`manifests/ui-pages.json`（由 `scan.ps1` 產生，不在此手抄）

## 基底與服務

| 檔案 | 用途 |
|------|------|
| `ERS-Pages/base.component.ts` | 多數頁面繼承；注入 `CommonService`、`WebApiService` 等 |
| `shared/service/common.service.ts` | 使用者、公司、共用 API 封裝 |
| `shared/service/webapi.service.ts` | HTTP 底層 |
| `shared/const/url.const.ts` | 所有 API URL 常數 |

## 命名慣例

- **目標**：元件檔 kebab-case、類別 PascalCase、selector `app-`
- **歷史例外**：`rq101`、`bd002`、`CashCarrytable`、`invoiceUpload` — 與同目錄一致，勿強制改名

## 共用元件分層

`shared/components/atoms/` → `molecules/` → `common/`（完整清單見 `manifests/shared-components.json`）

重點：`common/CashCarrytable/`（多頁嵌入的入帳表格）

## 修改簽核頁（rq104 等）

1. 讀 `manifests/crosswalk.json` 的 `rq104`
2. 前端：`rq104.component.ts` + `_components/sign-off/`
3. 後端：`ApprovalFlowDomainService`、`ApplicationDomainService`（部分欄位更新）
