# 計畫索引（自動產生，勿手改）

> 由 `npm run plan:index` 產生；來源為本目錄各群組 MD 的案例表與實際測試清單

## 1. 覆蓋率

| 群組 | draft | approved | scripted | known-gap | blocked | dropped | 合計 |
|---|---|---|---|---|---|---|---|
| [01-issue-header](./01-issue-header.md) | 0 | 0 | 15 | 3 | 0 | 0 | 18 |
| [02-issue-detail](./02-issue-detail.md) | 5 | 0 | 25 | 0 | 0 | 0 | 30 |
| [03-issue-paid-statement](./03-issue-paid-statement.md) | 2 | 0 | 9 | 0 | 0 | 0 | 11 |
| [04-issue-save-submit](./04-issue-save-submit.md) | 0 | 0 | 11 | 0 | 0 | 0 | 11 |
| [05-approval-stage1](./05-approval-stage1.md) | 1 | 0 | 15 | 0 | 0 | 0 | 16 |
| [06-approval-stage2-va](./06-approval-stage2-va.md) | 2 | 0 | 22 | 0 | 1 | 0 | 25 |
| [07-query-pending](./07-query-pending.md) | 0 | 0 | 6 | 0 | 0 | 0 | 6 |
| [08-query-submitted](./08-query-submitted.md) | 1 | 0 | 16 | 0 | 0 | 0 | 17 |
| [09-query-approved](./09-query-approved.md) | 1 | 0 | 11 | 0 | 0 | 0 | 12 |
| [10-carry-view-edit](./10-carry-view-edit.md) | 0 | 0 | 22 | 0 | 1 | 0 | 23 |
| [11-carry-generate-approve](./11-carry-generate-approve.md) | 1 | 6 | 13 | 0 | 0 | 0 | 20 |
| [12-carry-report](./12-carry-report.md) | 0 | 0 | 8 | 0 | 0 | 1 | 9 |
| [13-carry-pending-reverse](./13-carry-pending-reverse.md) | 0 | 0 | 3 | 0 | 1 | 0 | 4 |
| [14-master-data](./14-master-data.md) | 1 | 0 | 12 | 0 | 0 | 0 | 13 |
| [15-bank-statement-upload](./15-bank-statement-upload.md) | 0 | 0 | 4 | 0 | 0 | 0 | 4 |
| [16-payment-jobs](./16-payment-jobs.md) | 0 | 0 | 0 | 0 | 7 | 0 | 7 |
| [17-ar-mail-content](./17-ar-mail-content.md) | 0 | 17 | 11 | 1 | 0 | 0 | 29 |
| **合計** | 14 | 23 | 203 | 4 | 10 | 1 | 255 |

## 2. 待開發（approved 且尚無腳本）

- CRY-31 WZS postdate 空、WCD postdate=cdate；兩者 docdate 皆=cdate（[11-carry-generate-approve](./11-carry-generate-approve.md)）
- CRY-34 多帳號每 30000 拆多貸方行（[11-carry-generate-approve](./11-carry-generate-approve.md)）
- CRY-36 外幣匯率與 actamt2（[11-carry-generate-approve](./11-carry-generate-approve.md)）
- CRY-37 VN 回 CompanyNotSupported（[11-carry-generate-approve](./11-carry-generate-approve.md)）
- CRY-38 A09 的 asinmnt 為 XINZI 規則（[11-carry-generate-approve](./11-carry-generate-approve.md)）
- CRY-43 CASH 先過 Fund 再進 F1 才產製（[11-carry-generate-approve](./11-carry-generate-approve.md)）
- MAIL-04 TW Payment（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-04C CN Payment（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-05 TW PaymentPending（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-05C CN PaymentPending（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-07 TW SapError（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-07C CN SapError（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-09 TW ConfirmPostedApprove（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-09C CN ConfirmPostedApprove（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-10 TW ConfirmPostedReject（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-10C CN ConfirmPostedReject（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-11 TW OverThreeDay（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-11C CN OverThreeDay（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-16 NotifyPostingFail（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-17 ReminderPostedFail（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-24 TW VA（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-24C CN 無 VA（[17-ar-mail-content](./17-ar-mail-content.md)）
- MAIL-25C CN Makeup（[17-ar-mail-content](./17-ar-mail-content.md)）

