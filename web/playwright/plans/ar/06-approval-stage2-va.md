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
| APV-12 | CASH 第二階段含 Fund 關 | CASH 單 stage2 | Fund 關存在並可同意 | 簽核流程#第二階段簽核 | `scripted` | `[APV-12] @ar @scenario CASH stage2 Fund approval` | 2026-10-12 通過（202610120000422：Fund、PIC2 同意後停 Finance 1，清理駁回）；後端修正：簽核人員維護字典只能存 `Treasure`，Stage2 原只認 Fund／Treasury → 補認 Treasure；測試期間暫加 WHQ Treasure 簽核人 10004032，finally 刪除；標題移除 to approved（stub 路徑過不了 Finance 1 入帳） |
| APV-13 | IncorrectAmount 可產第二階段 | stub IncorrectAmount + stage2 | 成功 | 簽核流程#第二階段簽核 | `scripted` | `[APV-13] @ar @partial IncorrectAmount generates Stage2 future preserving pending Stage1` | 子 Agent 補腳本；typecheck／實跑通過；第一階段 ID 與待簽保持、Stage2 future；自建單不耗 statement，已駁回清理 |
| APV-14 | AR01 由 system 結案（NoNeedPost） | AR01 類型走完 | approved；無 carry head | 簽核流程#第二階段簽核 | `scripted` | `[APV-14] @ar @scenario AR01 system closes stage2 NoNeedPost without carry` | 2026-10-12 通過（202610120000428／429 approved、PIC2／Finance 1 由 system NoNeedPost）；入帳檢視限本單簽核人，system 結案無人可看 → 腳本加 manual-check 註記，唯讀 DB 確認 ar_cash_carryhead 0 筆 |
| APV-15 | 重複呼叫 stage2 為冪等 | 再呼叫 | 成功訊息、無重複關卡 | 簽核流程#第二階段簽核 | `scripted` | `[APV-15] @ar @partial repeat Stage2 is idempotent for full flow identities and shape` | 比對完整 flow ID／內容；typecheck／實跑通過；自建單 finally 駁回清理 |
| APV-16 | 真實富邦 Job 觸發第二階段 | Job 觸發 | — | 富邦收款資料抓取Job | `blocked` | | #21 未完成 |
| APV-30 | TW 同意後產虛擬帳號並可預覽 QR | WHQ 金額 70000 → 逐關同意 | 有主管則主管關產、否則承辦關產；帳號拆分；頁面可見 QR | 簽核流程#第一階段簽核<br>富邦銀行虛擬帳號QR#富邦虛擬帳號產生邏輯<br>富邦銀行虛擬帳號QR#驗收 | `scripted` | `@ar @scenario VA after approve: TW without manager`<br>`@ar @scenario VA after approve: TW with manager` | 兩路徑互斥時另一案 skip |
| APV-31 | Paid 同意後仍產虛擬帳號 | Paid 單同意 | 有 bank_account | 富邦銀行虛擬帳號QR#驗收 | `draft` | | 規格未明：Paid 是否應排除產號；審核保留：規格未明（Paid 是否產虛擬帳號），需產品確認預期 |
| APV-32 | 金額超過 30000 拆多段帳號 | 金額 > 30000 同意 | 帳號以 `;` 串接多段 | 富邦銀行虛擬帳號QR#富邦虛擬帳號產生邏輯 | `scripted` | `[APV-32] @ar @scenario split 70000 into nonzero virtual accounts capped at 30000` | 窄測 1 passed；真實 UI 建單與簽核，70000 拆三段；不耗 statement |
| APV-33 | 金額 0 的明細不產帳號 | 含 0 元明細 | 該列無帳號 | 富邦銀行虛擬帳號QR#驗收 | `scripted` | `[APV-33] @ar @scenario zero detail has no virtual account while nonzero detail has accounts` | 換身前等待首頁穩定後窄測 1 passed；初次失敗單 202610120000337 清理未確認 |
| APV-34 | 非 TW 不產虛擬帳號 | 非 TW 同意至 approved | 無 bank_account、無 QR 欄 | 富邦銀行虛擬帳號QR#驗收 | `scripted` | `@ar @scenario VA after approve: non-TW none` | 僅 TW 公司時 skip |
| APV-35 | 重新送出後虛擬帳號保留或重產 | 駁回 → 再送出 → 同意 | 文件化實際行為 | 富邦銀行虛擬帳號QR | `draft` | | 待確認規格；審核保留：預期未定（保留或重產虛擬帳號），需產品確認 |
| APV-36 | 核准後開立頁可見 VA／QR 預覽 | 連續同意至 approved → 開立頁 | detail 有 VA；頁面可見 QR／虛擬帳號文案 | 富邦銀行虛擬帳號QR#可以直接打開富邦APP轉帳的QR code圖案產生器<br>富邦銀行虛擬帳號QR#驗收 | `scripted` | `@ar @scenario after approve issue page QR preview`<br>`@ar @partial approved issue page shows VA or QR` | 後者為舊半套（ledger 認領） |
| APV-37 | 虛擬帳號固定欄位、日期流水與檢查碼格式 | 核准 TW 單後檢查 bank_account | 10942 + MMDD + 6 碼流水 + 1 碼檢查碼；總長 16 位且純數字 | 富邦銀行虛擬帳號QR#富邦虛擬帳號產生邏輯 | `scripted` | `[APV-37] @ar @scenario validate 16 digit virtual account fields and repository check digit` | 實跑 passed；真實帳號檢查固定欄位、日期與既有演算法檢查碼 |
| APV-38 | TWQRP payload 與 QR PNG 可解碼 | 已存 bank_account → 產 payload/QR | D1 為拆帳後單筆金額；D6 帳號；D5=012；PNG payload 可解碼 | 富邦銀行虛擬帳號QR#可以直接打開富邦APP轉帳的QR code圖案產生器 | `scripted` | `[APV-38] @ar @scenario decode real TWQRP PNG and match saved split account payload` | 實跑 passed；pngjs/jsqr 解碼真實 PNG，核對保存帳號與金額；不耗 statement |

## 待確認

- Paid 送出後第一階段簽完是否自動 Activate Stage2（或需手動 `/stage2`）
- Paid 是否應排除產虛擬帳號（APV-31）
- 舊半套 `@ar @partial approved issue page shows VA or QR` 是否已被 APV-36 取代，可刪
