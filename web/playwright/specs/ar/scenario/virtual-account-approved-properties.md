# 第一階段同意後虛擬帳號屬性

## 名稱對照

| 項目 | 英文名稱 | 中文名稱／說明 |
|---|---|---|
| 檔案 | virtual-account-approved-properties.spec.ts | Stage7 核准的 APV-32／33／37／38 |
| APV-32 | split 70000 into nonzero virtual accounts capped at 30000 | 七萬元拆成三組非零帳號，每段不超過三萬元 |
| APV-33 | zero detail has no virtual account while nonzero detail has accounts | 自建零元與七萬元兩列，逐列驗證產號與不產號 |
| APV-37 | validate 16 digit virtual account fields and repository check digit | 固定欄位、日期、流水與真正規則 M 檢查碼 |
| APV-38 | decode real TWQRP PNG and match saved split account payload | 取得真實 preview PNG，解碼後比對完整 payload |

## 步驟

1. 原申請人讀取既有 WHQ 開立選項與事項，選擇已有承辦的 fixture，禁止補寫主檔
2. 透過既有 UI helpers 開立七萬元 NTD／Unpaid 明細；APV-33 另透過 UI 新增零元列
3. UI 暫存取得真實單號，重新開啟並讀回明細確認金額、公司、Unpaid 與尚未產號
4. 使用 i18n `submit` 點送出，確認正式 submit 回應的 RNO 等於自己的暫存單
5. 每關讀真實 flows，切換至當前 `aassignedemplid`，UI 同意並確認該關由真正簽核人完成
6. 所有第一階段關卡同意後，確認 Unpaid／pending_approval 中間態，再逐列驗證 VA
7. 每案完整 `try/finally` 清理自己的未完成單；Stage1DoneUnpaid 則保留並登錄實際狀態

## 斷言

- APV-32：不是只查分號；七萬元明細必有三個相異且非空的帳號，真實 preview 的帳號順序對齊，D1 分別 30000、30000、10000，皆大於零、不超過 30000，合計 70000
- APV-33：查詢原始 details，不使用會濾掉空帳號的摘要；零元列帳號為空，七萬元列有三組帳號
- APV-37：每個帳號總長 16 且純數字，10942／MMDD／六碼流水／一碼檢查碼；日期可成立且落在實際 approval HTTP Date 的前後一天內，容許後端時區與跨日
- APV-37：依現有 `FubonDomainService.ComputeCheckDigit`，由左向右使用 3／7／1 循環權重，取加權總和個位數的十補數，個位數為零時檢查碼為零；沒有自創演算法
- APV-38：讀開立 UI 實際使用的 `/api/ArPaymentSlip/fubon/qr-preview`，以已存 amount／bank_account 作入參，驗證 TWQRP 路徑、D1、D6 與 D5=012
- APV-38：真實 `qrPngBase64` 必有 PNG signature，以 `pngjs` 讀成 RGBA，交 `jsqr` 解碼；三張 PNG 的解碼字串逐一完整等於 API payload

## 人工補充

### 範圍與安全邊界

- 每案獨立 UI save／submit，不認領既有 approved RNO，不直接呼叫 stage1，不 stub Paid，不產生 Stage2，不選用或消耗對帳單
- 無 SQL／DB writes，無事項、帳號或任何主檔寫入；只使用正常 App 建單、送出、簽核、取消路徑
- 缺既有可用 WHQ 含承辦事項或繳款方式時才 `DATA_NOT_AVAILABLE`；API、UI、簽核、零元驗證、解碼或斷言失敗不可轉成缺測資略過
- 真實目前待簽人 UI 駁回未完成單；沒有待簽人的未完成單由原申請人經 App cancel 清理，確認終態再寫 ledger
- 已完成第一階段的 Unpaid 單不假裝整單 approved；保留 `expectedStatus=pending_approval`、`checkStatus=Unpaid`，notes 明確寫 `Stage1DoneUnpaid`／`ST-S1-DONE-UNPAID`、`checksComplete` 與自己的案例 marker
- 清理失敗會讓測試失敗並在 ledger 記 `CLEANUP_FAILED` 與最後讀到的狀態，交父流程人工核對，不掃描或動到其他測試單
- 執行時正常使用 `recordRno` 登錄自己的單；本次實作不改靜態 ledger、seed、utils、plans、NAME-MAP、config 或 package

### 依賴與父流程責任

- 所需 dev dependencies：`jsqr`、`pngjs`、`@types/pngjs`；`jsqr` 自帶 TypeScript 宣告，無須自製型別或 decoder
- 父流程安裝缺少套件並負責註冊、名稱索引、typecheck 與實跑
- 限本次兩個新檔；已讀相鄰 virtual-account-after-approve 與 approval／assert-detail-virtual-account helpers，沿用既有流程與簽核動作斷言
- 本次不執行 shell、瀏覽器、測試、API 或 DB；只以 VS Code `get_errors` 作靜態檢查，不能視為 runtime pass
- 套件使用介面依原始 README：`https://raw.githubusercontent.com/cozmo/jsQR/master/README.md`、`https://raw.githubusercontent.com/pngjs/pngjs/master/README.md`

### 父流程執行方式

```text
npx playwright test specs/ar/scenario/virtual-account-approved-properties.spec.ts --project=chromium
```

沿用既有 auth、health check 與單 worker；不得在本次受限實作階段執行此命令