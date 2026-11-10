# master-data（主檔維護）

> 流程：繳款事項、繳款會科、手機條碼、客戶代碼四個主檔頁面
> 合併自舊計畫：既有 master-smoke、master-light-crud、customer-block-filter（無舊計畫 md）

## 範圍與規格依據

- 規格：`.cursor/tasks/繳款事項維護.md`、`繳款會科維護.md`、`手機條碼主檔.md`、`客戶代碼主檔.md`、`客戶主碼kafka資料抓取.md`
- 原則：既有資料列只做「查 → 開編輯看必填與長度 → 取消不存」；需要新增／修改／刪除的案例（MST-10、11、14、16 等）一律對**本輪建立的 `AGENT-TEST` 列**操作，不動既有業務資料列，測後保留
- 不在範圍：手機條碼拋送 SAP、通知類 Job（見 16）
- 不在範圍：`.cursor/tasks/舊系統整併.md#需求目的（規格前言）` — 專案背景，不是可觀察的繳款流程驗收
- 不在範圍：`.cursor/tasks/舊系統整併.md#Menu要分成請款作業跟繳款作業兩個大區塊，並且將共用的部分抽出` — 跨模組導覽配置；本計畫只驗收 AR 頁面與既有權限，不重測全站菜單
- 不在範圍：`.cursor/tasks/舊系統整併.md#聯絡窗口 新增 模組欄位` — 共用聯絡窗口／help_manual 平台欄位，非繳款頁流程

## 共用前置

- 身分：具主檔維護權限者；沒有就依 BUILD-PLAN 7.1 查 DB 找有權限的帳號後 `switch-user`，查不到才補角色設定；補不出來才 skip
- 單據紀錄：不產生單據
- 可重用片段：`open-master`、`master-light-crud`、`customer-code-columns`、`customer-server-search`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| MST-01 | 四個主檔頁面可開啟並查詢（煙霧） | 切換用戶 → 開頁 → 查詢 | 各頁可查 | 繳款事項維護#資料呈現<br>手機條碼主檔#資料呈現<br>客戶代碼主檔#介面呈現 | `scripted` | `@ar @master master smoke:` | 資料驅動 4 個 test；SMOKE |
| MST-02 | 四個主檔輕量 CRUD：查一筆、看編輯必填／長度、取消不存 | 查一筆 → 開編輯 → 取消 | 必填與長度對齊；取消不變更 | 繳款事項維護#操作-編輯<br>繳款會科維護 | `scripted` | `@ar @master master light CRUD:` | 資料驅動 4 個 test |
| MST-03 | 客戶代碼主檔依公司篩選並顯示欄位 | 開客戶代碼主檔 → 篩選公司 | 欄位與公司過濾正確 | 客戶代碼主檔#介面呈現<br>客戶代碼主檔#操作-查詢 | `scripted` | `@ar @master @customer customer code master: company filter and columns` | |
| MST-04 | 開立頁客戶代碼可伺服器端關鍵字搜尋 | 開立頁 → 客戶代碼輸入關鍵字 | 下拉依關鍵字回傳；凍結客戶不出現 | 客戶代碼主檔#操作-查詢<br>繳款單開立#header 區域 | `scripted` | `@ar @issue @customer issue customer code: server search by keyword` | 凍結客戶斷言待確認 |
| MST-10 | 繳款事項新增／修改欄位檢核 | 欄位缺漏／長度邊界／tax_rate → 儲存或取消 | 必填、長度、TW 發票；**tax_gl 有值時 tax_rate 必填且 0～1；TW 新增自動 0.05 且唯讀、編輯從 DB 帶出仍唯讀、存檔強制 0.05；新增切換非 TW 公司別稅率清空可輸入、切回 TW 再帶 0.05；稅率標籤 tooltip 說明 0～1 小數；輸入 >1 或 <0 即顯示錯誤原因**；取消不寫入 | 繳款事項維護#新增按鈕<br>繳款事項維護#操作-編輯 | `scripted` | `[MST-10] payment item add and edit` | 2026-11-03 UI TW 稅率唯讀；2026-11-10 切換公司別清空稅率與錯誤提示；DEV fixture 僅用 AGENT-TEST |
| MST-11 | 繳款會科新增／修改欄位檢核 | 新增或修改欄位 → 取消／驗證 | 必填欄位與代碼長度對齊規格 | 繳款會科維護 | `scripted` | | 使用 DEV AGENT-TEST 會科；發現：UI 會科代碼無 maxlength（測試以 known-gap 註記），超過 50 字 API 走 DB 例外回失敗、訊息不友善（待確認是否補檢核） |
| MST-12 | 本人手機條碼呈現與單筆儲存 | 查詢本人 → 修改／新增欄位 → 儲存 | 只維護登入者本人；格式、捐贈／列印預設與儲存訊息符合規格 | 手機條碼主檔#權限說明<br>手機條碼主檔#資料呈現<br>手機條碼主檔#儲存按鈕 | `scripted` | | 僅操作測試帳號本人資料；發現並已修正：單筆儲存可繞過格式檢核（後端補檢核） |
| MST-13 | AR_Barcode 大量上傳全列檢核 | 下載模板 → 以 valid/invalid rows 上傳 | 全部錯誤彙整；任一列錯誤時整批不寫入 | 手機條碼主檔#大量上傳 | `scripted` | | 用 DEV AGENT-TEST 帳號／條碼，測後保留；觀察：還原條碼資料會重設 reported_flag（待確認是否預期） |
| MST-14 | 繳款事項 Excel 上傳依主鍵新增或更新 | 上傳全新與既有主鍵列 | 全列驗證；有錯整批不寫；成功依 company/type/subject upsert | 繳款事項維護#大量上傳按鈕 | `scripted` | | 使用 DEV AGENT-TEST 事項，不改主檔既有列 |
| MST-15 | 繳款事項下載使用指定檔名與目前查詢條件 | 設查詢條件 → 下載 | 檔名 `PaymentItem.xlsx`；內容符合條件 | 繳款事項維護#下載按鈕 | `scripted` | | 規格原文寫 `PaymentItem.xslx`（拼字錯），以 `.xlsx` 為準 |
| MST-16 | 繳款事項軟刪除前確認 | 選 DEV AGENT-TEST 事項 → 刪除 → 取消／確認 | 取消不變；確認後只將目標列標記 deleted | 繳款事項維護#操作-刪除 | `scripted` | | 僅刪除本輪建立的 AGENT-TEST 列 |
| MST-17 | AR 角色範圍與繳款公司權限 | 以不同 module 角色查詢可維護公司／功能 | Admin 與 AR roles 選項受 module/company 權限限制 | 舊系統整併.md#公司權限管理 新增繳款所需權限<br>舊系統整併.md#角色權限管理 新增繳款所需權限 | `draft` | | 不測全站請款權限；審核保留：預期過於籠統，需列出要驗的角色與公司組合 |
| MST-18 | 客戶代碼主檔下載符合查詢條件的全部資料 | 設客戶／公司條件 → 下載 | Excel 欄位與查詢條件一致，涵蓋所有頁資料 | 客戶代碼主檔#操作-下載 | `scripted` | | DEV 資料保留 |

## 待確認

- （已決議 2026-10-08）DEV 允許對 `AGENT-TEST` 列實際新增／修改／刪除，資料保留
