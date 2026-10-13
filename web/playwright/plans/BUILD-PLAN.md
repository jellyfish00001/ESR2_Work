# 測試腳本建置計畫（交接給 Agent）

> 對象：接手開發 `web/playwright/` 測試腳本的 Agent。日期基準 2026-10-08
> 本檔是**工作指令**：先讀「0. 必讀與硬規則」，再依階段 1 → 5 依序執行；完成的階段在「7. 進度」打勾並回報給使用者

## 0. 必讀與硬規則

**必讀（依序）**：`.cursor/guides/playwright-scripts.md` → [plans/README.md](./README.md) → [ar/README.md](./ar/README.md) → [ar/INDEX.md](./ar/INDEX.md) → 要動的群組計畫 MD → [ar/TEST-MATRIX.md](./ar/TEST-MATRIX.md)（變因、狀態 ID、KG 清單）。規格原文在 `.cursor/tasks/`（索引 `01-線上繳款-索引.md`）

**硬規則**

1. **計畫 MD 是設計文件，腳本只是實作**。只有狀態為 `approved` 的案例可以新寫腳本；**不得自行把 `draft` 改成 `approved`**。本計畫「階段 2」的 6 個 `known-gap` 案例是使用者在 2026-10-08 明確授權先建的例外
2. 腳本改動後必須同步計畫 MD：狀態、「腳本」欄、備註；然後 `npm run plan:check` 要 **exit 0**
3. 目標環境只限 localhost 的 UI/API（DEV 資料庫）。**禁止指向 PRD**、**禁止寫入帳密**。DEV 缺資料時依 7.1 用 DEV 寫入工具補基本資料／UI 取不到的內容，不需詢問使用者，不必還原，但**要保留 SQL 檔**
4. 入賬欄位（lineText、asinmnt 等）**不可**寫 `[PW …]` 標記（可能拋 SAP）；簽核意見與明細備註才寫 `[PW <案例編號> <runId>] …`
5. 會消耗**不可回復資源**的案例（對帳單綁定後永久 posted，見 KG-07：ISS-59、CRY-32、CRY-40、CRY-24 前置）：先確認 AGENT-TEST-QR 對帳單餘量，不足就用 `gen-whq-qr-statement.mjs` 產生新的上傳檔經 App 上傳補足，**不需詢問使用者**；在驗收報告記錄消耗量
6. 命名：檔名、目錄、npm script、`test()`／`test.step()` 標題用英文；函式與變數可中文或英文（跟同檔）。新 test 標題以 `[編號]` 開頭，分類用 `{ tag: [...] }`
7. 每階段完成要附 verify-log（`.cursor/temp/verify-log.md`）一筆摘要；不可宣稱「已跑通」除非實際執行並貼出結果（passed／failed／skipped 數）
8. **不得憑空建立簽核狀態的單據**：測簽核一律從單據建立 → 送出 → 到達簽核開始（細節見 7.1）。前置 seed 也必須走相同的真實流程

**環境前置**：`cd web/playwright` → UI `:4200`、API `:5000` 已啟動（改過 `api/**` 要先重啟，見 `.cursor/AGENTS.md` 工作流）→ `npm run auth`（人工 MFA，登入檔超過 12 小時請重做）→ `npm run preflight` 必須通過

**完成標準（每階段共通）**：`npm run typecheck`、`npm run plan:check`（0 錯誤）、受影響案例用 `npm run test:case -- <編號>` 實跑；回報時附 `CLI-test-results/summary.md` 的摘要與 skip 原因

## 1. 階段 1：基準線——讓現有腳本全部跑通

目標：現有 64 個測試 **0 failed**；skip 都有明確、合理的原因（缺測資），且 SMOKE 案例（備註含 SMOKE 的 10 個）**零 skip**

