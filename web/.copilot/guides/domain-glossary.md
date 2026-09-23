# 領域詞彙（精簡）

易混詞與單據對照。完整 API／DTO 以程式為準，**不在此維護欄位全集**。

## 單據對照（一行）

| UI | 用途（概） | Domain |
|----|------------|--------|
| rq101 | 一般費用申請（極複雜，勿當模板） | Cash1 |
| rq201 / rq201a | 差旅等申請 | Cash2 / Cash2a |
| rq401 / rq401a | 申請變體 | Cash3 / Cash3a |
| rq501 | 申請（大型頁） | Cash4 |
| rq601 | 申請（中等，適合 reference） | Cash6 |
| rq701 | 特殊／模板相關(單一申請多張送出) | CashX |
| rq801 | 申請 | Cash5 |
| rq104 / rq204 | 簽核／審核 | ApprovalFlow + Application 等 |
| CashCarrytable | 共用入帳表格 | CashCarry* Domain |

完整路徑：`manifests/crosswalk.json`。

## 易混詞

| 詞 | 意義 |
|----|------|
| rno | 報銷／單據號碼 |
| formcode | 表單／單據類型代碼 |
| 報銷申請 | rq 申請頁 Save／Submit |
| 入帳 CashCarry | 會計入帳明細（Head／Detail），常嵌在簽核或財務流程 |
| Head vs Detail | 入帳表頭 vs 明細列 |
| Save vs Submit | 暫存／儲存 vs 送出簽核 |
| post status | 過帳／拋 SAP 相關狀態（以實際欄位為準） |

## 不維護

全狀態枚舉、全表欄位、所有 URL——查 `url.const.ts`、Entity、DTO。
