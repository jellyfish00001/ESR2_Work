# 富邦銀行虛擬帳號產生QR code 相關功能

> 來源：`ERS 2.0 線上繳款需求規格書.docx` · Word 章節：`富邦銀行虛擬帳號產生QR code 相關功能` · 同步：`2026-11-05`
> 欄位總表旁證：[`DB Table 規格文件.md`](./DB%20Table%20規格文件.md)

### 富邦虛擬帳號產生邏輯

- 格式請參考 虛擬帳號說明
- 如文件說明，虛擬帳號格式如下

| 字碼位置 (1開始) | 長度 | 說明 |
| --- | --- | --- |
| 1 | 5 | 固定為10942 |
| 6 | 4 | 產生當天的日期，格式MMDD |
| 10 | 6 | 使用DB的bank_acct_seq來組成，不足長度往左補0 |
| 16 | 1 | 檢查碼，產生方式請參考虛擬帳號說明 文件內 |

### 可以直接打開富邦APP轉帳的QR code圖案產生器

- 將以下字串轉成QR code 的圖案
- Table ar_payment_detail 別名 d
- 富邦虛擬帳號為d.bank_account 用;做分隔符取出
- TWQRP://個人轉帳/158/02/V1?D1={d.amount}&D6={富邦虛擬帳號}&D5=012

---

## 實作釐清

- 本檔為 `2026-09-16` 自 Word 新章節建立；檢查碼規則 M 改放「Word 未收錄補遺」（Word 正文僅摘要）
- **非獨立選單頁**：依附 [`繳款單開立`](./繳款單開立.md)（TW 虛擬帳號／QR）與 [`簽核流程`](./簽核流程.md)（承辦人／主管同意後發信、金額逾三萬拆帳號）
- 檢查碼只算前 15 碼（`10942` + `MMDD` + 6 碼流水）；權值循環 `3,7,1`；個位數為 0 時檢查碼為 `0`
- **獨立 Service**：Word 章節雖短，虛擬帳號／檢查碼／拆帳／TWQRP／QR 圖必須獨立成檔；**產號僅簽核同意路徑**（及 Stage1 無關卡立刻產號）；開立／唯讀僅預覽已存帳號的 TWQRP／QR；發信、對帳 Job 等可再呼叫同一 Service，以方法名區分功能
- **規格校正**：勿解讀為「開立暫存／送出可 `nextval`」；開立不產號（見下「驗收」與 [`繳款單開立`](./繳款單開立.md)）

### 驗收

- 規則 M：範例帳號檢查碼與補遺一致；本系統委託單位 `10942`
- 拆帳：`70000` → 三組 `30000;30000;10000`；QR `D1`＝拆帳後單筆金額（非明細總額）
- 非 TW：簽核路徑不寫 `bank_account`、不發 VA 信
- TW 產號時機與 [`簽核流程`](./簽核流程.md) §驗收交叉引用（無主管／有主管／無關卡）；避免兩份矛盾
- 開立／唯讀：`GET fubon/qr-preview` 只顯示已存帳號／QR；**不**呼叫 `NextBankAcctSeq`
- Playwright 半套／串測：`開立QR預覽`、`API核准後查VA`、`開立送出後同意`

### Word 未收錄補遺：檢查規則（M）

> 以下為銀行文件／先前對照補入；Word 正文僅摘要指向「虛擬帳號說明」文件。再同步時保留本節。

#### 虛擬帳號說明：帳單編號檢查規則（M）— 檢核繳款人識別碼（純數字）

<img src="../image/富邦銀行虛擬帳號QR/虛擬帳號說明-檢查規則M.png" alt="虛擬帳號說明-檢查規則M" width="480" />