1. `npm run preflight` → `npm run typecheck` → `npm run plan:check`，確認起點
2. 先跑 `npm run test:smoke`，修到全綠且零 skip
3. 再跑 `npm run test:ordered`（主鏈）、`npm run test:ordered:rigorous`、`npm run test:partial`、`npm run test:master`，逐一處理失敗。對「跑一次消耗一筆資源」的案例，先依硬規則 5 補足資源再跑，不需詢問
4. 每個失敗分類為：腳本問題（修腳本）／環境或測資問題（記錄、設 skip）／**疑似產品 bug**（不要硬改斷言去遷就，記入 verify-log 與對應群組 MD 的「待確認」，回報使用者）
5. 下列三項是**已知計畫與現況不一致**，階段 1 必須處理：

| 項目                                                                                                                          | 現況                                                                                                                                                                                                     | 要做的事                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| ----------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **APV-06**（`submit then return`）                                                                                    | 舊計畫曾寫「UI 無返回鈕」，實際開立頁唯讀態已掛 sign-off，UI 可返回                                                                                                                                      | 腳本行為本身正確。確認它斷言 head=`returned` 且出現暫存鈕、意見帶 `[PW APV-06 …]`；計畫 MD 備註已更正，不需改測試方向                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| **QRY-14**（`after approve cannot cancel submitted and approved read-only`，在 `reissue-and-status-rules.spec.ts`） | Unpaid 單第一階段簽完 head 仍`pending_approval`（KG-12，待 #21），永遠到不了 approved，「核准後不可取消」的斷言**根本沒被執行**，卻可能顯示通過                                                  | 改走能到 approved 的路徑：Paid（綁對帳單，會消耗資源→依硬規則 5 補足）或`stub/check-status`＋`stage2` 簽完。同時**新增 QRY-13**（Unpaid 中間態「仍可取消」）覆蓋 Unpaid 行為。腳本必須在斷言前確認 head=`approved`，否則 `test.fail` 或明確 skip，**不可靜默通過**                                                                                                                                                                                                                                                                                                                                            |
| **入賬 N 系列**（CRY-16、22、23、24；另 CRY-32、CRY-40 同受影響；CRY-61 認領條件）                                      | KG-15：`steps/ar/carry/query-carry-detail.ts` 把 `data.heads` 當陣列讀；N 系列用申請人（Admin）呼叫，但規則是「**Finance1 待簽人且具繳款管理角色**」才有權限；CRY-61 認領 `posted` 永遠 skip | ① 修`查詢入帳主檔清單`／`查詢入帳明細` 讀 `data.heads`。② N1／N3／N5／N6 改以 Finance1 待簽人＋管理角色身分呼叫 regenerate／update-detail（`switch-user` 用 flows 的 `aassignedemplid`）。③ CRY-22（AR01）：權限檢查先於錯誤訊息，預期訊息為 NoNeedPost。④ CRY-23／24 需要的 seed SQL（`02-carry-182-posted.sql`、`03-detail-185-no-stmt.sql` 及各 `.cleanup.sql`）在 `.cursor/temp/test-data/sql/`，2026-10-05 已 apply 並已 cleanup；要跑時依 7.1 重新 dry-run／apply，測完不必還原。⑤ CRY-61 改認領「已過 Finance1、acctant=登入者」的單，勿再要求 head.status=posted |

6. 階段 1 結束的交付：全部指令的實跑結果、skip 清單（案例編號＋原因）、新發現的問題清單

## 2. 階段 2：已知缺口改用 `test.fail()`

對下列 6 個 `known-gap` 案例新建腳本（授權例外）。腳本斷言「**規格期望的行為**」，並用 `test.fail(true, 'KG-xx …')` 標註；現況不符時測試顯示為預期失敗，**日後被修好時會變成「意外通過」而報錯**，提醒改回一般案例

| 案例   | KG    | 斷言的期望行為（現況不符）                              | 放哪份 spec                                                               |
| ------ | ----- | ------------------------------------------------------- | ------------------------------------------------------------------------- |
| ISS-03 | KG-03 | 非 TW 把對象切成 Vendor 後客戶代碼啟用且可搜尋          | `specs/ar/issue/`（與 ISS-08 同區）                                     |
| ISS-05 | KG-04 | TW 手機條碼為必填，清空後暫存／送出被擋                 | 同上                                                                      |
| ISS-28 | KG-01 | A09 薪資年月必填，不填確認被擋                          | `specs/ar/issue/` 新檔 `issue-detail-known-gaps.spec.ts` 或併入模組檔 |
| ISS-32 | KG-10 | A01 預支事項超過 200 字在 UI 即被擋（現況無 maxlength） | 同上                                                                      |
| ISS-33 | KG-10 | A08 產品名稱超過 200 字在 UI 即被擋（僅 WHQ）           | 同上                                                                      |
| ISS-56 | KG-06 | Paid 未選對帳單時不可確認明細                           | `specs/ar/issue/` 新檔 `issue-paid-known-gaps.spec.ts`                |

