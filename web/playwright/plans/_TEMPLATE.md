# {群組名稱}（{流程中文名}）

> 複製本檔到 `plans/{領域}/NN-{英文群組名}.md` 再填寫；一份文件 = 一個流程 + 該流程的多個情境
> 審核順序：Agent 草擬（`draft`）→ 人工審核改 `approved` → Agent 才寫腳本 → 完成後改 `scripted`
> 執行 `npm run plan:check` 檢查表格格式與腳本對應；`npm run plan:index` 重產 INDEX

## 範圍與規格依據

- 規格：`.cursor/tasks/{檔名}.md` §{章節}
- 程式：{相關頁面／Controller／DomainService，可省略}
- 不在範圍：{刻意不測的項目}

## 共用前置

- 身分：{Persona}
- 測資／起始狀態：{狀態 ID，見 TEST-MATRIX §3}；缺測資 → `DATA_NOT_AVAILABLE`（skip，不是 FAIL）
- 單據紀錄：{會產生或推進哪些狀態；可否重用；是否消耗不可回復資源}
- 可重用片段：{既有 steps 名稱；待增片段以「待增：」標示}

## 案例

> 狀態：`draft` 草擬待審｜`approved` 已審核可開發｜`scripted` 腳本已建｜`known-gap` 已知缺口（腳本用 `test.fail()` 標 KG 編號）｜`blocked` 受阻｜`dropped` 不做
> 欄位只寫「審核需要看的資訊」：步驟寫摘要即可，細節由 steps 實作；「腳本」填既有 test 標題（新腳本標題以 `[編號]` 開頭則可留空）；備註填 `SMOKE`（主鏈、不可 skip）、KG 編號、受阻原因

| 編號 | 情境 | 步驟摘要 | 預期 | 規格出處 | 狀態 | 腳本 | 備註 |
|---|---|---|---|---|---|---|---|
| XXX-01 | {一句話情境} | {1→2→3} | {可觀察的結果} | {檔名#章節} | `draft` | | |

## 待確認

- {需要產品／開發回答才能定案的問題}
