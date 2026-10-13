# carry-negative-cases（入帳明細負向案例）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | carry-negative-cases.spec.ts |
| 原中文名稱 | 入帳明細負向案例 |
| 說明 | 入帳明細產生／重產／編輯的邊界與負向案例（Plan N1～N6，N4 由單元測試 U9 涵蓋；N2 自 2026-10-05 改為跨月產生 SA） |
| 各 test 原中文標題 | `cross-month slip generates SA` → 跨月單產生 SA 入帳明細；`negative: AR01 closes without carry` → 負向：AR01 結案不產生；`negative: no txn_time keeps existing carry` → 負向：查無交易時間回錯且保留既有明細；`negative: posted carry is locked` → 負向：已入帳不可重產／編輯；`negative: update-detail whitelist only` → 負向：編輯只改白名單欄位 |

> 對應：`ar/partial/carry-negative-cases.spec.ts`

## 前置

1. N2：`ERS_QR_STATEMENT_SET=202609` 跑 `upload-whq-qr-statement.spec.ts`，上傳 `AGENT-TEST-QR-004`（交易時間 2026/09/30）
2. N3：需有未使用的 `AGENT-TEST-QR-003`（2026/10/04）；設 `ERS_CARRY_AR01_RNO` 可沿用已結案的 AR01 單
3. N6：dev 套用 `.cursor/temp/test-data/sql/03-detail-185-no-stmt.sql`，設 `ERS_CARRY_NO_STMT_RNO=202610050000185`
4. N1／N5 鎖定：dev 套用 `02-carry-182-posted.sql`，設 `ERS_CARRY_POSTED_RNO=202610050000182`
5. N5 白名單：設 `ERS_CARRY_RNO` 為 Unposted 入帳明細的單
6. 一次跑完可用 `.cursor/temp/pw-migrate/run-neg.cmd`；測完以對應 `.cleanup.sql` 還原

## 步驟與預期

| 案例 | 步驟 | 預期 |
| --- | --- | --- |
| N2 SA | WHQ／二維碼支付／CPBG NB/DT Paid，繳款日 2026-09-30 選 QR-004 → 簽到 Finance 1 → 切 Finance 1 重產、查詢、檢核 | 重產成功；只有 1 筆 doctyp SA 主檔；明細全為 50 貸方（無 01 合計）、item 從 1 起算、Line Text 以「2026/09 收」開頭；檢核通過（SA 不做借貸平衡） |
| N3 AR01 | WHQ／二維碼支付／汐止及高雄-RD設備類（AR01）Paid 選 QR-003 → 第一階段 → stage2 → 重產 | head approved（系統結案）、無入帳明細；重產回 AR01 不需入帳 |
| N6 | 申請人（Admin）對無 stmt_id 的單重產 | 回「第 1 行查無對帳單交易時間」含 rno；carryNo 不變 |
| N1／N5 鎖定 | 對 Posted 的單重產、編輯 lineText | 皆被拒且訊息含 rno；carryNo 與 lineText 不變 |
| N5 白名單 | 編輯 50 行 lineText＋acctCode | lineText 改、acctCode 不變、Id 不變、history_update 含 linetext |

## 注意

- Paid 明細的金額欄位唯讀，只能經「選擇已繳款單據」帶入，app 無法建立無對帳單的 Paid 明細，N6 改以 dev 測資解除 stmt_id
- 申請人 K24020138 具 Admin 角色，可直接重產；重產失敗在刪除舊明細前就返回，不影響既有入帳明細

## 使用片段

`steps/ar/carry/`：`新增已繳款對帳單明細`、`啟動第二階段簽核`、`簽核至會計一關`、`查詢入帳明細`、`查詢入帳主檔清單`、`重產入帳明細`、`檢核入帳明細`、`編輯入帳明細`

## 缺測資

未設對應環境變數或對帳單已用完 → skip（DATA_NOT_AVAILABLE）。

## 人工補充

### 需修正（2026-10-07 計畫）

- 進度：需修正｜KG-15
- 同 generate-carry：`query-carry-detail` 讀 `data.heads`
- N1／N3／N5／N6：改以 Finance 1 待簽人（＋管理角色）呼叫 regenerate／update；申請人會被拒且訊息可能不含 rno
- N3 AR01：重產預期 NoNeedPost；權限檢查在錯誤訊息之前
- Posted 鎖定案例需 SQL seed；測完 cleanup
- 單據紀錄：各 N 案例結束狀態寫入 ledger notes