完成後：計畫 MD 狀態**維持** `known-gap`、「腳本」欄填標題、備註保留 KG 編號；`INDEX` 重產。另外：KG-02（送出未寫 Detail check_status）、KG-05（繳款人姓名無真必填）目前沒有對應案例，若使用者要追蹤，先在對應群組新增 `draft` 案例請其審核

## 3. 階段 3：舊腳本標題補 `[編號]`

目標：64 個既有 test 的標題都帶案例編號，之後改標題不再需要同步計畫 MD

1. 依各群組 MD「腳本」欄的對應，在**標題最前面**加 `[編號] `，其餘文字不動（例：`[ISS-81] @ar @scenario issue slip and submit for approval`）。因為前綴不影響既有子字串，`run-ordered.mjs` 與 package.json 內的 `--grep` 仍有效
2. 一個 test 對應多個編號（目前：`matrix: module A01 or A04 sample`＝ISS-20／23；`generate carry on entering Finance 1`＝CRY-40／53；`VA after approve: TW …` 兩案例＝APV-30）：標題只放第一個編號，其餘編號保留在計畫 MD「腳本」欄登記；多個 test 對應同一編號（資料驅動，如 `master smoke:`）則全部加同一編號
3. 資料驅動的標題（`list detail nav: ${c.title}`、`master smoke: ${m.title}`）改在模板字串前加編號
4. 改完後：計畫 MD「腳本」欄可保留（`plan:check` 兩種方式都認），但每支 spec 的 `{ tag }` 先不強制搬；`npm run plan:check` 0 錯誤、`npm run test:ordered` 結果與階段 1 一致（改標題不得改變行為）
5. `NAME-MAP.md` 的 test 標題對照若有列到，一併更新

## 4. 階段 4：API seed 前置資料

目標：簽核、查詢、入賬類案例的**前置狀態用 API 快速造出**，UI 只用在被測的那一段，縮短時間並降低對執行順序與 ledger 的依賴

1. 新增 `steps/ar/seed/`（含 `index.ts`），每個函式回傳 `{ rno, company, persona, assigneeEmplid }` 並呼叫 `recordRno`（notes 標 `seed`）
2. 先做這四個（涵蓋多數案例的起點）：

| 函式（建議名）                     | 造出的狀態                       | 組成（沿用既有片段）                                                                                                |
| ---------------------------------- | -------------------------------- | ------------------------------------------------------------------------------------------------------------------- |
| `seedPendingApproval`            | `ST-S1-PENDING`                | `以API送出第一階段`（POST `/api/ArPaymentApproval/stage1`，新 rno 如 `PWyyMMddHHmmss`）＋`讀取單據待簽核人` |
| `seedFinance1Pending`            | `ST-S2-F1`                     | Paid 或`以Stub設定收款狀態` → `呼叫產生第二階段` → `簽核至會計一關`                                         |
| `seedApproved`                   | `ST-APPROVED`                  | seedFinance1Pending 之後同意到底（`連續同意至核准`）                                                              |
| `seedRejected`／`seedReturned` | `ST-REJECTED`／`ST-RETURNED` | seedPendingApproval 後以對應簽核動作                                                                                |

