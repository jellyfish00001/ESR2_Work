# query-pending（待簽核表單查詢）

> 流程：待簽核列表的篩選、排序、分攤與詳情導頁
> 合併自舊計畫：pending-filters-and-sort，與既有 pending-by-filters、pending-list-and-allocation

## 範圍與規格依據

- 規格：`.cursor/tasks/待簽核表單.md`
- 程式：`ArPaymentPendingDomainService`
- 變因：D7 Persona（待簽核依 `aassignedemplid` 過濾）

## 共用前置

- 起始狀態：ledger claim `ST-S1-PENDING`／`ST-S2-*` 單據；切換至 `aassignedemplid`；AR04 + PIC2 才有分配鈕；無單 → `DATA_NOT_AVAILABLE`
- 單據紀錄：查詢不改狀態；peer 案例會推進簽核 → 更新 ledger
- 可重用片段：`pending`、`query-filters`；待增：`fill-pending-filters`、`assert-pending-sort`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| QRY-01 | 依單號精確查詢並可重設 | 輸入 rno → 查詢 → 重設 | 精確命中；重設還原 | 待簽核表單#介面呈現<br>待簽核表單#操作-查詢<br>待簽核表單#篩選欄位<br>待簽核表單#篩選規則 | `scripted` | `@ar @query filters: pending by filters and reset` | 現況僅單號，其他條件見 QRY-02 |
| QRY-02 | 公司／申請人／日期／類別／事項條件縮小結果 | 逐一設條件 | 結果逐步縮小 | 待簽核表單#篩選欄位<br>待簽核表單#篩選規則 | `scripted` | `[QRY-02] pending UI filters narrow results` | 實跑 failed；員工 API 回 Result 包裝，前端對 body 呼叫 map 造成 TypeError，選項未渲染；UI 修復未獲授權，未轉 expected-fail |
| QRY-03 | 依待簽天數降序排序 | 查詢 | 待簽天數降序 | 待簽核表單#篩選規則 | `scripted` | `[QRY-03] pending days are ordered descending` | 實跑 passed；跨頁核對 pendingDays 降序；不寫共享 ledger |
| QRY-04 | 同關第二人同意後，該單從另一人待簽列表消失 | peer 同意 → 另一人查 | 列表無該單 | 待簽核表單#列表 | `scripted` | `[QRY-04] peer approval removes slip from original assignee pending list` | 實跑 passed；真實 multiPIC 自建單，清理 AppAPI 確認 canceled |
| QRY-05 | AR04 且 PIC2 才有分配下載／上傳 | seed AR04（WHQ PD特賣）stub Paid → 第二階段簽到 PIC2 → PIC2 開待簽核頁：先只用單號查 → 再加類別 AR04 查 → 下載 → 開上傳 | 無 AR04 條件時分攤鈕隱藏；AR04 條件時顯示；下載 xlsx 含該 rno；上傳視窗可開；清理由 PIC2 駁回 | 待簽核表單#操作-下載上傳分攤<br>待簽核表單#觸發條件<br>待簽核表單#下載<br>待簽核表單#上傳分攤 | `scripted` | `@ar @scenario pending allocation download and upload` | 2026-10-13 改寫：自建 PIC2 fixture（原依 ledger 撿單常無 canAllocate 而 skip），嚴格斷言 AR04 條件與下載內容；新增 seed `seedPic2AllocationPending`、step `簽核至指定關卡` |
| QRY-06 | 送出後待簽人列表可查到該單 | 送出 → 切待簽人 → 依單號查 | 列表有單並寫回 ledger | 待簽核表單#介面呈現<br>待簽核表單#資料表顯示規則 | `scripted` | `@ar @scenario pending list shows submitted slip` | SMOKE |

## 待確認

- 待簽天數起算＝關卡建立時間（非申請日）是否符合規格
