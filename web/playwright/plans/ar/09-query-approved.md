# query-approved（已簽核表單查詢與列表導頁）

> 流程：已簽核列表的可見性、篩選，以及各列表（已申請／待簽核／已簽核／入賬報表）點擊單號導到開立頁
> 合併自舊計畫：approved-visibility-by-state，與既有 approved-approver-and-reset、approved-list-and-qr（列表部分）、list-detail-navigation、approved-query-and-detail（舊半套）

## 範圍與規格依據

- 規格：`.cursor/tasks/已簽核表單查詢.md`
- 程式：Approved Domain（非 pending／future 且 `approveremplid` 含查詢人）
- 變因：D7；消費已簽過的單

## 共用前置

- 起始狀態：claim 曾同意／駁回／返回／邀簽的 rno；AR01 system 結案可能不掛使用者
- 單據紀錄：只讀消費，不改狀態
- 可重用片段：`approved-approver-and-reset`、`list-to-issue`；待增：`assert-approved-status-label`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| QRY-20 | 簽過（含駁回、返回）的人查得到該單 | 簽核人查已簽核 | 列表有單 | 已簽核表單查詢#2.1 篩選欄位<br>已簽核表單查詢#2.3 篩選規則 | `scripted` | `[QRY-20] signers who approved rejected or returned see the slip; non-signers do not` | 同意／駁回／返回三種簽核各 seed 一張；未簽過的申請人以 flows 為 oracle 斷言不可見 |
| QRY-21 | 邀簽（before）紀錄顯示在已簽核 | 邀簽 before 後查 | 顯示 invited | 已簽核表單查詢#四、資料表顯示規則<br>已簽核表單查詢#4.2 單據狀態集合 | `scripted` | `[QRY-21] before invitation is listed for the inviter with the current invite step` | 依賴 APV-22；實作顯示「目前步驟（InviteBefore）＋審核中」而非 invited（規格 4.2 不使用 Invited），見待確認 |
| QRY-22 | 狀態標籤對應 | 查多狀態單 | 標籤或原文 | 已簽核表單查詢#4.1 欄位定義（共 13 欄）<br>已簽核表單查詢#4.2 單據狀態集合<br>已簽核表單查詢#4.3 繳款狀態規則 | `scripted` | `[QRY-22] status and payment status tags follow the localized label mapping` | returned 不在規格 4.2 集合，畫面顯示原文 `returned`，見待確認 |
| QRY-23 | 一般人簽核人欄位鎖定，管理者可改；重設還原 | 一般人／管理者各查 | 一般人鎖定；管理可改 | 已簽核表單查詢#二、操作-查詢<br>已簽核表單查詢#2.1 篩選欄位<br>已簽核表單查詢#2.2 角色權限（簽核人欄位） | `scripted` | `@ar @query filters: approved approver and reset` | |
| QRY-24 | 單號優先 | 輸入 rno | 單號優先；公司權限略過需確認 | 已簽核表單查詢#2.3 篩選規則 | `draft` | | KG-11；審核保留：KG-11 公司權限是否略過待產品確認 |
| QRY-25 | 下載 | 點下載 | 觸發下載 | 已簽核表單查詢#三、操作-下載 | `scripted` | `[QRY-25] approved download produces a named nonempty xlsx workbook` | 檔名 `ArPaymentApproved_yyyy-MM-dd.xlsx`，驗 ZIP 簽章 |
| QRY-26 | 開詳情同分頁導頁 | 點單號 | navigate 無 preUrl | 已簽核表單查詢#4.1 欄位定義（共 13 欄） | `scripted` | `[QRY-26] clicking an RNO navigates in the same tab without preUrl` | `?data=` 內 rno 為明文（`CryptoService.encrypt` 直接回傳原值），見待確認 |
| QRY-27 | 連續同意至核准後，已簽核列表有該單且開立頁唯讀 | 同意至 approved → 查已簽核 → 開立頁 | 列表有列；暫存鈕隱藏；開立頁顯示 VA／QR | 已簽核表單查詢#一、介面呈現<br>已簽核表單查詢#四、資料表顯示規則<br>已簽核表單查詢#六、操作欄規則 | `scripted` | `@ar @scenario after approve approved query read-only`<br>`@ar @partial approved query and detail`<br>`@ar @partial approved issue page shows VA or QR` | 新增兩支半套查詢／詳情案例；VA/QR 案例資料不足時明確 skip；2026-10-13 情境加斷言唯讀表頭狀態顯示簽核中／已核准文字 |
| QRY-28 | 已簽核列表排序欄位切換升降序 | 點擊欄位標題兩次 | 新欄升序、重點降序；預設簽核時間降序 | 已簽核表單查詢#五、排序規則<br>已簽核表單查詢#5.1 可排序欄位<br>已簽核表單查詢#5.2 排序行為 | `scripted` | `[QRY-28] approved defaults to apply date descending and sortable columns toggle actual order` | 規格與實作預設為「申請日期」降序，腳本依規格；計畫原文「簽核時間」見待確認 |
| QRY-33 | 繳款對象顯示文字與重置清排序箭頭 | 駁回單 → 簽核人查單號 → 下載 → 點欄位排序 → 重置 | 表格與 Excel 繳款對象為「員工」翻譯；重置後回申請日期降序且箭頭清除 | 已簽核表單查詢#4.1 欄位定義（共 13 欄）<br>已簽核表單查詢#五、排序規則 | `scripted` | `[QRY-33] approved shows payee label in table and excel and reset clears sort arrows` | 2026-10-13 2abc94638 新行為；使用者授權 auto approved |
| QRY-40 | 已申請／待簽核／已簽核列表點單號導到開立頁 | 各列表依單號查 → 點進 | 進入對應開立頁 | 已申請表單查詢#列表 | `scripted` | `@ar @scenario list detail nav: submitted detail`<br>`@ar @scenario list detail nav: pending detail`<br>`@ar @scenario list detail nav: approved detail` | 資料驅動；無單 skip |
| QRY-41 | 入賬報表點單號導頁 | 報表依單號查 → 點進 | 進入開立頁 | 入賬清單明細報表#列表 | `scripted` | `@ar @scenario list detail nav: carry report` | |

## 待確認

- 舊期 count 紀錄是否仍出現在列表
- 舊半套 `approved query and detail` 是否已被 QRY-27 取代，可刪
- QRY-21：計畫預期「顯示 invited」，實作與規格 4.2 皆顯示「目前步驟＋審核中」；計畫預期是否改為後者（2026-10-12 Agent）
- QRY-22：`returned` 單在已簽核頁顯示英文原文；是否補 i18n 標籤或視為駁回（2026-10-12 Agent）
- QRY-26：`?data=` 的 rno 未加密（共用 `CryptoService.encrypt` 回傳明文），規格「加密 rno」是否仍要求（2026-10-12 Agent）
- QRY-28：計畫寫「預設簽核時間降序」，規格 5.2 與實作為申請日期降序；以規格為準（2026-10-12 Agent）