## 3. 待審核（draft）

共 14 筆；請在各群組 MD 審核後把狀態改為 `approved`（或 `dropped`）

## 4. 規格出處 → 案例（規格異動時用來決定該跑哪些）

### 繳款單開立

- ISS-01（scripted）TW（WHQ）顯示載具區並鎖定繳款對象
- ISS-02（scripted）非 TW 隱藏載具區、繳款對象可改
- ISS-03（scripted）非 TW 切 Vendor 後客戶代碼應啟用並可搜尋
- ISS-04（scripted）Employee 且事項有客戶代碼時自動帶入並停用
- ISS-05（known-gap）TW 手機條碼有星號但未真正必填
- ISS-06（scripted）表頭必填標示齊全，空表暫存失敗
- ISS-07（scripted）開立頁可填完表頭（煙霧）
- ISS-08（scripted）Employee 客戶欄不可維護，Vendor 可選
- ISS-10（known-gap）改公司清空明細與類別／事項／客戶
- ISS-11（known-gap）改類別清空事項與客戶
- ISS-12（scripted）已有明細時事項下拉鎖定
- ISS-13（scripted）選有 SOP 的事項顯示 SOP 連結
- ISS-14（scripted）選無 module 的事項預設 A01 欄位
- ISS-15（scripted）非 TW 從 Vendor 切回 Employee 重套事項客戶代碼
- ISS-16（scripted）已有明細時繳款類別／事項／狀態鎖定，刪光明細後解鎖
- ISS-17（scripted）改公司清空繳款方式
- ISS-18（scripted）Employee 且事項無客戶代碼時可自選客戶
- ISS-19（scripted）TW 捐贈發票 Y 帶入愛心碼、N 清空
- ISS-20（scripted）A01 模組三欄必填
- ISS-21（scripted）A02 社保兩欄必填
- ISS-22（scripted）A03 廠商必填且顯示公告
- ISS-23（scripted）A04 理賠兩欄必填
- ISS-24（scripted）A05 培訓部門必填
- ISS-25（scripted）A06 料號／報廢單號必填
- ISS-26（scripted）A07 政府單位／補助事項必填
- ISS-27（scripted）A08 訂單／產品名稱必填（僅 WHQ）
- ISS-28（scripted）A09 薪資年月必填
- ISS-29（scripted）A00 無額外欄位
- ISS-30（draft）事項（主旨）上限 100
- ISS-31（scripted）明細備註上限 500
- ISS-35（scripted）新增明細時必填未填會失敗，補齊後成功
- ISS-40（scripted）NTD 本位幣金額取整
- ISS-41（scripted）RMB 金額兩位小數
- ISS-42（scripted）VND 金額取整（同 NTD）
- ISS-43（scripted）TW 未稅 = round(LC / 1.05)
- ISS-44（scripted）非 TW 未稅為 0
- ISS-45（scripted）QR 方式明細必填 slip_code
- ISS-46（draft）無匯率幣別 LC 等於金額
- ISS-60（scripted）收據勾選僅 WZS／WTZS 顯示
- ISS-61（scripted）取消勾選收據跳確認
- ISS-62（scripted）勾選收據後可預覽
- ISS-63（draft）帶收據暫存不因 PDF 失敗而擋
- ISS-64（draft）符合條件的收據明細產生並保存收據資料
- ISS-65（scripted）單筆明細編輯後更新欄位
- ISS-66（scripted）單筆／勾選明細刪除
- ISS-50（scripted）Paid 時金額欄停用，須選對帳單
- ISS-53（scripted）對帳單僅能單選
- ISS-54（scripted）未選取就確認提示請選擇
- ISS-55（scripted）CASH 查已繳款單據回錯誤
- ISS-56（scripted）Paid 明細未選對帳單時確認被擋
- ISS-57（draft）Unpaid 切 Paid 時明細保留、未綁對帳單
- ISS-67（scripted）Paid 送出時明細缺對帳單由後端擋
- ISS-75（scripted）送出失敗後重載為暫存可編輯
- ISS-76（scripted）對 pending 單 API 儲存回 NotEditable
- ISS-80（scripted）開立繳款單並暫存取得單號
- ISS-81（scripted）開立繳款單並送出簽核
- ISS-82（scripted）半填逐步暫存阻擋，無明細送出阻擋
- ISS-83（scripted）開立單據上傳附件並關聯 rno

