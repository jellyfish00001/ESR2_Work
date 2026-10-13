# 已申請查詢：group08 核准案例

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | submitted-approved-cases.spec.ts |
| 原中文名稱 | 已申請查詢核准案例 |
| 說明 | Stage7 group08 的 QRY-10/15/16/18/19/29，僅使用本案例新建單據 |

| 編號 | 完整 test 標題 | 中文名稱 |
| --- | --- | --- |
| QRY-10 | `[QRY-10] submitted temporary rejected and canceled rows expose edit links` | 暫存、駁回、取消列具有編輯連結 |
| QRY-15 | `[QRY-15] manager changes applicant and queries another applicants own fresh slip` | 管理者改申請人查他人新單 |
| QRY-16 | `[QRY-16] nonapplicant cancel is rejected and leaves own fresh slip unchanged` | 非本人取消被拒且單據不變 |
| QRY-18 | `[QRY-18] submitted download produces a named nonempty xlsx workbook` | 下載有檔名且非空的 Excel |
| QRY-19 | `[QRY-19] submitted company applicant date type and subject filters narrow with AND` | 公司、申請人、日期、類別、事項 AND 篩選 |
| QRY-29 | `[QRY-29] submitted defaults to date descending and sortable columns toggle actual order` | 預設日期倒序及八欄升降序實際資料排序 |

所有案例使用 `@ar`、`@query` tags；精確標題供 parent 登記群組計畫與 NAME-MAP

## 步驟與斷言

### QRY-10

1. 正式 save 建立三張自己的暫存單；一張正式 submit 後由實際 pending 指派人 reject，一張由申請人 cancel
2. 分別先確認 head 狀態，再由 UI 單號查詢並確認 API 唯一列的單號與狀態
3. 對三種狀態彙整實際操作欄 edit 連結數，嚴格要求各一個且可見；不以開立頁直連代替列表連結
4. finally 還原申請人，取消剩餘 temporary/pending 單，保留 rejected/canceled 並更新 ledger

KG-09 在本地 group08、TEST-MATRIX 與舊計畫均只記錄 **returned 無編輯連結**，屬未核准 QRY-11，不能套用到本案三種狀態。本次沒有執行或重現，因此沒有加入 `test.fail`；若 parent 後續重現缺連結，須先精確對齊已文件化的狀態與缺口，只在該缺口斷言上標 expected failure，不能包住 seed、取消、查詢或清理失敗，也不能放寬連結斷言

### QRY-15

1. save 自己的新暫存單，從明確管理者工號或既有 sessionOriginUser 尋找不同身分
2. App 換身後核對實際工號，呼叫既有角色查詢確認 Admin/AR_Finance/AR_FinanceAdmin 任一角色，驗申請人欄啟用且預設該管理者
3. 不填單號，改申請人為 seed owner；比對 UI 請求申請人、API 全分頁皆符合 owner 模糊条件且包含新單
4. 再以單號定位及申請人條件核對唯一 DOM/API 列；finally 切回真正申請人清理

查不到可用管理角色時明確 `MISSING_ROLE` skip，HTTP/角色服務失敗不當成缺測資略過

### QRY-16

1. save 自己的 temporary 單，讀取完整 head/details 等 DTO 快照
2. 優先使用指定非申請人工號，再用不同身分的 sessionOriginUser 或事項真實承辦；核對換身實際成功
3. 非本人呼叫正式 submitted cancel，要求 HTTP 正常、**業務 status=2**、理由指向僅申請人可取消
4. 切回申請人，比較完整單據 DTO 與取消前相同，確認 head 仍 temporary；finally 再切回 owner 取消清理

不接受只檢查 HTTP 非成功、status 非 1 或任意錯誤訊息作為權限拒絕證據；無不同可用身分時明確 `MISSING_PERSONA` skip

### QRY-18

1. save 新單並經 UI 查到唯一列
2. 點 i18n download 按鈕並等待真實 download event
3. 要求檔名符合 `ArPaymentSubmitted_YYYY-MM-DD.xlsx`、download 無失敗、串流大於 100 bytes
4. 驗 XLSX ZIP magic 與 `[Content_Types].xml`、`xl/workbook.xml` entry 名称；不只驗檔名或按鈕可點

不新增解析套件，不自行輸出 workbook；完整 Excel 儲存格內容解析不在本案驗收範圍

### QRY-19

1. save 申請人的新單，驗證可用管理身分後，再正式 save 一張管理者自己的干擾單，兩張皆由本次建立且記 ledger
2. 管理者清空申請人取得完整 baseline，依次 UI 勾公司、填申請人、填新單當天起迄日、選真實類別名稱、填事項
3. 每步捕捉 UI 的真實 query 參數；以同條件 API 分頁取完整結果，要求恰等於前一步資料的獨立 predicate 子集合，非空且總數不增
4. 申請人條件必須嚴格排除受控管理者干擾單；最終仍含新單且全部 AND 條件保留、rno 為空
5. 不匹配事項須得零列，恢復後資料集合一致；改成合法的隔日範圍必須排除新單，恢复日期後集合一致
6. finally 依各自實際 owner 分別清理兩張新單，最後回到原申請人

