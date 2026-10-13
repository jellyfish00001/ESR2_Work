# 明細模組欄位

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `issue-detail-modules.spec.ts` | 明細模組欄位 | ISS-20～27 驗證 A01～A08 欄位；ISS-29 驗證 A00 無額外欄位 |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| ISS-20 | A01 fields are visible and required | A01 三欄顯示且必填 |
| ISS-21 | A02 fields are visible and required | A02 兩欄顯示且必填 |
| ISS-22 | A03 vendor field is visible and required | A03 廠商欄顯示且必填 |
| ISS-23 | A04 fields are visible and required | A04 兩欄顯示且必填 |
| ISS-24 | A05 field is visible and required | A05 部門欄顯示且必填 |
| ISS-25 | A06 fields are visible and required | A06 兩欄顯示且必填 |
| ISS-26 | A07 fields are visible and required | A07 兩欄顯示且必填 |
| ISS-27 | A08 fields are visible and required | A08 兩欄顯示且必填 |
| ISS-29 | A00 has no module-specific fields | A00 不顯示 A01～A08 的額外欄位 |

module 欄位以 `[formControlName]` 繫結，DOM 沒有 `formcontrolname` attribute，一律以標籤文字（`tExactRegex` 整段比對）定位

執行：`npm run test:case -- ISS-20 ISS-21 ISS-22 ISS-23 ISS-24 ISS-25 ISS-26 ISS-27 ISS-29`
