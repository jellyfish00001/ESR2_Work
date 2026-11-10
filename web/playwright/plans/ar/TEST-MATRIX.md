# AR Playwright 變因矩陣（TEST-MATRIX）

> 規劃用；對應 [README.md](./README.md) 與各群組計畫。測資抽樣：DEV `erswwdev`，2026-10-07。  
> 程式現況為準；規格與碼不一致處見 **KG**。

---

## 1. 變因維度

### D1 地區／公司

| 代碼 | 地區 | 本位幣 | 開立差異 | 簽核差異 | 入賬差異 | DEV 事項（有啟用） |
| --- | --- | --- | --- | --- | --- | --- |
| WHQ | TW | NTD | 載具區、對象鎖定、未稅 LC/1.05、QR 欄 | 無關卡→`TwPersonInChargeRequired`；遺失賠償才需主管 | DR／SA；postdate/docdate=null；小數 0 | 47；有承辦 46；模組 A00,A08 |
| WZS／WTZS | CN | RMB | 開立收據勾選；無載具 | 必有部級主管；無承辦時仍須主管 | WZS postdate/docdate=null；小數 2 | 各 23；**無承辦**；A00～A07 |
| WCD／WCQ | CN | RMB | 同 CN | 同 CN | postdate/docdate=`cdate`；reference=rno | WCD 20／WCQ 21；**無承辦**；含 A09 |
| WVN | VN | VND | 無載具；金額取整同 NTD | 必有部級主管 | **不支援**→`CompanyNotSupported` | 12；**無承辦**；A01,A03,A04,A07,A09 |
| 同組 | — | — | 公司清單含同組（重慶／中山／成都／昆山） | — | — | 過濾「須有事項」已被註解 |

> CN／VN 事項 `person_in_charge` 目前全空：送出非 TW 會走 `DeptManagerRequired`（找不到主管）或有主管則僅部級關。測非 TW 簽核前先確認組織樹／主管或 `DATA_NOT_AVAILABLE`。

### D2 繳款方式

| 值 | 影響 |
| --- | --- |
| REMIT | Paid 對帳單查 ICBC／CCB／Unified（公司相等） |
| QR | 明細 `slip_code` 必填（僅 UI）；Paid 查 `ar_bank_stmt_qr` |
| CASH | Paid 查對帳單回錯誤；第二階段多 Fund 關 |

### D3 繳款狀態 `check_status`

| 值 | 開立／送出 | 第二階段 |
| --- | --- | --- |
| Unpaid | 預設；手動金額 | 第一階段簽完→**中間態**（待 #21） |
| Paid | 金額從對帳單；送出綁定＋同次寫 Stage2（future） | 可 `/stage2` 或 stub |
| IncorrectAmount | 少見；與 Paid 同可產 Stage2 | 同左 |

### D4 模組（`payment_subject_module`）

| 模組 | 明細欄位（Entity 長度） | DEV 有資料公司 |
| --- | --- | --- |
| A00 | 無額外欄（常見預設） | WHQ／CN |
| A01 | 預支經辦 50／事項 200／單號 15 | WZS,WTZS,WCD,WCQ,WVN |
| A02 | 社保辦理人 50／部門 20 | WZS,WTZS,WCD |
| A03 | 廠商名稱 100；footer 公告 | WZS,WTZS,WCD,WCQ,WVN |
| A04 | 理賠人 50／部門 20；AR04 分攤／分配 | 同上 |
| A05 | 培訓費部門 20 | WZS,WTZS |
| A06 | 料號 50／報廢單號 15 | WZS,WTZS |
| A07 | 政府單位 100／補助事項 200 | WZS,WTZS,WCD,WCQ,WVN |
| A08 | 訂單 15／產品名稱 200 | **僅 WHQ** |
| A09 | 薪資年月 6（YYYYMM）；必填（KG-01 2026-10-13 已修） | WCD,WCQ,WVN |
| （無／空） | UI 預設當 A01 | — |

### D5 類別特例

| 條件 | 行為 |
| --- | --- |
| AR01 | Stage2 system 結案 `NoNeedPost`；不產入賬列 |
| AR04 | 分攤區；`Person In Charge 2nd` 可分配 |
| 類型名含「遺失賠償」 | TW 才加部級主管關；貸方 order 可帶 project_code |
| 特賣 | 貸方 order 可帶 project_code |

### D6 繳款對象

| 值 | TW | 非 TW |
| --- | --- | --- |
| Employee（預設） | 鎖定不可改 | 可選；客戶代碼常停用（事項有碼） |
| Vendor | — | 應啟用客戶代碼（KG-03 2026-10-13 已修，ISS-03／15） |

