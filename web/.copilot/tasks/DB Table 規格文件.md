# DB Table 規格文件（繳款／AR）

> 來源：`DB Table 規格文件.xlsx`（目錄＋各 Sheet 欄位定義；欄位數以各 Sheet 實際欄位為準）
>
> **專案標記說明**
> - ✅ **已建立**：`api/src/ERS.Domain/Entities` 已有對應 `[Table("...")]` Entity
> - ❌ **未建立**：規格有定義，但專案尚未找到對應 Entity

## 目錄跳轉

| 序號 | 模組／說明 | 資料表 | Sheet | 欄位數 | 專案狀態 |
| --- | --- | --- | --- | ---: | --- |
| 1 | 繳款類別 (大類) | [`ar_sys_payment_type`](#ar_sys_payment_type) | 基礎資料 | 14 | ✅ 已建立 |
| 2 | 繳款事項 | [`ar_sys_payment_item`](#ar_sys_payment_item) | 基礎資料 | 26 | ✅ 已建立 |
| 3 | 繳款事項簽核流程 | [`ar_sys_payment_approval_step`](#ar_sys_payment_approval_step) | 基礎資料 | 12 | ✅ 已建立 |
| 4 | 繳款方式 (現金/匯款/二維碼) | [`ar_sys_payment_method`](#ar_sys_payment_method) | 基礎資料 | 9 | ✅ 已建立 |
| 5 | 載具條碼 | [`ar_sys_barcode`](#ar_sys_barcode) | 基礎資料 | 12 | ✅ 已建立 |
| 6 | 愛心捐贈碼 | [`ar_sys_charity`](#ar_sys_charity) | 基礎資料 | 10 | ✅ 已建立 |
| 7 | 會計科目 | [`ar_sys_account`](#ar_sys_account) | 基礎資料 | 11 | ✅ 已建立 |
| 8 | 客戶主檔 | [`ar_sys_sd_customer`](#ar_sys_sd_customer) | 基礎資料 | 14 | ✅ 已建立 |
| 9 | 簽核人員維護 | [`ar_approver`](#ar_approver) | 基礎資料 | 13 | ✅ 已建立 |
| 10 | 繳款單_Header | [`ar_payment_head`](#ar_payment_head) | 填單 | 23 | ✅ 已建立 |
| 11 | 繳款單_Detail | [`ar_payment_detail`](#ar_payment_detail) | 填單 | 38 | ✅ 已建立 |
| 12 | 繳款單_附件 | [`ar_payment_file`](#ar_payment_file) | 填單 | 17 | ✅ 已建立 |
| 13 | 繳款單_專案分攤 | [`ar_payment_project`](#ar_payment_project) | 填單 | 14 | ✅ 已建立 |
| 14 | 簽核流程主檔 | [`ar_approval_flow`](#ar_approval_flow) | 簽核 | 22 | ✅ 已建立 |
| 15 | 入賬主檔 | [`ar_cash_carryhead`](#ar_cash_carryhead) | 入賬 | 23 | ✅ 已建立 |
| 16 | 入賬明細 | [`ar_cash_carrydetail`](#ar_cash_carrydetail) | 入賬 | 63 | ✅ 已建立 |
| 17 | 二維碼對賬單 | [`ar_bank_stmt_qr`](#ar_bank_stmt_qr) | 對賬單 | 32 | ✅ 已建立 |
| 18 | 工行對賬單 | [`ar_bank_stmt_icbc`](#ar_bank_stmt_icbc) | 對賬單 | 23 | ✅ 已建立 |
| 19 | 建行對賬單 | [`ar_bank_stmt_ccb`](#ar_bank_stmt_ccb) | 對賬單 | 25 | ✅ 已建立 |
| 20 | 統一對賬單格式 | [`ar_bank_stmt_unified`](#ar_bank_stmt_unified) | 對賬單 | 20 | ✅ 已建立 |
| 21 | 客戶主檔 | [`sub_sd_customer`](#sub_sd_customer) | DSP訂閱拋送 | 8 | ✅ 已建立 |
| 22 | 載具條碼拋送Air flow | [`pub_airflow_barcode`](#pub_airflow_barcode) | DSP訂閱拋送 | 8 | ✅ 已建立 |
| 23 | 繳款單_收據 | [`ar_payment_receipt`](#ar_payment_receipt) | 填單 | 12 | ✅ 已建立 |
| 24 | 富邦FTP明細 | [`ar_bank_fubon`](#ar_bank_fubon) | 對賬單 | 11 | ✅ 已建立 |

### 統計

- 規格資料表：**24**
- ✅ 專案已建立：**24**
- ❌ 專案未建立：**0**

---

## Sheet：基礎資料

<a id="ar_sys_payment_type"></a>

### `ar_sys_payment_type` — 繳款類別 (大類) · ✅ 已建立

- Sheet：`基礎資料`
- 規格欄位數：14
- Entity：`api/src/ERS.Domain/Entities/ArSysPaymentType.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArSysPaymentType/ArSysPaymentTypeDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主鍵，自動生成 |
| 2 | payment_type_code | 繳款類別代碼 | varchar(10) | 是 |  |
| 3 | payment_type_name_zhcn | 繳款類別名稱-簡體中文 | varchar(300) | 是 | 多語言欄位 |
| 4 | payment_type_name_zhtw | 繳款類別名稱-繁體中文 | varchar(300) | 是 | 多語言欄位 |
| 5 | payment_type_name_en | 繳款類別名稱-英語 | varchar(300) | 是 | 多語言欄位 |
| 6 | payment_type_name_vn | 繳款類別名稱-越南語 | varchar(300) | 否 | 多語言欄位 |
| 7 | payment_type_name_es | 繳款類別名稱-西班牙語 | varchar(300) | 否 | 多語言欄位 |
| 8 | payment_type_name_cz | 繳款類別名稱-捷克語 | varchar(300) | 否 | 多語言欄位 |
| 9 | payment_type_description | 繳款類別描述 | varchar(300) | 否 |  |
| 10 | cdate | 創建時間 | timestamp | 否 | 審計欄位 |
| 11 | cuser | 創建人 | varchar(20) | 否 | 審計欄位 |
| 12 | mdate | 修改時間 | timestamp | 否 | 審計欄位 |
| 13 | muser | 修改人 | varchar(20) | 否 | 審計欄位 |
| 14 | isdeleted | 是否刪除 | bool | 是 | 軟刪除標記 |

---

<a id="ar_sys_payment_item"></a>

### `ar_sys_payment_item` — 繳款事項 · ✅ 已建立

- Sheet：`基礎資料`
- 規格欄位數：26
- Entity：`api/src/ERS.Domain/Entities/ArSysPaymentItem.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArSysPaymentItem/ArSysPaymentItemDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主鍵，自動生成 |
| 2 | payment_type_code | 繳款類別 | varchar(10) | 是 | 關聯繳款類別代碼 |
| 3 | payment_subject | 繳款事項 | varchar(100) | 是 | 繳款事項說明 |
| 4 | payment_subject_module | 維護事項客製模組 | varchar(3) | 是 | 繳款事項在繳款單套用哪種額外的輸入項 |
| 5 | customer_code | 客戶代碼 | varchar(20) | 否 |  |
| 6 | invoice_name | 發票品名 | varchar(256) | 否 |  |
| 7 | gl_account | 會計科目 | varchar(50) | 否 |  |
| 8 | tax_gl_account | 稅金科目 | varchar(50) | 否 |  |
| 9 | tax_rate | 稅率 | numeric(15,2) | 否 |  |
| 10 | tax_code | 稅碼 | varchar(10) | 否 |  |
| 11 | assignment | 任務 | varchar(20) | 否 |  |
| 12 | finance1_pic | 財務1工號 | varchar(500) | 是 |  |
| 13 | finance2_pic | 財務2工號 | varchar(500) | 否 |  |
| 14 | person_in_charge | 承辦人工號 | varchar(500) | 否 |  |
| 15 | comments | 備註（填單提示） | varchar(200) | 否 | 選中此繳款事項跳提示 |
| 16 | isenable | 是否生效 | varchar(1) | 是 | Y=生效, N=失效 |
| 17 | cost_center | 成本中心 | varchar(20) | 否 |  |
| 18 | profit_center | 利潤中心 | varchar(20) | 否 |  |
| 19 | sop_path | SOP檔案路徑 | varchar(200) | 否 | SOP 檔案 MinIO存放路徑 |
| 20 | sop_filename | SOP檔案名稱 | varchar(200) | 否 | SOP 檔案原始名稱 |
| 21 | cdate | 創建時間 | timestamp | 否 | 審計欄位 |
| 22 | cuser | 創建人 | varchar(20) | 否 | 審計欄位 |
| 23 | mdate | 修改時間 | timestamp | 否 | 審計欄位 |
| 24 | muser | 修改人 | varchar(20) | 否 | 審計欄位 |
| 25 | isdeleted | 是否刪除 | bool | 是 | 軟刪除標記 |
| 26 | company | 公司 | varchar(20) | 是 | 默認空字符串 |

---

<a id="ar_sys_payment_approval_step"></a>

### `ar_sys_payment_approval_step` — 繳款事項簽核流程 · ✅ 已建立

- Sheet：`基礎資料`
- 規格欄位數：12
- Entity：`api/src/ERS.Domain/Entities/ArSysPaymentApprovalStep.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArSysPaymentApprovalStep/ArSysPaymentApprovalStepDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主鍵，自動生成 |
| 2 | payment_subject_id | 關聯繳款事項 | uuid | 是 | FK → ar_sys_payment_subject |
| 3 | step | 簽核步驟序號 | varchar(10) | 是 | 如 1,2,3… 決定簽核順序 |
| 4 | step_name | 簽核步驟名稱 | varchar(100) | 是 | 如 承辦簽核、會計覆核… |
| 5 | approver_emplid | 簽核人工號 | varchar(20) | 是 |  |
| 6 | approver_name | 簽核人姓名 | varchar(50) | 否 |  |
| 7 | cdate | 創建時間 | timestamp | 否 | 審計欄位 |
| 8 | cuser | 創建人 | varchar(20) | 否 | 審計欄位 |
| 9 | mdate | 修改時間 | timestamp | 否 | 審計欄位 |
| 10 | muser | 修改人 | varchar(20) | 否 | 審計欄位 |
| 11 | isdeleted | 是否刪除 | bool | 是 | 軟刪除標記 |
| 12 | company | 公司 | varchar(20) | 是 | 默認空字符串 |

---

<a id="ar_sys_payment_method"></a>

### `ar_sys_payment_method` — 繳款方式 (現金/匯款/二維碼) · ✅ 已建立

- Sheet：`基礎資料`
- 規格欄位數：9
- Entity：`api/src/ERS.Domain/Entities/ArSysPaymentMethod.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArSysPaymentMethod/ArSysPaymentMethodDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主鍵，自動生成 |
| 2 | method_code | 繳款方式代碼 | varchar(10) | 是 | 如 CASH/REMIT/QR |
| 3 | method_name | 繳款方式名稱 | varchar(100) | 是 | 如 現金/銀行匯款/二維碼支付 |
| 4 | cdate | 創建時間 | timestamp | 否 | 審計欄位 |
| 5 | cuser | 創建人 | varchar(20) | 否 | 審計欄位 |
| 6 | mdate | 修改時間 | timestamp | 否 | 審計欄位 |
| 7 | muser | 修改人 | varchar(20) | 否 | 審計欄位 |
| 8 | isdeleted | 是否刪除 | bool | 是 | 軟刪除標記 |
| 9 | company | 公司 | varchar(20) | 是 | 默認空字符串 |

---

<a id="ar_sys_barcode"></a>

### `ar_sys_barcode` — 載具條碼 · ✅ 已建立

- Sheet：`基礎資料`
- 規格欄位數：12
- Entity：`api/src/ERS.Domain/Entities/ArSysBarcode.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArSysBarcode/ArSysBarcodeDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | emplid | 员工代号 | varchar(11) | 是 | 来源 PS_Z_BARCODE_ID.EMPLID |
| 3 | barcode_id | 载具条码 | varchar(20) | 是 | 手机条码 |
| 4 | donate_indicator | 捐赠标识 | varchar(1) | 是 | Y/N，是否爱心捐赠 |
| 5 | charity_id | 爱心码ID | varchar(7) | 是 | 爱心捐赠码 |
| 6 | print_indicator | 打印标识 | varchar(1) | 是 | Y/N |
| 7 | reported_flag | 已申报标识 | varchar(1) | 是 | Y/N |
| 8 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 9 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 10 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 11 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 12 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

<a id="ar_sys_charity"></a>

### `ar_sys_charity` — 愛心捐贈碼 · ✅ 已建立

- Sheet：`基礎資料`
- 規格欄位數：10
- Entity：`api/src/ERS.Domain/Entities/ArSysCharity.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArSysCharity/ArSysCharityDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | charity_id | 爱心捐赠码ID | varchar(7) | 是 | FK → ar_sys_barcode.charity_id，如 888 |
| 3 | effdt | 生效日期 | date | 否 | 来源于 PS_Z_CHARITIES_TBL.EFFDT |
| 4 | status | 状态 | varchar(1) | 是 | A=有效 / I=无效 |
| 5 | descr | 慈善机构名称 | varchar(30) | 是 | 机构名称说明 |
| 6 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 7 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 8 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 9 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 10 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

<a id="ar_sys_account"></a>

### `ar_sys_account` — 會計科目 · ✅ 已建立

- Sheet：`基礎資料`
- 規格欄位數：11
- Entity：`api/src/ERS.Domain/Entities/ArSysAccount.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | acctcode | 科目代码 | varchar(50) | 是 | 会计科目代码，索引 acctcode_idx |
| 3 | acctname | 科目名称 | varchar(50) | 是 | 会计科目名称 |
| 4 | seq | 排序序号 | int4 | 是 | 排序用 |
| 5 | stat | 状态 | varchar(1) | 否 | 状态代码 |
| 6 | company | 公司 | varchar(20) | 是 | 公司代码 |
| 7 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 8 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 9 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 10 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 11 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

<a id="ar_sys_sd_customer"></a>

### `ar_sys_sd_customer` — 客戶主檔 · ✅ 已建立

- Sheet：`基礎資料`
- 規格欄位數：14
- Entity：`api/src/ERS.Domain/Entities/ArSysSdCustomer.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArSysSdCustomer/ArSysSdCustomerDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主鍵 | uuid | 是 | 主鍵，自動生成 |
| 2 | customer_code | 客戶代碼 | varchar(10) | 是 | 唯一識別客戶的代碼 |
| 3 | customer_name | 客戶名稱 | varchar(40) | 否 | 客戶正式登記的主要名稱 |
| 4 | account_group | 會科群組 | varchar(10) | 否 | 分類客戶帳戶，例如根據地區、類型分組 |
| 5 | company_code | 公司代碼 | varchar(4) | 否 |  |
| 6 | created_date | 建立日期 | timestamp | 否 | Date on which the Record Was Created |
| 7 | IS_block | 是否停用 | varchar(1) | 否 | Deletion Flag for Master Record (Company Code Level) |
| 8 | country_key | 國家代碼 | varchar(3) | 否 |  |
| 9 | vat_no | 增值稅登記號碼 | varchar(20) | 否 |  |
| 10 | cdate | 創建時間 | timestamp | 否 | 審計欄位 |
| 11 | cuser | 創建人 | varchar(20) | 否 | 審計欄位 |
| 12 | mdate | 修改時間 | timestamp | 否 | 審計欄位 |
| 13 | muser | 修改人 | varchar(20) | 否 | 審計欄位 |
| 14 | isdeleted | 是否刪除 | bool | 是 | 軟刪除標記 |

---

<a id="ar_approver"></a>

### `ar_approver` — 簽核人員維護 · ✅ 已建立

- Sheet：`基礎資料`
- 規格欄位數：13
- Entity：`api/src/ERS.Domain/Entities/ArApprover.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArApprover/ArApproverDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主鍵 | uuid | 是 | 主鍵，自動生成 |
| 2 | plant | 廠區 | varchar(20) | 否 | 廠區/據點代碼 |
| 3 | company | 公司 | varchar(20) | 是 | 公司代碼 |
| 4 | approver_emplid | 簽核人工號 | varchar(20) | 否 | 預設 '' (空字串) |
| 5 | approver_name | 簽核人姓名 | varchar(50) | 否 | 對應員工姓名 |
| 6 | category | 類別代碼 | varchar(30) | 否 | 預設 '0' |
| 7 | step_name | 簽核步驟名稱 | varchar(30) | 否 | 簽核關卡名稱 (如 承辦、部門主管) |
| 8 | signlevel | 簽核層級 | varchar(10) | 否 | 簽核順序層級 |
| 9 | cdate | 創建時間 | timestamp | 否 | 審計欄位 |
| 10 | cuser | 創建人 | varchar(20) | 否 | 審計欄位 |
| 11 | mdate | 修改時間 | timestamp | 否 | 審計欄位 |
| 12 | muser | 修改人 | varchar(20) | 否 | 審計欄位 |
| 13 | isdeleted | 是否刪除 | bool | 是 | 軟刪除標記 |

---

## Sheet：填單

<a id="ar_payment_head"></a>

### `ar_payment_head` — 繳款單_Header · ✅ 已建立

- Sheet：`填單`
- 規格欄位數：23
- Entity：`api/src/ERS.Domain/Entities/ArPaymentHead.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArPayment/ArPaymentHeadDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | rno | 缴款单号 | varchar(15) | 是 | 业务单据编号，系统自动生成 |
| 3 | formcode | 单据别 | varchar(10) | 是 | 如 缴款单 |
| 4 | company | 公司 | varchar(20) | 是 | 默认空字符串 |
| 5 | payment_method | 缴款方式 | varchar(10) | 是 | FK -> ar_sys_payment_method |
| 6 | payment_type | 缴款类别 | varchar(10) | 是 | FK -> ar_sys_payment_type |
| 7 | payment_subject | 缴款事项 | varchar(100) | 是 | FK -> ar_sys_payment_subject |
| 8 | category | 缴款对象 | varchar(10) | 否 | 员工/厂商(英文)，TW公司默认员工不可编辑 |
| 9 | customer_code | 客户代码 | varchar(20) | 否 | 员工时自动带入，厂商时必填搜索 |
| 10 | applicant_dept | 申请部门 | varchar(20) | 否 | 系统自动带入 |
| 11 | applicant_name | 申请人姓名 | varchar(50) | 否 | 系统自动带入 |
| 12 | mobile_barcode | 手机条码 | varchar(20) | 否 | TW only，来源为手机条码主档 |
| 13 | donate_invoice | 捐赠发票 | varchar(5) | 否 | TW only，N/Y，默认null |
| 14 | print_invoice | 是否列印發票 | varchar(5) | 否 | TW only，N/Y，默认null |
| 15 | charity_id | 愛心碼 | varchar(10) | 否 | TW only，如果勾選是，將設定的charity_id放入，默认null |
| 16 | total_amount | 缴款总金额 | numeric(15,2) | 否 | detail金额汇总 |
| 17 | status | 状态 | varchar(50) | 是 | 待签核/签核中/已签核/作废 |
| 18 | check_status | 繳款状态 | varchar(20) | 否 | Unpaid/IncorrectAmount/Paid |
| 19 | cdate | 创建时间 | timestamp | 否 | 审计字段，即申请日期 |
| 20 | cuser | 创建人 | varchar(20) | 否 | 审计字段，即申请人工号 |
| 21 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 22 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 23 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

<a id="ar_payment_detail"></a>

### `ar_payment_detail` — 繳款單_Detail · ✅ 已建立

- Sheet：`填單`
- 規格欄位數：38
- Entity：`api/src/ERS.Domain/Entities/ArPaymentDetail.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArPayment/ArPaymentDetailDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | rno | 缴款单号 | varchar(15) | 是 | FK -> ar_payment_head.rno，1:N 关联 |
| 3 | line_no | 行号 | varchar(10) | 是 | 明细行序号，如 1,2,3... |
| 4 | item_desc | 项目说明 | varchar(300) | 否 |  |
| 5 | payee_dept | 收款部门 | varchar(20) | 否 | 默认=申请部门，特卖有固定部门 |
| 6 | stmt_id | 對帳單id | uuid | 否 | 對齊銀行對帳單Table的id欄位 |
| 7 | amount | 金额 | numeric(15,2) | 否 | 繳款金額 |
| 8 | tax_amount | 税额 | numeric(15,2) | 否 |  |
| 9 | payer_name | 缴款人/厂商名称 | varchar(100) | 否 |  |
| 10 | advance_agent | 预支金经办人 | varchar(50) | 否 | 缴款事项=预支金缴回 |
| 11 | advance_item | 预支事项 | varchar(200) | 否 | 缴款事项=预支金缴回 |
| 12 | advance_rno | 预支单号 | varchar(15) | 否 | 缴款事项=预支金缴回 |
| 13 | social_agent | 社保办理人 | varchar(50) | 否 | 缴款事项=代收社保款 |
| 14 | social_agent_dept | 社保办理人部门 | varchar(20) | 否 | 缴款事项=代收社保款 |
| 15 | vendor_name | 厂商名称 | varchar(100) | 否 | 缴款事项=停车费/水电费等 |
| 16 | claim_person | 理赔人 | varchar(50) | 否 | 缴款事项=雇主责任险理赔 |
| 17 | claim_person_dept | 理赔人部门 | varchar(20) | 否 | 缴款事项=雇主责任险理赔 |
| 18 | training_dept | 培训费挂账部门 | varchar(20) | 否 | 缴款事项=员工外训缴回 |
| 19 | material_no | 料号 | varchar(50) | 否 | 缴款事项=来料赔偿款 |
| 20 | scrap_rno | 报废单号 | varchar(15) | 否 | 缴款事项=来料赔偿款 |
| 21 | gov_unit | 政府单位 | varchar(100) | 否 | 缴款事项=政府补助 |
| 22 | subsidy_item | 补助事项 | varchar(200) | 否 | 缴款事项=政府补助 |
| 23 | order_no | 订单编号 | varchar(15) | 否 | 缴款类别=内部销售 |
| 24 | product_name | 产品名称 | varchar(200) | 否 | 缴款类别=内部销售 |
| 25 | payroll_month | 薪資歸屬年月 | varchar(6) | 否 | 繳款類別=薪資繳回以SA分錄入帳 |
| 26 | issue_receipt | 开立收据 | varchar(5) | 否 | WZS，是/否 |
| 27 | payment_date | 缴款日期 | timestamp | 否 | 签核后回写 |
| 28 | check_status | 繳款状态 | varchar(20) | 否 | Unpaid : 未繳款<br>Overpaid:溢繳​<br>Shortfall: 短缺<br>Even: 金額一致 |
| 29 | currency | 币别 | varchar(10) | 是 | 依据公司别默认币别 |
| 30 | bank_name | 银行名称 | varchar(100) | 否 | 對賬單帶出 |
| 31 | bank_account | 虚拟账号 | varchar(170) | 否 | TW生成虛擬賬號時填入,其他Site的收款賬號 |
| 32 | project_code | 项目代码 | varchar(20) | 否 | 签核用，default=DEPT |
| 33 | description | 备注说明 | varchar(500) | 否 |  |
| 34 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 35 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 36 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 37 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 38 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

<a id="ar_payment_file"></a>

### `ar_payment_file` — 繳款單_附件 · ✅ 已建立

- Sheet：`填單`
- 規格欄位數：17
- Entity：`api/src/ERS.Domain/Entities/ArPaymentFile.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArPayment/ArPaymentFileDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | rno | 缴款单号 | varchar(20) | 是 | FK → ar_payment_head.rno |
| 3 | seq | 序号 | int4 | 是 | 附件顺序号 |
| 4 | item | 项目序号 | int4 | 是 | 项目行序号 |
| 5 | category | 附件分类 | varchar(50) | 否 |  |
| 6 | filetype | 文件类型 | varchar(100) | 否 | 如 pdf/jpg/png |
| 7 | path | 文件路径 | varchar(200) | 否 |  |
| 8 | filename | 文件名 | varchar(200) | 否 | 原始文件名 |
| 9 | tofn | 转换后文件名 | varchar(200) | 否 | 存储文件名 |
| 10 | status | 状态 | varchar(1) | 否 | A=有效 / I=无效 |
| 11 | ishead | 是否Head附件 | varchar(1) | 是 | Y/N |
| 12 | company | 公司 | varchar(20) | 是 | 默认空字符串 |
| 13 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 14 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 15 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 16 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 17 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

<a id="ar_payment_project"></a>

### `ar_payment_project` — 繳款單_專案分攤 · ✅ 已建立

- Sheet：`填單`
- 規格欄位數：14
- Entity：`api/src/ERS.Domain/Entities/ArPaymentProject.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArPayment/ArPaymentProjectDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | rno | 缴款单号 | varchar(15) | 是 | FK → ar_payment_head.rno |
| 3 | line_no | 明细行号 | varchar(10) | 是 | 同一明细行可分摊到多个专案 |
| 4 | project_code | 专案代码 | varchar(20) | 是 |  |
| 5 | deptid | 部门代码 | varchar(20) | 是 |  |
| 6 | amount | 分摊總金额 | numeric(15,2) | 是 | 该明细行分摊到此专案的金额 |
| 7 | tax_amount | 分摊稅金 | numeric(15,2) | 是 | 该明细行分摊到此专案的稅金 |
| 8 | net_amount | 分摊淨额 | numeric(15,2) | 是 | 该明细行分摊到此专案的淨额 |
| 9 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 10 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 11 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 12 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 13 | company | 公司 | varchar(20) | 是 | 默认空字符串 |
| 14 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

<a id="ar_payment_receipt"></a>

### `ar_payment_receipt` — 繳款單_收據 · ✅ 已建立

- Sheet：`填單`
- 規格欄位數：12
- Entity：`api/src/ERS.Domain/Entities/ArPaymentReceipt.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArPayment/ArPaymentReceiptDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | rno | 缴款单号 | varchar(20) | 是 | FK → ar_payment_head.rno |
| 5 | category | 附件分类 | varchar(50) | 否 |  |
| 6 | filetype | 文件类型 | varchar(100) | 否 | 如 pdf/jpg/png |
| 7 | path | 文件路径 | varchar(200) | 否 |  |
| 8 | filename | 文件名 | varchar(200) | 否 | 原始文件名 |
| 12 | company | 公司 | varchar(20) | 是 | 默认空字符串 |
| 13 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 14 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 15 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 16 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 17 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

## Sheet：簽核

<a id="ar_approval_flow"></a>

### `ar_approval_flow` — 簽核流程主檔 · ✅ 已建立

- Sheet：`簽核`
- 規格欄位數：22
- Entity：`api/src/ERS.Domain/Entities/Approval/ArApprovalFlow.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArApprovalFlow/ArApprovalFlowDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主鍵，自動生成 |
| 2 | rno | 單號 | varchar(200) | 是 |  |
| 3 | step | 簽核步驟 | numeric(8) | 是 |  |
| 4 | step_name | 步驟名稱 | varchar(100) | 否 |  |
| 5 | assigned_name | 指派人姓名 | varchar(100) | 是 |  |
| 6 | approver_name | 簽核人姓名 | varchar(100) | 否 |  |
| 7 | assigned_deptid | 指派部門 | varchar(100) | 否 |  |
| 8 | status | 簽核狀態 | varchar(50) | 是 |  |
| 9 | next_flowid | 下一流程ID | uuid | 是 | 默認 00000000-0000-0000-0000-000000000000 |
| 10 | company | 公司 | varchar(20) | 是 |  |
| 11 | mdate | 修改時間 | timestamp | 否 | 審計欄位 |
| 12 | cdate | 創建時間 | timestamp | 否 | 審計欄位 |
| 13 | cuser | 創建人 | varchar(20) | 否 | 審計欄位 |
| 14 | muser | 修改人 | varchar(20) | 否 | 審計欄位 |
| 15 | isdeleted | 是否刪除 | bool | 是 | 軟刪除標記 |
| 16 | comment | 備註 | varchar(500) | 否 |  |
| 17 | aassigned_emplid | 指派人帳號 | varchar(100) | 是 |  |
| 18 | approver_deptid | 簽核人部門 | varchar(100) | 否 |  |
| 19 | approver_emplid | 簽核人帳號 | varchar(100) | 否 |  |
| 20 | approve_date | 簽核時間 | timestamp | 否 |  |
| 21 | count | 計數 | numeric(8) | 是 | 默認 0 |
| 22 | order | 排序 | numeric(8) | 是 | 默認 0 |

---

## Sheet：入賬

<a id="ar_cash_carryhead"></a>

### `ar_cash_carryhead` — 入賬主檔 · ✅ 已建立

- Sheet：`入賬`
- 規格欄位數：23
- Entity：`api/src/ERS.Domain/Entities/ArCashCarryhead.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArCashCarryDetail/ArCashCarryheadDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | carryno | 入账编号 | varchar(20) | 是 | 业务单据编号，UNIQUE INDEX |
| 3 | postdate | 入账日期 | timestamp | 否 |  |
| 4 | acctant | 会计人员 | varchar(20) | 否 |  |
| 5 | company_code | 公司代码 | varchar(20) | 是 |  |
| 6 | company | 公司 | varchar(20) | 是 | 默认空字符串 |
| 7 | basecurr | 基准币别 | varchar(20) | 否 |  |
| 8 | company_sap | SAP公司代码 | varchar(20) | 否 |  |
| 9 | docdate | 凭证日期 | timestamp | 否 |  |
| 10 | doctyp | 凭证类型 | varchar(20) | 否 |  |
| 11 | rate | 汇率 | numeric(10,5) | 否 |  |
| 12 | reference | 参考号 | varchar(50) | 否 |  |
| 13 | rno | 关联单号 | varchar(20) | 否 | 关联缴款单号，FK → ar_payment_head.rno |
| 14 | doc_no | 凭证编号 | varchar(20) | 否 | SAP回写 |
| 15 | post_status | 过账状态 | varchar(20) | 否 | 參考ERS請款 |
| 16 | seq | 序号 | int4 | 是 | 默认0 |
| 17 | zmesgid | SAP消息ID | varchar(24) | 否 | SAP回写 |
| 18 | reverse_doc_no | 冲销凭证号 | varchar(20) | 否 |  |
| 19 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 20 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 21 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 22 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 23 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

<a id="ar_cash_carrydetail"></a>

### `ar_cash_carrydetail` — 入賬明細 · ✅ 已建立

- Sheet：`入賬`
- 規格欄位數：63
- Entity：`api/src/ERS.Domain/Entities/ArCashCarrydetail.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArCashCarryDetail/ArCashCarrydetailDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | carryno | 入账编号 | varchar(20) | 是 | FK → ar_cash_carryhead.carryno，1:N |
| 3 | cashcarryheadid | 入账头ID | uuid | 是 | FK → ar_cash_carryhead.Id |
| 4 | carritem | 入账项目 | int4 | 是 | 區分不同ar_payment_detail |
| 5 | seq | 序号 | int4 | 是 |  |
| 6 | item | 项目序号 | int4 | 是 | 默认0 |
| 7 | rno | 关联单号 | varchar(20) | 是 | 关联缴款单号 |
| 8 | docdate | 凭证日期 | timestamp | 是 |  |
| 9 | postdate | 过账日期 | timestamp | 否 |  |
| 10 | company_sap | SAP公司代码 | varchar(20) | 是 |  |
| 11 | basecurr | 基准币别 | varchar(20) | 是 |  |
| 12 | rate | 汇率 | numeric(10,5) | 是 |  |
| 13 | ref | 参考号 | varchar(50) | 否 |  |
| 14 | ref1 | 参考1 | varchar(20) | 是 |  |
| 15 | ref2 | 参考2 | varchar(50) | 否 |  |
| 16 | ref3 | 参考3 | varchar(50) | 否 |  |
| 17 | dochead | 凭证抬头 | varchar(20) | 否 |  |
| 18 | doctyp | 凭证类型 | varchar(20) | 是 |  |
| 19 | postkey | 过账码 | varchar(20) | 是 |  |
| 20 | acctcode | 会计科目代码 | varchar(20) | 否 |  |
| 21 | specgl | 特别总账标识 | varchar(20) | 否 |  |
| 22 | actamt1 | 本币金额 | numeric(18,2) | 是 |  |
| 23 | actamt2 | 外币金额 | numeric(18,2) | 是 |  |
| 24 | taxamt1 | 本币税额 | numeric(18,2) | 否 |  |
| 25 | taxamt2 | 外币税额 | numeric(18,2) | 否 |  |
| 26 | wtaxtyp | 预扣税类型 | varchar(20) | 否 |  |
| 27 | wtaxcode | 预扣税代码 | varchar(20) | 否 |  |
| 28 | wtaxamt1 | 本币预扣税额 | numeric(18,2) | 否 |  |
| 29 | wtaxamt2 | 外币预扣税额 | numeric(18,2) | 否 |  |
| 30 | payterm | 付款条件 | varchar(20) | 否 |  |
| 31 | paytyp | 付款方式 | varchar(20) | 否 |  |
| 32 | baslindate | 基准日期 | timestamp | 否 |  |
| 33 | txtcode | 文本代码 | varchar(20) | 否 |  |
| 34 | linetext | 行文本 | varchar(500) | 是 |  |
| 35 | costcenter | 成本中心 | varchar(20) | 否 |  |
| 36 | order | 订单号 | varchar(20) | 否 |  |
| 37 | proficenter1 | 利润中心1 | varchar(20) | 否 |  |
| 38 | proficenter2 | 利润中心2 | varchar(20) | 否 |  |
| 39 | plant | 工厂 | varchar(20) | 否 |  |
| 40 | busityp | 业务类型 | varchar(20) | 否 |  |
| 41 | mtrldiv | 物料部门 | varchar(20) | 否 |  |
| 42 | salsdiv | 销售部门 | varchar(20) | 否 |  |
| 43 | custercode | 客户代码 | varchar(20) | 否 |  |
| 44 | ecuster | 终端客户 | varchar(20) | 否 |  |
| 45 | tradingpartner | 贸易伙伴 | varchar(20) | 否 |  |
| 46 | asinmnt | 资产分配 | varchar(50) | 否 |  |
| 47 | formcode | 表单代码 | varchar(10) | 否 |  |
| 48 | pstitem | 过账项目 | int4 | 是 | 刪掉不要 |
| 49 | stat | 状态 | varchar(1) | 否 | 刪掉不要 |
| 50 | excelline | Excel行号 | varchar(20) | 否 | 刪掉不要 |
| 51 | acctant | 会计人员 | varchar(20) | 否 |  |
| 52 | docno | 凭证编号 | text | 否 | SAP回写 |
| 53 | sapmessage | SAP消息 | varchar(500) | 否 | SAP回写 |
| 54 | company | 公司 | varchar(20) | 是 | 默认空字符串 |
| 55 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 56 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 57 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 58 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 59 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |
| 60 | history_update | 历史更新 | varchar(200) | 否 |  |
| 61 | pname |  | varchar(256) | 否 |  |
| 62 | lieyi |  | varchar(1) | 否 |  |
| 63 | zlhyd |  | varchar(10) | 否 |  |

---

## Sheet：對賬單

<a id="ar_bank_stmt_qr"></a>

### `ar_bank_stmt_qr` — 二維碼對賬單 · ✅ 已建立

- Sheet：`對賬單`
- 規格欄位數：32
- Entity：`api/src/ERS.Domain/Entities/Bank/ArBankStmtQr.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | stmt_date | 对账单日期 | date | 是 |  |
| 3 | txn_time | 交易时间 | timestamp | 否 |  |
| 4 | terminal_id | 终端编号 | varchar(30) | 否 |  |
| 5 | icbc_order_no | 工行订单号 | varchar(50) | 是 | 主鍵（上傳要判斷不可已存在） |
| 6 | third_party_order_no | 第三方订单号 | varchar(50) | 否 |  |
| 7 | merchant_order_no | 商户订单号 | varchar(50) | 否 |  |
| 8 | txn_type | 交易类型 | varchar(20) | 否 | 消费/退款等 |
| 9 | pay_type | 支付类型 | varchar(20) | 否 | 微信支付/支付宝等 |
| 10 | pay_method | 支付方式 | varchar(30) | 否 | 扫商户二维码/公众号支付等 |
| 11 | merchant_extra | 商户附加信息 | varchar(200) | 否 |  |
| 12 | payer_bank | 付款银行 | varchar(50) | 否 |  |
| 13 | dc_flag | 借贷记标志 | varchar(4) | 否 | 借/贷 |
| 14 | card_no | 卡号 | varchar(30) | 否 |  |
| 15 | merchant_custom_data | 商户自定义数据包 | varchar(500) | 否 |  |
| 16 | total_amount | 订单总金额 | numeric(15,2) | 否 |  |
| 17 | paid_amount | 客户实付金额 | numeric(15,2) | 否 |  |
| 18 | fee_amount | 手续费金额 | numeric(15,2) | 否 |  |
| 19 | installment_fee | 分期贴息手续费 | numeric(15,2) | 否 |  |
| 20 | credit_amount | 入账金额 | numeric(15,2) | 否 |  |
| 21 | bonus_income | 红利收入 | numeric(15,2) | 否 |  |
| 22 | bonus_expense | 红利支出 | numeric(15,2) | 否 |  |
| 23 | coupon_amount | 代金券或立减优惠金额 | numeric(15,2) | 否 |  |
| 24 | rno | 單號 | varchar(30) | 否 | 對應繳款單號 |
| 25 | status | 狀態 | varchar(20) | 是 | unposted(未開單) / posted(已開單) / exempt(無需開單) |
| 26 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 27 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 28 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 29 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 30 | company | 公司 | varchar(20) | 是 | 默认空字符串 |
| 31 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |
| 32 | currency | 幣別 | varchar(10) | 否 |  |

---

<a id="ar_bank_stmt_icbc"></a>

### `ar_bank_stmt_icbc` — 工行對賬單 · ✅ 已建立

- Sheet：`對賬單`
- 規格欄位數：23
- Entity：`api/src/ERS.Domain/Entities/Bank/ArBankStmtIcbc.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | voucher_no | 凭证号 | varchar(30) | 否 |  |
| 3 | our_account | 本方账号 | varchar(30) | 是 |  |
| 4 | counter_account | 对方账号 | varchar(30) | 否 |  |
| 5 | txn_time | 交易时间 | timestamp | 是 | 精確到時分，不要秒，和balance組合主鍵 |
| 6 | dc_flag | 借贷标志 | varchar(4) | 否 | 借/贷 |
| 7 | debit_amount | 借方发生额 | numeric(15,2) | 否 |  |
| 8 | credit_amount | 贷方发生额 | numeric(15,2) | 否 | 實際發生金額 |
| 9 | counter_bank_no | 对方行号 | varchar(20) | 否 |  |
| 10 | summary | 摘要 | varchar(200) | 否 |  |
| 11 | purpose | 用途 | varchar(100) | 否 |  |
| 12 | counter_name | 对方单位名称 | varchar(100) | 否 |  |
| 13 | balance | 余额 | numeric(15,2) | 是 |  |
| 14 | extra_info | 个性化信息 | text | 否 | XML格式附加信息 |
| 15 | rno | 單號 | varchar(30) | 否 | 對應繳款單號 |
| 16 | status | 狀態 | varchar(20) | 是 | unposted(未開單) / posted(已開單) / exempt(無需開單) |
| 17 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 18 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 19 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 20 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 21 | company | 公司 | varchar(20) | 是 | 默认空字符串 |
| 22 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |
| 23 | currency | 幣別 | varchar(10) | 否 |  |

---

<a id="ar_bank_stmt_ccb"></a>

### `ar_bank_stmt_ccb` — 建行對賬單 · ✅ 已建立

- Sheet：`對賬單`
- 規格欄位數：25
- Entity：`api/src/ERS.Domain/Entities/Bank/ArBankStmtCcb.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | txn_time | 交易时间 | timestamp | 否 |  |
| 3 | debit_amount | 借方发生额(支取) | numeric(15,2) | 否 |  |
| 4 | credit_amount | 贷方发生额(收入) | numeric(15,2) | 否 |  |
| 5 | balance | 余额 | numeric(15,2) | 否 |  |
| 6 | currency | 币种 | varchar(10) | 否 | 人民币元等 |
| 7 | counter_name | 对方户名 | varchar(100) | 否 |  |
| 8 | counter_account | 对方账号 | varchar(30) | 否 |  |
| 9 | counter_bank | 对方开户机构 | varchar(100) | 否 |  |
| 10 | post_date | 记账日期 | date | 否 |  |
| 11 | summary | 摘要 | varchar(100) | 否 |  |
| 12 | remark | 备注 | varchar(200) | 否 |  |
| 13 | detail_no | 明细编号-交易流水号 | varchar(50) | 是 | 主鍵（上傳要判斷不可已存在） |
| 14 | corp_seq_no | 企业流水号 | varchar(50) | 否 |  |
| 15 | voucher_type | 凭证种类 | varchar(20) | 否 |  |
| 16 | voucher_no | 凭证号 | varchar(30) | 否 |  |
| 17 | medium_no | 交易介质编号 | varchar(30) | 否 |  |
| 18 | rno | 單號 | varchar(30) | 否 | 對應繳款單號 |
| 19 | status | 狀態 | varchar(20) | 是 | unposted(未開單) / posted(已開單) / exempt(無需開單) |
| 20 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 21 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 22 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 23 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 24 | company | 公司 | varchar(20) | 是 | 默认空字符串 |
| 25 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

<a id="ar_bank_stmt_unified"></a>

### `ar_bank_stmt_unified` — 統一對賬單格式 · ✅ 已建立

- Sheet：`對賬單`
- 規格欄位數：20
- Entity：`api/src/ERS.Domain/Entities/Bank/ArBankStmtUnified.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | txn_time | 交易时间 | timestamp | 是 | 精確到時分，不要秒，加上our_account，amount，company聯合主鍵 |
| 3 | our_account | 本方账号 | varchar(30) | 是 |  |
| 4 | counter_account | 对方账号 | varchar(30) | 否 |  |
| 5 | payer_name | 繳款姓名/廠商 | varchar(100) | 否 |  |
| 6 | pay_type | 支付类型 | varchar(20) | 是 | 銀行/微信支付等 |
| 7 | payer_bank | 付款银行 | varchar(50) | 否 |  |
| 8 | dc_flag | 借贷记标志 | varchar(4) | 否 | 借/贷 |
| 9 | currency | 幣別 | varchar(10) | 否 | RMB/VND/USD等 |
| 10 | amount | 入账金额 | numeric(15,2) | 是 |  |
| 11 | summary | 摘要 | varchar(200) | 否 |  |
| 12 | remark | 备注 | varchar(200) | 否 |  |
| 13 | rno | 單號 | varchar(30) | 否 | 對應繳款單號 |
| 14 | status | 狀態 | varchar(20) | 是 | unposted(未開單) / posted(已開單) / exempt(無需開單) |
| 15 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 16 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 17 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 18 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 19 | company | 公司 | varchar(20) | 是 | 默认空字符串 |
| 20 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

<a id="ar_bank_fubon"></a>

### `ar_bank_fubon` — 富邦FTP明細 · ✅ 已建立

- Sheet：`對賬單`
- 規格欄位數：11
- Entity：`api/src/ERS.Domain/Entities/Bank/ArBankFubon.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/ArBankFubon/ArBankFubonDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | line_content | 字串內容 | varchar(256) | 是 |  |
| 3 | txn_time | 交易时间 | timestamp | 是 |  |
| 4 | bank_account | 虛擬帳號 | varchar(20) | 是 |  |
| 5 | amount | 入账金额 | numeric(13,2) | 是 |  |
| 6 | ar_payment_detail | 對應detail | uuid | 否 | 比對成功後才會壓上，初始為null |
| 7 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 8 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 9 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 10 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 11 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

## Sheet：DSP訂閱拋送

<a id="sub_sd_customer"></a>

### `sub_sd_customer` — 客戶主檔 · ✅ 已建立

- Sheet：`DSP訂閱拋送`
- 規格欄位數：8
- Entity：`api/src/ERS.Domain/Entities/SubSdCustomer.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/SubSdCustomer/SubSdCustomerDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | KUNNR | 客戶代碼 | varchar(10) | 是 | 客戶代碼 |
| 2 | NAME1 | 客戶名稱 | varchar(40) | 否 | 客戶名稱 |
| 3 | KTOKD | account group | varchar(10) | 否 | 分類客戶帳戶，例如根據地區、類型分組 |
| 4 | BUKRS | Company Code | varchar(4) | 否 |  |
| 5 | ERDAT | Created Date | timestamp | 否 | Date on which the Record Was Created |
| 6 | LOEVM | Deletion Flag | varchar(1) | 否 | Deletion Flag for Master Record (Company Code Level) |
| 7 | COUNTRY | Country Key | varchar(3) | 否 |  |
| 8 | STCEG | VAT Registration Number | varchar(20) | 否 |  |

---

<a id="pub_airflow_barcode"></a>

### `pub_airflow_barcode` — 載具條碼拋送Air flow · ✅ 已建立

- Sheet：`DSP訂閱拋送`
- 規格欄位數：8
- Entity：`api/src/ERS.Domain/Entities/PubAirflowBarcode.cs`
- Dto：`api/src/ERS.Application.Contracts/DTO/PubAirflowBarcode/PubAirflowBarcodeDto.cs`

[↑ 回目錄](#目錄跳轉)

| 序號 | 欄位名 | 欄位描述 | 欄位類型 | 是否必填 | 備註 |
| --- | --- | --- | --- | --- | --- |
| 1 | Id | 主键 | uuid | 是 | 主键，自动生成 |
| 2 | emplid | 員工代號 | varchar(20) | 是 | 來自ar_sys_barcode.emplid |
| 5 | barcodeid | 載具條碼 | varchar(20) | 是 | 來自ar_sys_barcode.barcode_id |
| 6 | cdate | 创建时间 | timestamp | 否 | 审计字段 |
| 7 | cuser | 创建人 | varchar(20) | 否 | 审计字段 |
| 8 | mdate | 修改时间 | timestamp | 否 | 审计字段 |
| 9 | muser | 修改人 | varchar(20) | 否 | 审计字段 |
| 10 | isdeleted | 是否删除 | bool | 是 | 软删除标记 |

---

## 問題依據／驗收（2026-10-28 · 明細四態）

- `ar_payment_head.check_status`：Unpaid／Paid／IncorrectAmount（不變）
- `ar_payment_detail.check_status`：Unpaid／Even／Overpaid／Shortfall（明細專用；舊 Paid／IncorrectAmount 相容）
