# virtual-account-rules（虛擬帳號規則）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | virtual-account-rules.spec.ts（**尚未建立**） |
| 原中文名稱 | 虛擬帳號規則 |
| 說明 | TW 產號時機；Paid 也產；30000 拆段；金額 0 略過；非 TW 不產；重送是否沿用 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P1｜波次：2｜task：#8／#9

### 規格依據

- 富邦銀行虛擬帳號QR.md；`TryIssueTwVirtualAccounts`／`ShouldIssueVaOnApprove`；既有 `virtual-account-after-approve`、`assert-detail-virtual-account`

### 變因維度

- D1、D3

### 前置狀態與測資

- TW Unpaid／Paid 送出後待簽；明細金額可設＞30000、=0
- 非 TW 公司核准路徑（需主管可簽）

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| APV-30 | `@ar @approval TW VA after PIC or manager approve` | 有主管則主管關產；否則承辦關產；QR 可預覽 | PASS |
| APV-31 | `@ar @approval Paid TW also issues VA` | Paid 同意後仍有 bank_account | PASS（待確認規格） |
| APV-32 | `@ar @approval amount over 30000 splits accounts` | `;` 串接多段 | PASS |
| APV-33 | `@ar @approval zero amount detail skips VA` | 該列無帳號 | PASS |
| APV-34 | `@ar @approval non-TW never issues VA` | 無 bank_account／無 QR 欄 | PASS |
| APV-35 | `@ar @approval resubmit keeps or regenerates VA` | 文件化實際行為 | 待確認 |

### 產出狀態

- 同意後仍可能 `pending_approval`（Unpaid）或 approved；notes 記是否有 VA

### 單據紀錄

- 前綴 `APV-3x`；標記簽核意見；可重用含 VA 單供 QR／已簽核

### 可重用片段

- 既有：`assert-detail-virtual-account`、`issue-qr-preview`
- 待增：`assert-va-segment-count`

### 待確認

- Paid 是否應排除產號（規格未明）