3. 限制：seed 必須走**真實的建立 → 送出 → 簽核**鏈，等同 UI 做的事（可用 UI 實際使用的 save／submit／approve API 取代點畫面，但不能略過「建立單據」這一步，也不能直接寫 DB 造狀態）。`stub/check-status` 只存在本機 DEBUG API，僅用於模擬「收款結果」這類 App 外部才會產生的狀態（Job #21 未完成）；測後清理沿用 `以API駁回`；seed 單的簽核意見帶 `[PW SEED <runId>]`
3a. **合規審查（階段 7 開始前先做）**：檢視階段 4 已完成的 seed 與既有 `stage1-paid-generates-stage2` 這類直接呼叫 `POST /api/ArPaymentApproval/stage1` 且未先建立單據的寫法；凡是跳過「建立單據」的，改為先 save 再 submit（或走 UI）後才進簽核。QRY-13、QRY-14 的 seed 要重新驗證並重跑
4. 先在 1～2 個案例驗證（建議 QRY-13／QRY-14 與 CRY-04），確認時間明顯縮短、結果與 UI 走法一致，再逐步改其他案例；**不要一次改全部**，每改一支就跑一次
5. ledger 降為「複用單號以加速」：`claimRno` 找不到就 seed，不再因缺單而 skip

## 5. 階段 5：補齊所有繳款流程的計畫 MD（Agent 先做，不需審核）

目標：每個繳款相關規格章節都至少有案例列（`draft`），讓使用者審核的對象是**完整**的文件

1. 逐一對照 `.cursor/tasks/01-線上繳款-索引.md` 列出的規格檔，每份規格的每個章節（標題）都要在某個群組 MD 的「規格出處」欄出現；沒有的就補 `draft` 案例，確實不需要測的（純說明、外部系統）在群組 MD「範圍」註明「不在範圍」與原因
2. 優先補齊：`15-bank-statement-upload`（銀行明細上傳）、`16-payment-jobs`（Job／比對／SAP 拋送，先決定哪些可手動觸發並安全測）、`14-master-data` 的 MST-10～12、`13-carry-pending-reverse`（待簽核入賬／Reverse 的篩選與核准）；其餘群組對照規格查漏
3. 案例列保持精簡（步驟摘要一行、預期可觀察），已知缺口寫 `known-gap` 並標 KG 編號，受阻寫 `blocked` 與原因
4. 建議順手新增 `scripts/spec-coverage.mjs`（`npm run plan:spec-coverage`）：解析 `.cursor/tasks/*.md` 的標題，列出沒有任何案例引用的章節；完成標準＝清單為空或每項都有「不在範圍」註記
5. 完成後 `plan:check` 0 錯誤、`plan:index` 重產，回報「新增案例數／仍未覆蓋章節」

## 6. 階段 6：使用者審核（人工閘門）

- 審核順序見第 8 節。使用者可以逐案例改狀態，也可以在對話中下**群組層級指令**（例如「04 全部核准，除了 ISS-73」），此時 Agent 才可代為把該群組的 `draft` 改成 `approved`，並在回報列出實際變更的案例編號
- 沒有使用者明確指令，Agent 不得升級任何 `draft`

### 6.1 審核結果（2026-10-08）

- 審查依據：`plan:check` 0 錯誤、`plan:spec-coverage --strict` 通過（156 章節：145 已覆蓋、11 不在範圍、0 未覆蓋）、逐案例檢查「預期可觀察、符合規格、不違反資料政策」
- **核准 117 個**：除下列保留與 blocked／known-gap／scripted 以外的所有 `draft`
- **保留 draft（14）**：ISS-30、ISS-34、ISS-46、ISS-63、ISS-64、ISS-57、ISS-58、APV-24、APV-31、APV-35、QRY-11、QRY-24、CRY-44、MST-17——預期未定、與規格矛盾或需產品確認，原因寫在各案例備註；階段 7 不處理，待使用者決定
- **dropped**：CRY-65（已由 QRY-41 覆蓋）
- 審核同時修正了與新政策衝突的舊文字（04 的「禁止改主檔」、14 的「不新增刪除」、10 的 cleanup、15／16／13 的過時狀態與待確認），並把 APV-10 的步驟改為真實建立流程
- **階段 7 必須處理的已知事項**：①APV-10 與 `stage1-paid-generates-stage2` 腳本要改為先建單據（合規審查 3a）；②備註中的「無測資 skip」是舊寫法，改為先補資料；③JOB-01～06 維持 blocked，除非後端提供 DEV 手動觸發入口；④CRY-82／83 需先把單據走到 Finance1 再補 Post Review／Reverse 狀態

