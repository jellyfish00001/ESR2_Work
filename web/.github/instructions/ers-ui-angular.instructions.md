---
applyTo: "ui/**/*"
description: "ERS 前端（ui）— Angular 元件、服務、模板與 TS 慣例"
---

# ERS 前端規則（`ui/`）

僅在編輯 **`ui/`** 下檔案（`globs: ui/**/*`）時與共用規則一併套用。與既有程式衝突時，**以同目錄現況為準**。

---

## 1. 元件（`$component`）

- 檔名：**kebab-case** + `.component.ts`（例如 `finance-payment-list-report.component.ts`）。
- 類別名：**PascalCase**。
- Selector 前綴：**`app-`**（與 `angular.json` 的 `prefix` 一致）。
- 公開成員使用 **JSDoc**（或與同檔一致之註解風格）。

## 2. 服務（`$service`）

- 檔名：**kebab-case** + `.service.ts`。
- 類別名：**PascalCase**。
- **JSDoc** 說明公開方法／複雜邏輯。

## 3. 介面（`$interface`）

- **PascalCase**；若專案慣例對 TypeScript interface 使用 **`I`** 前綴則與同資料夾一致（舊 JSON曾描述 `I` 前綴，Angular 社群亦常無 `I` 前綴，**勿強行全面改名**）。

## 4. 模型與常數

- **Model**：檔名慣例 **\*.model.ts**，類別 **PascalCase**。
- **常數**：檔名 **\*.const.ts**，匯出常數使用 **UPPER_SNAKE_CASE**（與 `URLConst` 等既有檔一致）。

## 5. 變數與函式（`$variable`、`$function`）

- 變數、函式：**camelCase**。
- 公開或複雜函式：**JSDoc**（含 `param`、`returns` 等，依需要）。

## 6. 模板（`$template`）

- **縮排 2 spaces**。
- 屬性分行：單行屬性數不宜過多，**可讀優先**（舊規則「每行一屬性」可作為偏好，不必為此大改既有 HTML）。

## 7. 樣式（`$style`）

- 使用 **SCSS**（`.scss`），與專案設定一致。

## 8. 格式（`$formatting`）

- **縮排**：**2 spaces**。
- **分號**：使用分號（`semi: true`）。
- **字串**：偏好 **單引號**（`singleQuote: true`），與既有檔一致為優先。
- **檔尾**：**trailing newline**。
- **括號與空白**：`bracketSpacing: true` 等與 Prettier/ESLint 專案設定一致即可。

## 9. 與共用規則的關係

- **非業務邏輯避免巢狀／連續三元** 等見 `ers-project-standards.mdc`。
- `ui` 內不存放後端機密或正式環境連線字串。
