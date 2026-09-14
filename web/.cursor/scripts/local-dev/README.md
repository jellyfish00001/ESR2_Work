# 本機前後端啟動

放在 `.cursor/scripts/local-dev/`，**不要**放到 `web/scripts/`。

在 Cursor 終端（已在 `web/`）執行，**不要**把 `.cmd` 內容貼上（`%~dp0` 只在 cmd 檔內有效）：

```powershell
.\.cursor\scripts\local-dev\start-all.ps1
.\.cursor\scripts\local-dev\start-all.ps1 -Keep
```

雙擊請用同名 `.cmd`。

| 腳本 | 作用 | 位址 |
|------|------|------|
| `start-ui.ps1` | 前端 | `http://localhost:4200` |
| `start-api.ps1` | 後端（會編譯） | `http://localhost:5000` |
| `start-all.ps1` | 兩邊各開新視窗 | 同上 |

預設會停掉本專案既有行程再重開。加 `-Keep` 才沿用已在跑的服務。埠被其他程式佔用則拒絕啟動。

規範：[`../../guides/environment-parameters.md`](../../guides/environment-parameters.md)、[`../../USER.md`](../../USER.md)。
