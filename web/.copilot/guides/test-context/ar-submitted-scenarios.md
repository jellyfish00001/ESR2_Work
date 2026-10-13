# AR Submitted Scenarios（已申請表單查詢）

> **需時才讀**。  
> **Scope**：已申請表單查詢（`ar-payment-report-submitted`／`ArPaymentSubmitted`）。  
> 引用 [ui-verify.md](../ui-verify.md)、[db-readonly.md](../db-readonly.md)、[ar-personas.md](./ar-personas.md)、[ar-test-data.md](./ar-test-data.md)。

## Selection Hints（無自動 resolver）

改碼後看 `git diff` → 對照下方 **Affected when** → 跑受影響 Scenario（可多則）。無命中可不跑，或僅跑 `SC-AR-SUBMITTED-QUERY-01` 作煙霧。

| Scenario | Affected when |
|----------|----------------|
| `SC-AR-SUBMITTED-QUERY-01` | Submitted list query／filter／status display／list mapping／`ArPaymentSubmitted` query API／`ar-payment-report-submitted` UI |
| `SC-AR-SUBMITTED-APPLICANT-01` | applicant permissions／applicant input／role handling／Submitted `ManageRoles` |
| `SC-AR-SUBMITTED-RNO-01` | rno query／繳款單號優先／search priority／query API |

## 結果雙軌（每則必記）

| 維度 | 值 |
|------|-----|
| `functional_result` | `PASS` \| `FAIL` \| `DATA_NOT_AVAILABLE` |
| `evidence_status` | `COMPLETE` \| `INCOMPLETE` |

- Screenshot **不**參與 Functional 判定；缺圖 → 僅 `INCOMPLETE`，**不得**改成 Functional `FAIL`。  
- Fixture 找不到 → `DATA_NOT_AVAILABLE`（可無 UI 截圖）。

## Evidence 命名

目錄：`.copilot/temp/screenshots/`  
`run_id`＝`yyyyMMdd-HHmmss`（本地或 UTC，寫入 verify-log）

- `{SCENARIO_ID}_{run_id}_final.png`
- `{SCENARIO_ID}_{run_id}_failure.png`（僅 `functional_result=FAIL` 且需另幀）

## verify-log 欄位

```text
- kind: ui
- time: <execution timestamp>
- environment: DEV|qas|prd|local
- scenario: SC-…
- persona: TP-…
- fixture: FIX-…
- functional_result: PASS|FAIL|DATA_NOT_AVAILABLE
- evidence_status: COMPLETE|INCOMPLETE
- evidence: <paths>
- note: API/DB 摘要；無帳密
```

## Personal Run 接點

若 `.copilot/temp/agent-runs/current-run.md` 存在：於 **Verification** 摘要 `Scenario`／`Persona`／`Fixture`／`Result`（functional）／`Evidence`（status＋paths）。**不**改 template。無檔則只寫 verify-log。

---

## SC-AR-SUBMITTED-QUERY-01

| 項 | 值 |
|----|-----|
| Persona | `TP-AR-FINANCE-ADMIN` |
| Fixture | `FIX-AR-SUBMITTED-MULTI` |
| Route | `/ers/ar-payment-report-submitted`（或 menu 繳款已申請報表） |
| API | `/api/ArPaymentSubmitted` query（及 companies／types 若載入需要） |

### 流程

1. Preflight health（UI 4200／API 5000）  
2. Lookup Fixture（DEV）  
3. 以管理角色開頁 → 預設日期查詢 → 見列表  

### Functional PASS（皆成立）

1. Health OK  
2. Query API HTTP 200 且業務成功（如 `status=1`）  
3. DOM：表格可見 ≥1 列  
4. DB：抽樣 1 個畫面上 `rno`，`ar_payment_head` 存在且 `company`／`status`／`cuser` 與列摘要一致  

Fixture 失敗 → `functional_result: DATA_NOT_AVAILABLE`。

### Evidence

- 必備：`…_final.png`（進 UI 後）  
- FAIL：另 `…_failure.png`（可同幀則一張）  
- 缺圖 → `evidence_status: INCOMPLETE`

### Affected when

見上表 QUERY-01。

---

## SC-AR-SUBMITTED-APPLICANT-01

| 項 | 值 |
|----|-----|
| Persona | `TP-APPLICANT` |
| Fixture | `FIX-AR-APPLICANT-OWN`（**唯一**；不用 EMPTY） |

### 流程

1. Health → Fixture lookup（`cuser`＝當前登入工號）  
2. 開同一 route → 預設查詢  

### Functional PASS（規格 §2.2／2.3）

1. Health OK  
2. DOM：申請人輸入 **readonly／disabled**  
3. 申請人顯示值＝當前登入工號  
4. Query API 200／成功；每一列 `applicantEmplid`（＝`cuser`）＝當前工號  
5. DB 抽樣：`cuser`＝當前工號  

### Evidence

同 QUERY-01 規則。

### Affected when

見上表 APPLICANT-01。

---

## SC-AR-SUBMITTED-RNO-01

| 項 | 值 |
|----|-----|
| Persona | `TP-AR-FINANCE-ADMIN` |
| Fixture | `FIX-AR-HEAD-BY-RNO` |

### 流程

1. Health → 取得完整 `rno`  
2. 管理角色開頁 → 填該完整單號 → 查詢（單號優先：其餘篩選去除）  

### Functional PASS（規格 §2.3 精確定位；本 Scenario 測**完整單號**）

1. Health OK  
2. Query API 200／成功  
3. 每一回傳列之 `rno` 與輸入 **大小寫不敏感相等**  
4. 列數／`total`＝ DB `isdeleted=false` 且 `rno` 相等之筆數  
5. DOM 列表單號與輸入一致  

> API 實作為 `Contains`；完整唯一單號下與相等等價。部分字串模糊另案。

### Evidence

同 QUERY-01 規則。

### Affected when

見上表 RNO-01。
