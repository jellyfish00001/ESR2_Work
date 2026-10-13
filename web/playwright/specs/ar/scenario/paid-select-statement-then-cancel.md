# Paid 選對帳單送出後取消

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `paid-select-statement-then-cancel.spec.ts` | Paid 選對帳單送出後取消 | ISS-59 綁定專用 QR statement、送出後取消，確認該列回 unposted |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| ISS-59 | paid select statement then cancel | 確認唯一專用 fixture 可查 → 選取並正式送出 → 送出後 unposted query 查不到 → 取消 head → statement 回到 unposted query |

執行前以 `ERS_QR_STATEMENT_SET=20261013` 經 App 上傳專用 statement（`AGENT-TEST-QR-20261013-ISS59-001`）。2026-10-13 起取消會解綁，成功跑完 fixture 可重用；中途失敗未取消時，到已申請手動取消即可釋放。

執行：`npm run test:case -- ISS-59`
