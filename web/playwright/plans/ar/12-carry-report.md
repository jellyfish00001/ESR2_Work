# carry-report（入賬清單明細報表）

> 流程：入賬清單明細報表的查詢、篩選、金額加總、展開、下載與 Reverse
> 合併自舊計畫：carry-report-filters，與既有 carry-report-query

## 範圍與規格依據

- 規格：`.cursor/tasks/入賬清單明細報表.md`
- 程式：`ArAccountReportDomainService`
- 不在範圍：待簽核入賬清單／Reverse（見 13）

## 共用前置

- 起始狀態：單據已過 Finance1 且 `acctant`=登入者（未過 F1 的單預設查不到）；Posted／Reverse 受阻 #23 或 SQL seed
- 單據紀錄：查詢不改單據，可重用唯讀
- **既有腳本需修正**：勿 `claimRno({ expectedStatus: 'posted' })`（AR head 幾乎不會是 posted → 永遠 skip）；改認領已過 F1、acctant=登入者的單
- 可重用片段：`carry-report-query`；待增：`assert-report-credit-sum`、`download-account-report`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| CRY-60 | 預設以會計為篩選，未回壓的單查不到 | 開報表預設查詢 | 查無未過 F1 的單 | 入賬清單明細報表#一、介面呈現<br>入賬清單明細報表#二、操作-查詢<br>入賬清單明細報表#2.3 篩選規則 | `scripted` | `default accountant filter hides carries not yet written back by Finance 1` | `specs/ar/carry/carry-report.spec.ts`；未過 F1 的對照單取自 ledger CRY-42 |
| CRY-61 | 單號／公司／狀態／日期組合篩選，並可下載、開詳情 | 依來源認領 CRY-40 產生的 approved 單 → 依 Finance1 已簽核人切換 acctant → 查詢／下載／開單 | 結果符合；可下載；可開詳情 | 入賬清單明細報表#2.1 篩選欄位<br>入賬清單明細報表#2.2 篩選欄位分組<br>入賬清單明細報表#2.3 篩選規則<br>入賬清單明細報表#三、操作-下載<br>入賬清單明細報表#四、資料表顯示規則<br>入賬清單明細報表#4.1 欄位定義（共 16 欄）<br>入賬清單明細報表#4.2 入賬狀態規則 | `scripted` | `@ar @partial carry report query download and detail` | 不要求 head.status=posted；需 CRY-40 入賬單與 Finance1 簽核人 |
| CRY-62 | 金額僅加總貸方 actamt1 | 查詢後看合計 | 僅貸方加總 | 入賬清單明細報表#4.1 欄位定義（共 16 欄） | `scripted` | `amount sums credit actamt1 only` | API 明細貸方 50 加總＝列表金額＝畫面千分位 |
| CRY-63 | 展開可見關鍵欄位 | 展開明細 | 關鍵欄可見 | 入賬清單明細報表#4.3 入賬明細子表（展開行） | `scripted` | `expanding a row shows the carry line columns` | |
| CRY-64 | 下載本頁與全部 xlsx | 點下載 | xlsx | 入賬清單明細報表#三、操作-下載 | `scripted` | `download page and download all return AccountReport.xlsx` | |
| CRY-65 | 點單號新分頁開單 | 點 rno | 新分頁開立頁 | 入賬清單明細報表#五、操作-列操作 | `dropped` | | 導頁已由 QRY-41 覆蓋，審核時決定是否合併；2026-10-08 審核 dropped：導頁已由 QRY-41 覆蓋 |
| CRY-66 | Reverse 鈕僅 Posted 且為該會計時可用 | Posted 單 | disabled 條件正確 | 入賬清單明細報表#五、操作-列操作 | `scripted` | `Reverse is enabled only for Posted carries of the login accountant`<br>`Reverse needs a reason and a Reverse Review signer, then moves the carry to Reversing` | `specs/ar/carry/carry-reverse.spec.ts`；Posted 由 SQL 11 補（#23 不可達，單據已走真實流程到 F1 同意）；WHQ 無 Reverse Review 簽核人時先驗 NeedMaintainSigner 再暫加 AGENT-TEST 簽核人、跑完刪除；發現並修正 UI 字串 body 415（Reverse／更新傳票號原本必失敗） |
| CRY-67 | 更新 Reverse 傳票號後狀態為 Reversed | ApprovedReversed 單 → 更新傳票號 | 狀態 Reversed、寫 reverse_doc_no、兩鈕皆 disabled | 入賬清單明細報表#五、操作-列操作 | `scripted` | `updating the reverse voucher moves ApprovedReversed to Reversed` | 原計畫寫「後狀態為 ApprovedReversed」與規格不符，規格為 Reversed；鏈單向，重跑需另一張 Posted 單（新 SQL 補丁） |
| CRY-68 | 入賬報表支援欄位排序與升降序切換 | 點擊可排序欄位標題 | 新欄預設升序、重點切換降序、預設簽核時間降序 | 入賬清單明細報表#六、排序規則 | `scripted` | `list defaults to sign time descending and column headers toggle ascending then descending` | |

## 待確認

- Failed／Pending 與 enum 的對應
