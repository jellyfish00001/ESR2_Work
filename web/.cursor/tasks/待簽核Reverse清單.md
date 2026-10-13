# 待簽核Reverse清單

> 來源：`ERS 2.0 線上繳款需求規格書.docx` · Word 章節：`待簽核Reverse清單` · 同步：`2026-10-13`
> 欄位總表旁證：[`DB Table 規格文件.md`](./DB%20Table%20規格文件.md)

### 一、介面呈現

- 部分圖示如下，全部UI請參考待簽核Reverse清單
<img src="../image/待簽核Reverse清單/部分圖示如下，全部UI請參考待簽核Reverse清單.png" alt="部分圖示如下，全部UI請參考待簽核Reverse清單" width="480" />

### 二、操作-查詢

#### 2.1 篩選欄位

| 序號 | 欄位 | 類型 | 選項 / 預設 | 比對方式 |
| --- | --- | --- | --- | --- |
| 1 | 申請單號 | 文字輸入 | 自由輸入；placeholder「請輸入申請單號」 | 模糊比對（不分大小寫），比對 ar_payment_head.rno |
| 2 | 公司別 | 下拉選單 | 選項＝當前登錄人在 ar_approval_flow 中 Reverse Review 步驟之所有待簽核記錄的公司別去重；無「全部」選項，預設不選擇（placeholder「請選擇」） | 精確比對，比對 ar_cash_carryhead.company |
| 3 | 入賬會計 | 員工搜尋輸入框 | placeholder「Select users」；輸入工號 / 英文名關鍵字即時搜尋員工；點擊下拉項選中 | 精確比對，比對 ar_payment_head.cuser（工號） |
| 4 | 入賬日期(起) | 日期 | 自由選擇；默認空，不預設 | 入賬日期 ≥ 起始日期，比對 ar_cash_carryhead.postdate |
| 5 | 入賬日期(迄) | 日期 | 自由選擇；默認空，不預設 | 入賬日期 ≤ 結束日期，比對 ar_cash_carryhead.postdate |
| 6 | 繳款類別 | 下拉選單 | 由「繳款大類」主檔撈出所有大類（含：一般費用繳款 / 薪資請款申請 / 廠商與總務繳款 / 預支金繳回 / 代收社保款 / 內部銷售 …）（無「全部」選項，預設不選擇） | 精確比對，比對 ar_payment_head.payment_type |
| 7 | 繳款事項 | 文字輸入 | 自由輸入；placeholder「請輸入繳款事項」 | 模糊比對（不分大小寫），比對 ar_payment_head.payment_subject |

#### 2.2 公司別選項來源

- 頁面載入時，查詢 ar_approval_flow 中當前登錄人為簽核人、且步驟為 Reverse Review（迴轉簽核）、狀態為待簽核的所有記錄
- 將這些記錄對應的 ar_cash_carryhead.company 值去重後作為公司別下拉選項
- 選項動態生成，不同登錄人看到的選項可能不同
- 若登錄人無任何 Reverse Review 待簽核記錄，則公司別無可選選項，表格為空

#### 2.3 入賬會計搜尋框

- 輸入框右側顯示搜尋圖示（🔍）
- 未輸入時默認為空，下拉列表不顯示
- 輸入關鍵字後，查詢結果顯示「工號 + 英文名」（不加顏色樣式）
- 點擊員工項後，輸入框只顯示工號，selectedEmployee 變數儲存工號
- 再次點擊輸入框（focus），下拉列表顯示所有員工，格式為「工號 + 英文名」
- 未選中員工時（僅輸入文字未點擊下拉），selectedEmployee 為空，不篩選該欄位
- 下拉列表 z-index = 9999，確保不被下方元素遮擋

#### 2.4 篩選規則

- 所有篩選條件為 AND 關係，需同時滿足
- 空字串 / 未選擇視為不篩選，跳過該條件
- 查詢按鈕位於篩選列最右側
- 預設值（載入時帶入，頁面載入即依預設查詢）：
- 入賬日期(起) = 默認空，不預設
- 入賬日期(迄) = 默認空，不預設
- 其他條件（申請單號 / 公司別 / 入賬會計 / 繳款類別 / 繳款事項）不預設填值
- 查詢後重置已選行（selectedIds）、展開行（expandedRows），並重設至第 1 頁

