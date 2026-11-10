# payment-jobs（排程與比對）

> 流程：富邦收款資料抓取 Job、收款狀態比對、繳款單金額比對、SAP 自動入帳拋送、手機條碼拋送／通知等排程
> 目前狀態：JOB-01～06 全為 `blocked`（Job 無 DEV 手動觸發或外部系統／郵件無法接）；階段 7 不處理，待後端提供手動觸發入口後再解除

## 範圍與規格依據

- 規格：`.cursor/tasks/Job共用規格.md`、`富邦收款資料抓取Job.md`、`收款狀態比對.md`、`繳款單金額比對.md`、`SAP自動入帳拋送.md`、`手機條碼拋送至SAP.md`、`通知新到職員工維護手機載具.md`、`通知部門助理維護載具.md`
- 關聯：APV-16（真實 Job 觸發第二階段，受阻 #21）
- 不在範圍：`.cursor/tasks/手機條碼拋送至SAP.md#頻率`／`#功能說明` — 排程頻率需檢查外部 scheduler；Playwright DEV UI 不執行正式 Airflow/SAP 拋送
- 不在範圍：`.cursor/tasks/SAP自動入帳拋送.md#頻率`／`#功能說明`／`#Document type 判斷`／`#Document type – DR`／`#Document type – SA` — 頻率需檢查外部 scheduler；SAP Mapping/EAI 外部端點不在本機 DEV UI 驗收範圍
- 不在範圍：`.cursor/tasks/通知新到職員工維護手機載具.md#頻率`／`#功能說明`、`.cursor/tasks/通知部門助理維護載具.md#頻率`／`#功能說明` — 依賴 HR 員工來源與 SMTP 寄信，Playwright 無安全郵件 sink
- 不在範圍：`.cursor/tasks/客戶代碼主檔.md#操作-同步資料：` — 此 UI 按鈕屬 Kafka 客戶資料同步，由 JOB-04 規劃，非客戶頁 CRUD 回歸

## 共用前置

- 目標只限 localhost DEV；排程案例需有 DEV 手動 trigger，不呼叫 QAS／PRD；外部系統依範圍註記處理
- 單據紀錄：只有已走正常建立／送出流程的單據可作 Job 測資，不以 SQL 直接造簽核狀態

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| JOB-01 | 富邦收款檔案抓取、逐行去重與欄位解析 | 可控 DEV input → 手動觸發同步 → 核對新增行 | 只處理當日檔；line_content 去重；txn_time／bank_account／amount 正確 | 富邦收款資料抓取Job#頻率<br>富邦收款資料抓取Job#功能說明 | `blocked` | | Job 無 DEV 手動 trigger；上游 SFTP 需替代 fixture 入口 |
| JOB-02 | 繳款單金額比對並回寫 Detail／Header 狀態 | 正常送出 Unpaid 單 → 注入 DEV 收款資料 → 觸發比對 | 多帳號加總；逐筆 Paid/IncorrectAmount；head 狀態符合規則 | 繳款單金額比對#頻率<br>繳款單金額比對#功能說明 | `blocked` | | #21 Job 未註冊；不可直接寫入簽核狀態 |
| JOB-07 | 金額比對 Job 產生第二階段失敗寫 error_log | CASH 單、查無資金關人員 → 注入 DEV 收款資料 → 觸發 `UpdateCheckStatus` | 不產第二階段；`error_log` 新增 `name=ArPaymentCheckStatusSync`、`error_msg` 含 rno 與資金關錯誤訊息 | 簽核流程#2026-10-15 調整：現金資金關必填、遺失賠償改代碼<br>繳款單金額比對#功能說明 | `blocked` | | Job 無 DEV 手動 trigger；`GenerateStage2` 回錯部分由 APV-18 覆蓋；error_log 寫入需唯讀查庫確認 |
| JOB-03 | 收款狀態異常通知 | 今日 Unpaid/IncorrectAmount 單 → 觸發通知 | 收件角色、主旨、內文符合規格 | 收款狀態比對#頻率<br>收款狀態比對#功能說明<br>Job共用規格 | `blocked` | | #22 Job 未註冊；無 DEV SMTP test sink |
| JOB-04 | 客戶主碼同步欄位與 KUNNR upsert | 可控 DEV source fixture → 執行同步 → 查詢主表 | account group 過濾、KUNNR 補零、欄位 mapping/upsert 正確 | 客戶主碼kafka資料抓取#頻率<br>客戶主碼kafka資料抓取#功能說明<br>客戶代碼主檔#操作-同步資料： | `blocked` | | Kafka/HTTP source 尚無本機 fixture trigger；基本設定資料另依 7.1 |
| JOB-05 | 新到職員工載具通知 | 準備上月到職 DEV HR fixture → 手動觸發 | L600 site 篩選、收件人與信件文案正確 | 通知新到職員工維護手機載具#頻率<br>通知新到職員工維護手機載具#功能說明 | `blocked` | | Job 無 DEV 手動 trigger；無郵件 sink |
| JOB-06 | 部門助理載具通知 | 準備 AR_Barcode DEV fixture → 手動觸發 | 收件角色與信件文案正確 | 通知部門助理維護載具#頻率<br>通知部門助理維護載具#功能說明 | `blocked` | | Job 無 DEV 手動 trigger；無郵件 sink |

## 待確認

- 後端是否提供 DEV 手動觸發入口（JOB-01～06 的共同前提）
- 外部系統（富邦、SAP、郵件）回應的 stub 方式
