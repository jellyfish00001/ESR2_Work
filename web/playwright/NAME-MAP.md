# Playwright 名稱對照（NAME-MAP）

2026-10 起 `steps/`、`specs/` 目錄與檔名改為簡單英文（小寫加連字號），避免 PowerShell／終端機中文亂碼與 `npx playwright test <中文路徑>` 找不到測試。

- 匯出的函式名（如 `切換用戶`、`填寫開立表頭`）**不變**，import 只改路徑
- `test()`／`test.step()` 標題改英文，前置 ASCII 標籤（`@ar`、`@issue`、`@scenario`、`@partial`、`@query`、`@master`、`@carry`），可 `--grep @carry` 篩選
- 舊版 spec 同名 `.md` 的「名稱對照」已隨改版移到 `plans/_legacy/`；現行說明文件為 `plans/` 的群組計畫 MD（見 [plans/README.md](./plans/README.md)）
- `steps/` 片段第一行 JSDoc 寫原中文檔名與說明
- 來源：本機原檔遺失後由個人 mirror（2026-09-23 快照）還原再改名；9/23 之後本機新增的 `specs/共用`、`specs/品質`、`specs/繳款/簽核` 未能還原

## 目錄

| 新路徑 | 原中文路徑 |
| --- | --- |
| `steps/ar/master` | steps/繳款/主檔 |
| `steps/ar/query` | steps/繳款/查詢 |
| `steps/ar/approval` | steps/繳款/簽核 |
| `steps/ar/issue` | steps/繳款/開立 |
| `steps/ar` | steps/繳款 |
| `steps/common` | steps/共用 |
| `specs/ar/master` | specs/繳款/主檔 |
| `specs/ar/scenario` | specs/繳款/劇本 |
| `specs/ar/partial` | specs/繳款/半套 |
| `specs/ar/query` | specs/繳款/查詢 |
| `specs/ar/issue` | specs/繳款/開立 |
| `specs/ar/approval` | specs/繳款/簽核（計畫／腳本；新） |
| `specs/ar/carry` | specs/繳款/入賬（計畫／腳本；新） |
| `specs/ar` | specs/繳款 |
| `steps/ar/carry` | 入賬（新增） |

## steps（操作片段）

