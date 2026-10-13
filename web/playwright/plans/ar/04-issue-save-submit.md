# issue-save-submit（暫存與送出）

> 流程：開立繳款單後暫存、送出簽核，以及送出失敗的負向情境
> 合併自舊計畫：issue-submit-negative，與既有 issue-and-save-draft、issue-and-submit、partial-fill-and-submit-blocked

## 範圍與規格依據

- 規格：`.cursor/tasks/繳款單開立.md` §送出區域、`簽核流程.md`
- 程式：`GenerateStage1` 錯誤碼；Slip Persist 失敗回 temporary；`IsEditableStatus`／`NotEditable`
- 變因：D1、D3、D6
- 不在範圍：簽核動作（見 05、06）

## 共用前置

- 身分：申請人；表頭／明細資料來自 `.env`（`ERS_AR_*`）
- 單據紀錄：暫存 `ST-DRAFT`（ledger `temporary`）；送出 `ST-S1-PENDING`（`pending_approval`，nextStage=approval）；送出失敗回 `ST-DRAFT`，ledger notes 記錯誤碼，可重用
- 負向前置（缺的條件依 BUILD-PLAN 7.1 新增 `AGENT-TEST` 事項／客戶等基本資料，不改既有列；補不出來才 skip）：TW 無承辦＝WHQ 事項 `person_in_charge` 空；非 TW 無主管＝組織無部級主管；Paid 無 F1＝事項 `finance1_pic` 空；凍結客戶＝`is_block=X`（#18 後才有）
- 可重用片段：`submit-issue`、`click-save-should-fail`、`stepwise-required-save-blocked`、`save-draft`；待增：`assert-submit-error-code`、`api-save-expect-not-editable`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| ISS-70 | TW 事項無承辦人送出失敗 | 送出 | 訊息 TwPersonInChargeRequired；head 仍 temporary | 簽核流程#第一階段 | `scripted` | `[ISS-70] submitting a TW slip whose item has no person in charge keeps it temporary` | UI；新增 AGENT-TEST WHQ AR04 無承辦事項；須用非「專案遺失賠償」類別（AR02 在 TW 會加部級主管關而送出成功） |
| ISS-71 | 非 TW 無部級主管送出失敗 | 送出 | DeptManagerRequired；temporary | 簽核流程#第一階段 | `scripted` | `[ISS-71] a non-TW slip whose department manager cannot be resolved stays temporary` | API；WCD（CN）＋部門 GT0AF0（主管 9703032 不在 employeeinfo）；DEV 無主管為空的部門 |
| ISS-72 | Paid 事項無 Finance1 送出失敗 | 送出 | Finance1Required／AssigneesNotFound | 簽核流程#第二階段 | `scripted` | `[ISS-72] a Paid slip whose finance 1 cannot be resolved stays temporary` | API；事項 finance1_pic=NOEMP0000 → AssigneesNotFound；Finance1Required 因主檔必填無法建構 |
| ISS-73 | 客戶凍結送出失敗 | 送出 | 客戶凍結錯誤 | 客戶代碼主檔 | `scripted` | `[ISS-73] a blocked customer code rejects save and submit without creating a slip` | API；測資 SQL 09 凍結客戶 AGTBLK0973；新單 save／submit 與既有草稿 save 皆擋 |
| ISS-74 | 簽核進行中再送出失敗 | 正常建立 pending 單 → 重複 Stage1 | FlowOngoing；單據仍 pending | 簽核流程 | `scripted` | `[ISS-74] @ar @issue duplicate stage1 on pending slip returns FlowOngoing` | |
| ISS-75 | 送出失敗後重載為暫存可編輯 | 送出失敗 → 重載 | 單據為 temporary、可編輯 | 繳款單開立#送出區域 | `scripted` | `[ISS-75] a draft whose submit failed reopens editable and can be saved again` | 重開 ISS-70 草稿，公司可改、暫存／送出可按，再暫存同 rno |
| ISS-76 | 對 pending 單 API 儲存回 NotEditable | 正常建立 pending 單 → API save | 錯碼 NotEditable；單據狀態不變 | 繳款單開立#送出區域 | `scripted` | `[ISS-76] @ar @issue saving a pending slip returns NotEditable` | |
| ISS-80 | 開立繳款單並暫存取得單號 | 開立 → 逐步必填暫存阻擋 → 填表頭 → 新增明細 → 暫存 | 半填暫存皆失敗；成功取得 rno；ledger=temporary；成功 toast 含 rno | 繳款單開立#暫存<br>繳款單開立#送出區域 | `scripted` | `@ar @scenario issue slip and save draft` | SMOKE；2026-10-13 補斷言 toast「save-successfully:rno」（0d7fd88e6） |
| ISS-81 | 開立繳款單並送出簽核 | 同上 → 送出 | 無明細送出鈕 disabled；送出成功 modal 含單號；有待簽人；ledger=pending_approval | 繳款單開立#確認送出<br>繳款單開立#送出區域 | `scripted` | `@ar @scenario issue slip and submit for approval` | SMOKE；不含 Paid、不含 TW 產號 |
| ISS-82 | 半填逐步暫存阻擋，無明細送出阻擋 | 空表／僅公司／+方式／+類別／缺對象 → 暫存 | 皆失敗；無明細送出被擋 | 繳款單開立#送出區域 | `scripted` | `@ar @issue validation: partial save and submit without detail blocked` | |
| ISS-83 | 開立單據上傳附件並關聯 rno | 選檔 → 暫存 → 查附件 DTO | 附件 filename/path 關聯至暫存單 rno | 繳款單開立#上傳附件 | `scripted` | `[ISS-83] @ar @issue draft attachment is stored with the generated rno` | 使用非機密 Playwright 文字附件 |

## 待確認

- 非 TW 有主管時，正向送出路徑是否另在 05 覆蓋
- ISS-82 與 ISS-80／81 內含的「逐步必填暫存阻擋」重複，審核時決定是否精簡
