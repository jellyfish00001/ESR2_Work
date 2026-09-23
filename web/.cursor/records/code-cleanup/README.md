# 無用程式清理 — 長期紀錄（勿當 temp 清掉）

本目錄保存**人工決策、已刪清單、Hold、盤點快照**，供後續：

1. **復原**誤刪／需加回的內容  
2. **繼續刪除**尚待確認的 G3／G4／殘留 Domain 等  

任務入口：[tasks/無用程式清理.md](../../tasks/無用程式清理.md)  
操作指南：[guides/code-cleanup.md](../../guides/code-cleanup.md)

| 檔案 | 用途 |
|------|------|
| [deleted-ledger.md](./deleted-ledger.md) | **已刪／已瘦身索引**（復原優先看這裡） |
| [unused-api-confirm.md](./unused-api-confirm.md) | API 組別 G1～G5（含待確認 G3／G4） |
| [unused-service-confirm.md](./unused-service-confirm.md) | Service／Domain G1～G3 已刪與 Hold |
| [unused-ui-confirm.md](./unused-ui-confirm.md) | UI Phase 3 刪／還原／保留 |
| [external-hold-list.md](./external-hold-list.md) | MCP／Job／Demo 等不可刪 |
| [snapshots/](./snapshots/) | 當輪盤點 md／csv 快照（腳本可重產；此處保留決策當下狀態） |

**temp：** [temp/code-cleanup/](../../temp/code-cleanup/) 僅放腳本**可重產**的執行期產物，會被定期清空。新決策請寫回本目錄，不要只寫在 temp。
