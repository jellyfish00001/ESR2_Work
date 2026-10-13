# issue-and-submit（開立繳款單並送出）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | issue-and-submit.spec.ts |
| 原中文名稱 | 開立繳款單並送出 |
| 說明 | 開立繳款單並送出簽核 |
| 各 test 原中文標題 | `@ar @scenario issue slip and submit for approval` → `開立繳款單並送出簽核` |


> 對應測試程式：`ar/scenario/issue-and-submit.spec.ts`

## 這是什麼

本檔說明 **可執行的 Playwright 案例**（`.spec.ts`）。
`steps/` 的 `.ts` 是被 import 的**操作片段**，不是測試入口，因此**不**強制同名 md。

## 案例（test 標題）

- `@ar @scenario issue slip and submit for approval`

## 步驟與斷言（腳本組裝／呼叫）

1. 切換用戶
2. 挑選含承辦之開立表頭
3. 開啟開立頁
4. 逐步必填暫存阻擋
5. 斷言事項長度上限
6. 填寫開立表頭
7. 斷言送出無明細應阻擋（送出鈕 disabled）
8. 新增一筆明細
9. 送出開立
10. 讀取單據待簽核人
11. 断言送出取得單號並寫入 ledger

## 執行

```powershell
cd web/playwright
npm run test:issue-submit
```

## 缺測資

若出現 `DATA_NOT_AVAILABLE`／`test.skip`，屬缺測資略過，**不是**功能 FAIL。

## 人工補充

### 預期

- 無明細時送出 disabled；有明細後送出成功
- 成功 modal 含單號；`assignee`（Stage1 `aassignedemplid`）有值
- ledger：`expectedStatus=pending_approval`，`nextStage=approval`
- **不含**：Paid／`BindPaymentSlipRno`、TW 產號（產號在簽核同意後）

### 後續組裝

簽核劇本：`claimRno({ nextStage: 'approval', expectedStatus: 'pending_approval' })` → 查庫 `reconcileRnoAgainstDb` → 測完 `markRnoConsumed`。
