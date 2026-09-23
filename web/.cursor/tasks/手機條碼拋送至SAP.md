# 手機條碼拋送至SAP

> 來源：`ERS 2.0 線上繳款需求規格書.docx` · Word 章節：`手機條碼拋送至SAP` · 同步：`2026-09-23`
> 欄位總表旁證：[`DB Table 規格文件.md`](./DB%20Table%20規格文件.md)

### 頻率

- 每天PM3:55

### 功能說明

- 每次觸發先將pub_airflow_barcode所有資料isdeleted設為true
- 然後將ar_sys_barcode reported_flag = N and isdeleted = false且emplid需檢查為在職，新增進pub_airflow_barcode
- 欄位關係如下表

| ar_sys_barcode 欄位 | pub_airflow_barcode欄位 | 注意事項 |
| --- | --- | --- |
| emplid | emplid | 需在職 |
| barcode_id | barcodeid |  |

---

## 實作釐清

- 本檔為 `2026-09-15` 自 Word 新章節建立；請補 menukey／UI／API／排程實作位置

---

## Plan 執行狀態

> **說明**：`Plan初版`／`部分初版` = 已跑過實作 Plan、repo 有初版碼，**不代表規格完工**。`尚未Plan` = 尚無對應實作 Plan／無頁面初版。`規格未完` = Word 正文不足，暫不宜開實作 Plan。

| 項目 | 內容 |
| --- | --- |
| 狀態 | `尚未Plan` |
| 判定依據（約 2026-09-16） | Word 已有頻率、在職過濾與欄位對照表；尚無 Job 初版 |
| 後續建議 | 規格已夠，可排實作 Plan |
