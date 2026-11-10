# SAP自動入帳拋送

> 來源：`ERS 2.0 線上繳款需求規格書.docx` · Word 章節：`SAP自動入帳拋送` · 同步：`2026-11-05`
> 欄位總表旁證：[`DB Table 規格文件.md`](./DB%20Table%20規格文件.md)

### Job Name：SendArToSapJob(發送)、HandleArSapDataJob (拋送)

### 頻率

- 每天從00:00 每5分觸發

### 功能說明

#### Document type 判斷

- ar_cash_carryhead.rno可以查出ar_payment_head 若是ar_payment_head.cdate 的YYYYMM為【填單年月】不等於ar_payment_detail中對帳單內的交易時間(通常是txn_time)的年月此為【收款年月】，就為SA，反之為DR
- EAI 規格文件位置：ERS & SAP Mapping Table.xlsx

#### Document type – DR

- 轉換邏輯規格文件：轉換邏輯規格，sheet [DR規則討論] ，資料來源可以參 DR轉換邏輯
- 如果申請公司別的為TW (WHQ+WIH)、WZS，將現在日期時間放入BLDAT，WCD、WCQ、WVN則是將ar_cash_carryhead.postdate放入BLDAT
- 將ar_cash_carryhead. post_status為 Unposted的ar_cash_carryhead & ar_cash_carrydetail資料放入tibcoeai下的insap_ers_ar_post_header
- 不限申請公司別，需要將當下時間寫回ar_cash_carryhead的postdate
- 申請公司別的為WZS、WCD、WCQ、WVN時，需要將當下時間寫回 ar_cash_carrydetail的baslindate

#### Document type – SA

- 大部分內容參考ERS2.0 請款的作法
- 不同的部分請參考轉換邏輯規格文件：轉換邏輯規格，sheet [SA規則討論]，資料來源可以參考 SA轉換邏輯

---

## 實作釐清

- 本檔為 `2026-09-16` 自 Word 新 Job 章節建立；無獨立 UI／menukey
- 拋送目標：`tibcoeai.insap_ers_ar_post_header`；DR／SA 依填單年月 vs 收款年月
- 請款模組既有 SAP 拋送可當 reference，差異以本檔 Assignment／Line Text 為準
- `2026-09-30` Word：
  - 新增 EAI 規格 `ERS & SAP Mapping Table.xlsx`、轉換邏輯 sheet [DR規則討論]／[SA規則討論]（**兩份外部檔未放入 repo**，開做前需取得）
  - DR 的 BLDAT：TW（WHQ+WIH）、WZS 放現在日期時間；WCD／WCQ／WVN 放 `ar_cash_carryhead.postdate`
  - SA Assignment／Line Text 細節移至新章節 [`入賬明細轉換邏輯`](./入賬明細轉換邏輯.md)
- `2026-10-05` Word：拋送時回寫—TW（WHQ+WIH）、WZS 把當下時間寫回 `ar_cash_carryhead.postdate`／`docdate`；WZS、WCD、WCQ、WVN 把當下時間寫回 `ar_cash_carrydetail.baslindate`（與 `入賬明細轉換邏輯` DR 表一致）
- **2026-10-13 程式審查**（本章 Word 未改；非本人 commit `26b514493`、`3ed588e27`，10/9～10/12）：
  - 已有初版：`SendArToSapJob`（已註冊）→ `ArCashCarryHeadDetailDomainService.ProcessSingleRnoAsync`：取 approved 單的 Unposted ch，依 `Doctyp` 呼叫 DR／SA 預存程序寫 EAI；`HandleArSapDataJob` 處理 SAP 回傳（`OutArSapMessage` 新表＋migration）、失敗通知信
  - 日期回寫：ch `postdate` 空時補公司時區當下時間；`docdate`、cd `baslindate` 回寫仍是 `TODO`
  - BLDAT 在預存程序內組，repo 看不到，無法核對 TW／WZS 放現在時間、其他放 postdate
  - 與 [`入賬明細轉換邏輯`](./入賬明細轉換邏輯.md) 10/13 衝突：該章改 TW、WZS ch `docdate`＝`h.cdate`，本章仍寫拋送時把當下時間寫回 docdate，需確認以哪個為準

---

## Plan 執行狀態

> **說明**：`Plan初版`／`部分初版` = 已跑過實作 Plan、repo 有初版碼，**不代表規格完工**。`尚未Plan` = 尚無對應實作 Plan／無頁面初版。`規格未完` = Word 正文不足，暫不宜開實作 Plan。

| 項目 | 內容 |
| --- | --- |
| 狀態 | `部分初版` |
| 判定依據（2026-10-19） | 拋送 Job（`SendArToSapJob`）、SAP 回傳處理（`HandleArSapDataJob`）、失敗通知已有初版且皆已註冊（非本人）；10/19 Word 改「不限公司別回寫 postdate、不再回寫 docdate」，docdate 衝突解除；postdate 空才補當下時間、cd `baslindate` 非 TW 寫當下時間皆已對齊；BLDAT 在預存程序內無法核對 |
| 後續建議 | 等 #26 CN postdate 改放空後串測確認拋送時一律寫當下時間；取得預存程序與 Mapping Table 核對 BLDAT；有入賬明細後串測 Post Review |
