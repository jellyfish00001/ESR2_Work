# approval-stage2-va（第二階段與虛擬帳號）

> 流程：Paid／IncorrectAmount 的第二階段簽核至核准，以及同意後的虛擬帳號與 QR
> 合併自舊計畫：stage2-to-approved、virtual-account-rules，與既有 stage1-paid-generates-stage2、virtual-account-after-approve、approved-list-and-qr（QR 部分）、issue-qr-preview

## 範圍與規格依據

- 規格：`.cursor/tasks/簽核流程.md`、`富邦銀行虛擬帳號QR.md`
- 程式：`GenerateStage2`／`BuildStage2Candidates`／`CloseStage2BySystem`；`TryIssueTwVirtualAccounts`／`ShouldIssueVaOnApprove`
- 變因：D1、D2、D3、D5
- 不在範圍：入賬產製（見 11）

## 共用前置

- Paid 送出即有 Stage2 future；Unpaid 簽完需 stub `check-status` + `POST stage2`（案例標「stub 路徑」，單據 notes 註明）
- 事項需 `finance1_pic`；AR01 類型；CASH 需 Fund／Treasury 主檔
- **禁止依賴真實 Job #21**（APV-16 先 blocked）
- 單據紀錄：APV-11 → `ST-APPROVED`；APV-14 → `ST-AR01-CLOSED`；每關同意意見帶 `[PW …]`；VA 單可重用於 QR／已簽核
- 可重用片段：`stage2-via-api`、`approve-to-finance1`、`approval-chain`、`assert-detail-virtual-account`；待增：`approve-stage2-to-approved`、`assert-ar01-no-carry`、`assert-va-segment-count`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| APV-10 | Paid 送出即預產第二階段（future） | 開立 Paid 單（UI 建立並綁對帳單）→ 送出 → 查 flows | 承辦 pending；第二階段全 future 且 order 在承辦關後；head pending；對帳單已綁（查不到）；清理時申請人取消 → 無 pending／future、對帳單回 unposted | 簽核流程#產生簽核流程 系統<br>簽核流程#第二階段簽核<br>簽核流程#2026-10-07 Word 更新 | `scripted` | `@ar @partial stage1 paid generates stage2 future` | 2026-10-13：KG-06 後端要求 Paid 明細帶 stmt_id，seed 改綁專用 `AGENT-TEST-QR-20261013-APV10-001`（set `20261013`）；清理由駁回改為申請人取消，對帳單解綁可重跑 |
| APV-11 | 第二階段 PIC2 → Finance1 → Finance2 至核准 | 依序同意 | approved；意見標記 | 簽核流程#第二階段簽核 | `scripted` | `[APV-11] @ar @scenario stage2 chain PIC2 Finance1 Finance2 to approved` | 2026-10-12 通過（202610120000424 approved、1 筆 carry，查庫確認）；改走 UI 開 Paid 單綁 AGENT-TEST-QR-BNK 對帳單（stub 無對帳單時 Finance 1 進關產不出入帳，同意被 NotGenerated 擋）；依 7.1 新增並保留 `AGENT-TEST APV11 Finance2`（複製 CPBG NB/DT＋Finance2 10004032；CPBG 客戶 0000680013 不在客戶主檔，改用 0000008668） |
| APV-12 | CASH 第二階段含 Fund 關 | CASH 單 stage2 | Fund 關存在並可同意 | 簽核流程#第二階段簽核 | `scripted` | `[APV-12] @ar @scenario CASH stage2 Fund approval` | 2026-10-12 通過（202610120000422：Fund、PIC2 同意後停 Finance 1，清理駁回）；後端修正：簽核人員維護字典只能存 `Treasure`，Stage2 原只認 Fund／Treasury → 補認 Treasure；測試期間暫加 WHQ Treasure 簽核人 10004032，finally 刪除；標題移除 to approved（stub 路徑過不了 Finance 1 入帳）；2026-10-15 DEV WHQ 繳款方式只剩 REMIT（CASH 已停用），以 `DATA_NOT_AVAILABLE` skip，CASH 過 Stage1 的正向路徑暫由 APV-18 前半段覆蓋 |
| APV-13 | IncorrectAmount 可產第二階段 | stub IncorrectAmount + stage2 | 成功 | 簽核流程#第二階段簽核 | `scripted` | `[APV-13] @ar @partial IncorrectAmount generates Stage2 future preserving pending Stage1` | 子 Agent 補腳本；typecheck／實跑通過；第一階段 ID 與待簽保持、Stage2 future；自建單不耗 statement，已駁回清理 |
| APV-14 | AR01 承辦人二次照簽，會計初審才 system 結案 | UI 開立 Unpaid AR01 → stub Paid＋stage2 → UI 同意 Stage1／PIC2 後結案 | 承辦人二次簽核人不是 system；初審一／初審二為 system、意見 NoNeedPost；表頭 approved。此條 stub 無對帳單，不要求入賬列 | 簽核流程#第二階段簽核 | `scripted` | `[APV-14] @ar @scenario AR01 PIC2 approves then system closes finance NoNeedPost` | 開立／簽核／清理走 UI；stub 僅代 Job；缺主檔用 DEV DB 補；入賬改 CRY-22 |
| APV-15 | 重複呼叫 stage2 為冪等 | 再呼叫 | 成功訊息、無重複關卡 | 簽核流程#第二階段簽核 | `scripted` | `[APV-15] @ar @partial repeat Stage2 is idempotent for full flow identities and shape` | 比對完整 flow ID／內容；typecheck／實跑通過；自建單 finally 駁回清理 |
| APV-17 | CASH Paid 送出、查無資金關人員整筆擋下 | WHQ 確認無資金關人員 → 以 API 送出 CASH＋Paid 第一階段 | 回錯「付款方式為現金，需要資金簽核，請聯繫財務維護」；第一、二階段皆無 flow；head 未轉 pending | 簽核流程#2026-10-15 調整：現金資金關必填、遺失賠償改代碼 | `scripted` | `[APV-17] @ar @scenario CASH paid submit blocked without fund approver` | 走 API：WCD 暫存 CASH＋Paid 後送出；CASH 無對帳單可選（ISS-55），明細帶不存在的 `stmt_id` 通過送出前必填檢核（Stage1 失敗不綁定）；已有資金關人員則 skip |
| APV-18 | GenerateStage2 時 CASH 查無資金關人員回錯 | 暫加 WHQ Treasure 簽核人 → seed CASH Unpaid 送出 → 刪除暫加簽核人 → stub Paid → `POST stage2` | `stage2` 回 status≠1 且訊息同上；無任何第二階段 flow；第一階段關卡與待簽人不變 | 簽核流程#2026-10-15 調整：現金資金關必填、遺失賠償改代碼 | `scripted` | `[APV-18] @ar @scenario stage2 returns error when CASH fund approver is missing` | 改用 WCD（WHQ 已停用 CASH）；暫加簽核人時 CASH Unpaid 送出可過 Stage1（正向）；對應 Job 呼叫 `GenerateStage2` 失敗路徑（不含 error_log，見 JOB-07）；finally 駁回清理、確保暫加簽核人已刪 |
| APV-60 | CASH Unpaid 送出即產 Stage1＋Stage2 | WCD（或 `ERS_AR_CASH_COMPANY`）CASH Unpaid 送出（須有資金關） | flows 含 Fund／Treasury 等 Stage2 關 | 簽核流程#現金雙階段 | `scripted` | `[APV-60] @ar @scenario CASH unpaid submit creates Stage1 and Stage2` | 2026-11-02 `ShouldGenerateStage2OnSubmit`；缺 CASH／資金關則 skip |
| APV-16 | 真實富邦 Job 觸發第二階段 | Job 觸發 | — | 富邦收款資料抓取Job | `blocked` | | #21 未完成 |
| APV-30 | TW 同意後產虛擬帳號並可預覽 QR | WHQ 金額 70000 → 逐關同意 | 有主管則主管關產、否則承辦關產；帳號拆分；頁面可見 QR | 簽核流程#第一階段簽核<br>富邦銀行虛擬帳號QR#富邦虛擬帳號產生邏輯<br>富邦銀行虛擬帳號QR#驗收 | `scripted` | `@ar @scenario VA after approve: TW without manager`<br>`@ar @scenario VA after approve: TW with manager` | 兩路徑互斥時另一案 skip |
| APV-31 | Paid 同意後仍產虛擬帳號 | Paid 單同意 | 有 bank_account | 富邦銀行虛擬帳號QR#驗收 | `draft` | | 規格未明：Paid 是否應排除產號；審核保留：規格未明（Paid 是否產虛擬帳號），需產品確認預期 |
| APV-32 | 金額超過 30000 拆多段帳號 | 金額 > 30000 同意 | 帳號以 `;` 串接多段 | 富邦銀行虛擬帳號QR#富邦虛擬帳號產生邏輯 | `scripted` | `[APV-32] @ar @scenario split 70000 into nonzero virtual accounts capped at 30000` | 窄測 1 passed；真實 UI 建單與簽核，70000 拆三段；不耗 statement |
| APV-33 | 金額 0 的明細不產帳號 | 含 0 元明細 | 該列無帳號 | 富邦銀行虛擬帳號QR#驗收 | `scripted` | `[APV-33] @ar @scenario zero detail has no virtual account while nonzero detail has accounts` | 換身前等待首頁穩定後窄測 1 passed；初次失敗單 202610120000337 清理未確認 |
| APV-34 | 非 TW 不產虛擬帳號 | 非 TW Unpaid 同意至 approved | 無富邦 VA（`bank_account` 空）、無 QR 連結 | 富邦銀行虛擬帳號QR#驗收 | `scripted` | `@ar @scenario VA after approve: non-TW none` | Unpaid 無 stmt；Paid＋stmt 的收款帳號見 APV-39 |
| APV-39 | 非 TW（CN）Paid 同意後顯示銀行代碼／名稱與收款帳號 | WCQ／WCD Paid＋`stmt_id` → Stage1 任一關同意（無承辦亦可）→ 開立／簽核唯讀 | 銀行名稱＝工商／建設／QR／Unified；`bank_account`＝對帳單收款帳號；純文字無 QR link | 待簽核表單-繳款單檢視#銀行代碼 | `scripted` | `[APV-39] @ar @scenario non-TW Paid shows bank name and account without PIC` | 預設認領 `R26102100722`（`ERS_AR_CN_BANK_RNO`／`ERS_AR_CN_BANK_APPLICANT` 可覆寫）；10/22 修無承辦關＋收款帳號 |
| APV-35 | 重新送出後虛擬帳號保留或重產 | 駁回 → 再送出 → 同意 | 文件化實際行為 | 富邦銀行虛擬帳號QR | `draft` | | 待確認規格；審核保留：預期未定（保留或重產虛擬帳號），需產品確認 |
| APV-36 | 核准後開立頁可見 VA／QR 預覽 | 連續同意至 approved → 開立頁 | detail 有 VA；頁面可見 QR／虛擬帳號文案 | 富邦銀行虛擬帳號QR#可以直接打開富邦APP轉帳的QR code圖案產生器<br>富邦銀行虛擬帳號QR#驗收 | `scripted` | `@ar @scenario after approve issue page QR preview`<br>`@ar @partial approved issue page shows VA or QR` | 後者為舊半套（ledger 認領） |
| APV-37 | 虛擬帳號固定欄位、日期流水與檢查碼格式 | 核准 TW 單後檢查 bank_account | 10942 + MMDD + 6 碼流水 + 1 碼檢查碼；總長 16 位且純數字 | 富邦銀行虛擬帳號QR#富邦虛擬帳號產生邏輯 | `scripted` | `[APV-37] @ar @scenario validate 16 digit virtual account fields and repository check digit` | 實跑 passed；真實帳號檢查固定欄位、日期與既有演算法檢查碼 |
| APV-38 | TWQRP payload 與 QR PNG 可解碼 | 已存 bank_account → 產 payload/QR | D1 為拆帳後單筆金額；D6 帳號；D5=012；PNG payload 可解碼 | 富邦銀行虛擬帳號QR#可以直接打開富邦APP轉帳的QR code圖案產生器 | `scripted` | `[APV-38] @ar @scenario decode real TWQRP PNG and match saved split account payload` | 實跑 passed；pngjs/jsqr 解碼真實 PNG，核對保存帳號與金額；不耗 statement |
| APV-61 | stub 明細四態彙總表頭 | seed Unpaid → stub Even／Overpaid／Shortfall | 明細狀態正確；表頭分別 Paid／IncorrectAmount／IncorrectAmount | 繳款單金額比對#問題依據／驗收（2026-10-28 · 明細四態）<br>簽核流程#問題依據／驗收（2026-10-28 · 明細四態） | `scripted` | `[APV-61] @ar @partial stub` | 2026-10-28 passed（3 態各一案）；2026-11-10 由重複的 APV-40 改號 |
| APV-50 | 同關多簽核人各收待簽信 | 共簽 `aassignedemplid`（`;`／`,`／工號 姓名）→ 產關／同意進下一關 | maillog NextApply 每人一封；VA 信不替代待簽信 | 簽核流程#問題依據／驗收（2026-10-28 · 多簽核人待簽信） | `scripted` | `[APV-50] @ar @partial multi-assignee pending each gets NextApply mail` | 2026-10-28 測試確認計畫核准 |
| APV-51 | PIC2＋Shortfall 顯示補繳鈕 | stub Shortfall → 簽到 PIC2 待簽 → 開詳情 | 駁回旁可見補繳；非 PIC2 或無 Shortfall 不可見 | 簽核流程#問題依據／驗收（2026-10-28 · 補繳） | `scripted` | `[APV-51] @ar @partial PIC2 Shortfall shows makeup button` | 2026-10-28 測試確認計畫核准 |
| APV-52 | 補繳通過關閉後續關並寄短缺信 | PIC2 點補繳 | PIC2 approved 意見「金額短缺需補繳」；後續 pending／future 移除；暫無 open 關（不立刻重產 Stage2）；maillog ArMakeupShortfall；主旨含【ERS Notice】Makeup；內文含短缺中段＋Please link／Helpdesk／Expense Reimbursement System；Stage2 待 Job 補繳入帳後再產 | 簽核流程#問題依據／驗收（2026-10-28 · 補繳） | `scripted` | `[APV-52] @ar @partial makeup closes later steps without restarting Stage2` | 2026-11-03：mailtemple 25 對齊 VA 24 Notice＋footer；需 mailtemple type=25 |
| APV-53 | 溢繳入帳依實繳＋稅率重算 | stub Overpaid → 簽到 Finance1 產入帳 | 溢繳明細未稅／稅金依富邦實繳與 tax_rate；Even 維持應繳 | 入賬明細轉換邏輯#問題依據／驗收（2026-10-28 · 溢繳） | `scripted` | `[APV-53] @ar @partial Overpaid detail reaches Finance1 carry` | 2026-10-28 測試確認計畫核准；無 fubon 時 DATA_NOT_AVAILABLE |

## 待確認

- Paid 送出後第一階段簽完是否自動 Activate Stage2（或需手動 `/stage2`）
- Paid 是否應排除產虛擬帳號（APV-31）
- 舊半套 `@ar @partial approved issue page shows VA or QR` 是否已被 APV-36 取代，可刪
