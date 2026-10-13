# issue-field-length-limits（開立字數上限）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | issue-field-length-limits.spec.ts（**尚未建立**） |
| 原中文名稱 | 開立字數上限 |
| 說明 | 表頭事項 100、備註 500、A 模組 Entity 長度；UI 無 maxlength 時以後端／輸入行為斷言 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P1｜波次：1｜task：#7

### 規格依據

- MATRIX §2；`assert-subject-max-length`；Detail Entity StringLength；UI 多欄無 maxlength＝KG-10

### 變因維度

- 字數表；抽樣 D4

### 前置狀態與測資

- 一般 WHQ／WZS 開立即可

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| ISS-30 | `@ar @issue subject maxlength 100` | 輸入＞100 被截或無法送；對齊既有 step | PASS |
| ISS-31 | `@ar @issue detail comment maxlength 500` | maxlength=500；501 不可輸入 | PASS |
| ISS-32 | `@ar @issue A01 advance_item entity 200` | 超長暫存／確認：UI 未擋則後端錯或靜默截斷 | **KG-10** 文件化 |
| ISS-33 | `@ar @issue A08 product_name entity 200` | 同左（WHQ） | **KG-10** |
| ISS-34 | `@ar @issue approval comment maxlength 500` | 沿用既有 comment-length（簽核區）交叉引用 | PASS（已有 spec） |

### 產出狀態

- 可暫存失敗案例不寫 ledger；成功暫存：`ST-DRAFT`

### 單據紀錄

- 前綴 `ISS-3x`；字數負向可不留單；正向 draft 可重用

### 可重用片段

- 既有：`assert-subject-max-length`、`assert-comment-max-length`
- 待增：`fill-overflow-and-assert(field, max)`

### 待確認

- 是否補 UI maxlength 對齊 Entity（產品決策）
