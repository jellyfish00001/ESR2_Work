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
| CRY-03 | F1 待簽人即使無管理角色也可檢視／操作 | 一般 F1 待簽人開單 | canView=true；可編輯或重產 | 待簽核表單-繳款單檢視#權限說明<br>待簽核表單-繳款單檢視#入賬明細 區域 | `scripted` | | 2026-11-02：F1 待簽不強制管理角色 |
| CRY-04 | F1 待簽 + 管理角色可編輯；有明細隱藏重產 | 管理角色 F1 待簽人開單 | 編輯可見；`canRegenerate=false`；無重產鈕 | 待簽核表單-繳款單檢視#入賬明細 區域 | `scripted` | | 2026-11-03：有明細不顯示重產 |
| CRY-05 | F1 同意後入賬區塊唯讀 | F1 同意後再開單 | 無編輯／重產 | 待簽核表單-繳款單檢視#簽核紀錄 &簽核流程<br>待簽核表單-繳款單檢視#入賬明細 區域 | `scripted` | | |
| CRY-06 | Posted 隱藏編輯 | Posted 單 | 無編輯 | 入賬明細轉換邏輯 | `blocked` | | #23／需 seed |
| CRY-07 | 入賬資料尚未產生的空狀態文案 | 開無入賬資料的 F1 單（補產仍失敗時） | 有表頭空表＋「入賬資料尚未產生」 | 待簽核表單-繳款單檢視#入賬 | `scripted` | | 2026-11-02：空狀態改空表；開啟會嘗試補產，成功則 skip |
| CRY-08 | AR04 簽核詳情依條件顯示分攤明細 | AR04 且 ar_payment_project 有資料 → 唯讀詳情 | 行數大於 1 時呈現分攤明細區；表頭含繳款明細序號／繳款部門／分攤金額／稅額／分攤金額(未稅)；繳款描述有 Seq | 待簽核表單-繳款單檢視#分攤明細 區域 | `scripted` | `[CRY-08] @ar @partial AR04 readonly detail shows allocation when projects > 1` | 2026-11-03：補分攤欄名＋Seq 斷言；預設 `ERS_AR_CRY08_RNO=R26102800780` |
| CRY-10 | 編輯彈窗字串欄字數上限 | 開編輯彈窗輸入超長 | 字串白名單 maxlength 對齊（含 postKey／acctCode／txtCode；不含 Order） | 入賬明細轉換邏輯#可編輯欄位 | `scripted` | | 2026-10-22 Finance 白名單擴充 |
| CRY-11 | 儲存時前後空白去除 | 輸入含空白 → 存 | trim | 入賬明細轉換邏輯#可編輯欄位 | `scripted` | | |
| CRY-12 | 無異動儲存顯示無異動提示 | 不改直接存 | 無異動提示 | 入賬明細轉換邏輯#可編輯欄位 | `scripted` | | |
| CRY-13 | 取消編輯不儲存 | 改值 → 取消 → 重開 | 為舊值 | 入賬明細轉換邏輯#可編輯欄位 | `scripted` | | |
| CRY-14 | 會科 42180000 缺代碼標紅但不擋存 | 編輯該列 | 紅框、可存 | 入賬明細轉換邏輯 | `scripted` | | 無此會科列 skip |
| CRY-15 | 編輯寫入 history_update | 儲存 | 格式含 user／欄位；≤200 | 入賬明細轉換邏輯 | `scripted` | | |
| CRY-16 | 僅白名單欄位可更新 | 編輯 50 行 lineText + orderNo／ref1 | lineText 改、orderNo／ref1 與 Id 不變、history 含 linetext | 入賬明細轉換邏輯#可編輯欄位 | `scripted` | `@ar @partial @carry negative: update-detail whitelist only` | 2026-10-22 acctCode 已入白名單，改測非白名單 orderNo／ref1 |
| CRY-20 | 刪光後重產顯示確認框 | 全刪明細 → 點重產 → 取消 | popconfirm 文案；取消不呼叫 regenerate | 入賬明細轉換邏輯 | `scripted` | | 2026-11-03：先刪光才顯示重產 |
| CRY-21 | 刪光後確認重產重建 Unposted | 全刪 → 確認重產 | 重建平衡；重產鈕再隱藏 | 入賬明細轉換邏輯 | `scripted` | | 2026-11-03 |
| CRY-25 | 允許刪除全部入賬明細 | F1 Unposted 全刪 | 成功；無 head；`canRegenerate=true`；畫面有重產鈕 | 入賬明細轉換邏輯 | `scripted` | `[CRY-25] @ar @carry clear all details succeeds and exposes regenerate` | 2026-11-03：移除 CannotClearAllDetails |
| CRY-22 | AR01 結案產生 NoNeedPost 入賬並可重產 | 已繳款對帳單 AR01 簽到結案後重產 | 有入賬主檔且 post_status＝NoNeedPost；重產成功後仍是 NoNeedPost | 入賬明細轉換邏輯<br>簽核流程#第二階段簽核 | `scripted` | `[CRY-22] @ar @partial @carry AR01 closes with NoNeedPost carry` | 對帳單用盡時 DATA_NOT_AVAILABLE，不可把沒有明細當成通過 |
| CRY-23 | Posted 的單重產／編輯被拒 | 對 Posted 單重產、編輯 | 皆被拒、訊息含 rno、carryNo 與 lineText 不變 | 入賬明細轉換邏輯 | `scripted` | `@ar @partial @carry negative: posted carry is locked` | 需 SQL seed（依 BUILD-PLAN 7.1，不需 cleanup）；需修正（KG-15）；2026-10-12 gate 以 SQL 13（411 carry 暫改 Posted）＋`ERS_CARRY_POSTED_RNO=202610120000411` pass，已還原 |
| CRY-24 | 無對帳單交易時間的單重產被拒 | 申請人對無 stmt_id 單重產 | 「第 1 行查無對帳單交易時間」含 rno；carryNo 不變 | 入賬明細轉換邏輯 | `scripted` | `@ar @partial @carry negative: no txn_time keeps existing carry` | 需 SQL seed（依 BUILD-PLAN 7.1，不需 cleanup）；2026-10-12 gate 以 SQL 12（411 第 1 行暫清 stmt_id）＋`ERS_CARRY_NO_STMT_RNO=202610120000411` pass，已還原 |
| CRY-84 | 入賬複製／刪除 API | F1 Unposted：複製貸方不平應擋；搬移金額後可存；刪複本還原 | 失敗不落庫；成功後筆數＋1／刪後還原 | 入賬明細轉換邏輯#可編輯欄位 | `scripted` | `[CRY-84] @ar @carry @scenario copy delete carry lines via API` | 2026-11-02 增量 Inserts／Deletes；2026-11-10 由重複的 CRY-30 改號 |
| CRY-85 | 42180000 產製帶入 custercode | 重產後 42180000 列 | CusterCode＝view.customerCode | 入賬明細轉換邏輯#custercode | `scripted` | `[CRY-85] @ar @carry @scenario acct 42180000 auto fills custercode` | 無 42180000 列則 skip；2026-11-10 由重複的 CRY-31 改號 |

## 待確認

- 錯誤訊息「或」vs 程式「且」（KG-13）：斷言以程式為準，是否通知開發修文案
