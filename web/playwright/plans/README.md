# plans — 測試計畫（先審文件，再寫腳本）

測試流程的**設計文件**。人工審核通過的案例，Agent 才會依文件開發腳本；腳本實作細節在 `steps/`、`specs/`，這裡只寫「測什麼、預期什麼、依據哪份規格」

## 工作流程

```text
Agent 草擬案例列 (draft) → 你審核 → approved → Agent 依文件寫腳本 → scripted
                                  ↘ dropped（不做）        ↘ known-gap／blocked（受阻或已知缺口）
```

1. **一份 MD = 一個流程 + 多個情境**；複製 [_TEMPLATE.md](./_TEMPLATE.md) 開新檔，檔名 `NN-英文群組名.md`
2. **一列 = 一個案例**，欄位：編號、情境、步驟摘要、預期、規格出處、狀態、腳本、備註
3. 狀態只有 6 種：`draft`／`approved`／`scripted`／`known-gap`／`blocked`／`dropped`；**Agent 只對 `approved` 的案例寫腳本**，不得自行把 `draft` 升級
4. 規格異動時：改群組 MD 的案例列（預期、規格出處）→ 你重新審核 → 再讓 Agent 調整腳本
5. 備註 `SMOKE` = 主鏈案例，被 skip 視為失敗（`npm run test:smoke`）

## 案例與腳本怎麼對應

- 新腳本：test 標題以 `[編號]` 開頭，例如 `[ISS-03] header non-TW hides carrier`，用 `{ tag: ['@ar', '@issue'] }` 標註分類；「腳本」欄可留空
- 既有舊腳本（標題沒有編號）：把 test 標題原文填入「腳本」欄（多個用 `<br>` 分隔），之後改標題時順手補上 `[編號]` 即可
- 一個案例對多個 test（資料驅動）：標題都帶同一個 `[編號]`

## 指令（在 `web/playwright/` 執行）

| 指令 | 用途 |
|---|---|
| `npm run plan:check` | 檢查表格格式、編號重複、`scripted` 的腳本是否真的存在、孤兒測試、待開發清單 |
| `npm run plan:index` | 重產 `ar/INDEX.md`（覆蓋率、待開發、規格章節 → 案例） |
| `npm run test:case -- ISS-03 APV-07` | 依案例編號跑（只跑 `scripted`） |
| `npm run test:case -- --group 04-issue-save-submit` | 依群組跑 |
| `npm run test:case -- --spec 簽核流程` | 規格出處含關鍵字的案例（規格異動時用） |
| `npm run test:smoke` | 跑備註含 `SMOKE` 的主鏈 |
| `npm run preflight` | 開測前檢查：環境白名單、UI／API、登入檔 |

## 其他

- [BUILD-PLAN.md](./BUILD-PLAN.md)：交接給建置腳本 Agent 的工作計畫（基準線、KG 轉 `test.fail()`、補 `[編號]`、API seed、開發 approved 案例）
- `_legacy/`：改版前的逐 spec md 與舊計畫，審完新文件後可自行刪除，不再維護
- 各領域目錄：[ar/](./ar/README.md)（繳款）