條件可能合法重疊，因此不是每步都要求嚴格減少；但每步都核對精確子集合，且申請人必須嚴格減少。UI DOM 列順序須與 UI API 回傳頁完全相同，不接受只核對第一列

### QRY-29

1. 連續正式 save 三張不同金額的自己新單，不修改申請日期；預設查詢須包含三張新單
2. 驗 UI 請求 `applyDate/desc`，完整 API 列按真實時間倒序且日期有差異
3. 各欄重新開頁，以第一次標題 click 驗 `asc`，第二次 click 驗 `desc`
4. 八欄：company、rno、paymentTypeName、paymentSubject、statusDisplay、checkStatusDisplay、applyDate、totalAmount
5. 每次驗請求欄位與方向、完整資料實際排序、同值 RNO tie 排序、DOM 順序及 active 升降箭頭；升降序的單號集合必須一致
6. 日期、單號、金額須有不同值且升降序列順序實際改變；finally 只取消本次三張新單

字串轉小寫後比較，日期與金額使用數值比較。其他欄位若現存資料皆同值，仍驗實際單調序及 tie，不能僅以 click 通過

## 前置與資料邊界

- 僅 localhost/127.0.0.1 DEV UI/API；沿用既有 `.auth`，不建立、不覆寫登入檔
- 使用既有 `apiSessionHeaders`、`切換用戶`、`讀取單據待簽核人`、開立/查詢步驟、i18n、nz-form 與 ledger 工具
- 公司預設 `ERS_AR_COMPANY` 或 WHQ；只讀既有事項與方式；事項必須有真實承辦，不補 SQL、不改主檔
- 管理者 fixture：`ERS_QRY_MANAGER_EMPLID`，或 `ERS_AR_MANAGER_EMPLID`，或不同於申請人的管理角色 sessionOriginUser；不是假定某工號有權限
- 非申請人 fixture：`ERS_QRY_NONAPPLICANT_EMPLID`，或不同的 sessionOriginUser，或事項既有承辦
- 全部單據由正式 save 建立；rejected 必須先正式 submit，再由真實 pending assignee reject；不呼叫 stage1、不合成 rno、不認領舊 ledger
- 明細 description/item_desc、駁回意見及 ledger notes 都帶 `[PW QRY-xx runId]`
- 單號取得後立即加入本次 ownership 集合並 recordRno；finally 只处理集合內且 cuser 一致的單，清理錯誤不吞掉，所有狀態保留 ledger
- API 分頁上限 100 頁、每頁 200；total 漂移或重複單號視為失敗，不假裝資料集穩定
- Parent 應單 worker 跑本 spec，避免既有無跨 worker 鎖 ledger 的競態；不同案例獨立，不用 serial failure 跳過後續案例

## Parent 執行

本次只新增 spec 與本文件，不更新 plan/NAME-MAP/config/seed/utils/ledger 靜態檔。由 parent 登錄計畫及名稱，再執行既有檢查與驗收

```powershell
npm --prefix playwright run typecheck
npm --prefix playwright run plan:check
```

在既有 preflight/auth 都就緒且符合授權範圍後，由 parent 在 playwright 工作目錄執行：

```powershell
npx playwright test specs/ar/query/submitted-approved-cases.spec.ts --workers=1
```

## 靜態驗證與風險

- 首次建立 spec 後立即呼叫 `get_errors`，結果無錯誤；六案接上後亦無錯誤；最終結果以交付回報為準
- 已靜態核對 ResultHelper.Error=2、取消先驗 cuser、正式 save/submit、query 條件、欄位映射、Excel 端點與檔名；未實際執行測試、shell、browser、API 或 DB
- KG-09 只追蹤 returned，不預先掩蓋 QRY-10 的缺連結
- Submitted backend ApplySort 沒有 `checkStatusDisplay` 分支，UI 卻以此 key 送排序；QRY-29 保留規格断言以揭露可能退回日期排序的問題，未改產品、不標廣泛 known-gap
- 排序 active 箭頭 locator、日期 picker 文本提交、管理者公司權限及本機主檔可用性仍待 runtime；node_modules 原始碼被 Copilot 忽略規則阻擋，未宣稱已核對套件渲染
- 完整 DTO 快照與分頁穩定性斷言可揭露其他程序同時改單；parent 應隔離該執行期間
- 不提供 runtime 通過宣稱，不產生 verify-log、截圖或執行報告；parent 跑完後依實際結果登記