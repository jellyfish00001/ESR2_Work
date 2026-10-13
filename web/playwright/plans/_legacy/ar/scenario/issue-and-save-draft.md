# issue-and-save-draft（開立繳款單並暫存）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | issue-and-save-draft.spec.ts |
| 原中文名稱 | 開立繳款單並暫存 |
| 說明 | 開立繳款單並暫存 |
| 各 test 原中文標題 | `@ar @scenario issue slip and save draft` → `開立繳款單並暫存` |


> 對應測試程式：`ar/scenario/issue-and-save-draft.spec.ts`

## 這是什麼

本檔說明 **可執行的 Playwright 案例**（`.spec.ts`）。
`steps/` 的 `.ts` 是被 import 的**操作片段**，不是測試入口，因此**不**強制同名 md。

## 案例（test 標題）

- `@ar @scenario issue slip and save draft`

## 步驟與斷言（腳本組裝／呼叫）

1. 切換用戶
2. 開啟開立頁
3. 逐步必填暫存阻擋（空表／僅公司／+方式／+類別／缺對象皆暫存失敗；五必填齊後不在此成功暫存）
4. 斷言事項長度上限（`payment_subject` maxLength 100；fallback 明細 description maxlength 500）
5. 填寫開立表頭（補齊繳款狀態等）
6. 新增一筆明細
7. 暫存開立
8. 断言暫存取得單號並寫入 ledger

## 執行

```powershell
cd web/playwright
npm run test:issue-draft
```

## 缺測資

若出現 `DATA_NOT_AVAILABLE`／`test.skip`，屬缺測資略過，**不是**功能 FAIL。

## 人工補充

### 預期

- 半填狀態暫存皆失敗（error toast）
- 暫存成功取得 `rno`；ledger：`expectedStatus=temporary`
- 表頭／明細資料來自 `.env`（`ERS_AR_*`）
