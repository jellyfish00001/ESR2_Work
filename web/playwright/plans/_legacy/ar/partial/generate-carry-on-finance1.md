# generate-carry-on-finance1（進入會計一關產生入帳明細）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | generate-carry-on-finance1.spec.ts |
| 原中文名稱 | 進入會計一關產生入帳明細 |
| 說明 | WHQ Paid（QR）單選對帳單送出，第一階段核准後啟動第二階段，簽到 Finance 1 待簽時斷言已產生入帳明細 |
| 各 test 原中文標題 | `@ar @partial @carry generate carry on entering Finance 1` → `進入會計一關產生入帳明細` |

> 對應：`ar/partial/generate-carry-on-finance1.spec.ts`

## 前置

1. 先跑 `upload-whq-qr-statement.spec.ts` 上傳 `.cursor/temp/test-data/files/whq-qr-statement-202610.xlsx`（3 筆 `AGENT-TEST-QR-`，交易日 2026-10-03／04）
2. 每筆對帳單綁定後即 posted，只能用一次；3 筆用完需重產上傳檔（改 merchantOrderNo）再上傳

## 步驟

1. 申請人開立：WHQ／二維碼支付／CPBG NB/DT（AR02）／Paid
2. 新增明細：依交易日查已繳款單據，勾選 `AGENT-TEST-QR-` 列（帶入金額與 stmt_id）
3. 送出 → 第一階段依待簽人連續同意至無待簽人（Paid 單 head 仍為 pending_approval，不會變 approved）
4. `POST /api/ArPaymentApproval/stage2` 啟動第二階段 → 承辦 2nd 同意 → 停在 Finance 1 待簽（不可用「連續同意至核准」，會連 Finance 1 一起簽掉）
5. `GET /api/ArCashCarry/detail` 斷言：有資料、rno 相符、postStatus=Unposted、actamt1／actamt2 借貸平衡（TW 0 位小數）；回傳內容附加為 `carry-before-finance1.json`
6. 切 Finance 1 待簽人同意（含 validate）→ 斷言 ch 與每筆 cd 的 acctant 等於同意人工號

設 `ERS_CARRY_RNO=<rno>` 可沿用尚未過 Finance 1 的既有 Paid 單續跑（不再消耗對帳單）。

## 使用片段

`steps/ar/carry/`：`新增已繳款對帳單明細`、`啟動第二階段簽核`、`簽核至會計一關`、`查詢入帳明細`、`斷言入帳借貸平衡`

## 缺測資

無可選 `AGENT-TEST-QR-` 對帳單列 → skip（DATA_NOT_AVAILABLE）。

## 人工補充

### 需修正（2026-10-07 計畫）

- 進度：需修正｜對照 [TEST-PLAN.md](../TEST-PLAN.md)／KG-15
- `steps/ar/carry/query-carry-detail.ts`：改讀 API `data.heads`（勿當陣列）
- 斷言身分：Finance 1 待簽人且具繳款管理角色（申請人 Admin 不足以 canView）
- 對帳單：跑前補 AGENT-TEST-QR；取消綁定不會還原 unposted（KG-07）
- 單據紀錄：結束應為 ST-S2-F1／ST-CARRY-UNPOSTED；簽核意見改 `[PW …]` 格式（建腳本階段）
