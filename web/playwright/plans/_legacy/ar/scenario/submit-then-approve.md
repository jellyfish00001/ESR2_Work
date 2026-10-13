# submit-then-approve（開立送出後同意）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | submit-then-approve.spec.ts |
| 原中文名稱 | 開立送出後同意 |
| 說明 | 開立送出後同意 |
| 各 test 原中文標題 | `@ar @scenario submit then approve` → `開立送出後同意` |


> 對應測試程式：`ar/scenario/submit-then-approve.spec.ts`

## 案例

- `@ar @scenario submit then approve`

## 步驟與斷言

1. 申請人開立送出（含承辦事項）
2. 讀 flows 待簽人 → 切換簽核人
3. 待簽核點進開立 → 同意
4. 至少一關 `approved`；pending 推進
5. **VA 邏輯**：head=`approved` 且公司似 TW → detail 有 `bank_account`；尚有主管關 → 承辦同意後尚無帳號；非 TW → 無帳號

## 執行

```powershell
cd web/playwright
npx playwright test --project=chromium --grep "@ar @scenario submit then approve"
```

## 人工補充

規格：`簽核流程.md`／`富邦銀行虛擬帳號QR.md` §驗收。更細路徑見 `簽核同意後TW虛擬帳號`／`@ar @scenario VA after approve: non-TW none`。
