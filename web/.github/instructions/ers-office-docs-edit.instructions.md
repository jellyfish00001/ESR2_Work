---
applyTo: "**/*"
description: "Office 檔增量編輯：占用則改副本；禁手拆 OOXML"
---

# Office 文件編輯（Agent）

詳見 [guides/office-docs-edit.md](../guides/office-docs-edit.md)

1. **增量**改既有檔；禁止整本業務內容重產、禁止手拆 ZIP／XmlDocument 整頁重寫  
2. **占用**（Cursor 預覽／Office）→ 複製到 `.copilot/temp/office-work/` 再改；成功再覆蓋原檔，失敗須明示 out 路徑  
3. 驗證以**本機 Office**為準，勿只看 Cursor 預覽  
