# carry-generate-approve（入賬產製、觸發點與 Finance1 同意檢核）

> 流程：Paid 單進 Finance1 時產生入賬主檔／明細（依公司、跨月、多帳號、稅額等），以及 Finance1 同意時的檢核與 acctant 回壓
> 合併自舊計畫：carry-generation-by-company、carry-trigger-points、carry-finance1-approve-validation，與既有 generate-carry-on-finance1、carry-negative-cases（SA）、upload-whq-qr-statement（前置工具）

## 範圍與規格依據

- 規格：`.cursor/tasks/入賬明細轉換邏輯.md`、`SAP自動入帳拋送.md`；`.cursor/guides/flow-cashcarry-sign.md`
- 程式：`ArCashCarryHeadDetailDomainService`；Approval 於 F1 呼叫產製（GenerateStage2／Approve／invite after）；`ValidateForFinance1Async`
- 變因：D1、D2、D3、D4、D5
- 對照舊腳本編號：E1～E12／N1～N6（N 系列見 10、11）

## 共用前置

- 起始狀態：WHQ／WZS／WCD／WVN 的 Paid 單進 F1；跨月明細做 SA；多帳號明細；A09 事項（WCD）
- **對帳單測資**：每筆綁定後即 posted 只能用一次；3 筆用完需重產上傳檔（改 merchantOrderNo）再上傳；前置腳本 `upload-whq-qr-statement`（非案例，見下表）
- 以 API + DB 斷言為主；`query-carry-detail` 須先修（KG-15）
- 單據紀錄：`ST-CARRY-UNPOSTED`；history 記 carryno；重產會刪舊資料，勿當穩定測資
- 可重用片段：`generate-carry-on-finance1`、`assert-carry-balanced`、`approve-to-finance1`、`stage2-via-api`；待增：`assert-carry-head-fields(company)`、`assert-carry-exists-after-trigger`、`break-carry-balance`、`assert-acctant`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| SUP-01 | 輔助前置（非驗證案例）：上傳 WHQ QR 對帳單 | 呼叫 `/api/ArBankStmt/upload` 上傳 `.cursor/temp/test-data/files/whq-qr-statement-202610.xlsx` | 3 筆 `AGENT-TEST-QR-` 可供 Paid 單綁 stmt_id | 銀行明細上傳 | `scripted` | `@ar @partial @carry upload WHQ QR statement` | 重跑會重複匯入；清除見 test-data README；編號 SUP- 代表輔助腳本 |
| CRY-30 | TW 入賬 DR：postkey 01、postdate 空、docdate＝單據 cdate | WHQ Paid → F1 → 查入賬 | 欄位符合 E 系列 | 入賬明細轉換邏輯#TW | `scripted` | | 2026-10-13 09a5077b7 docdate 改 h.cdate，斷言同步更新 |
| CRY-31 | WZS postdate 空、WCD postdate=cdate；兩者 docdate 皆=cdate | 兩公司各一單 | CN 差異正確 | 入賬明細轉換邏輯#CN | `approved` | | 無測資 skip；2026-10-13 09a5077b7 docdate 一律填 cdate，預期同步更新 |
| CRY-32 | 跨月明細產 SA，僅貸方 50 | 繳款日跨月 → F1 重產 | 只有 1 筆 SA 主檔；明細全 50 貸方、item 從 1、Line Text 以「2026/09 收」開頭；檢核通過 | 入賬明細轉換邏輯#SA邏輯<br>入賬明細轉換邏輯#何種情況為SA<br>入賬明細轉換邏輯#SA轉換邏輯 | `scripted` | `@ar @partial @carry cross-month slip generates SA` | 需對帳單 QR-004（2026/09/30）；需修正（KG-15）；2026-10-12 QR-004 已綁、`ERS_CARRY_SA_RNO` 舊單 189 已被他人處理（approved 仍有 pending Invite(Before) 關、post_status 為非標準值 `Unposted1`），改上傳 `202609B`（`AGENT-TEST-QR-004-B01`）新開 rno 202610120000447 → SA carry 0000450 pass |
| CRY-33 | 同單 DR 與 SA 混合 | 同單有跨月與當月明細 | 兩個 head | 入賬明細轉換邏輯 | `scripted` | `@ar @partial @carry same slip mixes DR and SA` | 當月行 `AGENT-TEST-QR-20261012-CRY-003`＋跨月行 `AGENT-TEST-QR-004-C01`（`202609C` 上傳）；2026-10-12 pass：rno 202610120000494 → DR 0000499（2 行、借貸平衡）＋SA 0000501（1 行 50、Line Text「2026/09 收」），F1 檢核通過；重跑需再產跨月對帳單 |
| CRY-34 | 多帳號每 30000 拆多貸方行 | 金額 > 30000 | 多貸方行 | 入賬明細轉換邏輯 | `approved` | | 2026-10-12 受阻：拆帳只發生在 `bank_account` 有多個虛擬帳號（Unpaid > 30000 核准後產 VA）的明細；此時無 stmt_id，交易時間需逐帳號查 `ar_bank_fubon` 入帳，DEV 只能由銀行 JOB 產生（JOB 皆 blocked），以 SQL 造富邦入帳屬憑空造銀行資料，待使用者決定 |
| CRY-35 | 稅行與尾差落最後一筆 | 含稅明細 | 稅貸方筆數＝會科貸方；Σactamt1＝稅額；**TaxAmt1／TaxAmt2＝未稅淨額及其 LC**（≠稅額） | 入賬明細轉換邏輯 | `scripted` | | 2026-10-22 稅基公式修正 |
| CRY-36 | 外幣匯率與 actamt2 | 外幣單 | rate／actamt2 正確 | 入賬明細轉換邏輯 | `approved` | | |
| CRY-37 | VN 回 CompanyNotSupported | WVN Paid 進 F1 | 錯誤碼 CompanyNotSupported | 入賬明細轉換邏輯 | `approved` | | |
| CRY-38 | A09 的 asinmnt 為 XINZI 規則 | WCD A09 單 | SA asinmnt 符合 | 入賬明細轉換邏輯 | `approved` | | |
| CRY-39 | 遺失賠償貸方帶 order／project_code | 遺失賠償單 | order 欄正確 | 入賬明細轉換邏輯 | `scripted` | | |
| CRY-40 | 進 Finance1 時產生入賬並借貸平衡、acctant 回壓 | 開立 Paid 綁對帳單 → 送出 → stage2 → 承辦 2nd 同意 → 停 F1 → 以 F1 身分查入賬 → F1 同意 | 有資料、Unposted、借貸平衡（TW 0 位小數）；同意後 ch 與每筆 cd 的 acctant=同意人 | 入賬明細轉換邏輯#DR邏輯<br>入賬明細轉換邏輯#何種情況為DR<br>入賬明細轉換邏輯#DR轉換邏輯 | `scripted` | `@ar @partial @carry generate carry on entering Finance 1` | 需修正（KG-15）；`ERS_CARRY_RNO` 可沿用既有單；涵蓋 CRY-53 |
| CRY-41 | F1 同意推進後產製 | 同意推進至 F1 | 有 heads | 入賬明細轉換邏輯#觸發點 | `scripted` | | |
| CRY-42 | 邀簽（之後）進 F1 時產製 | 邀簽 after → F1 | 有 heads | 入賬明細轉換邏輯#觸發點 | `scripted` | | 依賴 APV-21 |
| CRY-43 | CASH 先過 Fund 再進 F1 才產製 | CASH 單 | Fund 後 F1 才產 | 入賬明細轉換邏輯#觸發點 | `approved` | | 2026-10-12 受阻（待確認）：CASH 單 rno 202610120000422（AR03，PIC→Fund→PIC 2nd→F1）進 F1 時確有觸發產製，但 API log `ArCashCarry generate skipped`：查無客戶代碼＋第 1 行查無對帳單交易時間；CASH 明細無 stmt_id、無虛擬帳號，現行程式取不到交易時間，CASH 單永遠產不出入帳——需確認 CASH 交易時間來源（規格／程式擇一修正）後再寫腳本 |
| CRY-44 | 產製失敗不擋簽核 | 模擬產製失敗 | 簽核仍可推進 | 入賬明細轉換邏輯#觸發點 | `draft` | | 難測，可能改文件化；審核保留：產製失敗難以模擬，可能改為文件化 |
| CRY-50 | 借貸不平衡時 F1 同意被擋 | 編輯造成不平衡 → F1 同意 | UI error；狀態仍 pending | 入賬明細轉換邏輯#檢核 | `scripted` | | |
| CRY-51 | 42180000 缺代碼時 F1 同意被擋 | 清除 custerCode → 同意 | 擋同意 | 入賬明細轉換邏輯#檢核 | `scripted` | | 無此會科 skip |
| CRY-52 | 欄位超寬時 F1 同意被擋 | 編輯 API 寫超寬 → 同意 | 擋同意 | 入賬明細轉換邏輯#檢核 | `scripted` | | |
| CRY-53 | F1 同意寫入 acctant | F1 同意 | head／detail 的 acctant=同意人 | 入賬明細轉換邏輯#檢核 | `scripted` | `@ar @partial @carry generate carry on entering Finance 1` | 同 CRY-40 的最後斷言 |

## 待確認

- SA 的 `ch.bank`、稅金 Assignment；pstitem／stat／excelline 預設值
- 第一階段零關卡邊界（TW 會擋）
