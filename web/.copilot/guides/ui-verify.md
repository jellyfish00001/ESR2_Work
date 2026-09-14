# 前端操作驗證（Agent）

目標：在**使用者同意**下，用 Playwright MCP 臨場操作本機前端，回報通過或失敗。不是完整 E2E 套件。Agent 測通常較慢且易卡登入／環境，**預設優先讓使用者自行快測**。

## 何時跑 Playwright

1. 畫面／流程改完後：**先問使用者**是否要 Agent 用 Playwright 驗證。
2. **同意**才啟動 MCP；可一併說明簡短自測步驟供對方選擇。
3. **未同意／自己測**：不開 Playwright；可附 2–5 步人工點測清單（路徑、期望），勿假裝已測。
4. 使用者主動要求驗證、回歸、截圖時：直接依下方流程執行。

## 前提

1. 前端已啟動（常見：`ui/` 下 `npm start` → `http://localhost:4200`；API 常見 `http://localhost:5000`）
2. MCP `ers-playwright` 已啟用（需 Node ≥ 20；見 wrapper）
3. 可選環境變數：
   - `ERS_UI_BASE_URL`（預設 `http://localhost:4200`）
   - `ERS_PLAYWRIGHT_HEADED=1`（要看瀏覽器視窗／首次 SSO 登入時）
   - `ERS_PLAYWRIGHT_PROFILE_DIR`（持久化 profile；預設 `.cursor/temp/pw-profile`）
   - `ERS_PLAYWRIGHT_OUTPUT_DIR`（截圖／snapshot；預設 `.cursor/temp/screenshots`）
   - `ERS_PLAYWRIGHT_BROWSER`（`chrome`｜`msedge`｜`chromium`；預設 `chrome`）
   - `ERS_MCP_NODE_DIR`（Node ≥ 20 目錄）

公司電腦擋自動化或 Node 不足 → 見 AGENTS「降級」，改列人工步驟。

## 登入（持久化 profile）與停等協議

Wrapper **不用** `--isolated`，改用 `--user-data-dir` 指向本機 profile（含 cookie，**不進 git**）。

1. **首次**：設 `ERS_PLAYWRIGHT_HEADED=1`，重整 Cursor MCP `ers-playwright` toggle，讓 Agent 開有頭瀏覽器 → 在視窗內**手動**完成 Microsoft SSO。
2. **之後**：預設 headless 會重用同一 profile，可直接驗登入後頁面。
3. 帳密由使用者在瀏覽器手動輸入；**勿**把帳密寫進 repo；profile 目錄已在 `.cursor/temp/.gitignore` 忽略。

### 需登入／換使用者時（已授權 Agent 測時）

1. Agent 偵測未登入、SSO 中斷、權限不足、或劇本需要**特定角色／使用者**時：
   - **立即停等**，用中文清楚說明：需要登入／換哪個身分、目標路由（若已知）
   - **不要**繼續點擊業務流程或宣稱驗證完成
2. 使用者在瀏覽器完成登入／換身並在對話中告知後，Agent 再 resume Playwright（snapshot → 確認已登入 → 操作 → 截圖）。

## 使用者同意後的驗證流程

1. 修改完成；若動過後端則本機 API 已重啟（見 `ers-agent-dev-cycle`）；前端已跑在 `ERS_UI_BASE_URL`
2. 用 `ers-playwright` 開啟目標路由並操作關鍵步驟
3. 截圖／snapshot 落在 `.cursor/temp/screenshots/`
4. **請使用者確認**（附路徑或摘要）；依回饋再修或收尾
5. 附加 [`.cursor/temp/verify-log.md`](../temp/verify-log.md)

## 驗證劇本模板

1. 開啟目標路由（例如 `/ers/rq601`，以實際 routing 為準）
2. 執行關鍵操作（填欄、存檔、切 tab…）
3. 期望：無未處理 console error；畫面出現預期文案／狀態
4. 失敗：記錄步驟、可見錯誤、必要時截圖說明

## Agent 規則

- 畫面／流程類：**先問再測**；未授權不長跑 Playwright
- **禁止**假裝「已測過畫面」
- 無 MCP 或使用者自測：輸出「人工點測清單」（路徑、步驟、期望）即可
- 有實際驗證時，於 [`.cursor/temp/verify-log.md`](../temp/verify-log.md) **附加**一筆（時間、路由／劇本、ok/fail、簡短說明）。截圖／snapshot／console log 落在 `.cursor/temp/screenshots/`（預設不進 git）。**禁止**寫入帳密。

環境變數分界：[environment-parameters.md](./environment-parameters.md)。