1. 檢查項目：委託單位代號 + 繳款人識別碼
2. 虛擬帳號組成：委託單位代號（5 碼）+ 繳款人識別碼（8～10 碼）+ 檢查碼（1 碼）
3. 虛擬帳號總長度以大於等於 14 碼，且小於等於 16 碼為限
4. 繳款人識別碼僅能使用純數字
5. 繳款人識別碼由企業用戶自行運用（銀行建議可代入身分證字號、統一編號、會員編號、訂單號碼等）；**本系統代入 `MMDD` + `bank_acct_seq`**
6. 檢查碼權值為循環 `(3, 7, 1, 3, 7, 1, …)`，由左至右對「委託單位代號 + 繳款人識別碼」每一位（不含檢查碼）
7. 權值與相對應數字相乘得一乘積，每一乘積分別相加得一和數；和數取個位數後，再用 10 減個位數，尾差數即為檢查碼
8. 若和的個位數為 0，則 `10-0=10`，檢查碼為 `0`
9. 範例（銀行文件，委託單位代號 `71599`、繳款人識別碼 `1234567890`）

將虛擬帳號乘以權值 `(3, 7, 1)` 後相加：

| 虛擬帳號 | 7 | 1 | 5 | 9 | 9 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 0 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 權值 | 3 | 7 | 1 | 3 | 7 | 1 | 3 | 7 | 1 | 3 | 7 | 1 | 3 | 7 | 1 |
| 乘積 | 21 | 7 | 5 | 27 | 63 | 1 | 6 | 21 | 4 | 15 | 42 | 7 | 24 | 63 | 0 |

乘積和 = `306` → 個位數 `6` → 檢查碼 `10-6=4`  
虛擬帳號 = `715991234567890`**`4`**

本系統實作時委託單位代號改為 `10942`，算法相同。

---

## 獨立 Fubon Service

> 目的：規格薄、呼叫點多。不要把規則散在開立／簽核／Mail 各寫一份，避免檢查碼或拆帳只改到一處

| 項目 | 路徑 |
| --- | --- |
| 介面 | `api/src/ERS.Domain/IDomainServices/IFubonDomainService.cs` |
| 實作 | `api/src/ERS.Domain/DomainServices/FubonDomainService.cs` |
| 單筆結果 DTO | `api/src/ERS.Application.Contracts/DTO/Fubon/FubonVirtualAccountItemDto.cs` |
| QR PNG 底層 | `api/src/ERS.Domain.Shared/QRCodeScan/QrCodePngWriter.cs`（ZXing + SkiaSharp；Service 對外只回 `byte[]`） |

ABP 會依 `IFubonDomainService` 慣例注入。各 API／DomainService **只注入介面**，不要複製組帳號或 TWQRP 字串。

Service 名稱用 **Fubon**（英文），不綁死「虛擬帳號 QR」——後續富邦收款對帳、FTP 明細比對等可再加方法。本規格對應方法如下。

### 常數／設定（本系統）

| 名稱 | 值／來源 | 說明 |
| --- | --- | --- |
| `EntrustedUnitCode` | `10942`（常數） | 委託單位代號 |
| `BankCode`／`BankName` | `appsettings` `Fubon:BankCode`／`Fubon:BankName`（缺省 `012`／`台北富邦銀行`） | TWQRP `D5`、寫入 `d.bank_name`、畫面／QR 彈窗；`IFubonDomainService` 屬性，開立 Options 一併回傳 |
| `VirtualAccountAmountLimit` | `30000` | 單組虛擬帳號金額上限（簽核拆帳） |
| `BankAccountSeparator` | `;` | `ar_payment_detail.bank_account` 多帳號分隔 |
| `VirtualAccountLength` | `16` | 本系統固定總長 |
| `BankAcctSeqLength` | `6` | 流水左補 0 |

### 方法（依功能）

