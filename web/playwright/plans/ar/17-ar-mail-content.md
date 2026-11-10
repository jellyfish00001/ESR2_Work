# ar-mail-content（繳款信件內容與格式 — 全 16 mailtype）

> 流程：AR module 16 種皆需可觸發並驗 maillog；UI 信種另於 DEV Outlook `ERS_DEV` 截圖
> CN 公司固定 **WZS**；TW=**WHQ**
> 審核：全信種方案 A（2026-11-05）；案例 `approved`／腳本完成改 `scripted`

## 範圍

| mt | 名稱 | 觸發 | 備註 |
|---:|---|---|---|
| 1 | NextApply | UI 送出／同意 | |
| 2 | FinishApply | UI 簽至 Approved | |
| 3 | RejectApply | UI 駁回 | |
| 4 | Payment | Paid 同步 Job／狀態落定 | |
| 5 | PaymentPending | 未繳催辦 Job | |
| 6 | Canceled | UI 取消 | |
| 7 | SapError | OutArSap Job | |
| 8 | Remind | 非 UI SUP | known-gap UI |
| 9 | ConfirmPostedApprove | 入帳結果同意 | |
| 10 | ConfirmPostedReject | 入帳結果駁回 | |
| 11 | OverThreeDayRemind | 逾時催辦 | |
| 15 | ReturnApply | UI 返回 | |
| 16 | NotifyPostingFail | 拋 SAP 失敗 Job | |
| 17 | ReminderPostedFail | 入帳失敗提醒 Job | |
| 24 | ArVirtualAccount | TW 產 VA；CN 負向 | |
| 25 | ArMakeupShortfall | UI 補繳 | |

- 程式：`ArMailDomainService`（module=AR）＋上述呼叫點
- 驗收：maillog remark／主旨／mailContent＋deep link（`assert-mail-links`）；VA／Makeup 另驗金額／QR
- 禁止：以 API 代替畫面做 submit／approve／reject／cancel／makeup／return（Job／SUP 除外；seed 前置除外）

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 remark | 狀態 | 腳本 |
|---|---|---|---|---|---|
| MAIL-01 | TW NextApply | WHQ 開立送出 | NextApply | `scripted` | `[MAIL-01] @ar @scenario TW NextApply after submit` |
| MAIL-01C | CN NextApply | WZS 開立送出 | NextApply | `scripted` | `[MAIL-01C] @ar @scenario CN NextApply after submit` |
| MAIL-02 | TW FinishApply | WHQ 簽至 Approved | FinishApply | `scripted` | `[MAIL-02] @ar @scenario TW FinishApply after approved` |
| MAIL-02C | CN FinishApply | WZS 簽至 Approved | FinishApply | `scripted` | `[MAIL-02C] @ar @scenario CN FinishApply after approved` |
| MAIL-03 | TW RejectApply | WHQ UI 駁回 | RejectApply | `scripted` | `[MAIL-03] @ar @scenario TW RejectApply after reject` |
| MAIL-03C | CN RejectApply | WZS UI 駁回 | RejectApply | `scripted` | `[MAIL-03C] @ar @scenario CN RejectApply after reject` |
| MAIL-04 | TW Payment | Paid 落定 | ArPayment | `approved` | `[MAIL-04]` |
| MAIL-04C | CN Payment | WZS Paid | ArPayment | `approved` | `[MAIL-04C]` |
| MAIL-05 | TW PaymentPending | 未繳催辦 | ArPaymentPending | `approved` | `[MAIL-05]` |
| MAIL-05C | CN PaymentPending | WZS 未繳催辦 | ArPaymentPending | `approved` | `[MAIL-05C]` |
| MAIL-06 | TW Canceled | QRY-44 UI 取消 | CanceledEmail | `scripted` | `[QRY-44] @ar @scenario cancel mail placeholders rno name remark` |
| MAIL-06C | CN Canceled | WZS UI 取消 | CanceledEmail | `scripted` | `[MAIL-06C] @ar @scenario CN CanceledEmail after cancel` |
| MAIL-07 | TW SapError | SAP 錯誤 Job | ArSapError | `approved` | `[SUP-MAIL-07]` |
| MAIL-07C | CN SapError | 同上 WZS | ArSapError | `approved` | `[SUP-MAIL-07C]` |
| MAIL-08 | Remind UI | — | known-gap | `known-gap` | |
| MAIL-09 | TW ConfirmPostedApprove | 入帳結果同意 | ArConfirmPostedApprove | `approved` | `[MAIL-09]` |
| MAIL-09C | CN ConfirmPostedApprove | WZS | ArConfirmPostedApprove | `approved` | `[MAIL-09C]` |
| MAIL-10 | TW ConfirmPostedReject | 入帳結果駁回 | ArConfirmPostedReject | `approved` | `[MAIL-10]` |
| MAIL-10C | CN ConfirmPostedReject | WZS | ArConfirmPostedReject | `approved` | `[MAIL-10C]` |
| MAIL-11 | TW OverThreeDay | 逾時催辦 | ArOverThreeDayRemind | `approved` | `[SUP-MAIL-11]` |
| MAIL-11C | CN OverThreeDay | WZS | ArOverThreeDayRemind | `approved` | `[SUP-MAIL-11C]` |
| MAIL-15 | TW ReturnApply | WHQ UI 返回 | ReturnApply | `scripted` | `[MAIL-15] @ar @scenario TW ReturnApply after return` |
| MAIL-15C | CN ReturnApply | WZS UI 返回 | ReturnApply | `scripted` | `[MAIL-15C] @ar @scenario CN ReturnApply after return` |
| MAIL-16 | NotifyPostingFail | Job | ArNotifyPostingFail | `approved` | `[SUP-MAIL-16]` |
| MAIL-17 | ReminderPostedFail | Job | ArReminderPostedFail | `approved` | `[SUP-MAIL-17]` |
| MAIL-24 | TW VA | 產 VA | ArVirtualAccount | `approved` | `[MAIL-24]` |
| MAIL-24C | CN 無 VA | 同意後無 VA 信 | （無） | `approved` | `[MAIL-24C]` |
| MAIL-25 | TW Makeup | UI 補繳 | ArMakeupShortfall | `scripted` | `[APV-52] @ar @partial makeup closes later steps without restarting Stage2` |
| MAIL-25C | CN Makeup | WZS UI 補繳 | ArMakeupShortfall | `approved` | `[MAIL-25C]` |
| SUP-MAIL-08 | Remind 抽樣 | 非 UI RemindMail | （催簽） | `approved` | `[SUP-MAIL-08]` |

## 共用

- helpers：`steps/ar/mail/query-maillog.ts`、`assert-mail-links.ts`、`assert-twqrp.ts`、`click-makeup.ts`
- 截圖：`.cursor/temp/screenshots/mail-outlook/{case}-{rno}.png`
- dump：`.cursor/temp/mail-compare/runtime/`