| 新檔 | 原中文檔名 | 說明 |
| --- | --- | --- |
| `steps/common/switch-user.ts` | 切換用戶 | 切換用戶／切換至簽核人若可（畫面右上「切換用戶」） |
| `steps/common/ledger.ts` | 單號Ledger | 單號 Ledger 認領、釋放、更新狀態 |
| `steps/common/skip-if-no-data.ts` | 缺測資則略過 | 缺測資則略過（DATA_NOT_AVAILABLE → test.skip） |
| `steps/common/close-webpack-overlay.ts` | 關閉WebpackOverlay若存在 | 關閉 Webpack 錯誤 Overlay（若存在） |
| `steps/ar/master/master-light-crud.ts` | 主檔輕量CRUD | 主檔輕量開啟編輯並取消 |
| `steps/ar/master/open-master.ts` | 開啟主檔 | 開啟主檔頁與主檔煙霧查詢 |
| `steps/ar/query/list-to-issue.ts` | 列表導開立 | 列表依單號查詢並點進開立頁 |
| `steps/ar/query/submitted.ts` | 已申請 | 已申請頁：查詢、點單號、編輯、取消 |
| `steps/ar/query/query-filters.ts` | 查詢條件 | 查詢條件：查詢、重設、單號優先 |
| `steps/ar/approval/pending.ts` | 待簽核 | 待簽核頁：查詢、點單號、分攤下載／上傳 |
| `steps/ar/approval/assert-detail-virtual-account.ts` | 斷言明細虛擬帳號 | 斷言明細虛擬帳號／開立頁 QR |
| `steps/ar/approval/approval-chain.ts` | 簽核主鏈組裝 | 簽核主鏈組裝：送出後切簽核人、連續同意至核准 |
| `steps/ar/approval/approval-actions.ts` | 簽核動作 | 簽核動作：填意見、同意、駁回、返回 |
| `steps/ar/approval/approval-step-check.ts` | 簽核關卡判斷 | 簽核關卡判斷：是否含主管關、是否承辦關 |
| `steps/ar/approval/read-pending-approvers.ts` | 讀取單據待簽核人 | 讀取單據待簽核人與簽核流程 |
| `steps/ar/approval/stage2-via-api.ts` | 以API產生第二階段 | 以 stub 改收款狀態並呼叫 stage2 |
| `steps/ar/approval/read-slip-status.ts` | 讀取繳款單狀態 | 讀取繳款單狀態 |
| `steps/ar/issue/fill-issue-header.ts` | 填寫開立表頭 | 填寫開立表頭 |
| `steps/ar/issue/pick-header-with-handler.ts` | 挑選含承辦之開立表頭 | 挑選含承辦之開立表頭 |
| `steps/ar/issue/add-detail-line.ts` | 新增一筆明細 | 新增一筆明細 |
| `steps/ar/issue/assert-subject-max-length.ts` | 斷言事項長度上限 | 斷言事項長度上限 |
| `steps/ar/issue/assert-detail-required-fails.ts` | 斷言明細必填確認應失敗 | 斷言明細必填確認應失敗 |
| `steps/ar/issue/assert-comment-max-length.ts` | 斷言簽核意見長度上限 | 斷言簽核意見長度上限 |
| `steps/ar/issue/assert-submit-without-detail-blocked.ts` | 斷言送出無明細應阻擋 | 斷言送出無明細應阻擋 |
| `steps/ar/issue/assert-issue-spec-fields.ts` | 斷言開立規格欄位 | 斷言開立規格欄位（必填標示、載具、對象） |
| `steps/ar/issue/save-draft.ts` | 暫存開立 | 暫存開立 |
| `steps/ar/issue/submit-issue.ts` | 送出開立 | 送出開立 |
| `steps/ar/issue/stepwise-required-save-blocked.ts` | 逐步必填暫存阻擋 | 逐步必填暫存阻擋 |
| `steps/ar/issue/open-issue-page.ts` | 開啟開立頁 | 開啟開立頁／開啟既有開立頁 |
| `steps/ar/issue/click-save-should-fail.ts` | 點暫存應失敗 | 點暫存應失敗 |
| `steps/ar/carry/upload-bank-statement.ts` | 上傳銀行對帳單 | 以 session 呼叫 /api/ArBankStmt/upload（QR／ICBC 不帶幣別） |
| `steps/ar/carry/add-paid-statement-line.ts` | 新增已繳款對帳單明細 | Paid 明細依繳款日期查對帳單並勾選（帶金額與 stmt_id） |
| `steps/ar/carry/approve-to-finance1.ts` | 簽核至會計一關 | 啟動第二階段簽核、依待簽人同意至 Finance 1 待簽；`簽核至指定關卡` 可停在任意關名（如 Person In Charge 2nd） |
| `steps/ar/carry/query-carry-detail.ts` | 查詢入帳明細 | GET /api/ArCashCarry/detail 取入帳主檔與明細（`查詢入帳主檔清單` 回 DR／SA 全部，`查詢入帳明細` 取第一筆） |
| `steps/ar/carry/assert-carry-balanced.ts` | 斷言入帳借貸平衡 | postkey 50 為貸方，actamt1／actamt2 各自平衡 |
| `steps/ar/carry/carry-actions.ts` | 重產／檢核／編輯入帳明細 | 呼叫 regenerate、validate、update-detail，回傳 status／message 不拋錯 |
| `steps/ar/seed/index.ts` | API seed | 以本機 DEV API 建立 pending／Finance1 pending／AR04 PIC2 pending（`seedPic2AllocationPending`）／approved／rejected／returned 測試單；Paid 送出可帶 `stmtId` 綁對帳單；未帶時非 TW 非現金自動綁一筆未過帳對帳單；客戶代碼與明細幣別比照開立頁自動帶入 |

## specs（可執行案例；說明見 plans/ 群組計畫 MD 的「腳本」欄）

