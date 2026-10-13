# 明細 QR、編輯與刪除

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `issue-detail-qr-edit-delete.spec.ts` | 明細 QR、編輯與刪除 | ISS-45 QR slip_code 必填、ISS-65 編輯、ISS-66 刪除 |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| ISS-45 | QR detail requires slip code | WHQ 選 QR，漏填 slip_code 被阻擋；補上後可新增 |
| ISS-65 | editing a detail updates the selected row | 編輯付款人名稱後確認該列更新 |
| ISS-66 | deleting one detail preserves the other row | 新增兩筆後刪除指定列，另一列保留 |

執行：`npm run test:case -- ISS-45 ISS-65 ISS-66`