| 方法 | 何時呼叫 | 說明 |
| --- | --- | --- |
| `GenerateVirtualAccount` | 只需一組帳號 | `10942` + `MMDD` + 6 碼流水 + 規則 M 檢查碼 |
| `SplitPaymentAmounts` | 先算要幾組流水 | `70000` → `30000, 30000, 10000`；`≤30000` 維持一筆 |
| `GenerateVirtualAccounts` | 簽核同意後寫入 detail | 拆帳後逐筆產帳號，並帶好各筆 TWQRP |
| `JoinBankAccounts` | 寫入 `d.bank_account` | 多組以 `;` 串接 |
| `ParseBankAccounts` | 讀出 `d.bank_account` | 以 `;` 拆開、去空白 |
| `ComputeCheckDigit` | 組帳號／檢核 | 規則 M；個位數 `0` 時檢查碼為 `0` |
| `IsValidVirtualAccount` | 對帳、重送前檢核 | 長度 14～16、純數字、檢查碼相符 |
| `BuildTwqrpPayload` | 已知單筆金額＋帳號 | `TWQRP://個人轉帳/158/02/V1?D1={元×100}&D6={VA}&D5=012` |
| `BuildTwqrpItems` | 發信／畫面（帳號已存） | 用明細金額再拆 3 萬，對齊已存帳號後組 TWQRP |
| `GenerateQrCodePng` | 信件／畫面要圖 | UTF-8 QR PNG |
| `NextBankAcctSeq` | 簽核產號前取流水 | `SELECT nextval('bank_acct_seq')`（EF `BankAcctSeqRepository`；Domain 不直接碰 Dapper） |

`bank_acct_seq`：SQL 見 `api/scripts/bank_acct_seq.sql`（`CREATE SEQUENCE IF NOT EXISTS`，6 碼、CYCLE）。開立頁仍不要自己 `nextval`；簽核已注入 `IFubonDomainService.NextBankAcctSeq`。mailtype 24 AR 範本見 `api/scripts/mailtemple_ar_virtual_account.sql`。

### 建議呼叫順序

**簽核同意後產帳號（TW）**

1. `SplitPaymentAmounts(d.amount)` → 需要幾組流水
2. 依筆數呼叫 `NextBankAcctSeq`
3. `GenerateVirtualAccounts(amount, seqs, 當天)`
4. `JoinBankAccounts(...)` 寫回 `d.bank_account`

**發信或畫面出 QR**

1. `BuildTwqrpItems(d.amount, d.bank_account)`
2. 對每個 `TwqrpPayload` 呼叫 `GenerateQrCodePng`

### 實作決定（Word 未寫死處）

- **QR `D1` 金額**：Word 寫 `D1={d.amount}`。逾 3 萬會拆多組帳號，若每張 QR 都帶明細總額會超收。實作改為 **拆帳後的單筆金額**（例 `70000` → 三張 QR 分別 `30000`／`30000`／`10000`）。`BuildTwqrpItems` 以同一套拆帳規則還原，不另存拆帳金額。掃碼實測少 100 倍：TWQRP `D1` 以分為單位，`FormatTwqrpAmount` 改為元 × 100（`578` → `D1=57800`）
- **虛擬帳號信金額**：`TrySendArVirtualAccountMail` 金額加千分位（`#,##0.##`）
- **`MMDD`**：用呼叫端傳入的 `generateDate`，未傳則 `DateTime.Now`；同一批多組帳號共用同一天
- **TWQRP 中文**：依規格原文組字串，QR 以 UTF-8 編碼，不做 URL encode
- **錯誤**：參數不合法丟 `ArgumentException`／`ArgumentOutOfRangeException`；已存帳號筆數與拆帳筆數不符丟 `InvalidOperationException`。HTTP API 層再轉 `Result<T>`

**已接線**：簽核同意／Stage1 無關卡寫 `ar_payment_detail.bank_account`＋VA 信（QR PNG）；開立／唯讀頁 `GET fubon/qr-preview` 顯示已存帳號／QR（**不在開立產號**）。

- 2026-09-30 Word：僅錯字修正（轉乘→轉成），規格無實質變更

---

## Plan 執行狀態

> **說明**：`Plan初版`／`部分初版` = 已跑過實作 Plan、repo 有初版碼，**不代表規格完工**。`尚未Plan` = 尚無對應實作 Plan／無頁面初版。`規格未完` = Word 正文不足，暫不宜開實作 Plan。

| 項目 | 內容 |
| --- | --- |
| 狀態 | `部分初版` |
| 判定依據（約 2026-09-23；規格同步 `2026-09-30` 僅錯字） | Service＋簽核產號／VA 信＋開立／唯讀 QR 預覽已接；規格校正（開立不產號）已寫入 |
| 後續建議 | 串測回歸同意→VA；勿在開立複製檢查碼／TWQRP |
