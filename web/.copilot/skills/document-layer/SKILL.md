---
name: document-layer
description: 讀取、轉換、逐頁渲染、驗證 Word／Excel／PowerPoint／PDF／Markdown 文件。使用者要看規格書內容、轉 PDF／CSV、檢查文件排版、編輯 Office 檔後確認沒改壞，或提到 docx、xlsx、pptx、pdf 時使用
---

# Document Layer

一律走 `.copilot/scripts/document/doc.ps1`，不要臨時寫 Python 解析、不要手拆 OOXML ZIP。

## 流程

1. 首次或報缺依賴（exit 3）：`doc.ps1 doctor`，依提示 `pip install --user -r .copilot/scripts/document/requirements.txt`
2. 依需求選子命令

```powershell
$doc = ".copilot/scripts/document/doc.ps1"
pwsh -NoProfile -ExecutionPolicy Bypass -File $doc read "<檔>"                      # 內容 → Markdown
pwsh -NoProfile -ExecutionPolicy Bypass -File $doc read "<檔>" --sheet "表名" --max-rows 500
pwsh -NoProfile -ExecutionPolicy Bypass -File $doc convert "<檔>" --to pdf|docx|xlsx|pptx|html|md|csv
pwsh -NoProfile -ExecutionPolicy Bypass -File $doc render "<檔>" --pages 1-3        # 版面 → PNG
pwsh -NoProfile -ExecutionPolicy Bypass -File $doc validate "<檔>" [--against "<原檔>"] [--strict]
```

3. stdout 只看 JSON 的路徑與 `status`；**內容用 Read 開輸出檔**（Windows 主控台中文會亂碼）
4. `render` 產生的 PNG 用 Read 開圖目視，必要時嵌入回覆

## 編輯 Office 檔

細節見 `guides/office-docs-edit.md`。硬性規則：

- **增量**改既有檔；禁止整本業務內容重產、禁止手拆 ZIP／`XmlDocument` 整頁重寫
- **占用**（Cursor 預覽／Office 開著）→ 複製到 `.copilot/temp/office-work/` 再改；成功再覆蓋原檔，失敗須明示輸出路徑與原檔是否已更新

改完固定跑：

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File $doc validate "<新檔>" --against "<原檔>"
```

- `status: error` → 修正後重跑，不可交付
- `diff.added`／`removed` 超出預期範圍 → 檢查是否誤改
- 版面變動 → `render` 目視確認
- 最終以**本機 Office** 開啟為準，勿只看 Cursor 預覽

## Exit code

0 成功／1 validate 失敗／2 參數或檔案錯誤／3 缺依賴（照 stderr `hint` 處理，勿改用其他工具繞過）

## 限制

- 無 LibreOffice 時用本機 Office COM 轉檔；Markdown↔docx 需 Pandoc（未安裝會回 exit 3 與 winget 指令）
- 掃描型 PDF 無文字層，`read` 會標示，需人工或 OCR
- 輸出集中在 `.copilot/temp/document/`，不寫在原檔旁