### DB Table 規格文件

- ISS-32（scripted）A01 預支事項（Entity 200）超長
- ISS-33（scripted）A08 產品名稱（Entity 200）超長

### 簽核流程

- ISS-34（draft）簽核意見上限 500
- ISS-70（scripted）TW 事項無承辦人送出失敗
- ISS-71（scripted）非 TW 無部級主管送出失敗
- ISS-72（scripted）Paid 事項無 Finance1 送出失敗
- ISS-74（scripted）簽核進行中再送出失敗
- APV-01（scripted）TW 僅承辦關，同意後 Unpaid 停在中間態
- APV-02（scripted）TW 遺失賠償類型需部級主管
- APV-03（scripted）非 TW 第一階段含部級主管關
- APV-04（scripted）多人承辦同關互簽（peer auto-approve）
- APV-05（scripted）駁回後 head=rejected
- APV-06（scripted）待簽核時返回鈕隱藏
- APV-07（scripted）送出後由待簽人同意，關卡推進
- APV-08（scripted）承辦舊格式（工號 姓名;）送出後可產第二階段
- APV-09（scripted）CASH 未繳款送出、公司查無資金關人員被擋
- APV-20（scripted）邀簽（之前）：受邀同意後回到原關
- APV-21（scripted）邀簽（之後）：視同同意並進下一關
- APV-22（scripted）邀簽紀錄出現在邀簽人已簽核列表
- APV-23（scripted）邀簽查無員工失敗
- APV-24（draft）邀簽之後不代簽同關其他人
- APV-40（scripted）駁回後申請人再開立並再送出
- APV-41（scripted）返回後申請人再開立並再送出
- APV-10（scripted）Paid 送出即預產第二階段（future）
- APV-11（scripted）第二階段 PIC2 → Finance1 → Finance2 至核准
- APV-12（scripted）CASH 第二階段含 Fund 關
- APV-13（scripted）IncorrectAmount 可產第二階段
- APV-14（scripted）AR01 承辦人二次照簽，會計初審才 system 結案
- APV-15（scripted）重複呼叫 stage2 為冪等
- APV-17（scripted）CASH Paid 送出、查無資金關人員整筆擋下
- APV-18（scripted）GenerateStage2 時 CASH 查無資金關人員回錯
- APV-60（scripted）CASH Unpaid 送出即產 Stage1＋Stage2
- APV-30（scripted）TW 同意後產虛擬帳號並可預覽 QR
- APV-50（scripted）同關多簽核人各收待簽信
- APV-51（scripted）PIC2＋Shortfall 顯示補繳鈕
- APV-52（scripted）補繳通過關閉後續關並寄短缺信
- QRY-44（scripted）取消信 placeholder：單號／申請人／原因
- JOB-07（blocked）金額比對 Job 產生第二階段失敗寫 error_log

### 銀行明細上傳

