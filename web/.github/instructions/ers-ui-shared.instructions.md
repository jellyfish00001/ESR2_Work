---
applyTo: "ui/src/app/shared/**/*"
description: "ERS 共用元件與服務（shared）"
---

# shared/ 規則

## 分層

`components/atoms/` → `molecules/` → `common/`

## 關鍵入口

| 路徑 | 用途 |
|------|------|
| `service/common.service.ts` | 使用者、公司、共用 API |
| `service/webapi.service.ts` | HTTP 封裝 |
| `const/url.const.ts` | 全部 API URL |
| `components/common/CashCarrytable/` | 入帳表格（多頁共用） |

## 慣例

- 服務：kebab-case 檔名、PascalCase 類別
- 常數：`*.const.ts`；純值 `UPPER_SNAKE_CASE`，物件／URL 對照 PascalCase（如 `URLConst`），細節見 `ers-ui-angular` §4

索引：`.copilot/manifests/shared-components.json`
