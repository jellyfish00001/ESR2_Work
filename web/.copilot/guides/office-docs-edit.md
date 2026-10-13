# Office 文件編輯（簡要）

適用：`.xlsx` / `.docx` / `.pptx` / `.pdf` 等規格、文件類檔案。

## Document CLI（讀／轉／看／驗）

統一入口 `.copilot/scripts/document/doc.ps1`，說明見 [scripts/document/README.md](../scripts/document/README.md)。

```powershell
$doc = ".copilot/scripts/document/doc.ps1"
powershell -ExecutionPolicy Bypass -File $doc read     "<檔>"                 # → temp/document/read/<檔名>.md
powershell -ExecutionPolicy Bypass -File $doc convert  "<檔>" --to pdf        # → temp/document/convert/
powershell -ExecutionPolicy Bypass -File $doc render   "<檔>" --pages 1-3     # → temp/document/render/<檔名>/
powershell -ExecutionPolicy Bypass -File $doc validate "<新檔>" --against "<原檔>"
```

| 情境 | 用哪個 |
|------|--------|
| 看規格內容、找欄位 | `read`（Excel 大表用 `--sheet`、`--max-rows`） |
| 要給人看 PDF／轉 CSV 匯入 | `convert` |
| 確認排版、分頁、圖表 | `render` 後用 Read 開 PNG |
| 編輯後、交付前 | `validate`（`--against` 看差異；`--strict` 連 warn 也擋） |

## 編輯作法優先

1. 本機 Excel／Word／PowerPoint 手動  
2. 函式庫增量改（如 openpyxl）或 COM／OfficeMCP  
3. **禁止**解 ZIP 手改 XML、整頁重寫 OOXML  

## 檔被占用（Cursor 預覽／Office 開著）

```text
複製 → .copilot/temp/office-work/<檔名>.work-*.xlsx（或對應副檔名）
只改副本（局部變更）
validate 副本 --against 原檔
原檔可寫則覆蓋；仍鎖定則告知 out 路徑，關閉預覽後再覆蓋
```

- 不要因鎖檔把整本內容重產成新檔  
- 覆蓋失敗須說清楚：改了哪份、原檔是否已更新  

## 內部超連結（僅 xlsx 提示）

- 連結 + 藍字底線即可在 **Excel 桌機** 明顯辨識  
- **「Ctrl+左鍵才跳轉」**：Excel **沒有**與 Word 相同的選項可勾；Cursor 預覽也可能單點就跳  
- `validate` 會檢查內部連結指向不存在的工作表（error）  

## 相關

- Skill：`.copilot/skills/document-layer/SKILL.md`  
- 工作副本目錄：`.copilot/temp/office-work/`；CLI 輸出：`.copilot/temp/document/`  