- ISS-51（scripted）QR 對帳單彈窗依日期與支付編碼篩選
- ISS-52（scripted）REMIT 彈窗公司精準比對
- ISS-58（draft）兩張暫存單可選同一筆未過帳對帳單
- ISS-59（scripted）Paid 選對帳單 → 送出 → 取消後對帳單回 unposted
- SUP-01（scripted）輔助前置（非驗證案例）：上傳 WHQ QR 對帳單
- BNK-01（scripted）支援的銀行明細上傳後建立 unposted 對帳單
- BNK-02（scripted）依公司別與賬單類型查詢並顯示對應欄位
- BNK-03（scripted）下載符合查詢條件的全部資料
- BNK-04（scripted）僅 unposted 列可設為 exempt，支援單筆與批次確認

### 客戶代碼主檔

- ISS-73（scripted）客戶凍結送出失敗
- MST-03（scripted）客戶代碼主檔依公司篩選並顯示欄位
- MST-04（scripted）開立頁客戶代碼可伺服器端關鍵字搜尋
- MST-18（scripted）客戶代碼主檔下載符合查詢條件的全部資料

### 富邦收款資料抓取Job

- APV-16（blocked）真實富邦 Job 觸發第二階段
- JOB-01（blocked）富邦收款檔案抓取、逐行去重與欄位解析

### 富邦銀行虛擬帳號QR

- APV-31（draft）Paid 同意後仍產虛擬帳號
- APV-32（scripted）金額超過 30000 拆多段帳號
- APV-33（scripted）金額 0 的明細不產帳號
- APV-34（scripted）非 TW 不產虛擬帳號
- APV-35（draft）重新送出後虛擬帳號保留或重產
- APV-36（scripted）核准後開立頁可見 VA／QR 預覽
- APV-37（scripted）虛擬帳號固定欄位、日期流水與檢查碼格式
- APV-38（scripted）TWQRP payload 與 QR PNG 可解碼

### 待簽核表單-繳款單檢視

- APV-39（scripted）非 TW（CN）Paid 同意後顯示銀行代碼／名稱與收款帳號
- CRY-01（scripted）進 Finance1 之前不顯示入賬區塊
- CRY-02（scripted）非待簽人（即使申請人是 Admin）看不到
- CRY-03（scripted）F1 待簽人即使無管理角色也可檢視／操作
- CRY-04（scripted）F1 待簽 + 管理角色可編輯；有明細隱藏重產
- CRY-05（scripted）F1 同意後入賬區塊唯讀
- CRY-07（scripted）入賬資料尚未產生的空狀態文案
- CRY-08（scripted）AR04 簽核詳情依條件顯示分攤明細

### 繳款單金額比對

- APV-61（scripted）stub 明細四態彙總表頭
- JOB-02（blocked）繳款單金額比對並回寫 Detail／Header 狀態

### 入賬明細轉換邏輯

- APV-53（scripted）溢繳入帳依實繳＋稅率重算
- CRY-06（blocked）Posted 隱藏編輯
- CRY-10（scripted）編輯彈窗字串欄字數上限
- CRY-11（scripted）儲存時前後空白去除
- CRY-12（scripted）無異動儲存顯示無異動提示
- CRY-13（scripted）取消編輯不儲存
- CRY-14（scripted）會科 42180000 缺代碼標紅但不擋存
- CRY-15（scripted）編輯寫入 history_update
- CRY-16（scripted）僅白名單欄位可更新
- CRY-20（scripted）刪光後重產顯示確認框
- CRY-21（scripted）刪光後確認重產重建 Unposted
- CRY-25（scripted）允許刪除全部入賬明細
- CRY-23（scripted）Posted 的單重產／編輯被拒
- CRY-24（scripted）無對帳單交易時間的單重產被拒
- CRY-84（scripted）入賬複製／刪除 API
- CRY-85（scripted）42180000 產製帶入 custercode
- CRY-30（scripted）TW 入賬 DR：postkey 01、postdate 空、docdate＝單據 cdate
- CRY-31（approved）WZS postdate 空、WCD postdate=cdate；兩者 docdate 皆=cdate
- CRY-32（scripted）跨月明細產 SA，僅貸方 50
- CRY-33（scripted）同單 DR 與 SA 混合
- CRY-34（approved）多帳號每 30000 拆多貸方行
- CRY-35（scripted）稅行與尾差落最後一筆
- CRY-36（approved）外幣匯率與 actamt2
- CRY-37（approved）VN 回 CompanyNotSupported
- CRY-38（approved）A09 的 asinmnt 為 XINZI 規則
- CRY-39（scripted）遺失賠償貸方帶 order／project_code
- CRY-40（scripted）進 Finance1 時產生入賬並借貸平衡、acctant 回壓
- CRY-41（scripted）F1 同意推進後產製
- CRY-42（scripted）邀簽（之後）進 F1 時產製
- CRY-43（approved）CASH 先過 Fund 再進 F1 才產製
- CRY-44（draft）產製失敗不擋簽核
- CRY-50（scripted）借貸不平衡時 F1 同意被擋
- CRY-51（scripted）42180000 缺代碼時 F1 同意被擋
- CRY-52（scripted）欄位超寬時 F1 同意被擋
- CRY-53（scripted）F1 同意寫入 acctant

