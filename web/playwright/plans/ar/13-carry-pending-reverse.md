# carry-pending-reverse（待簽核入賬清單與 Reverse）

> 流程：待簽核入賬清單、待簽核 Reverse 清單頁
> 目前狀態：舊計畫標為「延後」（需 Post Review seed、Posted 資料與 #23；KG-14）；既有半套腳本僅驗證頁面可開啟與列表導頁

## 範圍與規格依據

- 規格：`.cursor/tasks/待簽核入賬清單.md`、`待簽核Reverse清單.md`
- 已知問題：KG-14 明細 PascalCase 空白（2026-10-12 已修：明細欄位 key 改 camelCase）

## 共用前置

- 起始狀態：需 Posted／Reverse 申請資料（#23 或 SQL seed）；無資料 skip
- 單據紀錄：查詢不改單據

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| CRY-80 | 待簽核入賬清單頁可開啟並依單號查詢進詳情 | 開頁 → 依單號查 → 點進 | 進入開立頁 | 待簽核入賬清單 | `scripted` | `@ar @partial pending carry list and detail`<br>`@ar @partial pending carry page opens`<br>`@ar @scenario list detail nav: pending carry` | 現況為煙霧；無資料 skip |
| CRY-81 | 待簽核 Reverse 清單頁可開啟並依單號查詢進詳情 | 開頁 → 依單號查 → 點進 | 進入開立頁 | 待簽核Reverse清單 | `scripted` | `@ar @partial pending reverse list and detail`<br>`@ar @scenario list detail nav: pending reverse` | 同上 |
| CRY-82 | 待簽核入賬清單的篩選與核准 | 篩選條件 → 選 Post Review 列 → 同意／駁回 → 展開明細 | 欄位篩選、公司與會計來源、簽核確認／規則、14 欄與展開明細符合規格 | 待簽核入賬清單#一、介面呈現<br>待簽核入賬清單#二、操作-查詢<br>待簽核入賬清單#2.1 篩選欄位<br>待簽核入賬清單#2.2 公司別選項來源<br>待簽核入賬清單#2.3 入賬會計搜尋框<br>待簽核入賬清單#2.4 篩選規則<br>待簽核入賬清單#三、操作-簽核<br>待簽核入賬清單#3.1 簽核按鈕<br>待簽核入賬清單#3.2 簽核規則<br>待簽核入賬清單#四、資料表顯示規則<br>待簽核入賬清單#4.1 欄位定義（共 14 欄）<br>待簽核入賬清單#4.2 入賬狀態規則<br>待簽核入賬清單#4.3 入賬明細子表（展開行）<br>簽核流程#入賬簽核 | `blocked` | | 須正常建立單據並走到 Finance1；App 尚不能建立 Post Review，只能在已到該階段的單據上依 7.1 補 DEV 狀態 |
| CRY-83 | 待簽核 Reverse 清單的篩選與核准 | 篩選 Reverse Review 列 → 選列 → 同意／駁回 → 展開明細 | 篩選條件、簽核確認／規則、16 欄及 Reverse 狀態／傳票／原因符合規格 | 待簽核Reverse清單#一、介面呈現<br>待簽核Reverse清單#二、操作-查詢<br>待簽核Reverse清單#2.1 篩選欄位<br>待簽核Reverse清單#2.2 公司別選項來源<br>待簽核Reverse清單#2.3 入賬會計搜尋框<br>待簽核Reverse清單#2.4 篩選規則<br>待簽核Reverse清單#三、操作-簽核<br>待簽核Reverse清單#3.1 簽核按鈕<br>待簽核Reverse清單#3.2 簽核規則<br>待簽核Reverse清單#四、資料表顯示規則<br>待簽核Reverse清單#4.1 欄位定義（共 16 欄）<br>待簽核Reverse清單#4.2 入賬狀態規則<br>待簽核Reverse清單#4.3 入賬明細子表（展開行）<br>簽核流程#入賬簽核 | `scripted` | `pending reverse list: reject needs a remark and returns the carry to Posted`<br>`pending reverse list: approve moves the carry to ApprovedReversed` | `specs/ar/carry/carry-reverse.spec.ts`；Reverse Review 由入賬報表 Reverse 鈕在 app 內產生（Posted 仍由 SQL 11 補）；涵蓋未勾選提示、駁回必填意見、二次確認、Reversing 標籤、Reverse 原因欄、展開明細；過程修正 4 個產品問題（rno 篩選 LINQ 例外、多人簽核比對、明細 AutoMapper 例外、KG-14 欄位大小寫）及同意時 head.status 超長 |

## 待確認

- CRY-82：Post Review 關卡只有 SAP 拋轉（#23）成功後才會產生，app 內無入口；以 SQL 直接插 Post Review 流程等於憑空建立簽核狀態，維持 blocked 待 #23
- CRY-83：已用「SQL 只補 Posted（SAP 回寫）→ app 內 Reverse 產生 Reverse Review」解除 blocked；鏈為單向（跑完為 Reversed），重跑需另一張已過 F1 的單加新 SQL 補丁
- 同意 Reverse 會寫 `ar_payment_head.status=confirmed_posted_rejected`（25 字），欄位目前 varchar(20)；2026-10-13 使用者決定保留寫入、改欄位規格，欄位放寬前 CRY-83 同意案例會失敗