### D7 Persona

| ID | 用途 |
| --- | --- |
| TP-APPLICANT | 開立／已申請本人 |
| TP-AR-FINANCE／TP-AR-FINANCE-ADMIN／TP-ADMIN | 管理查詢；入賬需「管理角色 **且** Finance1 待簽人」 |
| （關卡指派人） | `aassignedemplid` 分號清單；待簽核依此過濾 |

### D8 頁面三態（`ar-payment-slip`）

| 模式 | head.status | UI |
| --- | --- | --- |
| 編輯 | temporary／rejected／canceled／returned | 可暫存送出 |
| 唯讀 | pending_approval／approved／… | 欄位唯讀 |
| 簽核 | 唯讀＋有 rno＋當前為待簽人 | `app-ar-payment-sign-off`；返回鈕隱藏 |

---

## 2. 字數／長度表

### 開立表頭

| 欄位 | UI maxlength／validator | Entity／DTO | 備註 |
| --- | --- | --- | --- |
| payment_subject | 100 | DTO 100 | 送出後端再檢 |
| rno | 唯讀 | 15 | — |
| customer_code | — | 20 | 空值後端放行；有值須存在且未凍結 |
| 手機條碼 | 星號無 required＝KG-04 | 20 | 僅 TW 顯示 |
| charity_id | 停用 | 10 | — |

### 開立明細

| 欄位 | UI | Entity | 備註 |
| --- | --- | --- | --- |
| 備註 comment | **maxlength 500** | 500 | 可寫 `[PW …]` 標記 |
| payer_name | 無 maxlength；無真 required＝KG-05 | 100 | — |
| A01～A09 | 多無 UI maxlength | 見 D4 | **明細欄位普遍無 maxlength＝KG-10** |
| payroll_month A09 | 月份選擇器 | 6 | 必填（KG-01 已修） |

### 簽核／入賬編輯

| 欄位 | 上限 | 可寫 PW 標記 |
| --- | --- | --- |
| 簽核意見 comment | 500 | **是** |
| 入賬 postKey／acctCode／txtCode／custerCode／tradingPartner／lineText／asinmnt／costCenter／profiCenter1（另含日期／金額互算；Order 不可編） | 2／10／2／10／20／50／18／10／10 | **否**（勿寫；lineText 等可能拋 SAP） |
| history_update | 200（後端截斷） | — |

---

## 3. 狀態 ID（腳本銜接）

| ID | 意義 | head.status | check_status | 典型 nextStage |
| --- | --- | --- | --- | --- |
| ST-DRAFT | 暫存 | temporary | 任意 | submit／temp_edit |
| ST-S1-PENDING | 第一階段待簽 | pending_approval | Unpaid 或 Paid+Stage2 future | approval／pending_list |
| ST-S1-DONE-UNPAID | Unpaid 第一階段簽完中間態 | pending_approval | Unpaid | （等 #21） |
| ST-S2-PIC2 | 第二階段承辦二次 | pending_approval | Paid／IncorrectAmount | approval |
| ST-S2-F1 | Finance 1 待簽（入賬已產或空） | pending_approval | Paid／IncorrectAmount | carry |
| ST-APPROVED | 核准 | approved | Paid／IncorrectAmount | approved_report |
| ST-AR01-CLOSED | AR01 system 結案 | approved | — | approved_report |
| ST-REJECTED | 駁回 | rejected | — | reopen |
| ST-RETURNED | 返回 | returned | — | reopen |
| ST-CANCELED | 取消 | canceled | — | reopen |
| ST-CARRY-UNPOSTED | 入賬主檔 Unposted | pending_approval @ F1 | Paid | carry |
| ST-CARRY-POSTED | 入賬 Posted | （受阻 #23） | — | — |

### 狀態 × 頁面呈現

| 狀態 ID | 待簽核 | 已申請 | 已簽核 | 開立頁 | 入賬區塊 |
| --- | --- | --- | --- | --- | --- |
| ST-DRAFT | 無 | 可編輯／可取消 | 通常無 | 編輯 | 無 |
| ST-S1-PENDING | 當前關簽核人 | 簽核中＋關卡名／可取消 | 已簽者可見 | 唯讀＋簽核 | 無（未到 F1） |
| ST-S1-DONE-UNPAID | **無人** | 簽核中／關卡空白／**仍可取消** | 已簽者可見 | 唯讀無人簽 | 無 |
| ST-S2-F1 | F1 待簽人 | **不可取消**（Finance1 閘門） | 已簽者 | 唯讀＋簽核 | 管理角色且簽核人可見 |
| ST-APPROVED | 無 | 不可編不可取消 | 已簽者 | 唯讀 | 同意後通常唯讀 |
| ST-REJECTED | 無 | 可編輯 | 可見 | 編輯 | 無 |
| ST-RETURNED | 無 | **無編輯連結**／下拉無 returned | 可見 | 編輯（直連） | 無 |
| ST-CANCELED | 無 | 可編輯 | 可見 | 編輯 | 無 |
| ST-AR01-CLOSED | 無 | 已核准 | system 關可能不掛人名 | 唯讀 | 無列／重產 NoNeedPost |
| ST-CARRY-POSTED | — | — | — | — | 受阻 |

