---
applyTo: "**/*"
description: "ERS Cash / CashCarry 領域專用導航"
---

# Cash / CashCarry 領域

## 前端

- `ui/.../shared/components/common/CashCarrytable/` — 入帳表格元件
- 申請頁：`rq101`、`rq501` 等（見 crosswalk）

## 後端

| 區塊 | DomainService |
|------|---------------|
| Cash1–6、CashX | `Cash1DomainService` … `CashXDomainService` |
| 入帳明細 | `CashCarryDetailDomainService` |
| 入帳表頭明細 | `CashCarryHeadDetailDomainService` |

- Controller：`CashCarrydetailController`、`Cash1Controller` … `CashXController`
- URL：`url.const.ts` 的 `SaveRq*`、`CashCarry*` 相關常數

修改前先讀 `.copilot/manifests/crosswalk.json` 對應頁面條目。

流程與入口：`.copilot/guides/flow-cashcarry-sign.md`。查庫／驗 UI：`guides/db-readonly.md`、`guides/ui-verify.md`。
