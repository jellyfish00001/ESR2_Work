# carry-view-edit（入賬明細顯示、編輯與重產）

> 流程：開立頁（簽核模式）的入賬區塊——誰看得到、能編輯什麼、重產入賬
> 合併自舊計畫：carry-visibility-by-role-stage、carry-edit-dialog、carry-regenerate

## 範圍與規格依據

- 規格：`.cursor/tasks/入賬明細轉換邏輯.md`、`待簽核表單-繳款單檢視.md`；`.cursor/guides/flow-cashcarry-sign.md`
- 程式：`ArCashCarryDomainService.ResolveAccessAsync`／`ResolveCarryAccess`；UI `ar-payment-carry-detail`；`ERSConsts` 編輯白名單長度；`update-detail`、regenerate API
- 變因：D5、D7、D8；字數表（TEST-MATRIX §2）

## 共用前置

- 起始狀態：Paid 單進 Finance1（`approve-to-finance1`）→ `ST-S2-F1`；入賬已產 → `ST-CARRY-UNPOSTED`
- 身分：入賬需「**管理角色且為 Finance1 待簽人**」；申請人 Admin 對照
- **先修腳本問題才能開發**：`query-carry-detail` 須讀 `data.heads`（KG-15）
- Posted 狀態需 SQL seed 或等 #23（先 blocked）
- **勿**在 lineText／asinmnt 等欄位寫 `[PW …]`（可能拋 SAP）
- 可重用片段：`carry-actions`（update-detail、regenerate）、`query-carry-detail`、`switch-user`；待增：`assert-carry-panel-flags`、`open-carry-edit-dialog`、`assert-history-update`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| CRY-01 | 進 Finance1 之前不顯示入賬區塊 | 查尚未到 F1 的單 | 區塊不顯示 | 待簽核表單-繳款單檢視#header 區域<br>待簽核表單-繳款單檢視#載具區域<br>待簽核表單-繳款單檢視#detail區域<br>待簽核表單-繳款單檢視#入賬明細 區域 | `scripted` | | 2026-10-13 Paid 送出須綁對帳單：綁 `AGENT-TEST-QR-20261013-CRY01-001`，測後申請人取消解綁可重用 |
| CRY-02 | 非待簽人（即使申請人是 Admin）看不到 | 申請人 Admin 開單 | canView=false | 待簽核表單-繳款單檢視#權限說明<br>待簽核表單-繳款單檢視#資料呈現 | `scripted` | | |
| CRY-03 | 待簽人但無管理角色看不到 | 一般 F1 待簽人開單 | canView=false | 待簽核表單-繳款單檢視#權限說明<br>待簽核表單-繳款單檢視#入賬明細 區域 | `scripted` | | KG-13 錯誤文案「或」vs 程式「且」 |
| CRY-04 | F1 待簽 + 管理角色可編輯、重產 | 管理角色 F1 待簽人開單 | 編輯／重產鈕可見 | 待簽核表單-繳款單檢視#入賬明細 區域 | `scripted` | | |
| CRY-05 | F1 同意後入賬區塊唯讀 | F1 同意後再開單 | 無編輯／重產 | 待簽核表單-繳款單檢視#簽核紀錄 &簽核流程<br>待簽核表單-繳款單檢視#入賬明細 區域 | `scripted` | | |
| CRY-06 | Posted 隱藏編輯 | Posted 單 | 無編輯 | 入賬明細轉換邏輯 | `blocked` | | #23／需 seed |
| CRY-07 | 入賬資料尚未產生的空狀態文案 | 開無入賬資料的 F1 單 | 「入賬資料尚未產生」 | 待簽核表單-繳款單檢視#入賬 | `scripted` | | |
| CRY-08 | AR04 簽核詳情依條件顯示分攤明細 | AR04 且 ar_payment_project 有資料 → 唯讀詳情 | 行數大於 1 時呈現分攤明細區與 project 欄位 | 待簽核表單-繳款單檢視#分攤明細 區域 | `approved` | | 需 DEV AGENT-TEST AR04 fixture |
| CRY-10 | 編輯彈窗七欄字數上限 | 開編輯彈窗輸入超長 | 各欄 maxlength 對齊白名單 | 入賬明細轉換邏輯#可編輯欄位 | `scripted` | | |
| CRY-11 | 儲存時前後空白去除 | 輸入含空白 → 存 | trim | 入賬明細轉換邏輯#可編輯欄位 | `scripted` | | |
| CRY-12 | 無異動儲存顯示無異動提示 | 不改直接存 | 無異動提示 | 入賬明細轉換邏輯#可編輯欄位 | `scripted` | | |
| CRY-13 | 取消編輯不儲存 | 改值 → 取消 → 重開 | 為舊值 | 入賬明細轉換邏輯#可編輯欄位 | `scripted` | | |
| CRY-14 | 會科 42180000 缺代碼標紅但不擋存 | 編輯該列 | 紅框、可存 | 入賬明細轉換邏輯 | `scripted` | | 無此會科列 skip |
| CRY-15 | 編輯寫入 history_update | 儲存 | 格式含 user／欄位；≤200 | 入賬明細轉換邏輯 | `scripted` | | |
| CRY-16 | 僅白名單欄位可更新 | 編輯 50 行 lineText + acctCode | lineText 改、acctCode 與 Id 不變、history 含 linetext | 入賬明細轉換邏輯#可編輯欄位 | `scripted` | `@ar @partial @carry negative: update-detail whitelist only` | 需修正：改用 F1 待簽人 + 管理角色（KG-15）；2026-10-12 gate 以 `ERS_CARRY_RNO=202610120000411`（F1 待簽、Unposted）pass，history 記 linetext |
| CRY-20 | 重產顯示確認框 | 點重產 | popconfirm 文案 | 入賬明細轉換邏輯 | `scripted` | | |
| CRY-21 | 重產刪除並重建 Unposted | 重產 | Id 可變；借貸仍平衡 | 入賬明細轉換邏輯 | `scripted` | | |
| CRY-22 | AR01 重產回「不需入賬」 | AR01 結案單重產 | NoNeedPost | 入賬明細轉換邏輯 | `scripted` | `@ar @partial @carry negative: AR01 closes without carry` | 需修正：權限檢查在錯誤訊息之前，改 F1 + 管理角色 |
| CRY-23 | Posted 的單重產／編輯被拒 | 對 Posted 單重產、編輯 | 皆被拒、訊息含 rno、carryNo 與 lineText 不變 | 入賬明細轉換邏輯 | `scripted` | `@ar @partial @carry negative: posted carry is locked` | 需 SQL seed（依 BUILD-PLAN 7.1，不需 cleanup）；需修正（KG-15）；2026-10-12 gate 以 SQL 13（411 carry 暫改 Posted）＋`ERS_CARRY_POSTED_RNO=202610120000411` pass，已還原 |
| CRY-24 | 無對帳單交易時間的單重產被拒 | 申請人對無 stmt_id 單重產 | 「第 1 行查無對帳單交易時間」含 rno；carryNo 不變 | 入賬明細轉換邏輯 | `scripted` | `@ar @partial @carry negative: no txn_time keeps existing carry` | 需 SQL seed（依 BUILD-PLAN 7.1，不需 cleanup）；2026-10-12 gate 以 SQL 12（411 第 1 行暫清 stmt_id）＋`ERS_CARRY_NO_STMT_RNO=202610120000411` pass，已還原 |

## 待確認

- 錯誤訊息「或」vs 程式「且」（KG-13）：斷言以程式為準，是否通知開發修文案
