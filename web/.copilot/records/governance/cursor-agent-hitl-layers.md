# ERS Agent HITL 分層（Personal Run + Test Context）

> **狀態**：2026-09-15 合併鎖定。Personal Run Level 1 **已落地**；Test Context guides **已落地**於 `guides/test-context/`（實作史見 §4.8；正式 guide 標題不標 MVP）。  
> **用途**：人／外部 AI／本機 Agent 共用的分層說明。行為短規則仍在 `USER.md`、`guides/personal-agent-run.md`、`AGENTS.md`。  
> **工作區**：`web/`（git 根常 ignore 整個 `web/.cursor`）。  
> **取代**：`cursor-control-plane-inventory.md`、`cursor-test-context-proposal.md`（已刪）。

---

## 0. 一句話

Cursor 原生負責 **Plan 與執行迴圈**（Plan Mode／Agent／`/goal`／`/loop`）；本專案只補強兩塊 Cursor 不知道的東西——**Personal Run（狀態與人工控制點）** 與 **Test Context（怎麼測的知識資產）**。不要用 Markdown 自造 Loop／Plan Queue 引擎。

---

## 1. Cursor Native Execution Boundary

| 能力 | 真正用途 | 取代 Cursor Plan？ | 本專案 Level 1 |
|------|----------|-------------------|----------------|
| **Plan Mode** | 研究 repo → implementation plan → 人審核 → Build | 本身就是正式 Plan | ✅ 核心 |
| **Agent Build** | 按批准 Plan 改碼、Terminal、測試 | 否（執行 Plan） | ✅ 核心 |
| **`/goal`** | 長期 objective，直到 fully complete | ❌ | ✅ 長任務執行 |
| **`/loop`** | 重複 prompt／skill，直到條件成立或人停 | ❌ | ✅ 測→修→重測 |
| **Automations** | schedule／事件 → Cloud Agent | ❌（不是 Plan scheduler） | ⚠️ 非本機 DEV 主流程 |
| **Cloud Agents** | 隔離 VM 背景執行 | ❌（不是本機 Plan queue） | ⚠️ 視內網／SSO／DEV |

### 邊界條文（必守）

- **Plan Mode**：建立、審核、批准 implementation Plan；Personal Run／Test Context **不取代** Plan。  
- **Agent／`/goal`**：執行**已批准** Plan 與長期 objective；遵守 Approved Scope 與 `current-run`。  
- **`/loop`**：僅在**已批准 scope** 內做 verification／repair／regression 循環；**不得**自行開新重大 Plan、自批自建 Plan 佇列。  
- **Automations**：schedule／event → Cloud Agent；**≠** 打開桌面已批准 Plan + 本機 Browser／SSO／DEV／DB MCP。Level 1 **不**當本機手眼驗證主流程。  
- **Cloud／My Machines**：可跑工具，但公司內網／VPN／本機 profile／DEV DB 未必可重現；**非** Level 1 必做基建。  
- **`current-run.md`**：只保存 execution state 與 human control；**不負責** scheduler／orchestration／Loop 引擎。  
- **Test Context**：只提供 Persona／Fixture／Scenario／Verification Recipe；**不負責**排程、loop、Plan orchestration。

### 沒有原生「Plan Queue」

Cursor **沒有**「自動建 Plan A→自批→Build→再自動建 Plan B/C」的佇列。人批 Plan 的 HITL Gate 刻意保留。

有價值的 Token 花在 **Plan 內部**自主迴圈（改碼→測→Browser→DB→修→回歸），不是讓 Agent 自批下一份 Plan。

| Human Gate | Autonomous（批准 Plan 內） |
|------------|----------------------------|
| Plan／Architecture／Scope／Dependency／DB structural change | Code／Test／Browser／DB verify／DEV fixture／Repair／Regression／Review Step |

---

## 2. 四層模型

