# api-approve-then-check-va（API核准後查VA）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | api-approve-then-check-va.md |
| 原中文名稱 | API核准後查VA |
| 說明 | API 核准後查 VA（已過時說明，無 spec） |
| 各 test 原中文標題 | （無 spec） |


> **已過時**：開立頁唯讀態已掛 `app-ar-payment-sign-off`（同意／駁回／返回）。請勿再用「沒有同意按鈕」當前提。

## 正式路徑（建議）

1. UI 劇本：`@ar @scenario submit then approve`（或 `簽核同意後TW虛擬帳號`）
2. 同意後以 `ArPaymentSlip/query`／開立頁斷言 `bank_account`／QR 預覽
3. ledger：`expectedStatus=approved`（或仍 `pending_approval` 若尚有主管關）
4. 後續：`@ar @scenario after approve approved query read-only`、`@ar @scenario after approve issue page QR preview`

## 查庫（可選）

- head.`status`、detail.`bank_account`（TW 產號關後才有；非 TW 不應有）

## 刻意不做

- 本說明不驗證寄信內容／附件
- 入賬 Post／Reverse 另見半套入賬腳本

## 相關

- tasks：`簽核流程.md`、`富邦銀行虛擬帳號QR.md`
- 劇本：`specs/ar/scenario/submit-then-approve.spec.ts`