### 待簽核表單

- QRY-01（scripted）依單號精確查詢並可重設
- QRY-02（scripted）公司／申請人／日期／類別／事項條件縮小結果
- QRY-03（scripted）依待簽天數降序排序
- QRY-04（scripted）同關第二人同意後，該單從另一人待簽列表消失
- QRY-05（scripted）AR04 且 PIC2 才有分配下載／上傳
- QRY-06（scripted）送出後待簽人列表可查到該單

### 已申請表單查詢

- QRY-10（scripted）temporary／rejected／canceled 有編輯連結
- QRY-11（draft）returned 無編輯連結但開立頁直連可編輯
- QRY-12（scripted）僅暫存與審核中可取消，取消成功為 canceled
- QRY-13（scripted）Unpaid 第一階段簽完中間態仍可取消
- QRY-14（scripted）核准後不可取消，已簽核可查、開立不可暫存
- QRY-15（scripted）管理者可改申請人查他人單
- QRY-16（scripted）非本人取消被後端拒絕
- QRY-17（scripted）單號優先，其他條件被略過；重設還原
- QRY-18（scripted）下載 Excel
- QRY-19（scripted）公司／申請人／日期／類別／事項條件縮小結果
- QRY-29（scripted）申請日期與可排序欄位升降序切換
- QRY-32（scripted）繳款對象顯示文字、重置清排序箭頭、點單號同分頁開啟
- QRY-30（scripted）暫存單編輯後再暫存
- QRY-31（scripted）取消後再開立編輯並暫存回 temporary
- QRY-42（scripted）Finance1 pending 不可取消
- QRY-43（scripted）審核中取消寫入 canceled 簽核列與原因
- QRY-40（scripted）已申請／待簽核／已簽核列表點單號導到開立頁

### 已簽核表單查詢

- QRY-20（scripted）簽過（含駁回、返回）的人查得到該單
- QRY-21（scripted）邀簽（before）紀錄顯示在已簽核
- QRY-22（scripted）狀態標籤對應
- QRY-23（scripted）一般人簽核人欄位鎖定，管理者可改；重設還原
- QRY-24（draft）單號優先
- QRY-25（scripted）下載
- QRY-26（scripted）開詳情同分頁導頁
- QRY-27（scripted）連續同意至核准後，已簽核列表有該單且開立頁唯讀
- QRY-28（scripted）已簽核列表排序欄位切換升降序
- QRY-33（scripted）繳款對象顯示文字與重置清排序箭頭

### 入賬清單明細報表