### 三、操作-簽核

#### 3.1 簽核按鈕

| 按鈕 | 位置 | 顯示條件 | 動作 |
| --- | --- | --- | --- |
| 同意 | Table 工具列（action-bar）最左側 | 永遠顯示 | 批次同意已勾選的 Reverse 資料 |
| 駁回 | Table 工具列，同意按鈕右側 | 永遠顯示 | 批次駁回已勾選的 Reverse 資料 |
| 簽核意見 | Table 工具列，駁回按鈕右側 | 永遠顯示 | 單行文字輸入框，placeholder「請輸入簽核意見」 |

#### 3.2 簽核規則

1. 同意：

- 需先勾選至少 1 筆資料，否則提示「請先勾選要簽核的入賬資料」
- 簽核意見為選填（同意時可不填）
- 點擊後彈出二次確認「確認同意已選的 N 筆入賬資料？」
- 確認後執行同意，入賬狀態修改為ApprovedReversed‌， 清空已選行與簽核意見，重新查詢
2. 駁回：

- 需先勾選至少 1 筆資料，否則提示「請先勾選要駁回的入賬資料」
- 簽核意見為必填，未填時提示「駁回時必須填寫簽核意見」並聚焦到輸入框
- 點擊後彈出二次確認「確認駁回已選的 N 筆入賬資料？\n簽核意見：{意見}」
- 確認後執行駁回，入賬狀態修改為Posted‌， 清空已選行與簽核意見，重新查詢

### 四、資料表顯示規則

#### 4.1 欄位定義（共 16 欄）

| 序號 | 欄位名稱 | 來源 | 顯示規則 |
| --- | --- | --- | --- |
| 1 | 勾選框 | — | 全選 / 單選 Checkbox，用於批次簽核 |
| 2 | 入賬明細 | — | 展開 / 收起按鈕（▶ / ▼），點擊展開該行入賬明細子表 |
| 3 | 公司別 | ar_cash_carryhead.company | 直接顯示，可排序 |
| 4 | 申請單號 | ar_payment_head.rno | 連結樣式，點擊開啟繳款單詳情頁，可排序 |
| 5 | 入賬日期 | ar_cash_carryhead.postdate | 格式 YYYY-MM-DD，可排序 |
| 6 | 入賬狀態 | ar_cash_carrydetail.post_status | 直接顯示英文 enum 值 + 色標（CashCarryDetailStatusEnum），可排序 |
| 7 | 表單類別 | 固定值 | 顯示「繳款單」，可排序 |
| 8 | 繳款類別 | ar_payment_head.payment_type | 直接顯示，可排序 |
| 9 | 繳款事項 | ar_payment_head.payment_subject | 直接顯示，可排序 |
| 10 | 幣別 | ar_cash_carryhead.basecurr | 直接顯示（基準幣別），可排序 |
| 11 | 金額 | ar_cash_carrydetail.actamt1 | 千分位格式（2 位小數），靠右對齊，可排序 |
| 12 | 申請人工號 | ar_payment_head.cuser | 直接顯示，可排序 |
| 13 | 申請人名 | ar_payment_head.applicant_name | 直接顯示，可排序 |
| 14 | 申請人部門 | ar_payment_head.applicant_dept | 直接顯示，可排序 |
| 15 | 傳票號 | ar_cash_carryhead.reverse_doc_no | 直接顯示，可排序 |
| 16 | Reverse原因 | ar_cash_carryhead.reverse_reason | 直接顯示，可排序 |

#### 4.2 入賬狀態規則

直接顯示英文 enum 值 + 色標（CashCarryDetailStatusEnum），與入賬清單一致。色標樣式沿用請款模組配色。Reverse 清單預設狀態為 Reversing（迴轉簽核中）。

#### 4.3 入賬明細子表（展開行）

點擊「入賬明細」按鈕展開，顯示該入賬記錄的明細行（Accordion 展開模式），資料來源 ar_cash_carrydetail。

---

## 實作釐清