```text
┌─────────────────────────────────────┐
│ ① Cursor Plan Mode                  │  WHAT / HOW
└──────────────────┬──────────────────┘
                   │ Human Approve
                   ▼
┌─────────────────────────────────────┐
│ ② Cursor Agent / /goal / /loop      │  EXECUTE / ITERATE
└──────────────────┬──────────────────┘
                   │
          ┌────────┴─────────┐
          ▼                  ▼
┌────────────────┐   ┌─────────────────┐
│ ③ Personal Run │   │ ④ Test Context  │
│ STATE/CONTROL  │   │ HOW TO VERIFY   │
└────────────────┘   └─────────────────┘
          │                  │
          └────────┬─────────┘
                   ▼
       Code → Test → Browser → DB
          ↑                    │
          └──── repair loop ───┘
                   │
                   ▼
             Final Review → Human git diff
```

建議夜間長跑形态（仍是本機 Agent／`/goal`，不是 Automations 打開桌面 Plan）：

```text
人批准 Plan →（可選）填 current-run Approved Scope
  → /goal：執行批准 Plan；遵守 Scope／current-run；
     implementation + verification + Browser + DB + regression；
     blocker 記 Question，其餘可續
  → 內部失敗用 /loop 或 Agent 迭代：修 → 重測
  → COMPLETE | WAITING_FOR_HUMAN | FAILED
  → 人看 Final Review + git diff
```

---

## 3. Personal Run（Level 1 · 已落地）

### 3.1 定位

- 個人 scratchpad／working state；**不是**新治理系統、不是 executor、**不是** Loop 引擎。  
- **Personal Run 不負責 Agent orchestration**；Cursor 原生 Agent、`/goal`、`/loop` 負責執行迴圈；`current-run` 僅保存跨 cycle／session 的 execution state 與 Human Feedback。  
- Cursor Plan 仍為進度真相；無 `current-run.md` → 完全走原流程。

### 3.2 路徑

```text
.copilot/temp/agent-runs/
├─ README.md
├─ current-run.template.md
└─ current-run.md          ← active；gitignore；僅本機
```

路徑 **A**（`temp/agent-runs`）已確認：無腳本清空整個 `temp/`；`temp/README` 標勿誤清 active run。

### 3.3 規則掛點（勿重複貼全文）

| 檔 | 職責 |
|----|------|
| `USER.md` | 語意：工作記憶 ≠ Plan／規格／Jira；非 orchestration |
| `guides/personal-agent-run.md` | 讀寫行為、Context Budget、Review Step（按需載入） |
| `AGENTS.md` | Router：有 active run → 依 personal-run |
| `MAP.md` | 目錄一行 |

### 3.4 單檔應含（保留 Approved Scope）

Task／**Approved Scope**（Expected + Do not change）／Plan 名／Current State／Open Issues／Human Feedback／Questions／Verification／Final Review（Expected／Unexpected／High-risk）／Resolved History（壓縮）。

### 3.5 Context Budget

| 保留全文 | 壓縮一句 | 只 reference |
|----------|----------|--------------|
| Scope、未解 Issue、未處理 HF、blocking Q、State、Verification 摘要、Final Review | 已結束項 | verify-log、screenshots |

**禁止**逐步操作流水帳（否則變成第二個 verify-log）。常態約 1k～3k tokens。

### 3.6 鎖定原則（摘要）

保留既有 90～95%；tasks ≠ Jira；不多檔 Control Plane；不多 alwaysApply；Review = 同 Agent Review Step + Diff 軟提示；升級靠 3～5 真實任務痛點。

### 3.7 人怎麼用

1. 長任務／跨 session／要插 HF：template → `current-run.md`，填 Task／Approved Scope／Plan。  
2. 糾正寫入 Human Feedback（NEW）。  
3. 看 Final Review + `git diff` 再 commit／push。  
4. 結束可刪或覆寫 `current-run.md`。

---

## 4. Test Context（guides／on-demand）

### 4.1 定位

- **需要時才讀**的測試知識資產：Persona × Fixture × Scenario × Verification Recipe。  
- **提供** Cursor Agent／`/goal`／`/loop` 的 verification reference；**本身不負責**排程、loop、Plan orchestration。  
- **不是** Rules／Control Plane／完整 Playwright CI suite／Personal Run 替代品；run 的 Verification 只引用 Scenario ID。
- **放置**：`.copilot/guides/test-context/`（仍屬 guides，**不**改成 rules）。Persona＝**domain** scope；Scenario＝**feature／頁面** scope。

### 4.2 為何需要

身分上下文、資料就緒、查庫重複發明、過度依賴 Screenshot。Browser／DB MCP **能力已有**（`guides/ui-verify.md`、`db-readonly.md`）；缺可重用上下文。

