# 富邦收款資料抓取Job

> 來源：`ERS 2.0 線上繳款需求規格書.docx` · Word 章節：`富邦收款資料抓取Job` · 同步：`2026-11-05`
> 欄位總表旁證：[`DB Table 規格文件.md`](./DB%20Table%20規格文件.md)

### Job Name： Fubon_PaymentInfoJob

### 頻率

- 每天每小時每20分

### 功能說明

- 抓取指定資料夾內當天日期的10942_YYYYMMDD(當天日期).TXT
- 抓出資料庫cdate 為今天的就為【既存資料】
- 每一行字串比對，比對當行字串不在存於【既存資料】的line_content中且就依下表新增，若沒有就跳過
- 當有新增就 將10942_YYYYMMDD(當天日期).TXT 並存進minIO，路徑為
- FubonPayment/{yyyyMMdd}/{yyyyMMddHHmmssfff}_{filename}
- 以下文件字節從1開始，程式撰寫請留意

| ftp 文件內容 | ar_bank_fubon欄位 | 注意事項 |
| --- | --- | --- |
|  | line_content | 抓取當行字串 |
| 字節 72 取 14碼 | txn_time | YYYYMMDDHHmmSS |
| 字節 41取 16碼 | bank_account |  |
| 字節 26 取 15碼 | amount | 整數取13碼後2碼是小數 |

---

## 實作釐清

- 本檔為 `2026-09-15` 自 Word 新章節建立；無獨立 UI／menukey
- 現況（非本人）：`Fubon_PaymentInfoJob`（`ERSJobModule` 已註冊）→ `FubonPaymentDataDomainService.FubonPaymentDataSync`
  - SFTP 目錄 `/download/A0000120/10942_Wistron`；已存在 `file_name` 略過
  - 解析：`Substring(71,14)` txn_time（`yyyyMMddHHmmss`）、`Substring(40,16)` bank_account、`Substring(25,15)` amount—與 `2026-09-30` Word（字節從 1 起：72 取 14、41 取 16、26 取 15）位移一致
- 與 Word 差距：
  - Word 寫「字節」，程式以 UTF-8 讀檔後用**字元** `Substring`；檔內若有非 ASCII 會錯位（需確認銀行檔編碼）
  - 頻率「每小時每 20 分」屬 hangfire 設定（`hangfire:jobs`），repo 未見對應 cron 值
- `2026-10-06` Word 改為「同一檔一天多次追加」的處理方式，與現況對照：

| Word 變更 | 現況 | 判定 |
| --- | --- | --- |
| 只抓當天的 `10942_YYYYMMDD.TXT` | 列整個目錄所有檔 | **待改** |
| 原檔存 MinIO：`FubonPayment/{yyyyMMdd}/{yyyyMMddHHmmssfff}_{filename}` | 已上傳 MinIO，但路徑為 `FubonPayment/{yyyyMMdd}/{filename}`（缺時間戳前綴，同檔多次抓取會覆蓋） | **待改** |
| 去重改「逐行比對」：`cdate` 為今天的資料＝既存資料，當行字串不在既存 `line_content` 才新增 | 以 `file_name` 判斷整檔已處理就略過（同檔追加的新行會漏抓） | **待改** |
| 欄位 `file_name` 改為 `line_content`（存整行字串） | Entity 有 `file_name`、無 `line_content` | **待改**（需加欄位） |

- 安全備註：`FubonPaymentDataDomainService` 內 SFTP 帳密寫死在程式碼，且會印到 Console；`appsettings` 也有明文密碼—建議改讀設定／機密管理

### 2026-10-13 Word 更新＋程式審查

10/12～10/13 非本人 commit（`aafa10f16` 調整富邦 job、`ed5699059` 調整 fubon table）已把 10/6 的四項待改都補上，對照 10/13 Word：

| Word 規則 | 現況 | 判定 |
| --- | --- | --- |
| 只抓當天 `10942_YYYYMMDD.TXT` | 檔名不符當天即略過 | 已對齊 |
| 以今天 `cdate` 的 `line_content` 為既存資料逐行去重 | `GetTodayLineContents` 後逐行比對，`ArBankFubon` 已改存 `line_content` | 已對齊 |
| （10/13）有新增才把原檔存 MinIO，路徑 `FubonPayment/{yyyyMMdd}/{yyyyMMddHHmmssfff}_{filename}` | 該檔有新行才上傳，路徑含時間戳 | 已對齊 |
| （10/13）amount 15 碼＝整數 13 碼＋小數 2 碼 | `Substring(25,15)` 後除以 100 | 已對齊 |

- 仍有差距：同一次讀檔內若有完全相同的兩行，兩行都會新增（只比對 DB 既存，未比對本輪待新增清單）；字節 vs 字元與編碼問題同上
- 安全備註仍在：程式註解留有 SFTP 明文帳密，且連線前把密碼印到 Console

---

## Plan 執行狀態

> **說明**：`Plan初版`／`部分初版` = 已跑過實作 Plan、repo 有初版碼，**不代表規格完工**。`尚未Plan` = 尚無對應實作 Plan／無頁面初版。`規格未完` = Word 正文不足，暫不宜開實作 Plan。

| 項目 | 內容 |
| --- | --- |
| 狀態 | `部分初版` |
| 判定依據（2026-10-13） | Job 已註冊（非本人）；10/6、10/13 Word 規則（當天檔、`line_content` 逐行去重、有新增才存 MinIO 含時間戳、金額 2 位小數）皆已對齊；dev `ar_bank_fubon` 無真實資料，未端到端驗證 |
| 後續建議 | 移除註解明文帳密與 Console 印密碼；確認銀行檔編碼與排程 cron；有富邦測試檔後連同 #21 跑端到端 |
