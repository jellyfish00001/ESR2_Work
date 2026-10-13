# 本機前後端啟動

放在 `.copilot/scripts/local-dev/`，**不要**放到 `web/scripts/`。

在 Cursor 終端（已在 `web/`）執行，**不要**把 `.cmd` 內容貼上（`%~dp0` 只在 cmd 檔內有效）：

```powershell
.\.copilot\scripts\local-dev\start-all.ps1
.\.copilot\scripts\local-dev\start-all.ps1 -Keep
```

雙擊請用同名 `.cmd`。

| 腳本 | 作用 | 位址 |
|------|------|------|
| `start-ui.ps1` | 前端 | `http://localhost:4200` |
| `start-api.ps1` | 後端（會編譯） | `http://localhost:5000` |
| `start-all.ps1` | 兩邊各開新視窗 | 同上 |

預設會停掉本專案既有行程再重開。加 `-Keep` 才沿用已在跑的服務。埠被其他程式佔用則拒絕啟動。

**Agent 注意**：`start-api.ps1` 會編譯，log 很長且不一定出現 `Now listening` 字樣；**以** `Invoke-WebRequest http://localhost:5000/swagger/index.html` **回 200** 判定就緒後再跑 Playwright。改了 Domain／Controller 必須重啟，否則腳本仍打到舊 DLL。

規範：[`../../guides/environment-parameters.md`](../../guides/environment-parameters.md)、[`../../USER.md`](../../USER.md)、Playwright 踩坑見 [`../../guides/playwright-scripts.md`](../../guides/playwright-scripts.md)「踩坑備忘」。