### 4.3 四元件

| 元件 | 解決 | 例 |
|------|------|-----|
| Persona | 誰測（角色／權限／起始頁；非帳密） | `TP-AR-OPERATOR` |
| Fixture | 資料狀態（可重建） | `FIX-AR-PENDING` |
| Scenario | 短流程 | `SC-AR-EDIT-01` |
| Verification Recipe | PASS 標準 | API／DOM／DB／必要截圖 |

Persona ≠ Fixture；禁止帳號永遠綁死單號；密碼／連線字串不進 guides。

### 4.4 建議放置

| 資產 | 路徑 |
|------|------|
| Personas（AR Domain） | `.copilot/guides/test-context/ar-personas.md` |
| DB／查詢 recipe（AR） | `.copilot/guides/test-context/ar-test-data.md` |
| Scenarios（已申請表單查詢） | `.copilot/guides/test-context/ar-submitted-scenarios.md` |
| Fixture SQL／腳本 | `.copilot/scripts/test-fixtures/`（**DEV only**；未建） |

不建議大量步驟進 alwaysApply。Scenario **引用**既有手眼指南，不重寫工具手冊。

### 4.5 驗證優先序（進 Execution Loop）

1. Health → 2. Network／API → 3. DOM／a11y → 4. 程式化 assertion → 5. Screenshot（最後）

### 4.6 MVP 節奏

先 3～5 Persona、3～5 Fixture、2～3 Scenario；只累積實際常用 fixture。成功：Agent 能用 ID 開工，少問帳號／資料／PASS 標準。

### 4.7 Test Context 不要做

全系統一次建完；帳密／PRD 寫入；Fixture 污染 QAS／PRD；取代 tasks／Jira；Level 1 Personal Run 未驗證前就上視覺回歸基建；全文 alwaysApply。

### 4.8 現況（含 MVP 實作史）

| 項目 | 狀態 |
|------|------|
| ui-verify／db-readonly | 已有；含判定／Evidence 雙軌與 Scenario verify-log 欄位 |
| `guides/test-context/` | **已落地**（AR personas／test-data；Submitted scenarios）。舊路徑 `guides/test-{personas,data,scenarios}.md` 已遷移並移除 |
| `scripts/test-fixtures/` | **未建**（特性查找＋`DATA_NOT_AVAILABLE`；升級條件見 `ar-test-data`） |
| Personal Run Level 1 | **已落地** |

---

## 5. 成熟度

| Level | 內容 |
|-------|------|
| **1（現在）** | Personal Run 單檔 + 原生 Agent／可選 `/goal`／`/loop`；Test Context guides 於 `guides/test-context/`（首批 AR／已申請） |
| **2** | exception Plan 區塊、較完整 Diff Manifest、1～3 從失敗長出的 validator；擴充更多 domain／feature Scenario |
| **3** | Independent Reviewer、hard gates、自動 E2E；Overnight／Cloud／My Machines（環境允許時） |

實驗只記：哪裡仍要人盯、Agent 最常偏哪、Final Review 是否縮短讀 diff、Scenario ID 是否減少問帳號／臨時 INSERT。

---

## 6. 明確不要做（總表）

- 用 Markdown 自造 Loop／Plan Queue／多檔 Control Plane  
- `/loop` 或 Agent 自建自批下一份重大 Plan  
- Level 1 用 Automations 當本機 DEV／Browser／DB 主驗證  
- tasks 當 Jira 鏡像；guides／manifests 塞进 run  
- current-run 變操作 log；Test Context 變 alwaysApply  

---

## 7. 已落地／未落地清單

| 路徑 | 狀態 |
|------|------|
| `temp/agent-runs/*`（template、README、gitignore） | 已落地 |
| `USER.md`／`guides/personal-agent-run.md`／`AGENTS.md`／`MAP.md` | Personal Run 短規則已落地（2026-10 自 dev-cycle 拆出） |
| `guides/test-context/`、`scripts/test-fixtures/` | Test Context guides **已落地**（MVP 首批：AR／已申請）；fixture scripts **未建** |
| 本檔 | 合併後單一真相 |

**未建** active `current-run.md`（需要時從 template 複製）。
