# 待確認／執行決策：前端 UI 無用程式（Phase 3 A～D）

Generated: 2026-09-07  
**門檻（已更新）：** `refCount=0` 為候選；**刪除內容本身最近 6 個月無異動**（cutoff **2026-03-07**）才可刪；近期有異動 → **先保留／還原**（可能仍有未掃到的使用）。  
舊 EligibleAge=12 個月僅供對照，**以 6 個月為準**。

依據（快照）：
- [snapshots/unused-ui-page-inventory.md](./snapshots/unused-ui-page-inventory.md)
- [snapshots/unused-url-const-inventory.md](./snapshots/unused-url-const-inventory.md)
- [snapshots/unused-ui-service-inventory.md](./snapshots/unused-ui-service-inventory.md)
- 年齡覆核：[snapshots/_age-audit-6m.csv](./snapshots/_age-audit-6m.csv)

已刪／還原索引：[deleted-ledger.md](./deleted-ledger.md)

**Hold：** MobileSign／MCP 平台；UG5 routed-no-menu；AR 幽靈選單（6 個月內有異動）。

---

## 6 個月門檻覆核結果（2026-09-07）

| 項目 | 最後異動 | 決策 |
|------|----------|------|
| `page-not-found` | **2026-09-02** | **已還原保留** |
| `sendmail` | **2026-06-03** | **已還原保留** |
| `token-info` | 2025-12-17 | 維持刪除（>6m） |
| `info-search*` | 2025-12-17 | 維持刪除（>6m） |
| UG3 AR 幽靈選單（menu） | **2026-08-18** | **保留**（未刪／已回有） |
| `URLConst.GetEmplidClock` | **2026-07-27** | **已還原保留** |
| 其餘已刪 dead `URLConst`（含 UG1 8 鍵＋後續 dead） | 多為 2025-01～2026-01 | 維持刪除（>6m 且 UI 無 `URLConst.X` 引用） |
| UG4 `getAllCompanys`／`getExpenseList`／`getFile`／`getTaxLoss` | ≤2025-09 | 維持刪除 |
| UG4 `checkApplicanAndPayee`／`debounce`／`SendMobileSignXMLData` | ≤2025-12 | 維持刪除（零外部引用；>6m） |
| BPM `BPMProxy`／`BPMSignLevel*`／`bpmurl` | ≤2025-07 | 維持刪除 |
| 表單 `bpmRno`／`bpmFlag`（rq401／rq404） | 2025-10-24 | 維持刪除（>6m；非活路 API） |
| i18n `bpm-signature-no`／`tips.bpm-attach-required` | — | 維持刪除（欄位已清） |
| i18n 幽靈 AR menu keys | — | **已還原**（menu 仍引用） |
| i18n `not-complete-upload` | — | **保留**（rq101 仍用；文案已中性化） |
| UG5 簽核頁 | — | **不刪** |

---

## 執行結果摘要

| 組 | 結果（套用 6 個月門檻後） |
|----|---------------------------|
| UG1 | 維持刪除 dead-high（皆 >6m） |
| UG2 | 刪 `info-search*`／`token-info`；**保留** `page-not-found`／`sendmail`／`login` |
| UG3 | **保留**（2026-08 有異動） |
| UG4 | 刪 7 個零引用方法（皆 >6m）；含原 Hold 的 `checkApplicanAndPayee`／`debounce`／`SendMobileSignXMLData` |
| UG5 | **不刪** |
| BPM UI | 清設定／死欄位／舊 `bpmRno`；**保留** `TransformSignApi` |
| URLConst 補充 | **還原** `GetEmplidClock`（2026-07 異動） |

---

## 組別總覽

| 組 | 來源 | 決策 |
|----|------|------|
| **UG1** | dead-high URLConst | **刪**（>6m） |
| **UG2** | legacy `app/pages` | **部分刪**（見上） |
| **UG3** | ghost-menu AR | **保留**（近期異動） |
| **UG4** | CommonService | **刪 7**（>6m、ref=0） |
| **UG5** | routed-no-menu | **不刪** |
| **UG6** | 後端對照 | 文件 only |

---

## 腳本

```powershell
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-ui-page-inventory.ps1
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-url-const-inventory.ps1
powershell -ExecutionPolicy Bypass -File .copilot/scripts/code-cleanup/build-unused-ui-service-inventory.ps1
```

盤點腳本若仍輸出 12 個月 EligibleAge，**刪除決策改以 6 個月為準**。