- QRY-41（scripted）入賬報表點單號導頁
- CRY-60（scripted）預設以會計為篩選，未回壓的單查不到
- CRY-61（scripted）單號／公司／狀態／日期組合篩選，並可下載、開詳情
- CRY-62（scripted）金額僅加總貸方 actamt1
- CRY-63（scripted）展開可見關鍵欄位
- CRY-64（scripted）下載本頁與全部 xlsx
- CRY-65（dropped）點單號新分頁開單
- CRY-66（scripted）Reverse 鈕僅 Posted 且為該會計時可用
- CRY-67（scripted）更新 Reverse 傳票號後狀態為 Reversed
- CRY-68（scripted）入賬報表支援欄位排序與升降序切換

### 入賬明細轉換邏輯<br>簽核流程

- CRY-22（scripted）AR01 結案產生 NoNeedPost 入賬並可重產

### 待簽核入賬清單

- CRY-80（scripted）待簽核入賬清單頁可開啟並依單號查詢進詳情
- CRY-82（blocked）待簽核入賬清單的篩選與核准

### 待簽核Reverse清單

- CRY-81（scripted）待簽核 Reverse 清單頁可開啟並依單號查詢進詳情
- CRY-83（scripted）待簽核 Reverse 清單的篩選與核准

### 繳款事項維護

- MST-01（scripted）四個主檔頁面可開啟並查詢（煙霧）
- MST-02（scripted）四個主檔輕量 CRUD：查一筆、看編輯必填／長度、取消不存
- MST-10（scripted）繳款事項新增／修改欄位檢核
- MST-14（scripted）繳款事項 Excel 上傳依主鍵新增或更新
- MST-15（scripted）繳款事項下載使用指定檔名與目前查詢條件
- MST-16（scripted）繳款事項軟刪除前確認

### 繳款會科維護

- MST-11（scripted）繳款會科新增／修改欄位檢核

### 手機條碼主檔

- MST-12（scripted）本人手機條碼呈現與單筆儲存
- MST-13（scripted）AR_Barcode 大量上傳全列檢核

### 舊系統整併.md

- MST-17（draft）AR 角色範圍與繳款公司權限

### 收款狀態比對

- JOB-03（blocked）收款狀態異常通知

### 客戶主碼kafka資料抓取

- JOB-04（blocked）客戶主碼同步欄位與 KUNNR upsert

### 通知新到職員工維護手機載具

- JOB-05（blocked）新到職員工載具通知

### 通知部門助理維護載具

- JOB-06（blocked）部門助理載具通知

### （未填）

- MAIL-01（scripted）TW NextApply
- MAIL-01C（scripted）CN NextApply
- MAIL-02（scripted）TW FinishApply
- MAIL-02C（scripted）CN FinishApply
- MAIL-03（scripted）TW RejectApply
- MAIL-03C（scripted）CN RejectApply
- MAIL-04（approved）TW Payment
- MAIL-04C（approved）CN Payment
- MAIL-05（approved）TW PaymentPending
- MAIL-05C（approved）CN PaymentPending
- MAIL-06（scripted）TW Canceled
- MAIL-06C（scripted）CN Canceled
- MAIL-07（approved）TW SapError
- MAIL-07C（approved）CN SapError
- MAIL-08（known-gap）Remind UI
- MAIL-09（approved）TW ConfirmPostedApprove
- MAIL-09C（approved）CN ConfirmPostedApprove
- MAIL-10（approved）TW ConfirmPostedReject
- MAIL-10C（approved）CN ConfirmPostedReject
- MAIL-11（approved）TW OverThreeDay
- MAIL-11C（approved）CN OverThreeDay
- MAIL-15（scripted）TW ReturnApply
- MAIL-15C（scripted）CN ReturnApply
- MAIL-16（approved）NotifyPostingFail
- MAIL-17（approved）ReminderPostedFail
- MAIL-24（approved）TW VA
- MAIL-24C（approved）CN 無 VA
- MAIL-25（scripted）TW Makeup
- MAIL-25C（approved）CN Makeup

## 5. 孤兒測試（有腳本但沒有案例認領）

（無）
