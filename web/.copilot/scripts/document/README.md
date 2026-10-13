# Document Layer（read／convert／render／validate）

Office／PDF／Markdown 的統一入口。Agent 不自行寫 Python 解析文件，一律呼叫本 CLI。

```powershell
# 在 web/ 根目錄；首次安裝依賴
python -m pip install --user -r .copilot/scripts/document/requirements.txt
powershell -ExecutionPolicy Bypass -File .copilot/scripts/document/doc.ps1 doctor
```

| 子命令 | 用途 | 預設輸出 |
|--------|------|----------|
| `read <檔> [--format md\|json] [--sheet 名稱] [--max-rows N] [--pages 1-3] [--formulas]` | 轉成 Markdown／JSON 供閱讀 | `temp/document/read/<檔名>.md`（`--out -` 印 stdout） |
| `convert <檔> --to pdf\|docx\|xlsx\|pptx\|html\|md\|csv` | 格式轉換 | `temp/document/convert/` |
| `render <檔> [--pages 1-3\|all] [--dpi 110]` | 逐頁 PNG 目視檢查版面 | `temp/document/render/<檔名>/page-NNN.png` |
| `validate <檔> [--against 原檔] [--strict]` | 結構／錯誤值／連結檢查；可比對文字差異 | stdout JSON＋`temp/document/validate/<檔名>.json` |
| `doctor` | 列出套件與引擎是否可用 | stdout |

## 支援格式與引擎

| 來源 | read | convert | render／validate |
|------|------|---------|------------------|
| docx／doc／rtf | python-docx（舊格式先轉 docx） | pdf／docx／html（LibreOffice → Word COM） | ✓ |
| xlsx／xls | openpyxl（快取值；`--formulas` 看公式） | pdf／xlsx（LibreOffice → Excel COM）、csv（每表一檔） | ✓ |
| pptx／ppt | python-pptx（含表格、備註） | pdf／pptx（LibreOffice → PowerPoint COM） | ✓ |
| pdf | PyMuPDF（逐頁；掃描檔會標示無文字層） | md | ✓ |
| md／html／csv／txt | 直讀 | md↔docx／html 需 Pandoc | validate 僅檢查 UTF-8 |

引擎選擇 `--engine auto|office|libreoffice|pandoc`；`auto` 優先 LibreOffice，沒有則用本機 Office COM（DispatchEx 獨立程序、唯讀開啟，不影響使用者已開的 Office；忙碌自動重試，逾時只結束本次程序）。

## Exit code

| code | 意義 |
|------|------|
| 0 | 成功（validate 為 ok／warn） |
| 1 | validate 為 error（`--strict` 時 warn 也算） |
| 2 | 參數／檔案錯誤（stderr JSON 含 `error`、`hint`） |
| 3 | 缺依賴（Pandoc／LibreOffice／Office） |

## 注意

- 輸出一律在 `.copilot/temp/document/`，**不寫在原檔旁**；`--out` 指到其他位置且檔案已存在時需 `--force`
- 中文內容請讀輸出檔，勿依賴 stdout（Windows 主控台 cp950 會亂碼）
- 編輯文件本身仍依 `guides/office-docs-edit.md`（增量改、鎖檔改副本）；改完用 `validate --against 原檔` 確認只動到預期範圍
