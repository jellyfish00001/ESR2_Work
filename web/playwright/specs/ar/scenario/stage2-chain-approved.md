# Stage7 第二階段核准鏈

## 名稱對照

| 項目 | 名稱／說明 |
|---|---|
| 英文檔名 | `stage2-chain-approved.spec.ts` |
| 中文名稱 | 自建單第二階段核准與 AR01 系統結案 |
| APV-11 | 第二次承辦、會計一、會計二依序同意至核准 |
| APV-12 | 現金第二階段資金關產生並可同意（停在會計一） |
| APV-14 | AR01 第二階段由 system 結案且無入帳主檔 |

## Exact Test Titles

- `[APV-11] @ar @scenario stage2 chain PIC2 Finance1 Finance2 to approved`
- `[APV-12] @ar @scenario CASH stage2 Fund approval`
- `[APV-14] @ar @scenario AR01 system closes stage2 NoNeedPost without carry`

## 步驟與斷言

1. 切至既有申請人，查詢 `/api/ArSysPaymentItem/query` 所有分頁
2. APV-11：Finance 1 進關即產入帳，需「事項客戶代碼＋綁定對帳單」，stub Paid 無對帳單會被 `ArCashCarry-NotGenerated` 擋
   - 事項：沿用或新增 `AGENT-TEST APV11 Finance2`（複製 WHQ `CPBG NB/DT`，Finance2＝`ERS_AR_APPROVER_EMPLID`）；CPBG 客戶不在客戶主檔時改用第一個未凍結客戶
   - UI 開 Paid 單（二維碼支付），明細綁 `AGENT-TEST-QR-BNK`（2026-01-15，由 BNK-01 上傳）；無可用對帳單 → `DATA_NOT_AVAILABLE`
   - 送出後連續同意至 Finance 1，斷言末三關為 PIC2／Finance 1／Finance 2、指派人符合主檔、已產入帳；再以實際指派人 UI 同意 Finance 1、Finance 2 至 approved
3. APV-12：AR03＋`CASH`，沿用 `seedPendingApproval`＋stub Paid＋`/stage2`
   - WHQ 無 Fund／Treasury／Treasure 簽核人時，以 `/api/ArApprover/add` 暫加 `Treasure`（AGENT-TEST，finally 刪除；殘留的 AGENT-TEST 列下次自動回收）
   - 斷言 Stage2 含 `Fund` 關，Fund、PIC2 經實際指派人 UI 同意，Finance 1 轉 pending；之後 finally 駁回清理
4. APV-14：AR01，人工同意 Stage1；Stage2 全由 `system` 以 `NoNeedPost` 結案、head approved
   - 入帳檢視限本單簽核人，system 結案無人可看：`canView=false` 時加 `manual-check` 註記，以唯讀 DB 確認 `ar_cash_carryhead` 無資料
5. `/api/ArApprover/query` 的 `category`／`step_name` 未帶會被當成精確 null 比對，查全部需帶 `-1`

## Own Seed 與清理

- 每案 try/finally，只處理本案 save 捕捉或送出回傳的 rno
- 未完成 pending 單：換至目前 pending 關實際指派人，以 reject API 駁回並確認 rejected
- 已 approved：保留，ledger notes 登錄 `ST-APPROVED` 與 `checksComplete`
- AGENT-TEST 事項（APV-11）保留供重跑與已核准單引用；暫加簽核人（APV-12）一律移除

## 執行方式

```text
npx playwright test --project=chromium specs/ar/scenario/stage2-chain-approved.spec.ts --workers=1
```

APV-11 每次消耗一筆 `AGENT-TEST-QR-BNK` 對帳單