- Menu／route／pageId：`ar-finance-pending-reverse-list`（API：`/api/ArFinancePendingReverse`）
- 相關表：`ar_cash_carryhead`／`ar_cash_carrydetail`、`ar_approval_flow`、`ar_payment_head`
- 與 `簽核流程.md` 會計主管 Reverse Review 銜接；UI／API 鏡像 `待簽核入賬清單`（步驟改 Reverse Review）
- Auth SQL：本期不補（與入賬待簽同；環境執行留待上線）

### 規格校正（實作 Plan 確認）

- **入賬會計篩選**：Word 原文寫比對 `ar_payment_head.cuser` 為誤；實作改比對 **`ar_cash_carryhead.acctant`**
- **入賬狀態**：Word 原文寫 `ar_cash_carrydetail.post_status` 為誤；實作改取 **`ar_cash_carryhead.post_status`**（清單隱含／預設 `Reversing`）
- **Reverse 原因**：Word 寫 `ar_cash_carryhead.reverse_reason`；**DB／Entity 無此欄**；顯示來源 = 發起 Reverse 時寫入的 **`ar_approval_flow.comment`**（對齊舊報銷 `reverseReason`）；不新增 DB 欄位
- **傳票號**：取 **`ar_cash_carryhead.reverse_doc_no`**（Entity `ReverseDocNo`）
- **展開子表欄位**：規格 §4.3 未列；對齊入賬待簽 `AccountDetailTableColumn`／Detail DTO
- **簽核副作用**：同意 → carry `PostStatus=ApprovedReversed` + flow Approved；並取消同 rno 待簽 Post Review；駁回 → carry `Posted` + flow Rejected；兩者皆不改 `ar_payment_head.status`
- **2026-10-12 校正**：原實作同意時寫 `ar_payment_head.status=confirmed_posted_rejected`（25 字），但欄位為 `varchar(20)`，同意一律 DB 例外；先移除該寫入。若仍要單據狀態變更，需另開 migration 放寬欄位（待確認）
- **申請單號連結**：**已導** `ar-payment-slip`（含 `preUrl`）
- **簽核 API（2026-10-06 補）**：原與入賬待簽共用 `financePending/approve|reject`（寫死 Post Review，Reverse 頁按同意會失敗）；改走專用 `POST /api/ArReport/financePending/reverse/approve`、`reverse/reject`（body `rnoList`、query `approveRemark`），前端 base component `submitSign` 依 `pageMode` 選 URL
- **簽核人比對**：Reverse Review 多人以 `;` 併存於 `aassignedemplid`，簽核時逐一比對工號
- 真資料依入賬報表發起 Reverse

### 本階段邊界（主單據鏈規格補齊｜本次）

- **做**：列表結構、同意／駁回 UI、導 `ar-payment-slip`（含 `preUrl`）
- **不做／暫不補**：真 Reverse Review 端到端、SAP 傳票回寫（依 #16 發起＋入賬鏈另開）
- Home 待辦仍指舊頁：另案；不在本次規格補齊範圍

### 待補測（入賬明細鏈）

| 項目 | 說明 | 觸發條件 |
| --- | --- | --- |
| 真實 Reverse Review | flow step=`Reverse Review`＋carry `Reversing` | 報表發起 Reverse 後 |
| SAP／Reverse 傳票號 | `reverse_doc_no` 回寫 | SAP／報表路徑定稿 |
| Home 待辦指舊頁 | 仍指 `finance-pending-reverse-list` | AR 另案 |
| DEV seed UX | 可另補 seed | 手測時 |

---

## Plan 執行狀態

> **說明**：`Plan初版`／`部分初版` = 已跑過實作 Plan、repo 有初版碼，**不代表規格完工**。`尚未Plan` = 尚無對應實作 Plan／無頁面初版。`規格未完` = Word 不足，暫不宜開實作 Plan。

| 項目 | 內容 |
| --- | --- |
| 狀態 | `部分初版` |
| 判定依據（約 2026-09-23） | 列表／簽核／導開立已接；本階段不做入賬／Reverse 產製端到端 |
| 2026-10-13 規格補齊 | 只列入賬 `post_status = Reversing`；繳款事項改不分大小寫模糊比對（`GetByRnoWithPaymentFiltersAsync` 加 `fuzzySubject`）；金額只加貸方；多簽核人比對同 #12 |
| 後續建議 | 與 #16 發起 Reverse 一併另開入賬鏈；回歸 `carry-reverse`；主單據鏈不擋 |
