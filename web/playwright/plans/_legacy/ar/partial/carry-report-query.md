# carry-report-query（入賬報表查詢）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | carry-report-query.spec.ts |
| 原中文名稱 | 入賬報表查詢 |
| 說明 | 半套：入賬報表查詢下載與點詳情 |
| 各 test 原中文標題 | `@ar @partial carry report query download and detail` → `半套：入賬報表查詢下載與點詳情` |


> 對應測試程式：`ar/partial/carry-report-query.spec.ts`

## 這是什麼

本檔說明 **可執行的 Playwright 案例**（`.spec.ts`）。`steps/` 底下的 `.ts` 是被本檔 import 的**操作片段**，本身不是 `playwright test` 入口，故不強制一對一同名 md。

## 案例（test 標題）

- `@ar @partial carry report query download and detail`

## 步驟與斷言（由腳本組裝／呼叫）

1. 切換用戶
2. 開啟繳款列表頁

## 執行

```powershell
cd web/playwright
npm run test:partial
```

## 缺測資

若出現 `DATA_NOT_AVAILABLE`／`test.skip`，屬缺測資略過，**不是**功能 FAIL。

## 人工補充

### 需修正（2026-10-07 計畫）

- 進度：需修正
- 勿 `claimRno({ expectedStatus: 'posted' })`：AR head 幾乎不會是 posted → 永遠 skip
- 改認領：已過 Finance 1、`acctant`＝登入者、或 carry Unposted／有主檔的 rno
- 增補斷言：貸方加總、展開欄、下載（見 `carry/carry-report-filters.md` 計畫）
- Posted／Reverse 按鈕案例標受阻 #23
