# AR Test Data／Fixture Recipes

> **需時才讀**。Fixture＝**特性查找**，非固定歷史 seed。  
> **Scope**：AR Domain 表／查找 recipe（目前 Fixture 供已申請等 Scenario 使用）。  
> **禁止** INSERT／UPDATE／DELETE（MCP 唯讀；假資料重建另開任務）。  
> 欄位來源（2026-09-15）：Entity `ArPaymentHead`／`BaseEntity`／`SuperBaseEntity`＋`ArPaymentSubmittedDomainService`（MCP `ers-db-readonly` 當次不可用，實跑前請再以 `TARGET=dev` SELECT 核對）。

## 環境

| Target | 用途 |
|--------|------|
| DEV（`ERS_DB_READONLY_TARGET=dev`） | Fixture lookup／Scenario 資料 |
| QAS／PRD | 僅診斷 SELECT；**不得**當 Fixture 寫入環境 |

申請日 UI 預設區間：當年 1/1～系統當天（規格）；DB 對應欄位 **`cdate`**（Domain 篩選）。

---

## 表速查：`ar_payment_head`

| 欄位 | 用途 |
|------|------|
| `rno` | 繳款單號（唯一） |
| `company` | 公司別 |
| `status` | 單據狀態（如 `temporary`／`pending_approval`／`approved`／`rejected`／`canceled`／`posted`…＝`FormStatus` Description） |
| `check_status` | 繳款狀態（`Unpaid`／`Paid`／`IncorrectAmount` 等） |
| `cuser` | **申請人工號**（API 列表 `applicantEmplid`＝`cuser`；篩選亦比對 `cuser`） |
| `applicant_name`／`applicant_dept` | 顯示用 |
| `cdate` | 申請日（查詢起迄） |
| `isdeleted` | 軟刪；查詢加 `isdeleted = false` |
| `payment_type`／`payment_subject` | 類別／事項 |

規格文件寫 `applicant_id`；**現行實作以 `cuser` 為準**。

可選：`ar_approval_flow`（審核中步驟；`status = pending_approval` 時列表顯示用）。

### 抽樣 SELECT（DEV）

```sql
SELECT rno, company, status, check_status, cuser, applicant_name, cdate, isdeleted
FROM ar_payment_head
WHERE isdeleted = false
  AND cdate::date >= date_trunc('year', CURRENT_DATE)::date
  AND cdate::date <= CURRENT_DATE
ORDER BY cdate DESC
LIMIT 50;
```

```sql
SELECT status, COUNT(*) AS cnt
FROM ar_payment_head
WHERE isdeleted = false
  AND cdate::date >= date_trunc('year', CURRENT_DATE)::date
  AND cdate::date <= CURRENT_DATE
GROUP BY status;
```

---

## Fixture 共通規則

1. 依 **Required characteristics** lookup。  
2. 找到 → 回傳具體 `rno`／`cuser` 等（寫入當次 verify-log note）。  
3. 找不到 → **`DATA_NOT_AVAILABLE`**（非 Functional FAIL）；**不得 INSERT**。  
4. 建議後續 DEV fixture 任務（見升級條件）。  
5. **不**假設歷史 `SUBM260914*` 永存。

### 升級條件

同一 Fixture 在 ≥3 次真實測試中有 **≥2 次** `DATA_NOT_AVAILABLE` → 提議建立 DEV fixture seed（另任務；本檔不附 INSERT）。

---

## FIX-AR-SUBMITTED-MULTI

### Required characteristics

- `environment = DEV`
- ≥2 筆 `ar_payment_head`（`isdeleted = false`）
- `cdate` 落在當年 1/1～今天
- 理想：`status` 至少 2 種不同值；若庫中區間內僅 1 種 status，仍要求 ≥2 筆並在 note 記錄實際 status 集合

### Lookup strategy

1. 跑上方 GROUP BY／LIMIT 50 抽樣  
2. 若 `COUNT(*) >= 2` → 取至少 2 個 `rno` 回傳  
3. 否則 → `DATA_NOT_AVAILABLE`

---

## FIX-AR-APPLICANT-OWN

### Required characteristics

- `environment = DEV`
- ≥1 筆：`cuser`＝**當前 TP-APPLICANT 登入工號**（大小寫不敏感）
- `cdate` 在可查區間；`isdeleted = false`

### Lookup strategy

```sql
SELECT rno, company, status, cuser, cdate
FROM ar_payment_head
WHERE isdeleted = false
  AND lower(cuser) = lower(:current_emplid)
  AND cdate::date >= date_trunc('year', CURRENT_DATE)::date
  AND cdate::date <= CURRENT_DATE
LIMIT 20;
```

1. 有 ≥1 列 → 回傳 rno 列表  
2. 否則 → `DATA_NOT_AVAILABLE`

---

## FIX-AR-HEAD-BY-RNO

### Required characteristics

- `environment = DEV`
- 一個**完整** `rno`（建議從 MULTI 結果挑一筆）
- `isdeleted = false`；該 `rno` 在 head 唯一

### Lookup strategy

1. 從 `FIX-AR-SUBMITTED-MULTI` 結果取完整 `rno`，或  

```sql
SELECT rno FROM ar_payment_head
WHERE isdeleted = false AND rno = :full_rno
LIMIT 1;
```

2. 找不到 → `DATA_NOT_AVAILABLE`

> 列表 API 對 rno 為 `Contains`（模糊）；Scenario 仍用**完整單號**並断言回傳列 `rno` 與輸入相等（見 [ar-submitted-scenarios.md](./ar-submitted-scenarios.md)）。