## 7. 階段 7：DEV 測資準備與逐群組開發跑通

### 7.1 DEV 測資寫入（缺資料時的標準做法）

**原則（使用者 2026-10-08 指示）**：DEV 是開發環境，資料寫入不需逐次詢問，測完也**不必還原**（測試後要保留狀態）；唯一要求是**保留寫入用的 SQL 檔**（含 `apply-log.md` 紀錄）。

**寫入範圍只限兩類**：① 基本資料／設定（事項、會科、客戶、匯率、組織、角色與簽核人設定…）；② 目前 UI／API 流程**無法取得或建立**的內容（例如 SAP 拋轉未接才會有的 Posted、Job #21 尚未完成才會有的收款結果）。

**絕對禁止——憑空建立簽核狀態的單據**：凡 UI／API 流程能走到的單據狀態（暫存、送出、待簽核、駁回、返回、核准、取消、第二階段、Finance1 入賬已產…），一律**從建立單據開始**：開立 → 暫存／送出 → 到達簽核 → 由真實簽核人處理。不可用 SQL 直接 INSERT／UPDATE `ar_payment_head`、`ar_payment_detail`、`ar_approval_flow`、入賬主檔／明細來「捏」出某個狀態，也不可用未經正常流程的捷徑寫入。唯一例外是第 ② 類中 App 確實推不到的狀態，且必須**作用在已走正常流程到該階段的單據上**，並在檔頭註明為何 App 做不到

DEV 寫入工具（注意 `ers-db-readonly` MCP 是 SELECT-only，刻意如此，不要放寬它）：

```powershell
# 在 web 根目錄；預設 dry-run（交易後 ROLLBACK），確認列數後才加 --apply
node .cursor/temp/db-write/db-write.mjs .cursor/temp/test-data/sql/NN-說明.sql
node .cursor/temp/db-write/db-write.mjs .cursor/temp/test-data/sql/NN-說明.sql --apply
```

工具內建護欄：只接受 `.cursor/temp/test-data/sql/` 下的檔案、`current_database()` 必須是 `erswwdev`、禁止 DDL／權限／交易控制語句、每次執行寫入 `.cursor/temp/test-data/apply-log.md`。規則見 `.cursor/temp/test-data/README.md`

Agent 補測資的流程：

1. 先用 `ers-db-readonly` 查現況（DEV），確認資料真的缺，查詢與結果摘要記進 verify-log；能經 App 流程產生的（開單、簽核、上傳對帳單）一律走 App
2. 寫 `NN-說明.sql`：檔頭註明目的、影響的表、對應案例編號；新增資料用 `AGENT-TEST` 前綴以便查找；UPDATE 必須帶 WHERE。`cleanup.sql` **不再必要**（可選）
3. dry-run 確認影響列數 → `--apply`，**不需詢問使用者**，也不必撤回；SQL 檔與 apply-log 保留
4. 在對應群組 MD 的「共用前置」記錄用了哪支 SQL

**找人／切身分，不要問使用者**：需要某個角色或簽核人（例如「Finance1 待簽人且具管理角色」）時，① 用唯讀 MCP 查 DB 誰有該權限；② 或從畫面／`ArPaymentApproval/flows` 的簽核流程帶出該關的 `aassignedemplid`，直接用 `switch-user` 切到該帳號操作。查不到任何符合的人才依第 ① 類補基本資料（角色／簽核人設定）

### 7.2 預期需要補的測資（Agent 先查現況再決定，以下來自各群組 MD 的前置說明）

