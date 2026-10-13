# 開立表頭核准案例

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `issue-header-approved.spec.ts` | 開立表頭核准案例 | ISS-04、ISS-10～14 的表頭連動與事項呈現 |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| ISS-04 | employee customer code is populated and locked | 使用有客戶代碼事項；Employee 自動帶入代碼且欄位停用 |
| ISS-10 | changing company clears dependent header and details | KG-16；改公司後明細、類別、事項、客戶皆應清空 |
| ISS-11 | changing payee type clears payment item and customer | KG-17；使用非 TW 且有客戶代碼事項；切 Vendor 後事項與客戶清空 |
| ISS-12 | payment item is locked after adding a detail | 新增明細後確認事項下拉停用 |
| ISS-13 | payment item with SOP displays a link | 選有 SOP 路徑事項後確認連結顯示 |
| ISS-14 | payment item without module defaults to A01 fields | 選 module 空白事項後確認 A01 三欄顯示且必填 |

執行：`npm run test:case -- ISS-04 ISS-10 ISS-11 ISS-12 ISS-13 ISS-14`

## 已知缺口

- KG-16：改公司後 category 仍保留 Employee；ISS-10 以 `test.fail()` 保留規格斷言
- KG-17：切 Vendor 後 payment_subject 未清空；ISS-11 以 `test.fail()` 保留規格斷言
- ISS-14：現有 application options 未提供 module 空白事項；補足 DEV 主檔後重跑