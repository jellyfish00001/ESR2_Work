# submit-legacy-pic-then-stage2（承辦舊格式送出後產第二階段）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | submit-legacy-pic-then-stage2.spec.ts |
| 原中文名稱 | 承辦舊格式送出後產第二階段 |
| 說明 | 繳款事項承辦人存「工號 姓名;」仍可送出；第一階段未完成時第二階段先 future，承辦同意後推進 |
| 各 test 原中文標題 | `@ar @scenario submit legacy pic then stage2` → `承辦舊格式送出後產第二階段` |


> 對應測試程式：`ar/scenario/submit-legacy-pic-then-stage2.spec.ts`

## 案例

- `@ar @scenario submit legacy pic then stage2`

## 步驟與斷言

1. 申請人開立送出（預設 WHQ／`高雄-識別證/門禁卡`，dev 承辦人為「工號 姓名;」多人格式）
2. `Person In Charge` 關 pending，`aassignedemplid` 只有工號（無空白、多人以 `;` 分隔）
3. stub 將 `check_status` 改 `Paid` → 呼叫 `stage2`
4. 第二階段全部 `future_approval`，order 接在承辦關之後；承辦關仍 pending
5. 切至承辦人同意 → 第二階段第一關 `pending_approval`、其餘 future；head 仍 `pending_approval`

## 執行

```powershell
cd web/playwright
npx playwright test specs/ar/scenario/submit-legacy-pic-then-stage2.spec.ts --project=chromium
```

可用 `ERS_AR_LEGACY_PIC_COMPANY`／`ERS_AR_LEGACY_PIC_SUBJECT` 改事項。`stub/check-status` 僅本機 DEBUG API 可用。

## 人工補充

規格：`簽核流程.md` §2026-10-07 Word 更新、§問題修正：繳款事項有設承辦人送出報錯。