| 需求 | 影響案例 | 做法提示 |
|---|---|---|
| 非 TW（WZS／WCD／WVN）有承辦人或可簽的部級主管的事項／組織 | APV-02／03、ISS-71、VA 非 TW | 新增 AGENT-TEST 事項（含 `person_in_charge`、`finance1_pic`）；主管來自組織資料，直接補組織／主管設定 |
| TW 事項無承辦、事項無 `finance1_pic` | ISS-70、ISS-72 | 新增 AGENT-TEST 事項（刻意空白） |
| 凍結客戶（`is_block=X`） | ISS-73 | 新增 AGENT-TEST 客戶；#18 前現況為 0 筆 |
| 事項帶 `sop_path`、無 module、帶 customer_code | ISS-04／13／14 | 新增 AGENT-TEST 事項 |
| 各模組 A01～A09 在各公司的事項 | ISS-20～29 | 先查，缺哪個補哪個 |
| REMIT 對帳單（ICBC／CCB／Unified，unposted 且公司相符） | ISS-52 | 優先走 app 上傳；不能才 INSERT AGENT-TEST 列 |
| QR 對帳單（現有 4 筆 `AGENT-TEST-QR` 皆已綁單） | ISS-51、ISS-59、CRY-32／40 | 用 `gen-whq-qr-statement.mjs` 產生新 merchantOrderNo 的 xlsx，經 app 上傳（SUP-01） |
| 匯率主檔（外幣 → 本位幣） | ISS-40～46 | 先查，缺才補 |
| Posted 入賬、Reverse 申請、Post Review 資料（SAP 拋轉／#23 未接，App 推不到） | CRY-06／23／66／67／82／83 | 先走真實流程把單據做到 Finance1 入賬已產，再用 SQL 補 App 推不到的 Posted／Reverse；沿用 `02-carry-182-posted.sql`、`03-detail-185-no-stmt.sql`（已在 `sql/`）；Post Review 的 seed 另寫，檔頭註明 App 為何做不到 |
| AR01、AR04、CASH（含 Fund／Treasury 主檔）的事項與單據 | APV-11～15、CRY-22／43 | 新增 AGENT-TEST 事項 |
| Finance1 待簽人且具管理角色的測試身分 | CRY-04／16／22／23／24 | 依 7.1「找人／切身分」：查 DB 或由 flows 帶出簽核人後 `switch-user`；查不到才補角色／簽核人設定 |

### 7.3 逐群組開發與跑通

對每個已 `approved` 的群組，依群組順序：

1. 補測資（7.1）→ 2. 補 seed／steps → 3. 寫案例腳本（`[編號]` 標題）→ 4. `test:case -- --group <群組>` 實跑到 **0 failed**，skip 只允許「缺測資」且要寫明缺什麼 → 5. 狀態改 `scripted`、`plan:check`、`plan:index` → 6. verify-log 一筆

規則：沿用 5（來自舊階段 5）——缺測資用 `缺測資則略過('…')`；擴充既有 step 優先；順手把用到的 `waitForTimeout` 換成等 response／元素狀態；`data-testid` 暫不處理。**疑似產品 bug 不要改斷言去遷就**：寫進 verify-log 與群組 MD「待確認」，必要時將該案例改 `known-gap` 並用 `test.fail()` 標 KG 編號，回報使用者

## 8. 建議給使用者的審核順序

`04-issue-save-submit` → `05-approval-stage1` → `07-query-pending` → `08-query-submitted` → `09-query-approved` → `01-issue-header` → `02-issue-detail` → `06-approval-stage2-va` → `10`～`12` 入賬。`03`、`13`～`16` 因資源消耗或受阻，最後處理。每審完一份就把確定要做的 `draft` 改 `approved`（或下群組層級指令），再交給 Agent 做階段 7

## 9. 最終驗收（「所有繳款腳本跑通」的定義）

1. `npm run typecheck`、`npm run plan:check`（0 錯誤、0 孤兒）、`plan:spec-coverage`（若已建置）通過
2. 所有 `approved` 案例都已 `scripted`；`INDEX` 的「待開發」為空
3. 全量回歸：`npm run test:ordered:all`、`npm run test:partial`、`npm run test:master`、`npm run test:smoke` 皆 **0 failed、0 unexpected pass**；SMOKE 零 skip
4. 剩餘 skip 逐一列在驗收報告，原因皆為明確的缺測資或 `blocked`（受阻原因寫在群組 MD），且沒有可以靠 7.1 補資料解決卻未處理的項目
5. 會消耗對帳單等不可回復資源的案例，驗收時列出每案例的消耗量與剩餘量
6. 驗收報告（寫進 verify-log）：執行指令、passed／expected-fail／failed／skipped 數、skip 清單、產品疑似 bug 清單、本輪新增的 SQL 檔清單（皆已保留於 `sql/`）
7. 沒有任何案例的前置是「直接寫 DB 造出的簽核狀態單據」

