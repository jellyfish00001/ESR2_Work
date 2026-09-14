# .NET 編輯器分工與 Trial 到期提醒

> 記錄日：2026-08-04；**覆核：2026-08-26**  
> 用途：提醒 Trial 結束後改用哪套擴充；**明確區分 Cursor 與 VS Code**（兩套設定不要混裝）  
> 無密碼／憑證；可放 `.cursor/temp`

---

## 1. 編輯器分工（目標態）

| 編輯器 | C# 語言服務／偵錯 | 不要裝 |
|--------|-------------------|--------|
| **Cursor** | **Anysphere C#**（`anysphere.csharp`）— Cursor 官方相容方向 | Microsoft `C#` / `C# Dev Kit` / IntelliCode for C#（授權綁 VS Code）；**勿**依賴 JetBrains ReSharper 當長期方案（公司不買授權） |
| **VS Code** | **公司提供的原本插件**（`ms-dotnettools.csharp`、`ms-dotnettools.csdevkit` 等） | 不強制裝 ReSharper；勿把 Cursor 專用 Anysphere 當成 VS Code 唯一來源（可另裝，但以公司包為準） |

同一工作區 `web/` 的 `launch.json`（`type: coreclr`）兩邊都能用偵錯，但 **提供 coreclr 的擴充必須對應到當前編輯器**

### 為何分開

- Microsoft **C# Dev Kit** 在 Cursor 會授權失敗（日誌：僅允許 Visual Studio Code／Codespaces 等）
- 先前 Cursor 同時裝 MS C# + Dev Kit + ReSharper → 導航／跳實作失效
- ReSharper 2026.2 可在 Cursor 偵錯，但需 **Trial 或付費**；公司不購買 → **不適合作長期方案**

---

## 2. ReSharper Trial 時間

| 項目 | 內容 |
|------|------|
| 試用性質 | JetBrains **約 30 天** 完整功能 trial |
| 本機參考 | 2026-08-04 日誌約剩 **16 天** → 粗估到期 **約 2026-08-20**（以 ReSharper Hub 顯示為準） |
| **覆核（2026-08-26）** | 已過粗估到期日；若 Hub 顯示 0／未授權，應立刻執行 §4 |
| 到期後 | 未授權則語言服務／導航／偵錯會停；勿用「非商業免費授權」覆蓋 **公司商用專案（ERS）** |
| 公司政策 | **不會購買** ReSharper → Trial 後改走 **Anysphere（Cursor）+ 公司插件（VS Code）** |

確認剩餘天數：Cursor 狀態列／ReSharper Hub → License／Trial

---

## 3. 現況（2026-08-26）

- Cursor：**已卸載** `jetbrains.resharper-code`；**已安裝** `anysphere.csharp` **v1.0.1**
- 工作區建議／unwanted 已對齊（見 `.vscode/extensions.json`）
- 殘留擴充**資料夾**（ReSharper／csdevkit／IntelliCode）因 Cursor 仍開啟而刪除失敗；Reload／關閉 Cursor 後可手動刪 `%USERPROFILE%\.cursor\extensions\` 下對應目錄（不影響已 uninstall 狀態）
- **待你本機**：Reload Window → 開啟 `api/ERS.sln` → 測 F12／F5
- VS Code：繼續用公司既有 MS 插件；與 Cursor 擴充目錄分離

---

## 4. Trial 到期後：Cursor 改 Anysphere 步驟（Checklist）

粗估日已過（**≥ 2026-08-20**）或 Hub 顯示 0 天時執行：

1. [x] Cursor Extensions：**卸載** `JetBrains.resharper-code`（C# by ReSharper）— 2026-08-26 CLI ok
2. [x] 安裝 **Anysphere C#**（`anysphere.csharp` v1.0.1）— 2026-08-26 CLI ok
3. [x] 確認**未再裝** `ms-dotnettools.csdevkit`、`ms-dotnettools.csharp`（Cursor 會授權失敗）
4. [x] 勿用 Extension Pack 把 MS C# 裝回 Cursor
5. [ ] `Ctrl+Shift+P` → **Developer: Reload Window**（**請你執行**）
6. [ ] 開啟／載入 solution：`api/ERS.sln`
7. [ ] 驗證：F12、Go to Implementation、參數來源；F5 **.NET Core Launch (ERS.Host)**
8. [x] 切換當日記一筆於 `verify-log.md`

### 工作區檔（已對齊目標態／切換時再確認）

- `.vscode/extensions.json` → recommend `anysphere.csharp`；unwanted：MS Dev Kit + ReSharper
- `.vscode/launch.json` → `coreclr`；Attach 用通用 `pickProcess`（勿綁死 ReSharper 命令）
- `.vscode/settings.json` → 卸 ReSharper 後可移除 `resharper.solution.*`

---

## 5. VS Code 側（公司插件）— 勿與 Cursor 搞混

| 動作 | 說明 |
|------|------|
| 繼續使用公司發的 C# / C# Dev Kit | 導航、Solution Explorer、偵錯以這套為準 |
| 勿因 Cursor 文件去卸載公司插件 | VS Code 授權合法 |
| 開同一 repo | 可開 `web/`；solution 仍 `api/ERS.sln` |
| 與 Cursor 並行 | 設定與擴充隔離；改 extension 時確認開著的是哪個編輯器 |

---

## 6. 到期日曆提醒（手動）

- ~~約 2026-08-15：提前一週確認~~（已過）
- ~~約 2026-08-20：切 Anysphere~~（粗估到期；**2026-08-26 覆核：請儘速完成 §4**）
- 切換當日記一筆於 `verify-log.md`

---

## 7. 參考連結（官方）

- ReSharper 註冊／Trial／授權：<https://www.jetbrains.com/help/resharper-vscode/Register.html>
- Cursor 入門 ReSharper：<https://www.jetbrains.com/help/resharper-vscode/get_started_cursor.html>
- （歷史）MS C# Dev Kit 在 Cursor 授權限制：Cursor 論壇相關討論

---

## 8. temp 清理說明

- **保留**：`pw-profile/`（Cookies／Login Data／Local Storage 等 SSO）、`verify-log.md`、`README.md`、`office-work/README.md`、本檔
- **可刪**：`screenshots/*` 舊產物、一次性查庫腳本／JSON、`_imglist.txt`、smoke／port 檔、profile Cache
- **縮減**：`pw-profile` 內 Cache／GPU／Shader／Crashpad（不動 Cookies／Login Data）
- 下次 Playwright 若被導向 `/login`，再 headed 登入一次即可
