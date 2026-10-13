# issue-header（開立表頭）

> 流程：繳款單開立頁的 header 區域、載具區域、繳款對象／客戶代碼，以及表頭連動清空
> 合併自舊計畫：issue-header-by-region、issue-header-cascade-reset，與既有 fill-issue-header、header-required-and-company-fields、issue-scenario-matrix（對象／載具部分）

## 範圍與規格依據

- 規格：`.cursor/tasks/繳款單開立.md` §header 區域、§載具區域
- 程式：UI `payment-slip-head`（`isTwCompany`、載具 `*ngIf`）、`ar-payment-slip.component.ts`（預設對象 Employee、改公司清空明細）
- 變因：D1 地區／公司、D6 繳款對象（見 [TEST-MATRIX](./TEST-MATRIX.md)）
- 不在範圍：明細欄位（見 02）、Paid 對帳單（見 03）

## 共用前置

- 身分：申請人（`ERS_SWITCH_USER`，預設 Wiwi）；需可開 WHQ 與至少一間非 TW（WZS／WCD／WVN）
- 起始狀態：不需既有單據；多為純 UI 斷言，不必留單；若暫存則為 `ST-DRAFT`（可重用）
- 非 TW 切 Vendor 若客戶搜尋無資料 → `DATA_NOT_AVAILABLE`
- 可重用片段：`open-issue-page`、`fill-issue-header`、`assert-issue-spec-fields`；待增：`assert-carrier-region`、`assert-payee-type-locked`、`change-company-expect-clear`、`assert-subject-locked`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| ISS-01 | TW（WHQ）顯示載具區並鎖定繳款對象 | 開立 → 選 WHQ | 載具區可見；對象鎖定 Employee；捐贈／列印預設 N | 繳款單開立#載具區域 | `scripted` | `@ar @issue spec: TW carrier and target locked` | 既有腳本未驗捐贈／列印預設值，可補 |
| ISS-02 | 非 TW 隱藏載具區、繳款對象可改 | 開立 → 選 WZS／WCD | 載具隱藏；對象可改為 Vendor | 繳款單開立#載具區域 | `scripted` | `@ar @issue spec: non-TW hides carrier`<br>`@ar @issue scenario: TW vs non-TW carrier and target` | 僅有 TW 公司時 skip |
| ISS-03 | 非 TW 切 Vendor 後客戶代碼應啟用並可搜尋 | 非 TW 選帶 customer_code 事項（Employee 鎖定）→ 切 Vendor → 以客戶主檔第一筆代碼搜尋 | Vendor 後客戶代碼啟用且清空；搜尋結果皆含關鍵字 | 繳款單開立#header 區域 | `scripted` | `[ISS-03] non-TW vendor customer code is searchable` | KG-03 2026-10-13 已修，轉正向；改由 `/options` 挑非 TW 帶客戶代碼事項（原取第一間非 TW 公司常無繳款類別而誤判），腳本移至 `issue-header-approved.spec.ts` |
| ISS-04 | Employee 且事項有客戶代碼時自動帶入並停用 | 選有 customer_code 的事項 | 客戶代碼帶入、不可維護 | 繳款單開立#header 區域 | `scripted` | `[ISS-04] employee customer code is populated and locked` | |
| ISS-05 | TW 手機條碼有星號但未真正必填 | WHQ 清空條碼 → 填明細 → 暫存 | 規格為必填；空白暫存應被阻擋 | 繳款單開立#載具區域 | `known-gap` | `[ISS-05] TW mobile barcode blocks draft save` | KG-04；以 `test.fail()` 標註 |
| ISS-06 | 表頭必填標示齊全，空表暫存失敗 | 開立 → 不填直接暫存 | 公司／方式／類別／事項／對象有必填標；錯誤 toast | 繳款單開立#header 區域 | `scripted` | `@ar @issue spec: header required marks and empty save fails` | |
| ISS-07 | 開立頁可填完表頭（煙霧） | 申請人開立 → 填表頭 | 可進入開立；各下拉都有值，畫面依公司別呈現 | 繳款單開立#權限說明<br>繳款單開立#資料呈現<br>繳款單開立#header 區域 | `scripted` | `@ar @issue issue page can fill header` | SMOKE |
| ISS-08 | Employee 客戶欄不可維護，Vendor 可選 | 非 TW 選 Employee／Vendor | Employee 鎖定；Vendor 可選；無 Vendor 事項 skip | 繳款單開立#header 區域 | `scripted` | `@ar @issue scenario: Employee and Vendor customer field` | 與 ISS-03 重疊部分待審核時合併 |
| ISS-10 | 改公司清空明細與類別／事項／客戶 | 填表頭 + 一筆明細 → 改公司 | 明細清空；類別／事項／客戶清空 | 繳款單開立#header 區域 | `known-gap` | `[ISS-10] changing company clears dependent header and details` | KG-16；2026-10-13 程式改為「重設為 Employee」，使用者決議以規格（清空）為準，維持 expected-fail |
| ISS-11 | 改類別清空事項與客戶 | 選類別事項後改類別 | 事項／客戶清空 | 繳款單開立#header 區域 | `known-gap` | `[ISS-11] changing payee type clears payment item and customer` | KG-17；切 Vendor 後 payment_subject 未清空 |
| ISS-12 | 已有明細時事項下拉鎖定 | 有明細 → 開事項下拉 | 事項 disabled | 繳款單開立#header 區域 | `scripted` | `[ISS-12] payment item is locked after adding a detail` | |
| ISS-13 | 選有 SOP 的事項顯示 SOP 連結 | 選 sop_path 非空的事項 | 顯示可開啟的連結；無此事項 skip | 繳款單開立#繳款事項 | `scripted` | `[ISS-13] payment item with SOP displays a link` | |
| ISS-14 | 選無 module 的事項預設 A01 欄位 | 選無 module 事項 | 出現 A01 欄且必填；無此事項 skip | 繳款單開立#明細模組 | `scripted` | `[ISS-14] payment item without module defaults to A01 fields` | 2026-10-12 通過；SQL 10 新增 `AGENT-TEST ISS14 no module`（API／上傳皆要求 module，app 無法建立）；原定位用 formcontrolname attribute 抓不到，改標籤文字 |
| ISS-15 | 非 TW 從 Vendor 切回 Employee 重套事項客戶代碼 | 選帶 customer_code 事項 → Vendor → Employee | 客戶代碼回填事項代碼並鎖定 | 繳款單開立#header 區域 | `scripted` | `[ISS-15] switching back to Employee re-applies item customer code` | 2026-10-13 新增（21e380102 繳款對象 ngModelChange）；使用者授權 auto approved |
| ISS-16 | 已有明細時繳款類別／事項／狀態鎖定，刪光明細後解鎖 | 選事項 → 新增明細 → 刪除明細 | 有明細：三欄 disabled；無明細：恢復可選 | 繳款單開立#header 區域 | `scripted` | `[ISS-16] details lock payment type and status until removed` | 2026-10-13 新增（0d7fd88e6 `hasDetails`）；使用者授權 auto approved |
| ISS-17 | 改公司清空繳款方式 | 選事項（含方式）→ 改公司 | 繳款方式／類別／事項清空 | 繳款單開立#header 區域 | `scripted` | `[ISS-17] changing company clears payment method` | 2026-10-13 新增（0d7fd88e6）；與 ISS-10 分開，避免 KG-16 expected-fail 遮蔽；使用者授權 auto approved |
| ISS-18 | Employee 且事項無客戶代碼時可自選客戶 | 選 customer_code 空白事項 | 對象 Employee；客戶代碼啟用且空白 | 繳款單開立#header 區域 | `scripted` | `[ISS-18] employee item without customer code allows picking a customer` | 2026-10-13 新增；使用者授權 auto approved |
| ISS-19 | TW 捐贈發票 Y 帶入愛心碼、N 清空 | WHQ 選有愛心碼的手機條碼 → 捐贈 N → Y | N：愛心碼空白；Y：帶入該條碼愛心碼 | 繳款單開立#載具區域 | `scripted` | `[ISS-19] TW donate invoice syncs charity code` | 2026-10-13 新增（`syncCharityId`）；申請人條碼皆無愛心碼則 skip；使用者授權 auto approved |
## 待確認

- KG-03 已修（ISS-03 轉正向）；ISS-08 與 ISS-03 是否合併仍待決
- KG-16／KG-17：改公司重設 Employee（規格為清空）、切 Vendor 未清空事項；以 ISS-10／11 expected-fail 記錄
- 改「繳款方式」是否也應清空明細（目前不清空，規格未說明）