| 新檔 | 原中文檔名 | 說明 |
| --- | --- | --- |
| `specs/ar/master/master-smoke.spec.ts` | 主檔煙霧 | 主檔煙霧：四個主檔頁可開啟並查詢 |
| `specs/ar/master/master-light-crud.spec.ts` | 主檔輕量CRUD | 主檔輕量 CRUD：開啟編輯後取消，不落資料 |
| `specs/ar/scenario/paid-select-statement-then-cancel.spec.ts` | Paid選對帳單送出後取消 | ISS-59 專用 QR statement → 正常送出 → 取消並確認該列不再 unposted |
| `specs/ar/scenario/stage1-unpaid-idle.spec.ts` | Unpaid 第一階段中間態 | APV-01 TW Unpaid 承辦同意後仍 pending 且無後續待簽人 |
| `specs/ar/scenario/stage1-peer-auto-approve.spec.ts` | 同關承辦互簽 | APV-04 多承辦同關由一人同意後 peer auto-approve |
| `specs/ar/scenario/stage1-manager-required.spec.ts` | 部級主管簽核 | APV-02／03 驗證遺失賠償（AR02）及非 TW 主管簽核鏈 |
| `specs/ar/scenario/cash-fund-approver-required.spec.ts` | 現金需資金關人員 | APV-09／17／18 CASH 查無資金關人員時送出與第二階段皆擋下、不產流程 |
| `specs/ar/scenario/approval-invite-negative.spec.ts` | 邀簽無效員工 | APV-23 無效員工邀簽拒絕與清理 |
| `specs/ar/scenario/approval-invite-before.spec.ts` | 邀簽流程與紀錄 | APV-20／21／22 before／after 與邀簽人已簽核列表 |
| `specs/ar/partial/stage2-generation-approved.spec.ts` | 第二階段產生與冪等性 | APV-13 IncorrectAmount、APV-15 完整 flow ID 與內容不變 |
| `specs/ar/scenario/stage2-chain-approved.spec.ts` | 第二階段核准簽核鏈 | APV-11／12／14；Finance2／Fund 測資與無 carry 查證受阻 |
| `specs/ar/scenario/virtual-account-approved-properties.spec.ts` | 虛擬帳號欄位與 PNG 解碼 | APV-32／33／37／38；四案已各自實跑通過 |
| `specs/ar/query/pending-approved-cases.spec.ts` | 待簽查詢核准案例 | QRY-02／03／04；02 產品錯誤待修，03／04 通過 |
| `specs/ar/query/submitted-approved-cases.spec.ts` | 已申請查詢核准案例 | QRY-10／15／16／18／19／29／32；QRY-32 繳款對象文字、重置清箭頭、同分頁開單已實跑 |
| `specs/ar/scenario/list-detail-navigation.spec.ts` | 列表詳情導頁 | 各列表點單號導到詳情頁 |
| `specs/ar/scenario/approved-list-and-qr.spec.ts` | 同意後已簽核與QR | 同意後已簽核查詢唯讀與開立頁 QR 預覽 |
| `specs/ar/scenario/cancel-pending-slip.spec.ts` | 已申請取消審核中單 | 已申請頁取消審核中單 |
| `specs/ar/scenario/cancel-finance1-blocked.spec.ts` | Finance1 不可取消 | QRY-42 Finance1 pending UI／API 皆不可取消 |
| `specs/ar/scenario/cancel-pending-writes-flow.spec.ts` | 取消寫入 canceled 簽核列 | QRY-43 審核中取消寫入 canceled 列與原因 |
| `specs/ar/scenario/cancel-then-reissue-edit.spec.ts` | 已申請取消後再開立編輯 | 已申請取消後再開立編輯 |
| `specs/ar/scenario/cancel-draft-slip.spec.ts` | 已申請取消暫存單 | 已申請頁取消暫存單 |
| `specs/ar/scenario/edit-draft-and-resave.spec.ts` | 已申請暫存單編輯再暫存 | 已申請暫存單編輯再暫存 |
| `specs/ar/scenario/pending-list-and-allocation.spec.ts` | 待簽核列表與分攤 | 待簽核列表出現送出單與分攤下載／上傳 |
| `specs/ar/scenario/virtual-account-after-approve.spec.ts` | 簽核同意後虛擬帳號 | 簽核同意後 TW 產虛擬帳號、非 TW 不產 |
| `specs/ar/scenario/reissue-and-status-rules.spec.ts` | 簽核後再開與狀態規則 | 駁回／返回後再開立再送出與同意後狀態規則 |
| `specs/ar/scenario/issue-and-save-draft.spec.ts` | 開立繳款單並暫存 | 開立繳款單並暫存 |
| `specs/ar/scenario/issue-and-submit.spec.ts` | 開立繳款單並送出 | 開立繳款單並送出簽核 |
| `specs/ar/scenario/submit-then-approve.spec.ts` | 開立送出後同意 | 開立送出後同意 |
| `specs/ar/scenario/submit-legacy-pic-then-stage2.spec.ts` | 承辦舊格式送出後產第二階段 | 承辦人「工號 姓名」格式送出＋第二階段 future→pending |
| `specs/ar/partial/stage1-paid-generates-stage2.spec.ts` | 已繳款送出一併產第二階段 | stage1 帶 Paid 同次產第二階段（future），駁回清理 |
| `specs/ar/scenario/submit-then-return.spec.ts` | 開立送出後返回 | 開立送出後返回 |
| `specs/ar/scenario/submit-then-reject.spec.ts` | 開立送出後駁回 | 開立送出後駁回 |
| `specs/ar/partial/api-approve-then-check-va.md` | API核准後查VA | API 核准後查 VA（已過時說明，無 spec） |
| `specs/ar/partial/carry-report-query.spec.ts` | 入賬報表查詢 | 半套：入賬報表查詢下載與點詳情 |
| `specs/ar/partial/approved-query-and-detail.spec.ts` | 已簽核查詢與點詳情 | 半套：已簽核查詢與點詳情 |
| `specs/ar/partial/pending-carry-and-reverse.spec.ts` | 待簽核入賬與Reverse | 半套：待簽核入賬與 Reverse 列表 |
| `specs/ar/partial/issue-qr-preview.spec.ts` | 開立QR預覽 | 半套：已簽核開立頁可見虛擬帳號或 QR |
| `specs/ar/partial/upload-whq-qr-statement.spec.ts` | 上傳WHQ_QR對帳單 | 半套：上傳 WHQ QR 銀行對帳單（入帳明細測資） |
| `specs/ar/partial/generate-carry-on-finance1.spec.ts` | 進入會計一關產生入帳明細 | 半套：Paid 選對帳單 → 簽到 Finance 1 產生入帳明細並驗平衡、同意後回壓 acctant |
| `specs/ar/partial/carry-negative-cases.spec.ts` | 入帳明細負向案例 | 半套：N2 SA、N3 AR01、N6 查無交易時間、N1／N5 鎖定、N5 白名單 |
| `specs/ar/partial/cry-08-ar04-allocation-visible.spec.ts` | AR04 分攤區可見 | CRY-08 唯讀詳情在 projects>1 時顯示專案分攤 |
| `specs/ar/partial/apv-50-53-makeup-mail-overpaid.spec.ts` | 多簽核信／補繳／溢繳入帳 | APV-50～53 |
| `specs/ar/partial/detail-check-status-four-states.spec.ts` | 明細四態 stub | APV-61 Even／Overpaid／Shortfall 明細與表頭彙總 |
| `specs/ar/query/submitted-reset-and-rno-priority.spec.ts` | 已申請重設與單號優先 | 查詢條件：已申請重設與單號優先 |
| `specs/ar/query/approved-approver-and-reset.spec.ts` | 已簽核簽核人與重設 | 查詢條件：已簽核簽核人與重設 |
| `specs/ar/query/pending-by-filters.spec.ts` | 待簽核依條件 | 查詢條件：待簽核依條件與重設 |
| `specs/ar/issue/fill-issue-header.spec.ts` | 填寫開立表頭 | 開立頁可填寫表頭 |
| `specs/ar/issue/partial-fill-and-submit-blocked.spec.ts` | 開立半填與送出阻擋 | 開立校驗：半填暫存與送出無明細阻擋 |
| `specs/ar/issue/issue-scenario-matrix.spec.ts` | 開立情境矩陣 | 開立情境／矩陣：TW 與非 TW、對象、模組抽樣 |
| `specs/ar/issue/issue-header-approved.spec.ts` | 開立表頭核准案例 | ISS-04、ISS-10～14 的表頭連動與事項呈現 |
| `specs/ar/issue/issue-detail-modules.spec.ts` | 明細模組欄位 | ISS-20～27 模組欄位與 ISS-29 A00 無額外欄位 |
| `specs/ar/issue/issue-detail-calculations-receipts.spec.ts` | 明細金額與收據 | ISS-40～44 幣別/未稅，ISS-60～62 收據控制與預覽 |
| `specs/ar/issue/issue-detail-qr-edit-delete.spec.ts` | 明細 QR、編輯與刪除 | ISS-45 QR slip_code 必填、ISS-65 編輯、ISS-66 刪除 |
| `specs/ar/issue/paid-statement-controls.spec.ts` | Paid 對帳單控制 | ISS-50～55 Paid UI/query 行為；不送出或綁定 statement |
| `specs/ar/issue/issue-save-submit-approved.spec.ts` | 開立送出核准案例 | ISS-74 pending 重送、ISS-76 防編輯、ISS-83 附件 RNO 關聯 |
| `specs/ar/issue/detail-required.spec.ts` | 開立明細必填 | 開立校驗：明細必填 |
| `specs/ar/issue/comment-length.spec.ts` | 開立簽核意見長度 | 開立校驗：簽核意見長度上限 |
| `specs/ar/issue/header-required-and-company-fields.spec.ts` | 開立表頭必填與公司別欄位 | 開立規格：表頭必填與公司別欄位 |
| `specs/ar/issue/issue-detail-known-gaps.spec.ts` | 開立明細已知缺口 | ISS-28／32／33；2026-10-13 修正後轉正向 |
| `specs/ar/issue/issue-paid-known-gaps.spec.ts` | Paid 明細已知缺口 | ISS-56 轉正向；ISS-67 後端擋 Paid 缺對帳單 |

