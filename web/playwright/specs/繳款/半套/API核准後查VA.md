# API 核准後查 VA／發信（過時半套說明 → 改指正式 UI 同意）

> **已過時**：開立頁唯讀態已掛 `app-ar-payment-sign-off`（同意／駁回／返回）。請勿再用「沒有同意按鈕」當前提。

## 正式路徑（建議）

1. UI 劇本：`開立送出後同意`（或 `簽核同意後TW虛擬帳號`）
2. 同意後以 `ArPaymentSlip/query`／開立頁斷言 `bank_account`／QR 預覽
3. ledger：`expectedStatus=approved`（或仍 `pending_approval` 若尚有主管關）
4. 後續：`同意後已簽核查詢與唯讀`、`同意後開立頁QR預覽`

## 查庫（可選）

- head.`status`、detail.`bank_account`（TW 產號關後才有；非 TW 不應有）

## 刻意不做

- 本說明不驗證寄信內容／附件
- 入賬 Post／Reverse 另見半套入賬腳本

## 相關

- tasks：`簽核流程.md`、`富邦銀行虛擬帳號QR.md`
- 劇本：`specs/繳款/劇本/開立送出後同意.spec.ts`
