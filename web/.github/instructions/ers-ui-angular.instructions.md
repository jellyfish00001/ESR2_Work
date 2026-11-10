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

- **PascalCase**；若專案慣例對 TypeScript interface 使用 **`I`** 前綴則與同資料夾一致（Angular 社群常無 `I` 前綴，**勿強行全面改名**）。

## 4. 模型與常數

- **Model**：檔名慣例 **\*.model.ts**，類別 **PascalCase**。
- **常數**：檔名 **\*.const.ts**，匯出的**純值常數**（顏色、MIME、i18n key 清單）用 **UPPER_SNAKE_CASE**（如 `EXCEL_MIME_XLSX`）；**物件／欄位設定／URL 對照**用 **PascalCase**（如 `URLConst`、`*TableColumn`），成員依同檔既有風格

## 5. 變數與函式（`$variable`、`$function`）

- 變數、函式：**camelCase**。
- 公開或複雜函式：**JSDoc**（含 `param`、`returns` 等，依需要）。

## 6. 模板（`$template`）

- **縮排 2 spaces**。
- 屬性分行：單行屬性數不宜過多，**可讀優先**（舊規則「每行一屬性」可作為偏好，不必為此大改既有 HTML）。

### 6.1 自由文字字數檢核（對齊 DB）

後續開發／改表單時，**自由文字**輸入須與後端 DB／Entity 長度一致，避免送出後才因欄位過長失敗。

**適用**（須同時滿足）：

1. 對應 **DB／Entity 字串欄位長度 ≤ 100**（以 Entity `[StringLength(n)]`、EF `HasMaxLength`、或表規格 `varchar(n)`／`char(n)` 為準）
2. UI 為使用者 **自由輸入**（`input`、`textarea`、可輸入的 `nz-input` 等）

→ **必須**在前端加上與後端相同的字數上限。

**不適用**（可省略）：

- **下拉選單**（`nz-select`、`select`、固定選項清單）
- 日期／時間選擇器、開關、純數字元件等非自由文字控件
- 唯讀顯示、系統帶入且不可編輯的欄位
- 長度 **> 100**：本條不強制；若同頁已有檢核慣例可一併加上

**實作**：

1. **上限數字 = DB／Entity 長度**（不可任意放寬；也不要未經查證硬編與庫不符的數字）
2. **模板**：`maxlength="N"` 或 `[attr.maxlength]="N"`
3. **Reactive Forms**：另加 `Validators.maxLength(N)`；錯誤提示與同檔／同頁既有慣例一致
4. 常數可抽成元件內 `readonly xxxMaxLength = N`，避免 HTML／TS 各寫一處後漂移
5. 新增或改欄位時：**先對 Entity／表規格**再寫 UI；若 Entity 無長度註記，查庫或規格文件後再設

```html
<!-- ❌ BAD：varchar(20) 自由輸入卻無上限 -->
<input formControlName="assignment" nz-input />

<!-- ✅ GOOD -->
<input formControlName="assignment" nz-input maxlength="20" />
```

```typescript
assignment: [null, [Validators.maxLength(20)]],
```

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
