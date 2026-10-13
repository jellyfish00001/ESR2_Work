# AR Playwright 測試規劃清單（TEST-PLAN）

> 只寫計畫 md，**不建** `.spec.ts`。變因見 [TEST-MATRIX.md](./TEST-MATRIX.md)。  
> 腳本進度：`計畫中` → `腳本已建` → `需修正`。實際單號見 [fixtures/RNO-RECORDS.md](../../fixtures/RNO-RECORDS.md)（建腳本後自動產生）。

---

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

建議建立順序：波次 1 issue → 2 approval → 3 query → 4～5 carry。延後：待簽入賬／Reverse（需 seed＋#23）。

---

## 3. 規劃總表

| 計畫檔 | 中文 | 領域 | 優先 | 波次 | 消費狀態 | 產出狀態 | 主要變因 | 進度 | 受阻 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| [issue/issue-header-by-region](./issue/issue-header-by-region.md) | 表頭依地區 | issue | P0 | 1 | — | ST-DRAFT（可選） | D1,D6 | 計畫中 | — |
| [issue/issue-header-cascade-reset](./issue/issue-header-cascade-reset.md) | 表頭連動清空 | issue | P0 | 1 | — | — | D1 | 計畫中 | — |
| [issue/issue-detail-module-fields](./issue/issue-detail-module-fields.md) | 模組明細欄 | issue | P0 | 1 | — | — | D4 | 計畫中 | CN 測資 |
| [issue/issue-field-length-limits](./issue/issue-field-length-limits.md) | 字數上限 | issue | P1 | 1 | — | — | 字數表 | 計畫中 | KG-10 |
| [issue/issue-detail-amount-currency](./issue/issue-detail-amount-currency.md) | 金額幣別 | issue | P1 | 1 | — | — | D1,D2 | 計畫中 | — |
| [issue/issue-paid-statement-selection](./issue/issue-paid-statement-selection.md) | Paid 對帳單 | issue | P0 | 1 | 對帳單 unposted | ST-DRAFT／送出 | D2,D3 | 計畫中 | 測資消耗 KG-07 |
| [issue/issue-receipt-wzs-wtzs](./issue/issue-receipt-wzs-wtzs.md) | 開立收據 | issue | P2 | 1 | — | — | D1 WZS | 計畫中 | — |
| [issue/issue-submit-negative](./issue/issue-submit-negative.md) | 送出負向 | issue | P0 | 1 | — | ST-DRAFT | D1 | 計畫中 | 無承辦／無主管 |
| [approval/stage1-chain-by-region](./approval/stage1-chain-by-region.md) | 第一階段依地區 | approval | P0 | 2 | ST-S1-PENDING | ST-S1-DONE-UNPAID 等 | D1,D5 | 計畫中 | CN 無承辦 |
| [approval/stage2-to-approved](./approval/stage2-to-approved.md) | 第二階段至核准 | approval | P0 | 2 | ST-S1-PENDING＋stub | ST-APPROVED／F1 | D2,D3,D5 | 計畫中 | #21 真實鏈 |
| [approval/invite-before-after](./approval/invite-before-after.md) | 邀簽前後 | approval | P1 | 2 | ST-S1-PENDING | 視路徑 | — | 計畫中 | — |
| [approval/virtual-account-rules](./approval/virtual-account-rules.md) | 虛擬帳號規則 | approval | P1 | 2 | ST-S1-PENDING TW | 含 VA | D1,D3 | 計畫中 | Paid 是否應產號待確認 |
| [query/pending-filters-and-sort](./query/pending-filters-and-sort.md) | 待簽核篩選 | query | P1 | 3 | ST-S1-PENDING | 不改狀態 | — | 計畫中 | — |
| [query/submitted-status-actions](./query/submitted-status-actions.md) | 已申請狀態動作 | query | P0 | 3 | 多狀態 | 取消→ST-CANCELED | 狀態矩陣 | 計畫中 | — |
| [query/approved-visibility-by-state](./query/approved-visibility-by-state.md) | 已簽核可見性 | query | P1 | 3 | 已簽過的單 | 不改 | — | 計畫中 | — |
| [carry/carry-visibility-by-role-stage](./carry/carry-visibility-by-role-stage.md) | 入賬顯示權限 | carry | P0 | 4 | ST-S2-F1 | — | D7 | 計畫中 | Posted 受阻 |
| [carry/carry-edit-dialog](./carry/carry-edit-dialog.md) | 入賬編輯彈窗 | carry | P0 | 4 | ST-CARRY-UNPOSTED | — | 字數 | 計畫中 | — |
| [carry/carry-regenerate](./carry/carry-regenerate.md) | 入賬重產 | carry | P0 | 4 | ST-S2-F1／AR01 | — | D5 | 計畫中 | Posted 受阻 |
| [carry/carry-generation-by-company](./carry/carry-generation-by-company.md) | 入賬產製依公司 | carry | P0 | 4 | ST-S2-F1 | ST-CARRY-UNPOSTED | D1 | 計畫中 | VN 負向 |
| [carry/carry-trigger-points](./carry/carry-trigger-points.md) | 產製觸發點 | carry | P1 | 4 | Paid Stage2 | ST-S2-F1 | D2 | 計畫中 | #21 |
| [carry/carry-finance1-approve-validation](./carry/carry-finance1-approve-validation.md) | F1 同意檢核 | carry | P0 | 5 | ST-S2-F1 | ST-APPROVED 或擋 | — | 計畫中 | — |
| [carry/carry-report-filters](./carry/carry-report-filters.md) | 入賬報表篩選 | carry | P1 | 5 | 有 acctant 的單 | — | — | 計畫中 | Posted／Reverse 受阻 |

### 延後（本次不建計畫檔）

- 待簽核入賬清單、待簽核 Reverse（需 Post Review seed／Posted／#23；KG-14）

### 既有 spec 需修正（詳見各檔「人工補充」）

| 檔 | 問題 |
| --- | --- |
| `partial/generate-carry-on-finance1`、`carry-negative-cases` | KG-15：讀 `data.heads`；N 系列改 F1＋管理角色 |
| `scenario/reissue-and-status-rules` | Unpaid 永不跑「核准後不可取消」 |
| `scenario/paid-select-statement-then-cancel` | KG-07 消耗對帳單 |
| `partial/carry-report-query` | 認領 `posted` 永遠 skip |

---

## 4. 案例編號前綴

| 前綴 | 領域 |
| --- | --- |
| ISS- | issue |
| APV- | approval |
| QRY- | query |
| CRY- | carry |

完整案號例：`ISS-01`、`APV-03`（寫入 `[PW APV-03 <runId>]`）。
