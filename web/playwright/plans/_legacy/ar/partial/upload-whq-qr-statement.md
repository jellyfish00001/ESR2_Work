# upload-whq-qr-statement（上傳WHQ QR對帳單）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | upload-whq-qr-statement.spec.ts |
| 原中文名稱 | 上傳WHQ QR對帳單 |
| 說明 | 半套：以目前 session 呼叫 `/api/ArBankStmt/upload` 上傳 `.cursor/temp/test-data/files/whq-qr-statement-202610.xlsx`，供開 WHQ Paid 單綁 stmt_id、產生入帳明細 |
| 各 test 原中文標題 | `@ar @partial @carry upload WHQ QR statement` → `半套：上傳WHQ QR對帳單` |

- 對帳單檔由 `node .cursor/temp/test-data/gen-whq-qr-statement.mjs` 產生（3 筆，merchantOrderNo 前綴 `AGENT-TEST-QR-`）。
- 重跑會重複匯入同樣 3 筆；清除方式見 `.cursor/temp/test-data/README.md`。
