# carry-regenerate（入賬重產）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | carry-regenerate.spec.ts（**尚未建立**） |
| 原中文名稱 | 入賬重產 |
| 說明 | popconfirm；刪後重建；AR01 NoNeedPost；Posted 不可重產 |
| 各 test 原中文標題 | 見案例清單 |

## 人工補充

### 計畫狀態

- 狀態：計畫中｜優先：P0｜波次：4｜task：#26

### 規格依據

- regenerate API；重產僅 Unposted；AR01 權限過後 NoNeedPost

### 變因維度

- D5；ST-S2-F1

### 前置狀態與測資

- 一般 Paid F1；AR01 結案單；Posted seed（受阻）

### 案例清單

| 編號 | test 標題（規劃） | 斷言 | 預期 |
| --- | --- | --- | --- |
| CRY-20 | `@ar @carry regenerate shows popconfirm` | 文案確認 | PASS |
| CRY-21 | `@ar @carry regenerate deletes and recreates Unposted` | Id 可變；平衡仍成立 | PASS |
| CRY-22 | `@ar @carry regenerate AR01 returns NoNeedPost` | 錯誤訊息 | PASS |
| CRY-23 | `@ar @carry regenerate blocked when Posted` | 拒絕 | **受阻** |

### 產出狀態

- Unposted 仍可編；notes=`regenerated`

### 單據紀錄

- 前綴 `CRY-2x`；可重用 F1 單

### 可重用片段

- 既有：`carry-actions` regenerate；修 KG-15 後斷言

### 待確認

- 無
