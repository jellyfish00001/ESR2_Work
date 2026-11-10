# 客戶主碼kafka資料抓取

> 來源：`ERS 2.0 線上繳款需求規格書.docx` · Word 章節：`客戶主碼kafka 資料抓取` · 同步：`2026-11-05`
> 欄位總表旁證：[`DB Table 規格文件.md`](./DB%20Table%20規格文件.md)
> 關聯頁面：[`客戶代碼主檔`](./客戶代碼主檔.md)（查詢／下載讀同一主表）

### Job Name：

### 頻率

- 每天AM4:00

### 功能說明

- Topic：whq.sap.sd.ww_customer_master
- 每次觸發就從sub_sd_customer中KTOKD= Z001,Z005,Z006, Z007,Z009依照下表全刪全存，以KUNNR為key，沒有就新增，有就修改的方式 存入ar_sys_sd_customer

| sub_sd_customer 欄位 | ar_sys_sd_customer欄位 | 注意事項 |
| --- | --- | --- |
| KUNNR | customer_code | 不足10碼向左補0 |
| NAME1 | customer_name |  |
| KTOKD | account_group |  |
| BUKRS | company_code |  |
| ERDAT | created_date |  |
| LOEVM | IS_block |  |
| COUNTRY | country_key |  |
| STCEG | vat_no |  |

---

## 實作釐清

與上方規格原文分開；以下為既有實作筆記（同步時保留）。

- 本檔為 `2026-09-15` 自 Word 新章節建立；**無獨立 UI／menukey**（資料消費端見 [`客戶代碼主檔`](./客戶代碼主檔.md)）
- 現況管線（與 Word Kafka 章節**尚未對齊**）：
  1. `DSPInfoSyncJob` → `VcfCustomerSyncDomainService.DownloadAndSync`
  2. 訂閱／HTTP（設定節 `VcfCustomer:*`；訂閱名規格仍寫 `vcf-customer-general-data-ww`）→ upsert `sub_sd_customer`（`KUNNR`／`NAME1`／`KTOKD`）
  3. `CALL procedure_sub_sd_customer_to_ar_sys_sd_customer()` → 主表 `ar_sys_sd_customer`
- Entity／Repository：`SubSdCustomer`／`ISubSdCustomerRepository`（含 `UpsertByKunnrAsync`、`SyncToMain`）
- 與 Word 差距（待釐清後再增量）：
  - Topic `whq.sap.sd.ww_customer_master`、每天 AM 4:00 尚未見獨立 Kafka consumer／Cron 對應
  - KTOKD 僅 `Z001,Z005,Z006,Z007,Z009` 過濾後寫主表（`2026-09-30` Word 加 `Z005`）：C# 未見 KTOKD 過濾，procedure 是否已實作需對庫確認
  - `2026-10-06` Word：寫主表方式由「全刪全存」改為**以 `KUNNR` 為 key 的 upsert**（沒有就新增、有就修改）
  - `2026-10-06` Word 新增 5 欄對照：`BUKRS→company_code`、`ERDAT→created_date`、`LOEVM→IS_block`、`COUNTRY→country_key`、`STCEG→vat_no`；`SubSdCustomer` 只有 KUNNR／NAME1／KTOKD，`ArSysSdCustomer` 只有 customer_code／customer_name／account_group → **兩張表都要加欄位**（含 DB、Entity、DTO、procedure）
  - 下游依賴：`IS_block` 供 [`繳款事項維護`](./繳款事項維護.md)／[`繳款單開立`](./繳款單開立.md) 客戶代碼過濾；`company_code`／`vat_no` 供 [`客戶代碼主檔`](./客戶代碼主檔.md) 顯示與篩選
  - `2026-10-07` 對 dev 庫確認：兩張表 5 欄皆已建（`sub_sd_customer`：`bukrs`／`erdat`／`loevm`／`country`／`stceg`；`ar_sys_sd_customer`：`company_code`／`created_date`／`is_block`／`country_key`／`vat_no`），但主表 288 筆新欄位**全為空** → 下游頁面已可用，等本 task 的抓數／upsert 寫入值
  - `customer_code` 不足 10 碼向左補 0：應用層未見明確 pad
  - `2026-09-21` Word 新增對照：`KTOKD` → `ar_sys_sd_customer.account_group`；主表／procedure 是否已有欄位需對齊
- 暫存／主表欄位詳見 [`DB Table 規格文件.md`](./DB%20Table%20規格文件.md) 之 `sub_sd_customer`、`ar_sys_sd_customer`
- scripts 仍有舊名 `procedure_sub_vcf_customer_to_ar_sys_vcf_customer.sql`；執行時呼叫名為 `procedure_sub_sd_customer_to_ar_sys_sd_customer`（需與 DB 實際物件對齊）

---

## Plan 執行狀態

> **說明**：`Plan初版`／`部分初版` = 已跑過實作 Plan、repo 有初版碼，**不代表規格完工**。`尚未Plan` = 尚無對應實作 Plan／無頁面初版。`規格未完` = Word 正文不足，暫不宜開實作 Plan。

| 項目 | 內容 |
| --- | --- |
| 狀態 | `部分初版` |
| 判定依據（2026-10-06） | 已有 DSP／HTTP → `sub_sd_customer` → procedure 初版；與 Word Kafka／KTOKD／補碼不一致；規格同步 `2026-10-06` 改 upsert＋新增 5 欄（2026-10-07：欄位已建、尚未寫入值） |
| 後續建議 | 欄位已建；先補抓數寫入 5 欄與 procedure 以 KUNNR upsert（目前主表新欄位皆空）；再釐清 Kafka topic 來源、KTOKD 過濾、補 0、排程時刻 |
