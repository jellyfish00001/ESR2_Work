# 唯讀 DB 查詢（Agent）

ERS Host 使用 **PostgreSQL**（`ConnectionStrings:Default`）。Agent 經 MCP `ers-db-readonly` 執行 **SELECT 類**查詢。

## 本機啟用

1. **優先**：設定使用者環境變數（**勿提交**連線字串／密碼）：

```text
ERS_DB_READONLY=postgresql://USER:PASSWORD@HOST:PORT/DATABASE
```

2. **Fallback**：未設 `ERS_DB_READONLY` 時，wrapper 會從 `api/src/ERS.Host/appsettings.json` 解析**註解中**的 `*_read` `Default` 行（標註 `// AgentReadOnly QAS` / `// AgentReadOnly PRD`），轉成 `postgresql://` URL（user/pass URL-encode）。  
   - `ERS_DB_READONLY_TARGET=qas|prd|dev`（預設 `qas`；`dev` 讀註解／現行 `erswwdev` Default，仍僅 SELECT）  
   - 這些連線必須保持註解，**應用程式不得啟用**唯讀帳號當 Default。

### 新表建完後（常見：`list_tables` 看不到 `ar_*`）

MCP 用 `*_read` 帳號；**建表不會自動授權**。若 `pg_catalog` 看得到表、但 `information_schema`／`list_tables`／`SELECT` 失敗（`permission denied`），請用**建表 owner**執行：

```sql
-- 例：QAS
GRANT SELECT ON ALL TABLES IN SCHEMA public TO erswwqas_read;  -- 或只對 ar_% 逐表 GRANT
ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT SELECT ON TABLES TO erswwqas_read;
```

授權後**不必**重啟 MCP 即可再查；若仍舊，再 Settings → MCP refresh。  
本機可跑 `.copilot/temp/grant_ar_select_to_read.py`（讀 Host appsettings 註解 owner，對 QAS/PRD 的 `ar_%` 授權；勿提交含密碼輸出）。

3. 可選：`ERS_MCP_NODE_DIR` = Node **≥ 20** 目錄（wrapper 會選 nvm 最新 ≥20；或自行指定）。
4. 可選：`ERS_DB_SSLMODE` = `no-verify`（預設，公司 CA）| `require`（附 `uselibpqcompat=true`）| `verify-ca` | `verify-full` | `disable`。  
   - appsettings 轉出的 URL 會帶對應 `sslmode`；若 `ERS_DB_READONLY` 已含 `sslmode=` 則不覆寫。
5. **重啟 Cursor MCP**（Settings → MCP → refresh／重開視窗）。
6. 狀態見 [AGENTS.md](../AGENTS.md)「手眼」一節。

手動把 Npgsql 風格 `host=...;Port=...;database=...;user id=...;Password=...` 轉成上方 URL 時，密碼含特殊字元請 URL-encode；公司環境建議加 `?sslmode=no-verify`。

## 何時查庫

- 核對 `rno`、簽核／過帳狀態、入帳列是否與畫面一致
- 確認欄位實際值（Entity／API 說不清時）
- **診斷／查錯**：使用者給了單號或錯誤與「資料狀態」有關時，**先查庫再改碼**（勿只靠推測）

## QAS → PRD 查詢順序

MCP 連線在**啟動時**決定目標庫（見下方 `ERS_DB_READONLY_TARGET`）；一次 session 連一個環境。

1. **預設先查 QAS**（`ERS_DB_READONLY_TARGET=qas` 或未設；fallback 讀 `*_qas_read` 註解行）。
2. 若結果為 **0 列**、或明確「查無該 `rno`／定位鍵」→ **改查 PRD**：
   - 將使用者環境變數設為 `ERS_DB_READONLY_TARGET=prd`（勿把連線字串寫進 repo）
   - **重啟** Cursor MCP `ers-db-readonly`（Settings → MCP refresh 或重開視窗）
   - 再執行同一（或收斂後的）SELECT
3. `verify-log.md` 必須註明實際查到的環境（`qas`／`prd`）與是否觸發切換。
4. 若已設固定 `ERS_DB_READONLY` 指向單一庫、無法靠 TARGET 切換：QAS 無資料時**明確告知使用者**需改連 PRD 唯讀 URL 或暫提供查詢結果，禁止假裝已查 PRD。
5. PRD 可能含正式個資：回覆只保留診斷必要欄位；敏感值可遮罩。

## 何時不要查

- 讀 Entity／既有 API 已足夠
- 正式環境個資／敏感資料且與任務無關：先問使用者或遮罩後摘要
- MCP 未連上：改 Entity、API，或請使用者貼查詢結果

## 禁忌

- **禁止** INSERT／UPDATE／DELETE／DDL／TRUNCATE
- **禁止**把連線字串寫進 repo、commit、PR、聊天紀錄以外的分享管道
- 查詢加合理 `LIMIT`；避免全表掃
- **Fixture／假資料重建僅 DEV**；QAS／PRD 維持唯讀診斷。查找 recipe 見 [test-context/ar-test-data.md](./test-context/ar-test-data.md)；找不到資料記 `DATA_NOT_AVAILABLE`，不得因測試自行寫入

## 驗證紀錄

查庫或連線驗證後，於 [`.copilot/temp/verify-log.md`](../temp/verify-log.md) **附加**一筆摘要（時間、目標 qas/prd、ok/fail、錯誤類別）。**禁止**寫入密碼、連線字串、或可還原憑證的內容。

## 套件

`@fauzitech/mcp-postgres`（read-only by default）via [`.copilot/scripts/cursor-mcp/run-db-readonly.ps1`](../scripts/cursor-mcp/run-db-readonly.ps1)。

參數來源對照（與後端 runtime／前端驗證分開）：[environment-parameters.md](./environment-parameters.md)。
