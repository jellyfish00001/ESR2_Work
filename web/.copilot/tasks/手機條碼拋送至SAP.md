# 手機條碼拋送至SAP

> 來源：`ERS 2.0 線上繳款需求規格書.docx` · Word 章節：`手機條碼拋送至SAP` · 同步：`2026-11-05`
> 欄位總表旁證：[`DB Table 規格文件.md`](./DB%20Table%20規格文件.md)

### Job Name：PubBarcodeSyncJob

### 頻率

- 每天PM3:55

### 功能說明

- 每次觸發先將pub_airflow_barcode所有資料isdeleted設為true(PS：不論本次有沒有要新增)
- 然後將ar_sys_barcode reported_flag = N and isdeleted = false且emplid需檢查為在職，新增進pub_airflow_barcode
- 新增完畢後將ar_sys_barcode.reported_flag設為Y
- 欄位關係如下表

| ar_sys_barcode 欄位 | pub_airflow_barcode欄位 | 注意事項 |
| --- | --- | --- |
| emplid | emplid | 需在職 |
| barcode_id | barcodeid |  |

---

## 實作釐清

- 本檔為 `2026-09-15` 自 Word 新章節建立；無獨立 UI／menukey
- 現況（非本人，2026-10-13 審查）：`PubBarcodeSyncJob`（`ERSJobModule` 已註冊）→ `PubAirflowBarcodeDomainService.PubBarcodeSync` → `PubAirflowBarcodeRepository.SyncMobileBarcode` 只執行 DB 預存程序 `procedure_ar_sys_barcode_to_pub_airflow_barcode()`
- 預存程序原始碼**不在 repo**，無法核對 Word 規則；排程（每天 PM 3:55）在 hangfire 設定，repo 未見
- `2026-10-13` Word 補兩點，需到 DB 確認預存程序是否已做：
  - 每次觸發都先把 `pub_airflow_barcode` 全部 `isdeleted = true`（不論本次有沒有要新增）
  - 新增完畢後把 `ar_sys_barcode.reported_flag` 設為 `Y`

---

## Plan 執行狀態

> **說明**：`Plan初版`／`部分初版` = 已跑過實作 Plan、repo 有初版碼，**不代表規格完工**。`尚未Plan` = 尚無對應實作 Plan／無頁面初版。`規格未完` = Word 正文不足，暫不宜開實作 Plan。

| 項目 | 內容 |
| --- | --- |
| 狀態 | `部分初版` |
| 判定依據（2026-10-13） | Job 已註冊（非本人），邏輯全在 DB 預存程序、repo 看不到；10/13 Word 新增「一律先全刪」與「新增後回寫 `reported_flag = Y`」無法從程式碼確認 |
| 後續建議 | 向負責同仁取得預存程序定義（或唯讀查 DB）核對在職過濾、全刪、`reported_flag` 回寫；預存程序建議納入 repo／migration 管理 |
