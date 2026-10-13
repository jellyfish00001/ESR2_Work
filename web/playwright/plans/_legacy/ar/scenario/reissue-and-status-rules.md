# reissue-and-status-rules（簽核後再開與狀態規則）

## 名稱對照

| 項目 | 內容 |
| --- | --- |
| 英文檔名 | reissue-and-status-rules.spec.ts |
| 原中文名稱 | 簽核後再開與狀態規則 |
| 說明 | 駁回／返回後再開立再送出與同意後狀態規則 |
| 各 test 原中文標題 | `@ar @scenario reissue and resubmit after reject` → `駁回後再開立再送出`<br>`@ar @scenario reissue and resubmit after return` → `返回後再開立再送出`<br>`@ar @scenario after approve cannot cancel submitted and approved read-only` → `同意後已申請不可取消與已簽核唯讀` |


> 對應：`ar/scenario/reissue-and-status-rules.spec.ts`

## 案例

- `@ar @scenario reissue and resubmit after reject` — 開立頁同意區駁回 → rejected → 申請人同頁再開編輯 → 再送出 pending
- `@ar @scenario reissue and resubmit after return` — 開立頁返回 → returned → 再開編輯送出
- `@ar @scenario after approve cannot cancel submitted and approved read-only` — 連續同意至 approved；已申請無取消；已簽核可查、開立不可暫存

## 步驟／斷言

1. `開立送出並切至簽核人` 後以 `open existing issue page`（同頁 data query；已申請列表為 `window.open` 故不點列）
2. 駁回／返回後 `讀取繳款單狀態` 為 `rejected`／`returned`
3. 切回申請人 → 已申請查單 → 再開可見暫存 → 再送出後 pending 且有待簽人
4. 同意至 approved：已申請列無「取消」；已簽核列表有列且開立暫存隱藏

## 執行

```powershell
cd web/playwright
npx playwright test --project=chromium --grep "再開立再送出|已申請不可取消"
```

## 人工補充

### 需修正（2026-10-07 計畫）

- 進度：需修正
- 「核准後不可取消」對 **Unpaid** 單：第一階段簽完 head 仍 `pending_approval`（KG-12），永遠到不了 approved → 該斷言未執行
- 修正方向：另開 **Paid**（或 stub＋stage2 簽完）路徑再斷言不可取消；或斷言 Unpaid 中間態「仍可取消」
- returned：已申請頁無編輯連結（KG-09），再開應直連開立頁
- 簽核意見改 `[PW …]`；ledger 記錄 rejected／returned／approved
