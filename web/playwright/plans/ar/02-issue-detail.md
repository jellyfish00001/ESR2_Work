# issue-detail（開立明細）

> 流程：明細新增與必填、模組欄位、字數上限、金額幣別、中山收據
> 合併自舊計畫：issue-detail-module-fields、issue-field-length-limits、issue-detail-amount-currency、issue-receipt-wzs-wtzs，與既有 detail-required、comment-length、issue-scenario-matrix（模組抽樣）

## 範圍與規格依據

- 規格：`.cursor/tasks/繳款單開立.md` §detail 區域（模組欄位、備註、金額）；`DB Table 規格文件.md`（欄位長度）
- 程式：`payment-slip-body`（`requiredByModule`、footer A03 公告）、`ar-payment.ts` 匯率與 LC、`format.service` 捨入
- 變因：D1、D2、D4 模組、字數表（見 [TEST-MATRIX](./TEST-MATRIX.md) §1、§2）
- 不在範圍：Paid 對帳單（見 03）、表頭（見 01）

## 共用前置

- 身分：申請人；公司用法見 TEST-MATRIX（WHQ 僅 A08，A01～A07／A09 用 WZS／WCD 等）
- 起始狀態：不需既有單據；多為彈窗內斷言，可不暫存；若暫存為 `ST-DRAFT`，備註可帶 `[PW 編號 runId]`
- 無對應模組事項 → `DATA_NOT_AVAILABLE`；匯率案例需匯率主檔有外幣 → 本位幣
- 測資查詢：`SELECT company, payment_subject, payment_subject_module FROM ar_sys_payment_item WHERE isdeleted=false AND isenable='Y' AND payment_subject_module=:module LIMIT 5`
- 可重用片段：`add-detail-line`、`assert-detail-required-fails`、`assert-subject-max-length`、`assert-comment-max-length`；待增：`assert-module-fields(module)`（資料驅動）、`fill-overflow-and-assert(field, max)`、`assert-amount-lc`、`assert-untaxed`、`select-payment-method-qr`、`assert-receipt-checkbox-visible`、`toggle-receipt-with-confirm`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| ISS-20 | A01 模組三欄必填 | 選 A01 事項 → 新增明細 | 三欄顯示且必填 | 繳款單開立#明細模組 | `scripted` | `A01 fields are visible and required` | 2026-10-12 通過；原 KG-18 為腳本誤判（見待確認） |
| ISS-21 | A02 社保兩欄必填 | 同上 | 辦理人／部門顯示且必填 | 繳款單開立#明細模組 | `scripted` | `A02 fields are visible and required` | 2026-10-12 通過；原 KG-18 撤銷 |
| ISS-22 | A03 廠商必填且顯示公告 | 同上 | 廠商名稱顯示且必填；footer 公告可見 | 繳款單開立#明細模組 | `scripted` | `A03 vendor field is visible and required` | 2026-10-12 通過（廠商欄）；footer 公告未斷言；原 KG-18 撤銷 |
| ISS-23 | A04 理賠兩欄必填 | 同上 | 理賠人／部門顯示且必填 | 繳款單開立#明細模組 | `scripted` | `A04 fields are visible and required` | 2026-10-12 通過；原 KG-18 撤銷 |
| ISS-24 | A05 培訓部門必填 | 同上 | 部門顯示且必填 | 繳款單開立#明細模組 | `scripted` | `A05 field is visible and required` | 2026-10-12 通過；原 KG-18 撤銷 |
| ISS-25 | A06 料號／報廢單號必填 | 同上 | 兩欄顯示且必填 | 繳款單開立#明細模組 | `scripted` | `A06 fields are visible and required` | 2026-10-12 通過；原 KG-18 撤銷 |
| ISS-26 | A07 政府單位／補助事項必填 | 同上 | 兩欄顯示且必填 | 繳款單開立#明細模組 | `scripted` | `A07 fields are visible and required` | 2026-10-12 通過；原 KG-18 撤銷 |
| ISS-27 | A08 訂單／產品名稱必填（僅 WHQ） | WHQ 選 A08 | 兩欄顯示且必填 | 繳款單開立#明細模組 | `scripted` | `A08 fields are visible and required` | 2026-10-12 通過；原 KG-18 撤銷 |
| ISS-28 | A09 薪資年月必填 | 選 A09 → 不填確認 | 錯誤提示、明細視窗不關閉 | 繳款單開立#明細模組 | `scripted` | `[ISS-28] A09 payroll month is required` | KG-01 2026-10-13 已修，移除 `test.fail()` 轉正向 |
| ISS-29 | A00 無額外欄位 | 選 A00 | 無 A01～A09 欄位 | 繳款單開立#明細模組 | `scripted` | `[ISS-29] @ar @issue A00 has no module-specific fields` | |
| ISS-30 | 事項（主旨）上限 100 | 輸入超過 100 字 | 被截或無法送出 | 繳款單開立#header 區域 | `draft` | | 既有 step `assert-subject-max-length` 已在 ISS-80／ISS-81 流程內執行，審核時決定是否拆成獨立案例；審核保留：已在 ISS-80／81 流程內執行，需決定是否拆成獨立案例 |
| ISS-31 | 明細備註上限 500 | 輸入 501 字 | maxlength=500，501 不可輸入 | 繳款單開立#detail 區域 | `scripted` | `@ar @issue validation: comment max length` | |
| ISS-32 | A01 預支事項（Entity 200）超長 | 輸入 201 字至 advance_item | UI 限制最多 200 字 | DB Table 規格文件 | `scripted` | `[ISS-32] A01 advance item blocks over 200 characters` | KG-10 2026-10-13 已修（maxlength），轉正向 |
| ISS-33 | A08 產品名稱（Entity 200）超長 | WHQ 輸入 201 字至 product_name | UI 限制最多 200 字 | DB Table 規格文件 | `scripted` | `[ISS-33] A08 product name blocks over 200 characters` | KG-10 2026-10-13 已修（maxlength），轉正向 |
| ISS-34 | 簽核意見上限 500 | 簽核區輸入 501 字 | 對齊 500 | 簽核流程 | `draft` | | 與既有簽核意見檢核交叉引用，審核時決定是否併入 05；審核保留：簽核意見字數屬簽核區，需決定歸屬（併入 05 或維持）且與既有檢核重複 |
| ISS-35 | 新增明細時必填未填會失敗，補齊後成功 | 新增明細不填 → 確認 → 補填 | 先失敗後成功 | 繳款單開立#detail 區域 | `scripted` | `@ar @issue validation: detail required` | |
| ISS-40 | NTD 本位幣金額取整 | WHQ 外幣或整數金額 | LC 顯示取整 | 繳款單開立#detail 區域 | `scripted` | `[ISS-40] @ar @issue NTD amount rounds to integer` | |
| ISS-41 | RMB 金額兩位小數 | WZS | LC 兩位 | 繳款單開立#detail 區域 | `scripted` | `[ISS-41] @ar @issue RMB amount rounds to two decimals` | |
| ISS-42 | VND 金額取整（同 NTD） | WVN | 取整；無測資 skip | 繳款單開立#detail 區域 | `scripted` | `[ISS-42] @ar @issue VND amount rounds to integer` | |
| ISS-43 | TW 未稅 = round(LC / 1.05) | WHQ | 未稅正確 | 繳款單開立#detail 區域 | `scripted` | `[ISS-43] @ar @issue TW before-tax amount reverses VAT` | |
| ISS-44 | 非 TW 未稅為 0 | WZS | 顯示 0 | 繳款單開立#detail 區域 | `scripted` | `[ISS-44] @ar @issue non-TW before-tax amount is zero` | |
| ISS-45 | QR 方式明細必填 slip_code | 方式 = QR → 確認 | 無支付編碼確認失敗 | 繳款單開立#detail 區域 | `scripted` | `[ISS-45] @ar @issue QR detail requires slip code` | 僅 UI 檢核 |
| ISS-46 | 無匯率幣別 LC 等於金額 | 選無匯率外幣 | LC ≈ 金額（現況預設 1） | 繳款單開立#detail 區域 | `draft` | | 文件化現況，審核時決定要不要測；審核保留：「現況預設 1」預期未定，需產品確認匯率缺漏的正確行為 |
| ISS-60 | 收據勾選僅 WZS／WTZS 顯示 | WHQ 與 WZS 各開一次 | WHQ 無；WZS 有 | 繳款單開立#detail 區域 | `scripted` | `[ISS-60] @ar @issue receipt control is hidden for WHQ`<br>`[ISS-60] @ar @issue receipt control is available for WZS` | WZS/WTZS 不在登入者可選公司時缺測資 skip |
| ISS-61 | 取消勾選收據跳確認 | 勾選後取消勾選 | 出現確認框 | 繳款單開立#Detail 區域-新增 & 編輯 介面-建立收據資料 | `scripted` | `[ISS-61] @ar @issue removing receipt asks for confirmation` | |
| ISS-62 | 勾選收據後可預覽 | 勾選 | 預覽鈕可見可開 | 繳款單開立#Detail 區域-新增 & 編輯 介面-建立收據資料 | `scripted` | `[ISS-62] @ar @issue receipt preview opens in modal` | |
| ISS-63 | 帶收據暫存不因 PDF 失敗而擋 | 勾選 → 暫存 | 暫存成功 | 繳款單開立#detail 區域 | `draft` | | 難模擬失敗，可能改文件化；審核保留：難以模擬 PDF 失敗，且與 ISS-64 對 receipt 的預期互相矛盾 |
| ISS-64 | 符合條件的收據明細產生並保存收據資料 | WZS／WTZS 勾選開立收據 → 儲存 | 產生預覽並建立對應 receipt record；取消勾選確認後移除 | 繳款單開立#Detail 區域-新增 & 編輯 介面-建立收據資料 | `draft` | | 需 DEV 測試公司及可用 receipt generation；審核保留：預期「建立 receipt record」與待確認「本期不寫 ar_payment_receipt」矛盾，需先釐清規格 |
| ISS-65 | 單筆明細編輯後更新欄位 | 新增明細 → 點編輯 → 修改可編欄位 → 確認 | 指定明細更新；未選欄位不變 | 繳款單開立#Detail 區域-每筆資料操作-編輯按鈕 | `scripted` | `[ISS-65] @ar @issue editing a detail updates the selected row` | 未儲存主單，避免改正式主檔 |
| ISS-66 | 單筆／勾選明細刪除 | 新增兩筆 → 刪除其中一筆 | 僅指定明細移除；另一筆保留 | 繳款單開立#Detail 區域-每筆資料操作-刪除按鈕<br>繳款單開立#Detail 區域-刪除按鈕 | `scripted` | `[ISS-66] @ar @issue deleting one detail preserves the other row` | 只在未儲存表單操作 |

## 待確認

- 明細 `amount` 依本位幣捨入是否符合規格（ISS-40～42）
- 收據未寫 `ar_payment_receipt`（本期不做）是否要斷言「無列」
- UI maxlength 已於 2026-10-13 對齊 Entity（ISS-32／33 轉正向）
- KG-18（2026-10-12 撤銷）：module 欄位以 `[formControlName]` 屬性繫結，DOM 不產生 `formcontrolname` attribute，舊腳本以 attribute 定位才判定「未渲染」；改以標籤文字定位後 A01～A08 均顯示且必填，ISS-29 也改為有效斷言（原本恆為 0 筆）
