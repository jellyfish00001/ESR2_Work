# 單號 Ledger（個人本機）

驗證／劇本產出的繳款 `rno` 寫入 `rno-ledger.json`，供後續簽核、報表查詢**優先取用**。

## 為何需要

- console／verify-log 的單號易散落、難組裝
- 中間可能被人工開單編輯／簽核／刪除 → 腳本需能標記 **stale（＝廢棄）** 並改取下一筆／再開新單

## lifecycle

| 狀態 | 意義 |
|------|------|
| `available` | 可被後續劇本 `claimRno` |
| `claimed` | 已認領進行中（預設 4h 未完成 → `abandoned`） |
| `consumed` | 該階段測完 |
| `stale` | 庫狀態與 `expectedStatus` 不符，或 `isdeleted`，或手動呼叫 `標記Ledger單號廢棄`（人工介入＝廢棄） |
| `abandoned` | 認領逾時 |

## 寫入（開立劇本）

```ts
import { recordRno, nextStageForStatus } from '../../utils/rno-ledger';

recordRno({
  rno,
  source: '開立繳款單並暫存',
  expectedStatus: 'temporary',
  nextStage: nextStageForStatus('temporary'),
  persona: 'Wiwi',
  company: 'WHQ',
  checkStatus: 'Unpaid',
});
```

## 取用（簽核／報表／已申請）

```ts
import { 從Ledger認領單號, 若無單號則略過, 標記Ledger單號廢棄 } from '../../steps/共用/…';

const entry = 從Ledger認領單號({
  expectedStatus: 'temporary',
  claimBy: '已申請編輯',
});
若無單號則略過(entry); // DATA_NOT_AVAILABLE → test.skip

// 取用前建議查庫後核對；不符會標 stale
// 手動廢棄：標記Ledger單號廢棄(rno, '人工已改單');
```

無符合條件的單 → **`test.skip`（DATA_NOT_AVAILABLE）**，不當功能 FAIL；請先跑 `test:開立暫存`／`test:開立送出` 或補測資。

## 查庫核對 SQL（DEV）

```sql
SELECT rno, company, status, check_status, cuser, isdeleted, cdate
FROM ar_payment_head
WHERE rno = :rno;
```

狀態與 ledger `expectedStatus` 不一致 → `reconcileRnoAgainstDb` 會標 **stale**，勿繼續當測資。
