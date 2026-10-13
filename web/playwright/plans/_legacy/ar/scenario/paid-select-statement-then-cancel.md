# paid-select-statement-then-cancel（Paid選對帳單送出後取消）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | paid-select-statement-then-cancel.spec.ts |
| 原中文名稱 | Paid選對帳單送出後取消 |
| 說明 | Paid 選對帳單送出後取消 |
| 各 test 原中文標題 | `@ar @scenario paid select statement then cancel` → `Paid選對帳單送出後取消` |


> 對應：`ar/scenario/paid-select-statement-then-cancel.spec.ts`

## 案例

- `@ar @scenario paid select statement then cancel`

## 步驟

1. 開立 check_status=Paid，選對帳單列
2. 送出 → 已申請取消 → head=`canceled`

## 缺測資

無已繳款查詢鈕／無對帳單列 → skip。

## 人工補充

### 需修正（2026-10-07 計畫）

- 進度：需修正｜KG-07
- 取消後 `UnbindPaymentSlipRno` 只清 rno，對帳單 `status` 仍 posted → **每跑一次永久消耗一筆**
- 跑前必須上傳新 QR／換 merchantOrderNo；ledger notes 標 `statement-consumed`
- 建議增斷言：取消後該 stmt 不可再被 Paid 查詢選到
- API header 勿讀錯 localStorage token（既有 verify-log 紀錄）
- 對照新計畫 `issue/issue-paid-statement-selection.md` ISS-59
