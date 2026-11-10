# query-submitted（已申請表單查詢）

> 流程：申請人與管理者查詢已申請單據，各狀態下可編輯／可取消的動作，取消後再開立與編輯暫存單
> 合併自舊計畫：submitted-status-actions，與既有 submitted-reset-and-rno-priority、cancel-draft-slip、cancel-pending-slip、cancel-then-reissue-edit、edit-draft-and-resave、reissue-and-status-rules（核准後不可取消）

## 範圍與規格依據

- 規格：`.cursor/tasks/已申請表單查詢.md`；TEST-MATRIX §3 狀態 × 頁面呈現
- 程式：Submitted Domain Cancel；前端可編輯／可取消矩陣
- 變因：D7、D8 頁面三態

## 共用前置

- 起始狀態：需多狀態 rno（draft／pending／approved／rejected／returned／canceled／中間態）→ 優先 ledger claim 各 ST-*；管理角色 Persona；另一申請人的單（驗非本人取消）
- 單據紀錄：取消 → `ST-CANCELED`（可重用 reopen）；其餘不改
- 可重用片段：`submitted`、`query-filters`、`list-to-issue`；待增：`assert-submitted-row-actions(status)`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| QRY-10 | temporary／rejected／canceled 有編輯連結 | 依狀態查詢 | 有編輯連結 | 已申請表單查詢#四、資料表顯示規則<br>已申請表單查詢#4.2 單據狀態集合<br>已申請表單查詢#六、操作欄規則 | `scripted` | `[QRY-10] submitted temporary rejected and canceled rows expose edit links` | 子 Agent 補寫；typecheck 通過，未實跑 |
| QRY-11 | returned 無編輯連結但開立頁直連可編輯 | 查 returned 單 | 列表無編輯；直連可編 | 已申請表單查詢#4.2 單據狀態集合<br>已申請表單查詢#六、操作欄規則 | `draft` | | KG-09，文件化現況；審核保留：KG-09 產品意圖未定（returned 無編輯連結是否為預期） |
| QRY-12 | 僅暫存與審核中可取消，取消成功為 canceled | 取消暫存單／審核中單 | 取消後 head=canceled | 已申請表單查詢#一、介面呈現<br>已申請表單查詢#六、操作欄規則 | `scripted` | `@ar @scenario cancel draft slip`<br>`@ar @scenario cancel pending-approval slip` | SMOKE；暫存單由案例自建，避免依賴舊 ledger 測資；2026-10-12 gate 失敗修正：①進頁初始查詢未回時「查詢」按鈕為 loading，點擊被吞（trace 確認未送 rno 查詢），步驟改等按鈕可按並等查詢回應；②審核中單限認領「開立繳款單並送出簽核／save/submit seed stage1 pending」來源，避免取消到 APV-03（WCD）或帶對帳單／入帳的保留測資 |
| QRY-13 | Unpaid 第一階段簽完中間態仍可取消 | Unpaid 送出 → 第一階段簽完 → 查已申請 → 取消 | head 仍 pending_approval、無待簽人；可取消且 head=canceled | 已申請表單查詢#四、資料表顯示規則<br>已申請表單查詢#4.2 單據狀態集合<br>已申請表單查詢#六、操作欄規則 | `scripted` | `[QRY-13] unpaid first stage remains cancelable` | 依賴 KG-12 中間態 |
| QRY-14 | 核准後不可取消，已簽核可查、開立不可暫存 | stub 設 Paid → 產生第二階段 → 簽核至核准 → 查已申請／已簽核 | 先斷言 head=approved；已申請列無取消；已簽核有列；開立暫存隱藏 | 已申請表單查詢#4.2 單據狀態集合<br>已申請表單查詢#4.3 繳款狀態規則<br>已申請表單查詢#六、操作欄規則 | `scripted` | `@ar @scenario after approve cannot cancel submitted and approved read-only` | 改用 DEV stub 避免消耗對帳單；對照 KG-12 |
| QRY-15 | 管理者可改申請人查他人單 | 管理者改申請人 | 查到他人單 | 已申請表單查詢#2.1 篩選欄位<br>已申請表單查詢#2.2 角色權限（申請人欄位） | `scripted` | `[QRY-15] manager changes applicant and queries another applicants own fresh slip` | typecheck 通過，未實跑；需管理角色 |
| QRY-16 | 非本人取消被後端拒絕 | 他人單取消 | 後端拒絕 | 已申請表單查詢#六、操作欄規則 | `scripted` | `[QRY-16] nonapplicant cancel is rejected and leaves own fresh slip unchanged` | typecheck 通過，未實跑；自建單與 owner guard |
| QRY-17 | 單號優先，其他條件被略過；重設還原 | 輸入 rno 與其他條件 | 單號優先；跨公司可見需確認 | 已申請表單查詢#二、操作-查詢<br>已申請表單查詢#2.3 篩選規則 | `scripted` | `@ar @query filters: submitted reset and rno priority` | KG-11 待確認 |
| QRY-18 | 下載 Excel | 點下載 | 觸發下載 | 已申請表單查詢#三、操作-下載 | `scripted` | `[QRY-18] submitted download produces a named nonempty xlsx workbook` | typecheck 通過，未實跑 |
| QRY-19 | 公司／申請人／日期／類別／事項條件縮小結果 | 逐一設定查詢條件 | AND 規則生效且結果逐步縮小 | 已申請表單查詢#2.1 篩選欄位<br>已申請表單查詢#2.2 角色權限（申請人欄位）<br>已申請表單查詢#2.3 篩選規則 | `scripted` | `[QRY-19] submitted company applicant date type and subject filters narrow with AND` | typecheck 通過，未實跑；日期控制與累加篩選待驗 |
| QRY-29 | 申請日期與可排序欄位升降序切換 | 點擊欄位標題兩次 | 新欄預設升序；再次點擊降序；預設日期倒序 | 已申請表單查詢#五、排序規則<br>已申請表單查詢#5.1 可排序欄位<br>已申請表單查詢#5.2 排序行為 | `scripted` | `[QRY-29] submitted defaults to date descending and sortable columns toggle actual order` | typecheck 通過，未實跑；checkStatusDisplay 後端排序支援疑點尚未重現 |
| QRY-32 | 繳款對象顯示文字、重置清排序箭頭、點單號同分頁開啟 | 建暫存單 → 查單號 → 下載 → 點欄位排序 → 重置 → 點單號 | 表格與 Excel 繳款對象為「員工」翻譯而非代碼；重置後回申請日期降序且箭頭清除；同分頁導向 `ar-payment-slip?data=` 並帶 rno／preUrl | 已申請表單查詢#4.1 欄位定義<br>已申請表單查詢#五、排序規則 | `scripted` | `[QRY-32] submitted shows payee label, reset clears sort arrows and rno opens in the same tab` | 2026-10-13 2abc94638 新行為；使用者授權 auto approved |
| QRY-30 | 暫存單編輯後再暫存 | 開立暫存 → 已申請查單 → 編輯 → 再暫存 | 再暫存成功 | 已申請表單查詢#4.1 欄位定義（共 14 欄）<br>已申請表單查詢#六、操作欄規則 | `scripted` | `@ar @scenario edit draft and resave` | SMOKE |
| QRY-31 | 取消後再開立編輯並暫存回 temporary | 暫存 → 取消 → 同頁再開編輯 → 暫存 | canceled 可編；暫存後為 temporary | 已申請表單查詢#4.2 單據狀態集合<br>已申請表單查詢#六、操作欄規則 | `scripted` | `@ar @scenario cancel then reissue edit` | |
| QRY-42 | Finance1 pending 不可取消 | Unpaid 送出 → stub Paid＋stage2 → 簽至 Finance1 pending → 已申請查詢 | 列表無取消；API cancel 失敗且 head 仍 pending_approval | 已申請表單查詢#六、操作欄規則<br>簽核流程#取消 | `scripted` | `[QRY-42] @ar @scenario Finance1 pending cannot cancel` | 對齊請款 NotCanCancelled；無對帳單 stub 路徑 |
| QRY-43 | 審核中取消寫入 canceled 簽核列與原因 | Stage1 pending 自建單 → 已申請取消填原因 | head=canceled；flows 含 stepname=canceled 且 comment＝原因 | 已申請表單查詢#六、操作欄規則<br>簽核流程#取消 | `scripted` | `[QRY-43] @ar @scenario pending cancel writes canceled flow with reason` | 寄信有範本則 maillog 可選斷言 |
| QRY-44 | 取消信 placeholder：單號／申請人／原因 | pending 取消填原因 → 查 maillog CanceledEmail | mailcontent 含 rno 與原因；原因欄位不是 rno | 簽核流程#取消<br>mailtemple mailtype=6 | `scripted` | `[QRY-44] @ar @scenario cancel mail placeholders rno name remark` | 2026-11-02 Format 順序修正 |

## 待確認

- KG-09（returned 無編輯連結）、KG-11（單號查詢略過公司權限）的產品意圖
