# Phase 2 A/B/C/D — 方法層（2026-09-07 修訂）

## D 準則修正

**舊**：檔案 6 個月內有任何 commit → 不刪  
**新**：**以 API 方法／endpoint 為單位**；同檔其他變更不阻擋。刪除順序：**後端 Controller（必要時 Application）先刪**，用建置／執行驗證前後端是否脫節。

詳細待確認清單（含誤判、Hold）：[unused-api-confirm.md](./unused-api-confirm.md)

## 本輪動作

- 已產出分類＋原因，**等人工確認後再刪**。
- 未因「檔案有改」單獨否決 G1。
