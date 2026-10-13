# bank-statement-upload（銀行明細上傳）

> 流程：銀行對帳單上傳（ICBC／CCB／Unified／WHQ QR）、重複檢核、狀態（unposted／posted）
> 目前狀態：已有 BNK-01～04 草擬案例；輔助腳本 `upload WHQ QR statement`（SUP-01，見 11）可共用

## 範圍與規格依據

- 規格：`.cursor/tasks/銀行明細上傳.md`、`DB Table 規格文件.md`
- 關聯：Paid 開立選對帳單（見 03）

## 共用前置

- 環境：只用 localhost DEV；測試 xlsx 由 `.cursor/temp/test-data/gen-whq-qr-statement.mjs` 產生，每次使用新 merchantOrderNo；上傳資料測後保留，不需要 cleanup；消耗量記 verify-log
- 單據紀錄：產生對帳單資料，不產生繳款單

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| BNK-01 | 支援的銀行明細上傳後建立 unposted 對帳單 | 選公司／賬單類型／幣別 → 上傳對應模板 | 上傳成功；新列狀態為 unposted；Unified 模板標題為英文 | 銀行明細上傳#介面呈現<br>銀行明細上傳#操作-上傳 | `scripted` | | 每次以新 merchantOrderNo 產生測試檔；DEV 資料保留 |
| BNK-02 | 依公司別與賬單類型查詢並顯示對應欄位 | 選公司及類型 → 查詢 | 權限範圍內列出資料；欄位依類型切換；不提供 ALL | 銀行明細上傳#操作-查詢 | `scripted` | | 無資金角色／公司資料時明確缺測資 |
| BNK-03 | 下載符合查詢條件的全部資料 | 設查詢條件 → 下載 | 下載包含所有符合資料，不限目前頁 | 銀行明細上傳#操作-下載 | `scripted` | | `specs/ar/bank/bank-statement-upload.spec.ts`；發現並已修正：下載只含目前頁、分頁排序不穩定 |
| BNK-04 | 僅 unposted 列可設為 exempt，支援單筆與批次確認 | 選 unposted 與 posted 列 → 單筆／批次操作 | unposted 可經確認變 exempt；posted 不可變更 | 銀行明細上傳#操作-無需開單 | `scripted` | | 使用 DEV 自有 AGENT-TEST 列；不還原；發現並已修正：posted 列可被設為 exempt、UI 失敗仍顯示成功 |

## 待確認

- （已決議 2026-10-08）測試對帳單每次以新 merchantOrderNo 上傳，資料保留不清除，消耗量記 verify-log
