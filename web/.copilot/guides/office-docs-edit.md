# Office 文件編輯（簡要）

適用：`.xlsx` / `.docx` / `.pptx` 等規格、文件類檔案。

## 作法優先

1. 本機 Excel／Word／PowerPoint 手動  
2. 函式庫增量改（如 openpyxl）或 COM／OfficeMCP  
3. **禁止**解 ZIP 手改 XML、整頁重寫 OOXML  

## 檔被占用（Cursor 預覽／Office 開著）

```text
複製 → .copilot/temp/office-work/<檔名>.work-*.xlsx（或對應副檔名）
只改副本（局部變更）
原檔可寫則覆蓋；仍鎖定則告知 out 路徑，關閉預覽後再覆蓋
```

- 不要因鎖檔把整本內容重產成新檔  
- 覆蓋失敗須說清楚：改了哪份、原檔是否已更新  

## 內部超連結（僅 xlsx 提示）

- 連結 + 藍字底線即可在 **Excel 桌機** 明顯辨識  
- **「Ctrl+左鍵才跳轉」**：Excel **沒有**與 Word 相同的選項可勾（見下節）；Cursor 預覽也可能單點就跳  

## 相關

- Agent 規則：`.copilot/rules/ers-office-docs-edit.mdc`  
- 工作副本目錄：`.copilot/temp/office-work/`  
