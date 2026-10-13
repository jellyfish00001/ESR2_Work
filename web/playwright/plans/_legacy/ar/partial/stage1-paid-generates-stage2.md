# stage1-paid-generates-stage2（已繳款送出一併產第二階段）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | stage1-paid-generates-stage2.spec.ts |
| 原中文名稱 | 已繳款送出一併產第二階段 |
| 說明 | `stage1` 帶 `check_status=Paid` 時同次寫入第二階段，第一關 future；測後駁回清理 |
| 各 test 原中文標題 | `@ar @partial stage1 paid generates stage2 future` → `已繳款送出一併產第二階段` |


> 對應測試程式：`ar/partial/stage1-paid-generates-stage2.spec.ts`

## 案例

- `@ar @partial stage1 paid generates stage2 future`

## 步驟與斷言

1. 切換申請人 → 直接 `POST /api/ArPaymentApproval/stage1`（新 rno `PWyyMMddHHmmss`，`check_status=Paid`，無明細）
2. `Person In Charge` pending；第二階段全部 `future_approval`，order 在承辦關之後；head `pending_approval`
3. 清理：以承辦工號 `reject` → 不再有 pending／future 關（含預產的第二階段）

## 執行

```powershell
cd web/playwright
npx playwright test specs/ar/partial/stage1-paid-generates-stage2.spec.ts --project=chromium
```

UI 開立選 Paid 需對帳單測資，故此處以 API 驗引擎；事項可用 `ERS_AR_LEGACY_PIC_*`／`ERS_AR_APPLICANT_DEPT` 覆寫。

## 人工補充

規格：`簽核流程.md` §2026-10-07 Word 更新。
