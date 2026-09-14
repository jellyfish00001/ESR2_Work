# temp/code-cleanup（可清空）

腳本執行期產物目錄。**會被定期清理**，不要只把刪除決策寫在這裡。

| 長期保存 | 路徑 |
|----------|------|
| 已刪總帳、confirm、Hold、盤點快照 | [../../records/code-cleanup/](../../records/code-cleanup/) |
| 任務入口 | [../../tasks/無用程式清理.md](../../tasks/無用程式清理.md) |
| 指南 | [../../guides/code-cleanup.md](../../guides/code-cleanup.md) |

重跑盤點（輸出到本目錄）：

```powershell
# 在 web/ 根目錄
powershell -ExecutionPolicy Bypass -File .cursor/scripts/code-cleanup/build-unused-service-inventory.ps1
powershell -ExecutionPolicy Bypass -File .cursor/scripts/code-cleanup/build-unused-api-inventory.ps1
powershell -ExecutionPolicy Bypass -File .cursor/scripts/code-cleanup/build-unused-ui-page-inventory.ps1
```

新決策／刪除結果請 **回寫 records/**（並更新 `deleted-ledger.md`）。