## test 標題

| 英文標題 | 原中文標題 |
| --- | --- |
| `[MST-01] @ar @master master smoke: ${m.title}` | 主檔煙霧：${m.title} |
| `[MST-02] @ar @master master light CRUD: ${m.title}` | 主檔輕量CRUD：${m.title} |
| `[ISS-59] @ar @scenario paid select statement then cancel` | Paid選對帳單送出後取消 |
| `[QRY-40] @ar @scenario list detail nav: ${c.title}` | 列表詳情導頁：${c.title} |
| `[QRY-41] @ar @scenario list detail nav: carry report` | 列表詳情導頁：入賬報表 |
| `[CRY-80] @ar @scenario list detail nav: pending carry` | 列表詳情導頁：待簽核入賬 |
| `[CRY-81] @ar @scenario list detail nav: pending reverse` | 列表詳情導頁：待簽核Reverse |
| `[QRY-27] @ar @scenario after approve approved query read-only` | 同意後已簽核查詢與唯讀 |
| `[APV-36] @ar @scenario after approve issue page QR preview` | 同意後開立頁QR預覽 |
| `[QRY-12] @ar @scenario cancel pending-approval slip` | 已申請取消審核中單 |
| `[QRY-31] @ar @scenario cancel then reissue edit` | 已申請取消後再開立編輯 |
| `[QRY-12] @ar @scenario cancel draft slip` | 已申請取消暫存單 |
| `[QRY-30] @ar @scenario edit draft and resave` | 已申請暫存單編輯再暫存 |
| `[QRY-06] @ar @scenario pending list shows submitted slip` | 待簽核列表出現送出單 |
| `[QRY-05] @ar @scenario pending allocation download and upload` | 待簽核分攤下載、欄位與上傳錯誤 |
| `[APV-30] @ar @scenario VA after approve: TW without manager` | 簽核同意後TW虛擬帳號_無主管 |
| `[APV-30] @ar @scenario VA after approve: TW with manager` | 簽核同意後TW虛擬帳號_有主管 |
| `[APV-34] @ar @scenario VA after approve: non-TW none` | 簽核同意後非TW無虛擬帳號 |
| `[APV-40] @ar @scenario reissue and resubmit after reject` | 駁回後再開立再送出 |
| `[APV-41] @ar @scenario reissue and resubmit after return` | 返回後再開立再送出 |
| `[QRY-14] @ar @scenario after approve cannot cancel submitted and approved read-only` | 同意後已申請不可取消與已簽核唯讀 |
| `[ISS-80] @ar @scenario issue slip and save draft` | 開立繳款單並暫存 |
| `[ISS-81] @ar @scenario issue slip and submit for approval` | 開立繳款單並送出簽核 |
| `[APV-07] @ar @scenario submit then approve` | 開立送出後同意 |
| `@ar @scenario submit then return` | 開立送出後返回 |
| `[APV-05] @ar @scenario submit then reject` | 開立送出後駁回 |
| `[CRY-61] @ar @partial carry report query download and detail` | 半套：入賬報表查詢下載與點詳情 |
| `[QRY-27] @ar @partial approved query and detail` | 半套：已簽核查詢與點詳情 |
| `[CRY-80] @ar @partial pending carry list and detail` | 半套：待簽核入賬列表與點詳情 |
| `[CRY-81] @ar @partial pending reverse list and detail` | 半套：待簽核Reverse列表與點詳情 |
| `[CRY-80] @ar @partial pending carry page opens` | 半套：待簽核入賬頁可開啟 |
| `[APV-36] @ar @partial approved issue page shows VA or QR` | 半套：已簽核開立頁可見虛擬帳號或QR |
| `[SUP-01] @ar @partial @carry upload WHQ QR statement` | 半套：上傳WHQ QR對帳單 |
| `[CRY-40] @ar @partial @carry generate carry on entering Finance 1` | 進入會計一關產生入帳明細 |
| `[CRY-32] @ar @partial @carry cross-month slip generates SA` | 跨月單產生 SA 入帳明細 |
| `[CRY-22] @ar @partial @carry AR01 closes with NoNeedPost carry` | AR01 結案產生 NoNeedPost 入賬 |
| `[CRY-24] @ar @partial @carry negative: no txn_time keeps existing carry` | 負向：查無交易時間回錯且保留既有明細 |
| `[CRY-23] @ar @partial @carry negative: posted carry is locked` | 負向：已入帳不可重產／編輯 |
| `[CRY-16] @ar @partial @carry negative: update-detail whitelist only` | 負向：編輯只改白名單欄位 |
| `[QRY-17] @ar @query filters: submitted reset and rno priority` | 查詢條件：已申請重設與單號優先 |
| `[QRY-23] @ar @query filters: approved approver and reset` | 查詢條件：已簽核簽核人與重設 |
| `[QRY-01] @ar @query filters: pending by filters and reset` | 查詢條件：待簽核依條件與重設 |
| `[ISS-07] @ar @issue issue page can fill header` | 開立頁可填寫表頭 |
| `[ISS-82] @ar @issue validation: partial save and submit without detail blocked` | 開立校驗：半填暫存與送出無明細阻擋 |
| `[ISS-02] @ar @issue scenario: TW vs non-TW carrier and target` | 開立情境：TW與非TW載具及對象 |
| `[ISS-08] @ar @issue scenario: Employee and Vendor customer field` | 開立情境：對象Employee與Vendor客戶欄 |
| `[ISS-20] @ar @issue matrix: module A01 or A04 sample` | 開立矩陣：模組欄A01或A04抽樣 |
| `[ISS-35] @ar @issue validation: detail required` | 開立校驗：明細必填 |
| `[ISS-31] @ar @issue validation: comment max length` | 開立校驗：簽核意見長度上限 |
| `[ISS-06] @ar @issue spec: header required marks and empty save fails` | 開立規格：表頭必填標示與未填暫存失敗 |
| `[ISS-01] @ar @issue spec: TW carrier and target locked` | 開立規格：TW載具區與對象鎖定 |
| `[ISS-02] @ar @issue spec: non-TW hides carrier` | 開立規格：非TW隱藏載具 |
| `[ISS-03] non-TW vendor customer code is searchable` | ISS-03 非TW Vendor 客戶代碼搜尋 |
| `[ISS-05] TW mobile barcode blocks draft save` | ISS-05 TW 手機條碼必填 |
| `[ISS-28] A09 payroll month is required` | ISS-28 A09 薪資年月必填 |
| `[ISS-32] A01 advance item blocks over 200 characters` | ISS-32 A01 預支事項長度 |
| `[ISS-33] A08 product name blocks over 200 characters` | ISS-33 A08 產品名稱長度 |
| `[ISS-56] Paid detail requires statement selection` | ISS-56 Paid 明細須選對帳單 |
| `[ISS-67] Paid submit without statement is rejected by backend` | ISS-67 後端擋 Paid 缺對帳單 |
| `[QRY-33] approved shows payee label in table and excel and reset clears sort arrows` | QRY-33 已簽核繳款對象文字與重置清箭頭 |

