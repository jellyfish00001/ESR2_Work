# virtual-account-after-approve（簽核同意後虛擬帳號）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | virtual-account-after-approve.spec.ts |
| 原中文名稱 | 簽核同意後虛擬帳號 |
| 說明 | 簽核同意後 TW 產虛擬帳號、非 TW 不產 |
| 各 test 原中文標題 | `@ar @scenario VA after approve: TW without manager` → `簽核同意後TW虛擬帳號_無主管`<br>`@ar @scenario VA after approve: TW with manager` → `簽核同意後TW虛擬帳號_有主管`<br>`@ar @scenario VA after approve: non-TW none` → `簽核同意後非TW無虛擬帳號` |


> 對應：`ar/scenario/virtual-account-after-approve.spec.ts`

## 案例

- `@ar @scenario VA after approve: TW without manager` — WHQ、金額 70000；同意後有帳號且拆分號；頁面可見 QR
- `@ar @scenario VA after approve: TW with manager` — 承辦同意無帳號；主管同意後有帳號
- `@ar @scenario VA after approve: non-TW none` — 非 WHQ 公司同意至 approved 後無 bank_account

## 執行

```powershell
cd web/playwright
npx playwright test --project=chromium --grep "簽核同意後"
```

## 缺測資

有／無主管路徑互斥時會 skip 另一案；僅有 TW 公司時非 TW 案 skip。
