# submitted-status-actions（已申請狀態與動作）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | submitted-status-actions.spec.ts（**尚未建立**） |
| 原中文名稱 | 已申請狀態與動作 |
| 說明 | 各狀態編輯／取消連結；returned；中間態；管理角色查他人；非本人取消；下載；單號優先 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：3｜task：#14

### 規格依據

- 已申請表單查詢.md；Submitted Domain Cancel；前端可編輯／可取消矩陣；MATRIX §3；既有 cancel／submitted-reset

### 變因維度

- D7、D8；狀態矩陣

### 前置狀態與測資

- 需多狀態 rno（draft／pending／approved／rejected／returned／canceled／中間態）→ 優先 ledger claim 各 ST-*
- 管理角色 Persona；另一申請人單（非本人取消）

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| QRY-10 | `@ar @query submitted edit link temporary rejected canceled` | 有編輯 | PASS |
| QRY-11 | `@ar @query submitted no edit link returned` | 無編輯（KG-09）；開立直連可編 | PASS |
| QRY-12 | `@ar @query submitted cancel temporary and pending only` | 按鈕條件；取消成功→canceled | PASS |
| QRY-13 | `@ar @query submitted unpaid idle still cancelable` | 中間態可取消 | PASS |
| QRY-14 | `@ar @query submitted no cancel when approved` | 不可取消 | PASS（需 Paid 核准單） |
| QRY-15 | `@ar @query submitted admin can query others` | 改申請人查到他人 | PASS |
| QRY-16 | `@ar @query submitted cancel blocked for non-owner` | 後端拒絕 | PASS |
| QRY-17 | `@ar @query submitted rno priority skips other filters` | 單號優先；**跨公司可見＝KG-11** | PASS／待確認 |
| QRY-18 | `@ar @query submitted download excel` | 下載觸發 | PASS |

### 產出狀態

- 取消：`ST-CANCELED`；其餘不改或依操作

### 單據紀錄

- 前綴 `QRY-1x`；取消操作可在系統無簽核意見時於 notes 記；可重用 canceled→reopen

### 可重用片段

- 既有：`submitted`、`query-filters`、cancel 系列 scenario
- 待增：`assert-submitted-row-actions(status)`

### 待確認

- KG-09／KG-11 產品意圖
