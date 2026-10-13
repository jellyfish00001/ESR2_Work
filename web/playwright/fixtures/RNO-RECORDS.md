# 測試單據紀錄（RNO-RECORDS）

> **唯一**人看檔。由 `rno-ledger.json` 產生（建腳本後：`npm run records:refresh`／globalTeardown）。  
> 目前為占位；尚無自動產生時請直接查 `rno-ledger.json` 或下方 SQL。  
> 規範：[plans/ar/README.md](../plans/ar/README.md) §1

## 查庫核對

```sql
SELECT rno, company, status, check_status, cuser, isdeleted, cdate
FROM ar_payment_head WHERE rno = :rno;

SELECT rno, step, "order", status, aassignedemplid, approveremplid, comment, count
FROM ar_approval_flow WHERE rno = :rno ORDER BY count DESC, "order";
```

## 摘要表

| 單號 | 公司／地區 | 類別／模組 | 方式 | 繳款狀態 | 建立腳本／案例 | 最後腳本／案例 | 關卡 | 結束 status | 時間 | 結果 | lifecycle | 備註 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| （尚無自動產生；見 rno-ledger.json） | | | | | | | | | | | | |
