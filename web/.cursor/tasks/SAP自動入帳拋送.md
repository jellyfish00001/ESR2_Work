# SAP自動入帳拋送

> 來源：`ERS 2.0 線上繳款需求規格書.docx` · Word 章節：`SAP自動入帳拋送` · 同步：`2026-09-23`
> 欄位總表旁證：[`DB Table 規格文件.md`](./DB%20Table%20規格文件.md)

### 頻率

- 每天從00:00 每5分觸發

### 功能說明

#### Document type 判斷

- ar_cash_carryhead.rno可以查出ar_payment_head 若是ar_payment_head.cdate 的YYYYMM為【填單年月】不等於ar_payment_detail中對帳單內的交易時間(通常是txn_time)的年月此為【收款年月】，就為SA，反之為DR

#### Document type – DR

- 將ar_cash_carryhead. post_status為 Unposted的ar_cash_carryhead & ar_cash_carrydetail資料放入tibcoeai下的insap_ers_ar_post_header

#### Document type – SA

- 大部分內容參考ERS2.0 請款的作法，以下僅列出不同之處
- Assignment：
- 一般情況：

| 借方 | ar_payment_head.payment_subject + ar_payment_detail中對帳單內的交易時間月日 |
| --- | --- |
| 貸方 | 用ar_payment_head.payment_type &  ar_payment_head. payment_subject找到ar_sys_payment_item，顯示 ar_sys_payment_item.gl_account |

- 維護事項客製模組(註) 為A09：

| 借/貸方 | "XINZI"+【收款年月】 + "-" + ar_cash_carryhead.company |
| --- | --- |

- Line Text：
- 一般情況：

| 借/貸方 | 【收款年月】+ ” ” + “收” + ar_payment_detail.payer_name +”繳” +ar_payment_head. payment_subject |
| --- | --- |

- 維護事項客製模組(註) 為A09：

| 借/貸方 | 【填單年月】+"繳回"+【收款年月】+ ar_payment_head. payment_subject +"-"+ ar_cash_carryhead .bank + ar_cash_carryhead.company |
| --- | --- |

(註) 用ar_payment_head.payment_type &  ar_payment_head. payment_subject找到ar_sys_payment_item，ar_sys_payment_item.payment_subject_module就是該明細的維護事項客製模組

---

## 實作釐清

- 本檔為 `2026-09-16` 自 Word 新 Job 章節建立；無獨立 UI／menukey
- 拋送目標：`tibcoeai.insap_ers_ar_post_header`；DR／SA 依填單年月 vs 收款年月
- 請款模組既有 SAP 拋送可當 reference，差異以本檔 Assignment／Line Text 為準

---

## Plan 執行狀態

> **說明**：`Plan初版`／`部分初版` = 已跑過實作 Plan、repo 有初版碼，**不代表規格完工**。`尚未Plan` = 尚無對應實作 Plan／無頁面初版。`規格未完` = Word 正文不足，暫不宜開實作 Plan。

| 項目 | 內容 |
| --- | --- |
| 狀態 | `尚未Plan` |
| 判定依據（約 2026-09-16） | Word 新章節／本次同步新建；尚無對應頁面初版 |
| 後續建議 | 依優先序排實作 Plan |
