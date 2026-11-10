# approval-stage1（第一階段簽核）

> 流程：送出後的第一階段關卡（承辦／主管）、同意／駁回、隱藏中的返回功能、邀簽，以及駁回／返回後的再開立
> 合併自舊計畫：stage1-chain-by-region、invite-before-after，與既有 submit-then-approve／reject／return、submit-legacy-pic-then-stage2、reissue-and-status-rules

## 範圍與規格依據

- 規格：`.cursor/tasks/簽核流程.md`（含 2026-10-07 Word 更新）
- 程式：`GenerateStage1`／`NeedDeptManagerStep`／`Approve` peer；`ProcessInviteOnApprove`；sign-off 邀簽參數檢核
- 變因：D1 地區、D5 類別特例、D3=Unpaid、D7 Persona
- 不在範圍：第二階段（見 06）、虛擬帳號（見 06）

## 共用前置

- 身分：申請人 → 簽核人（由 `ArPaymentApproval/flows` 的 `aassignedemplid` 決定，不是申請人）
- 起始狀態：開立送出 → `ST-S1-PENDING`（可 claim ledger 的 `pending_approval` + Unpaid）
- 非 TW：DEV 事項無承辦 → 多為主管關或送出失敗（見 ISS-71），有主管才跑正向
- 單據紀錄：**簽核意見必寫** `[PW <編號> <runId>] …`；中間態 notes=`ST-S1-DONE-UNPAID`；rejected／returned 可再開，中間態勿當 approved 測資
- 可重用片段：`approval-chain`、`approval-actions`、`read-pending-approvers`、`switch-user`；待增：`assert-unpaid-idle-after-stage1`、`assert-peer-auto-approve`、`invite-approver(before|after)`、`assert-invite-flow-shape`

