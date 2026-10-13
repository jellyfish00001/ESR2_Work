# Flow：CashCarry 與簽核交界（精簡）

一條縱切，方便排查／延伸。細節以程式為準。

## UI

- 元件：`ui/.../shared/components/common/CashCarrytable/`
- 常嵌入簽核／財務相關頁（如 rq104 流程）
- URL 常數（`url.const.ts`）：`GetCashCarryDetailData`、`SaveCashCarryHeadAndDetail`、`UpdateCashCarrydetailData`、`RePostToSAP` 等

## API → Domain

| 能力 | 入口（概） |
|------|------------|
| 存頭+明細 | `SaveCashCarryHeadAndDetail` → `CashCarryHeadDetailDomainService` |
| 更新明細 | `UpdateCashCarrydetailData` → `CashCarryDetailDomainService.UpdateCashCarrydetail` |
| 讀明細 | `GetCashCarryDetailData` / `GetCarryDetailByRno` |
| 重拋 SAP | `RePostToSAP` |

Controller：`CashCarrydetailController`。

## Cash1–6／CashX（報銷單）

| 層 | 入口（概） |
|----|------------|
| 申請頁 | `rq101`、`rq501` 等（頁↔API 對照見 `manifests/crosswalk.json`） |
| URL 常數 | `url.const.ts` 的 `SaveRq*`、`CashCarry*` |
| Controller | `Cash1Controller` … `CashXController` |
| Domain | `Cash1DomainService` … `CashXDomainService` |

修改前先讀 `manifests/crosswalk.json` 對應頁面條目。

## 簽核交界

- `rq104`：Sign／Reject／GetFormData；Domain 含 `ApprovalFlowDomainService`、`ApplicationDomainService`，並可能碰 CashCarry
- 改簽核邏輯先看 ApprovalFlow；改入帳列先看 CashCarry* ——不要兩邊亂改

## Reference／禁碰

- 新入帳行為：對齊既有 CashCarrytable 事件 + 上表 API，**不要**複製 rq101 全檔
- God-file：只改相關方法區段（見 `god-files.json`）

## 驗證

- 資料：`guides/db-readonly.md`
- 畫面：`guides/ui-verify.md`
