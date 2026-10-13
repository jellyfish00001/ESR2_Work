# 待簽核已核准查詢案例

## 名稱對照

| 項目 | 名稱／說明 |
|---|---|
| 英文檔名 | `pending-approved-cases.spec.ts` |
| 中文名稱 | 待簽核條件、排序與同關簽核後移除 |
| `[QRY-02] pending UI filters narrow results` | 公司／申請人／日期／類別／事項條件縮小結果 |
| `[QRY-03] pending days are ordered descending` | 依待簽天數降序排序 |
| `[QRY-04] peer approval removes slip from original assignee pending list` | 同關另一位指派人同意後，原指派人待簽列表排除該單 |

## 步驟與斷言

### QRY-02

1. 從現有 available pending ledger 候選逐筆讀取 AppAPI flows，切到真正待簽人
2. 開啟待簽頁，等待初始化查詢；不填 rno，避免單號優先蓋過其他條件
3. 以實際 response 第一列依序填公司、員工搜尋選申請人、申請日起迄、繳款類別、繳款事項
4. 每次檢查 UI POST payload、總筆數非增加且正向結果非空、每列符合累積條件與 DOM 一致
5. 在事項加入本次唯一標記，斷言 total=0、response 空陣列、DOM 無資料列，證明結果確實縮小

### QRY-03

1. 沿用現有 pending fixture 與真正指派人，不新建單據
2. 直接檢查 response 的 `pendingDays`；不使用不存在的 `waitingdays`，也不先排序結果
3. 使用 `tRegex('ar-payment-pending.pending-days')` 找實際欄位位置，逐列比對 DOM 數值與 response
4. UI 換頁並檢查跨頁邊界降序，直到讀完查詢結果
5. 少於兩列或全部天數相同時，明確 `DATA_NOT_AVAILABLE`，不把無辨識力的 fixture 算通過

### QRY-04

1. `try/finally` 從 seed 前開始，呼叫既有 `seedPendingApproval({ company: 'WHQ', paymentType: 'AR03', requireMultiplePic: true })`
2. 既有 seed 必須走真實 save → submit；不使用 synthetic RNO 或直接 stage1 API
3. 讀 flows，確認目前同關有至少兩名不同指派人；兩人各自用 UI 查到 fresh rno
4. 切到第二位指派人的 page context，用 AppAPI approve，意見帶 `[PW QRY-04 runId]`
5. 證實同關已 approved，切回原指派人，UI 依 rno 查詢；response total=0、data=[]、DOM 無該單
6. `finally` 等 idle 後重新讀 flows，由當下真正待簽人駁回；無待簽人則精確切回 seed 時擷取的申請人工號取消，核對 terminal head 與 pending flows 空陣列
7. 清理涵蓋 seed 中途失敗但已登錄的本次新單；只接受本次 seed 呼叫期間新登錄且來源、persona、SEED 標記吻合的單，不掃描清理歷史單

## 人工補充

- 實作範圍僅 QRY-02/03/04 approved；沒有新增 draft 案例
- DB MCP 不可用：腳本使用既有 AppAPI 與 UI network/DOM 證據，不宣稱 DB 查證
- HTTP、JSON contract、員工搜尋、UI locator、錯誤身分、同關 fixture 結構與清理失敗均為 failure，不任意 skip
- seed 缺 WHQ multiPIC 事項／繳款方式時，只匹配既有 seed 的明確缺資料訊息才標記 `DATA_NOT_AVAILABLE`；其他 seed 例外不攔截為 skip
- ledger notes 在執行時使用 `[PW QRY-02 runId]`、`[PW QRY-03 runId]`、`[PW QRY-04 runId]`；無帳密或正式個資輸出
- seed 失敗追蹤依賴既有 seed 在 save 後登錄 ledger；ledger 無跨 worker 鎖，父流程須維持 seed／ledger 單 worker，不與其他 seed process 並行
- 案例使用 default 模式，不因前一案例失敗連帶略過後續案例；清理開始前即補 QRY-04 ledger 標記，保留失敗追溯
- 父流程負責計畫／NAME-MAP 登錄、preflight、typecheck、plan check 與實跑；本次未執行 shell、browser、tests、API 或 DB
- 沿用既有 `@playwright/test`、i18n、nz-form、api-session、switch-user、seed、rno-ledger；無新依賴

## 執行指令

由父流程完成既有登入與 preflight 後，於 `playwright` 執行：

```text
npx playwright test specs/ar/query/pending-approved-cases.spec.ts
```