---

## 4. 已知缺口／疑似 bug（KG）

| ID | 摘要 | 建議案例標示 |
| --- | --- | --- |
| KG-01 | ~~A09 未進 `requiredByModule`~~（2026-10-13 已修） | 2026-10-13 回歸通過，ISS-28 已轉正向 |
| KG-02 | 送出寫 Detail `check_status` 經查已存在；實繳金額規則待問（＝繳款金額或對帳單） | 待確認後回歸 |
| KG-03 | ~~非 TW 切換對象無 `ngModelChange`~~（2026-10-13 改繳款對象會重套客戶代碼規則） | 2026-10-13 ISS-03 轉正向（改挑帶客戶代碼的非 TW 事項）；新增 ISS-15 切回 Employee 重鎖 |
| KG-04 | 手機條碼無真 required | expected-fail |
| KG-05 | 繳款人姓名無真 required | expected-fail |
| KG-06 | ~~Paid 不選對帳單仍可確認明細~~（2026-10-13 已修：前端確認擋＋後端送出檢核） | 2026-10-13 ISS-56 轉正向；新增 ISS-67 驗後端；APV-10 seed 改綁對帳單 |
| KG-07 | ~~取消後對帳單未回 unposted（永久消耗）~~（2026-10-13 76026519f 取消解綁全部對帳單） | ISS-59 改斷言回 unposted，fixture 可重用 |
| KG-08 | 申請日／繳款日用 UTC | 邊界案例 |
| KG-09 | 已申請 returned 無編輯連結 | 文件化現況 |
| KG-10 | ~~明細多數字數僅 Entity、UI 無 maxlength~~（2026-10-13 明細自由文字依 Entity 補 `maxlength`＋validator） | 2026-10-13 ISS-32／33 轉正向（UI 截斷 200） |
| KG-11 | 單號查詢略過公司權限 | 待確認 |
| KG-12 | Unpaid 簽完停 pending（#21） | 中間態專案 |
| KG-13 | 入賬錯誤文案「或」vs 程式「且」 | 斷言以程式為準 |
| KG-14 | 待簽入賬／Reverse 明細 PascalCase 空白 | 2026-10-12 已修（欄位 key 改 camelCase；同時修明細 API AutoMapper 例外），CRY-83 驗證 |
| KG-15 | `query-carry-detail` 未讀 `data.heads`；N 系列身分過時 | 既有腳本先修 |
| KG-16 | 改公司後繳款對象未清空（2026-10-13 程式改為重設 Employee；使用者決議以規格「清空」為準） | ISS-10 維持 expected-fail；改公司清空繳款方式另由 ISS-17 正向驗證 |
| KG-17 | 改繳款對象後繳款事項未清空（規格未寫，待問）；客戶代碼已會重套規則 | ISS-11 維持 expected-fail 待確認 |
| KG-18 | ~~A01～A08 明細 modal 未渲染 module extraColumns~~（2026-10-12 撤銷：腳本以不存在的 formcontrolname attribute 定位） | ISS-20～27 改為正向通過 |

---

## 5. DEV 測資速查 SQL

```sql
-- 公司地區
SELECT company, area, base_currency FROM bd_company_category
WHERE isdeleted = false AND company IN ('WHQ','WZS','WTZS','WCD','WCQ','WVN');

-- 事項：承辦／F1／模組
SELECT company, payment_subject_module, payment_type_code, payment_subject,
       person_in_charge, finance1_pic
FROM ar_sys_payment_item
WHERE isdeleted = false AND isenable = 'Y' AND company = :company;

-- 單據核對（人工／腳本）
SELECT rno, company, status, check_status, cuser, isdeleted, cdate
FROM ar_payment_head WHERE rno = :rno;

SELECT rno, step, "order", status, aassignedemplid, approveremplid, comment, count
FROM ar_approval_flow WHERE rno = :rno ORDER BY count DESC, "order";
```
