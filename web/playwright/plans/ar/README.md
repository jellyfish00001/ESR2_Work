# 繳款（AR）測試計畫

> 本領域的群組計畫 MD 清單、案例編號規則、單據紀錄規範。通用流程見 [../README.md](../README.md)
> 覆蓋率與待開發清單看自動產生的 [INDEX.md](./INDEX.md)；變因與狀態 ID 看 [TEST-MATRIX.md](./TEST-MATRIX.md)

## 0. 群組文件

| 檔 | 流程 | 前綴 |
|---|---|---|
| [01-issue-header](./01-issue-header.md) | 開立表頭、載具、對象、連動清空 | ISS-0x／1x |
| [02-issue-detail](./02-issue-detail.md) | 開立明細、模組欄位、字數、金額、收據 | ISS-2x／3x／4x／6x |
| [03-issue-paid-statement](./03-issue-paid-statement.md) | Paid 對帳單選取 | ISS-5x |
| [04-issue-save-submit](./04-issue-save-submit.md) | 暫存、送出、送出負向 | ISS-7x／8x |
| [05-approval-stage1](./05-approval-stage1.md) | 第一階段簽核、邀簽、駁回／返回後再開 | APV-0x／2x／4x |
| [06-approval-stage2-va](./06-approval-stage2-va.md) | 第二階段至核准、虛擬帳號 | APV-1x／3x |
| [07-query-pending](./07-query-pending.md) | 待簽核表單查詢 | QRY-0x |
| [08-query-submitted](./08-query-submitted.md) | 已申請表單查詢、取消、再編輯 | QRY-1x／3x |
| [09-query-approved](./09-query-approved.md) | 已簽核表單查詢、列表導頁 | QRY-2x／4x |
| [10-carry-view-edit](./10-carry-view-edit.md) | 入賬明細顯示權限、編輯、重產 | CRY-0x／1x／2x |
| [11-carry-generate-approve](./11-carry-generate-approve.md) | 入賬產製、觸發點、Finance1 同意檢核 | CRY-3x／4x／5x／7x |
| [12-carry-report](./12-carry-report.md) | 入賬清單明細報表 | CRY-6x |
| [13-carry-pending-reverse](./13-carry-pending-reverse.md) | 待簽核入賬清單、待簽核 Reverse | CRY-8x |
| [14-master-data](./14-master-data.md) | 繳款事項、會科、手機條碼、客戶代碼主檔 | MST- |
| [15-bank-statement-upload](./15-bank-statement-upload.md) | 銀行明細上傳（空白，待撰寫） | BNK- |
| [16-payment-jobs](./16-payment-jobs.md) | 收款抓取／狀態比對／金額比對／SAP 拋送（空白，待撰寫） | JOB- |
| [17-ar-mail-content](./17-ar-mail-content.md) | 繳款信件內容／格式（TW／CN、Outlook ERS_DEV） | MAIL-／SUP-MAIL- |

> **備註欄的「無測資 skip」「無條件 skip」是舊寫法**：現在缺資料時先依 [BUILD-PLAN 7.1](../BUILD-PLAN.md) 補 `AGENT-TEST` 基本資料，補不出來才 skip，並寫明缺什麼

## 案例編號前綴

| 前綴 | 領域 |
|---|---|
| ISS- | 開立 |
| APV- | 簽核 |
| QRY- | 查詢 |
| CRY- | 入賬 |
| MST- | 主檔 |
| BNK- | 銀行明細上傳 |
| JOB- | 排程與比對 |
| MAIL- | 繳款信件內容 |
| SUP- | 輔助腳本（前置工具，非驗證案例） |

寫入單據的標記格式：`[PW <案例編號> <runId>] <中文說明>`

## 1. 測試單據紀錄規範（單一檔案）

目標：大量測試盡量沿用單據；人只開**一個檔**即可用單號查「哪支腳本、跑到哪一關、結束狀態」。

### 1.1 檔案

| 檔 | 角色 |
| --- | --- |
| `playwright/fixtures/rno-ledger.json` | 腳本讀寫（既有）；含 lifecycle／history |
| `playwright/fixtures/RNO-RECORDS.md` | **唯一**人看摘要；由 ledger **整份覆寫產生**；各領域目錄**不**另留紀錄檔 |

### 1.2 RNO-RECORDS.md 欄位（每張單一列，最新在前）

單號｜公司／地區｜類別／模組｜繳款方式｜繳款狀態｜建立腳本＋案例編號｜最後腳本＋案例編號｜跑到哪一關｜結束 `status`／`check_status`｜結束時間｜結果 pass／fail／skip｜lifecycle（可重用否）｜備註（stale 原因等）

檔頭附查庫 SQL（見 MATRIX §5）。完整歷程在 ledger `history[]`，人看檔只留最後摘要。

### 1.3 腳本標記（寫進單據）

格式：`[PW <案例編號> <runId>] <中文說明>`  
例：`[PW APV-03 20261007-1510] 駁回測試`

| 可寫 | 不可寫 |
| --- | --- |
| 簽核意見（≤500）、明細備註（≤500） | 入賬 lineText／asinmnt 等（可能拋 SAP）、短業務關鍵欄 |

取代現有零散字串如 `Playwright 駁回測試`。

### 1.4 重用與核對

1. 依 `expectedStatus`、`nextStage`、變因 tags（地區／公司／模組／繳款狀態／方式）`claimRno`  
2. 查庫 `reconcileRnoAgainstDb`；不符→`stale`（保留歷程）→下一筆；皆無→開新單  
3. 消耗不可回復資源（綁對帳單＝KG-07）→計畫標「不可重用」  
4. 紀錄＝**腳本結束當下**；之後人工改單不回寫，下次認領才標 stale

### 1.5 建腳本階段才做的程式（本次只定規格）

- `rno-ledger.types.ts`：`caseId`、`spec`、`tags`、`history[]`  
- `recordRnoStep`：每步推進後呼叫（含 fail）  
- `globalTeardown`＋`npm run records:refresh` → 重產 RNO-RECORDS.md  
- `buildPwMarker(caseId)` 統一組字

### 1.6 各計畫 md 的「單據紀錄」段

只寫：會產生／推進哪些狀態 ID、結束關卡、可重用條件、案例編號前綴。**不放實際單號**。

---

## 2. 狀態依賴

```mermaid
flowchart LR
  issueUnit[issue 單元檢核] --> submitFlow[開立送出]
  submitFlow --> stage1[approval 第一階段]
  stage1 --> stage2[approval 第二階段 stub]
  stage1 --> queryPages[query 三報表]
  stage2 --> queryPages
  stage2 --> carryGen[carry 產生於 F1]
  carryGen --> carryView[carry 顯示編輯重產]
  carryView --> carryApprove[carry F1 同意檢核]
  carryApprove --> carryReport[carry 入賬報表]
```

建議開發順序：01～04 開立 → 05～06 簽核 → 07～09 查詢 → 10～12 入賬；待簽入賬／Reverse 需 seed＋#23，先 blocked。

---