## 案例

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| APV-01 | TW 僅承辦關，同意後 Unpaid 停在中間態 | 正常建單 → 承辦同意 | head 仍 pending；無後續待簽人；已申請關卡空白仍可取消 | 簽核流程#第一階段 | `scripted` | `[APV-01] @ar @scenario TW Unpaid first stage approval remains idle` | KG-12（等 #21） |
| APV-02 | TW 遺失賠償類型需部級主管 | 正常建單 → 承辦同意 → 主管同意 | 兩關；主管同意後才進下一關 | 簽核流程#第一階段<br>簽核流程#2026-10-15 調整：現金資金關必填、遺失賠償改代碼 | `scripted` | `[APV-02] @ar @scenario loss compensation requires manager approval` | 2026-10-15 規格改以繳款類別代碼 `AR02` 判斷（不再比對名稱），腳本改以 `paymentType: 'AR02'` 建單，重跑通過；2026-10-12 通過（202610120000418：Person In Charge 8904068 → Department K24020132 皆 approved，查庫確認）；先前 skip 為腳本誤判：主管關名稱取自 `bd_treelevel.levelname`（Department／Division），舊 regex 未涵蓋 |
| APV-03 | 非 TW 第一階段含部級主管關 | 送出 → 逐關同意 | 有主管關、同意鏈完整 | 簽核流程#第一階段 | `scripted` | `[APV-03] @ar @scenario non TW stage1 includes department manager approval` | 2026-10-12 通過（202610120000419 WCD：Person In Charge 10004032 → Department K24020132 皆 approved，查庫確認）；DEV 非 TW 事項皆無承辦，依 7.1 新增並保留 `AGENT-TEST APV03 non-TW PIC`（WCD ARWW，承辦 10004032）供重跑沿用；2026-10-15 CASH 送出需資金關人員，WCD 預設第一個方式為 CASH 會被擋，腳本改指定 `REMIT`（`ERS_AR_NON_TW_METHOD` 可換），重跑通過 |
| APV-04 | 多人承辦同關互簽（peer auto-approve） | `person_in_charge` 含 `;` → 一人同意 | 同關其他人 approved；待簽核消失 | 簽核流程#第一階段 | `scripted` | `[APV-04] @ar @scenario same-step assignees auto approve together` | 從現有 WHQ 多人承辦事項唯讀挑選 |
| APV-05 | 駁回後 head=rejected | 送出 → 待簽人填意見駁回 | head=rejected；其餘關 rejected | 簽核流程#駁回 | `scripted` | `@ar @scenario submit then reject` | SMOKE |
| APV-06 | 待簽核時返回鈕隱藏 | 送出 → 待簽人開啟單據 | head 維持 pending_approval；返回鈕不可見 | 簽核流程#返回 | `scripted` | `@ar @scenario submit then return button hidden` | SMOKE；本期 UI 預期隱藏，API 保留 |
| APV-07 | 送出後由待簽人同意，關卡推進 | 申請人送出 → 切簽核人 → 同意 | 至少一關 approved；pending 推進；TW／主管關 VA 邏輯正確 | 簽核流程#流程圖<br>簽核流程#填寫報銷申請-申請人<br>簽核流程#產生簽核流程 系統<br>簽核流程#第一階段簽核 | `scripted` | `@ar @scenario submit then approve` | SMOKE |
| APV-08 | 承辦舊格式（工號 姓名;）送出後可產第二階段 | 送出 → stub 改 Paid → stage2 → 承辦同意 | `aassignedemplid` 僅工號；第二階段全 future，承辦同意後第一關 pending | 簽核流程#2026-10-07 Word 更新 | `scripted` | `@ar @scenario submit legacy pic then stage2` | 依賴本機 DEBUG stub API |
| APV-09 | CASH 未繳款送出、公司查無資金關人員被擋 | WHQ 確認無 Fund／Treasury／Treasure 簽核人 → 開立頁選 CASH、Unpaid → 送出 | 畫面顯示「付款方式為現金，需要資金簽核，請聯繫財務維護」；單據停在暫存；`flows` 無任何關卡 | 簽核流程#2026-10-15 調整：現金資金關必填、遺失賠償改代碼 | `scripted` | `[APV-09] @ar @scenario CASH unpaid submit blocked without fund approver` | DEV WHQ 已停用 CASH，改用 WCD（`ERS_AR_CASH_COMPANY` 可換）＋`AGENT-TEST APV03 non-TW PIC`；公司已有資金關人員則 `DATA_NOT_AVAILABLE` skip，不刪真實主檔；暫存單登錄 ledger 並標 stale |
| APV-20 | 邀簽（之前）：受邀同意後回到原關 | 邀簽 before → 受邀同意 | 原關 pending；邀簽人再簽；意見標記 | 簽核流程#邀簽 | `scripted` | `[APV-20] @ar @scenario before invite returns to original approval step` | DEV 窄測 1 passed；比對 Invite(Before) 含邀請人後綴；finally 駁回清理 |
| APV-21 | 邀簽（之後）：視同同意並進下一關 | 邀簽 after → 受邀同意 | 進下一關 | 簽核流程#邀簽 | `scripted` | `[APV-21] @ar @scenario after invite advances to the next approval step` | AR03 Paid 正常送出，受邀同意後下一人工關 pending；窄測 1 pass，駁回清理；2026-10-13 Paid 送出須綁對帳單，改 Unpaid 送出後 stub Paid＋產第二階段 |
| APV-22 | 邀簽紀錄出現在邀簽人已簽核列表 | 邀簽後查已簽核 | 列表可見 invited | 簽核流程#邀簽 | `scripted` | `[APV-22] @ar @scenario before invitation appears in inviter approved list`<br>`[APV-22] @ar @scenario after invitation appears in inviter approved list` | before／after 分別通過；API invited 歸屬與 UI 列表可見；截圖在 temp；與 QRY-21 相依 |
| APV-23 | 邀簽查無員工失敗 | 正常建 pending 單 → 邀簽不存在工號 | InviteEmployeeNotFound；無 invite flow | 簽核流程#邀簽 | `scripted` | `[APV-23] @ar @scenario invite rejects an unknown employee` | 以真實待簽人駁回清理 |
| APV-24 | 邀簽之後不代簽同關其他人 | 邀簽 after | 同關其他人仍 pending | 簽核流程#邀簽 | `draft` | | 文件化現況，待確認是否符合規格；審核保留：文件化現況，規格是否允許同關殘留 pending 待確認 |
| APV-40 | 駁回後申請人再開立並再送出 | 駁回 → 申請人已申請查單 → 再開編輯 → 再送出 | 再送出後 pending 且有待簽人 | 簽核流程#駁回 | `scripted` | `@ar @scenario reissue and resubmit after reject` | |
| APV-41 | 返回後申請人再開立並再送出 | DEV return API → 申請人直連開立 → 再送出 | returned 可編輯；再送出後 pending 且有待簽人 | 簽核流程#返回 | `scripted` | `@ar @scenario reissue and resubmit after return` | UI 返回鈕隱藏；API 保留；已申請頁無編輯連結（KG-09） |

## 待確認

- TW 找不到主管時僅 log 略過，是否要案例
- 邀簽之後同關其他人殘留 pending 是否符合規格（APV-24）
