# Manifests 索引

機器可解析的專案地圖；由 `scripts/cursor-scan/scan.ps1` **重產**。  
人看表格版：[`../scan-report.md`](../scan-report.md) · 導航：[`../MAP.md`](../MAP.md)

| 檔案 | 用途 | 典型讀法 |
|------|------|----------|
| `ui-pages.json` | ERS-Pages 目錄：pageId、route、行數、category、是否 BaseComponent | 找畫面元件路徑 |
| `crosswalk.json` | rq／form／簽核／cashcarry → UI + Controller + Domain + url.const keys | 改單據主線 |
| `api-routes.json` | HttpApi Controllers、routeBase、抽樣 endpoints、對應 Domain 檔（若存在） | 找 REST 入口 |
| `god-files.json` | ≥1500 行檔案列表 | **禁止無故全文讀**；grep 局部 |
| `shared-components.json` | `shared/components` 下列元件名／layer | 共用表、atoms/molecules |
| `commented-code-baseline.json` | 註解死碼 baseline（`scripts/code-cleanup/` 產生，Phase 1 比對用） | 死碼清理 |

## 欄位速查

### ui-pages
`pageId`, `route`, `component`, `path`, `lines`, `category` (`requisition`|`base-data`|`finance`|`report`|`other`), `baseComponent`

### crosswalk
key = page/id（如 `rq101`, `rq104`, `cashcarry`）  
value：`ui`, `lines?`, `controller`, `domain`, `urls[]`, 可選 `note`

### api-routes
`controller`, `file`, `routeBase`, `domain`, `endpoints[]`（method + path，每控最多約 12 筆）

## 注意

- `crosswalk` 含 **手動 override**（簽核頁、rq501/rq801 命名例外等）；改 scan.ps1 時勿抹除。
- 新增頁／Controller 後請重跑 scan，並人工核對 crosswalk 是否要補 manual 區。
- JSON 內 `meta.generatedAt` = 掃描時間。
- `guides/*.md` 為手寫做法說明，**不手抄**本目錄的頁面／Controller／god-file 清單，一律改寫成指向對應 JSON。