## npm scripts

| 新 script | 原 script |
| --- | --- |
| `test:issue` | test:開立 |
| `test:issue-spec` | test:開立規格 |
| `test:issue-draft` | test:開立暫存 |
| `test:issue-submit` | test:開立送出 |
| `test:submitted` | test:已申請 |
| `test:pending` | test:待簽核 |
| `test:approval` | test:簽核 |
| `test:detail-nav` | test:詳情導頁 |
| `test:master` | test:主檔 |
| `test:partial` | test:半套 |
| `typecheck` | （新增）`tsc --noEmit` |
| `test:carry` | （新增）`--grep @carry` |
| `names:refresh-md` | （已移除）改版為 plans/ 群組計畫；改用 `plan:check`／`plan:index` |

## 測試計畫

舊的逐檔計畫 md 已合併為 `plans/ar/NN-*.md` 群組計畫，原檔留在 `plans/_legacy/`。總覽：[plans/ar/README.md](./plans/ar/README.md)、覆蓋率：[plans/ar/INDEX.md](./plans/ar/INDEX.md)、變因矩陣：[plans/ar/TEST-MATRIX.md](./plans/ar/TEST-MATRIX.md)。單據紀錄：[fixtures/RNO-RECORDS.md](./fixtures/RNO-RECORDS.md)。
