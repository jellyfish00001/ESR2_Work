---
applyTo: "ui/src/app/ERS-Pages/**/*"
description: "ERS 業務頁面（ERS-Pages）結構與命名慣例"
---

# ERS-Pages 規則

## 目錄結構

- 主元件：`{dir}/{dir}.component.ts`（歷史例外見同目錄）
- 資料模型：`classes/data-item.ts`、`classes/table-column.ts`
- 共用子元件：`_components/`（sign-off、invoices-modal 等）
- 路由：`ERSPages-routing.module.ts`

## 繼承

多數頁面繼承 `base.component.ts`（`CommonService`、`WebApiService`、`TranslateService`）。

## 前後端對照

申請/簽核頁對照見 `.copilot/manifests/crosswalk.json`；API URL 見 `shared/const/url.const.ts`。

## 歷史命名例外

`rq101`、`bd002`、`CashCarrytable`、`invoiceUpload` 等—與同目錄一致，勿大範圍改名。

## God-file

`rq101`、`rq501` 等超大檔：只改相關方法，不重構全檔。