## 10. 進度（完成時打勾並註明日期）

- [x] 階段 1：基準線（執行子集 0 failed、SMOKE 零 skip、三項不一致已處理；ISS-59 與其他對帳單資源案例依授權未跑；2026-10-08）
- [x] 階段 2：6 個 known-gap 案例改 `test.fail()`；expected-fail 6、unexpected fail 0（2026-10-08）
- [x] 階段 3：既有 test 標題補 `[編號]`（含資料驅動標題；SMOKE/rigorous 驗證完成；2026-10-08）
- [x] 階段 4：API seed helper 與至少 2 個案例驗證（QRY-13、QRY-14；2026-10-08）
- [x] 階段 5：補齊所有繳款流程的計畫 MD（新增 25 列；156 章節 0 uncovered；2026-10-08）
- [x] 階段 6：審核完成（2026-10-08，使用者委派審查）：核准 117、保留 draft 14（原因見各案例備註）、dropped 1（CRY-65）；JOB-01～06 全 blocked 不在階段 7 範圍
- [ ] 階段 7：DEV 測資準備與逐群組開發跑通（2026-10-12：01～04 可執行範圍完成；05 已補全部核准腳本，APV-20/21/22 正向分別通過，APV-02 缺 `EmpOrg.manager_id`、APV-03 缺非 TW 含承辦事項；06 APV-13/15 子 Agent 補腳本並實跑 2 pass；唯讀並行 2 workers：15 pass/2 expected-fail/1 skip/0 fail，3.6 分鐘；03 ISS-53 缺第二筆 REMIT，ISS-59 消耗 1 列專用 QR；未執行 DEV SQL；其他核准案例與最終全量 gate 待續）
  - 2026-10-12 晚間：§9 gate 實跑（細節見 verify-log「BUILD-PLAN §9 全量 gate」）。typecheck／plan:check（201 案：draft 14、scripted 162、known-gap 8、blocked 9、dropped 1、待開發 7）／spec-coverage 通過；smoke 14/14（QRY-12 修測試競態後）；ordered（master＋main 1～9＋rigorous 1～4，排除 ISS-59 不重跑）60 pass／4 skip（QRY-05、APV-30、APV-34、APV-36）；partial 修正與補資料後僅剩 APV-36、CRY-80／81（無 pending Post Review／Reverse Review）skip；CRY-14 無缺代碼會科 skip。未勾階段 7 與最終驗收：待開發 7 案（CRY-08／31／34／36／37／38／43，其中 34、43 受阻）、ISS-59 依指示未重跑、`test:ordered:all` 以排除 ISS-59 的等價波次代跑
- [ ] 最終驗收（第 9 節）

2026-10-12 交接暫停：06 APV-32/33/37/38 各自實跑通過；APV-11/12 缺 Finance2/Fund 主檔，APV-14 無 carry 查證受阻。07 QRY-03/04 通過、QRY-02 確認前端員工回應未解包造成 TypeError，尚未授權修 UI。08 六案已補腳本但未實跑。`scripted` 不代表驗收完成；本機測試已改預設可見外部瀏覽器（CI 除外），只通過靜態設定檢查，未重新開測。
交接入口：[handoff-stage7-20261012.md](../../.cursor/temp/handoff-stage7-20261012.md)；後续以群組計畫與 INDEX 為準，階段 7 仍未完成。

## 11. 回報格式

每階段結束回報：①做了什麼（檔案清單）②實跑指令與結果（passed／expected-fail／failed／skipped）③skip 原因清單 ④新發現的產品疑似 bug ⑤本輪新增／套用的 SQL（檔名、dry-run 與 apply 列數）⑥需要使用者決定的事。不要貼大量 log，細節寫進 verify-log
