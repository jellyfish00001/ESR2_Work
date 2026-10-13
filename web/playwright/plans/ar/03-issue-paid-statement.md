# issue-paid-statement（Paid 對帳單選取）

> 流程：繳款狀態為 Paid 時，從銀行對帳單選取已繳款單據並帶入金額
> 合併自舊計畫：issue-paid-statement-selection，與既有 paid-select-statement-then-cancel

## 範圍與規格依據

- 規格：`.cursor/tasks/繳款單開立.md` §detail 區域（Paid）、`銀行明細上傳.md`
- 程式：`ArBankStmtDomainService` QueryPaidDocuments；body Paid 金額 disabled
- 變因：D2 繳款方式、D3 繳款狀態
- 不在範圍：對帳單上傳（見 15）

## 共用前置

- 身分：申請人
- 測資：QR → `ar_bank_stmt_qr` status=unposted（可先跑 `upload-whq-qr-statement` 產 AGENT-TEST-QR）；REMIT → ICBC／CCB／Unified unposted 且公司相符；無資料 → `DATA_NOT_AVAILABLE`
- **對帳單回收**：2026-10-13 起取消會解綁並還原 unposted（KG-07 已修），ISS-59／APV-10 專用列可重跑；若中途失敗未取消，先到已申請手動取消該單即可釋放；無法取消時才以 `gen-whq-qr-statement.mjs` 產新 set 經 SUP-01 上傳
- 單據紀錄：暫存 `ST-DRAFT`（Paid）、送出 `ST-S1-PENDING`（含 Stage2 future）、取消 `ST-CANCELED`；ledger tags 記 `checkStatus=Paid`、`method=QR|REMIT`
- 可重用片段：`add-paid-statement-line`、`upload-bank-statement`；待增：`open-paid-document-modal`、`assert-stmt-status-after-cancel`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| ISS-50 | Paid 時金額欄停用，須選對帳單 | 方式 Paid → 新增明細 | 金額 disabled；「選擇已繳款單據」鈕可見 | 繳款單開立#detail 區域 | `scripted` | `[ISS-50] @ar @issue Paid amount is disabled and statement selector is visible` | |
| ISS-51 | QR 對帳單彈窗依日期與支付編碼篩選 | 開彈窗 → 查詢 | Query 只回傳 fixture 的 icbcOrderNo；不選列以免綁定 | 銀行明細上傳 | `scripted` | `[ISS-51] @ar @issue QR paid query sends payment date and slip code` | 使用 AGENT-TEST-QR-20261012-001；query-only |
| ISS-52 | REMIT 彈窗公司精準比對 | 方式 REMIT → 開彈窗 | query 帶 company 與 payerName | 銀行明細上傳 | `scripted` | `[ISS-52] @ar @issue REMIT paid query sends company and payer filter` | query-only |
| ISS-53 | 對帳單僅能單選 | 勾選兩筆 | 僅一筆可勾 | 繳款單開立#detail 區域 | `scripted` | `[ISS-53] @ar @issue paid statement selector is single-select` | 2026-10-12 通過；REMIT 少於兩筆時改用 QR 2026-01-15（BNK-01 上傳的 AGENT-TEST-QR-BNK），只勾選不確認、不消耗 statement；兩者皆不足才 skip |
| ISS-54 | 未選取就確認提示請選擇 | 不勾 → 確認 | 提示請選擇 | 繳款單開立#detail 區域 | `scripted` | `[ISS-54] @ar @issue confirming without a selected statement warns` | 不選取、不綁定 |
| ISS-55 | CASH 查已繳款單據回錯誤 | 方式 CASH → 查詢 | Invalid payment method | 繳款單開立#detail 區域 | `scripted` | `[ISS-55] @ar @issue CASH paid query returns invalid payment method` | query-only |
| ISS-56 | Paid 明細未選對帳單時確認被擋 | Paid → 不選對帳單 → 確認明細 | 錯誤提示、明細視窗不關閉 | 繳款單開立#detail 區域 | `scripted` | `[ISS-56] Paid detail requires statement selection` | KG-06 2026-10-13 已修（前端確認擋），轉正向；不綁定或消耗對帳單 |
| ISS-57 | Unpaid 切 Paid 時明細保留、未綁對帳單 | 切換繳款狀態 | 明細不清空 | 繳款單開立#header 區域 | `draft` | | 文件化現況；審核保留：僅「文件化現況」，需先定義預期是否為規格；**0d7fd88e6 起有明細時繳款狀態 disabled（見 ISS-16），此情境 UI 已不可達，建議 dropped（待使用者決定）** |
| ISS-67 | Paid 送出時明細缺對帳單由後端擋 | API 直接 submit Paid、明細無 stmt_id | status≠1；訊息為 PaidStatementRequired；不產生單號 | 繳款單開立#detail 區域 | `scripted` | `[ISS-67] Paid submit without statement is rejected by backend` | 2026-10-13 新增（KG-06 後端檢核）；使用者授權 auto approved |
| ISS-58 | 兩張暫存單可選同一筆未過帳對帳單 | 兩單各選同一筆 → 暫存 | 暫存不綁定 | 銀行明細上傳 | `draft` | | 文件化現況；審核保留：僅「文件化現況」，需先定義預期是否為規格 |
| ISS-59 | Paid 選對帳單 → 送出 → 取消後對帳單回 unposted | 選專用 QR statement → 送出（查不到該列）→ 已申請取消 → 再查 statement | head=canceled；該列回 unposted 可再選 | 銀行明細上傳 | `scripted` | `[ISS-59] @ar @scenario paid select statement then cancel` | KG-07 2026-10-13 已修（76026519f 取消解綁全部對帳單），預期改為「回 unposted」，fixture 可重用；改用 `AGENT-TEST-QR-20261013-ISS59-001`（set `20261013`） |

## 待確認

- 綁定衝突「覆蓋 vs 拒絕」，註解與程式不一致
- 駁回／返回是否也應解綁對帳單（目前只有取消會解綁）
