# 測試單據紀錄（RNO-RECORDS）

> 由 `rno-ledger.json` 整份覆寫產生，勿手改；更新：`npm run records:refresh`  
> ledger 更新：2026-10-13 13:27（+08）；共 502 筆；依建立時間新到舊  
> 規範：[plans/ar/README.md](../plans/ar/README.md) §1

## 統計

- lifecycle：available 483、stale 10、abandoned 7、claimed 1、consumed 1
- 結束 status：pending_approval 231、canceled 92、rejected 84、temporary 46、approved 36、returned 13
- 公司：WHQ 490、（空） 10、WCD 2

## 查庫核對

```sql
SELECT rno, company, status, check_status, cuser, isdeleted, cdate
FROM ar_payment_head WHERE rno = :rno;

SELECT rno, step, "order", status, aassignedemplid, approveremplid, comment, count
FROM ar_approval_flow WHERE rno = :rno ORDER BY count DESC, "order";
```

## 單號清單

| 單號 | 公司 | 繳款狀態 | 腳本／案例（最後寫入） | 結束 status | 下一階段 | lifecycle | 建立時間 | 最後核對 | 備註 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 202610130000603 | WHQ | Paid | QRY-27 核准後開立頁 VA/QR | approved | approved_report | available | 2026-10-13 13:26 | 2026-10-13 13:26 |  |
| 202610130000602 | WHQ | Unpaid | 已申請取消後再開立編輯 | temporary | submit | available | 2026-10-13 13:25 | 2026-10-13 13:25 | canceled → 再開暫存 |
| 202610130000601 | WHQ | Paid | Paid選對帳單送出後取消 | canceled | reopen | available | 2026-10-13 13:23 | 2026-10-13 13:24 | canceled after Paid bind; QR statement AGENT-TEST-QR-20261013-ISS59-001-ICBC released to unposted |
| 202610130000600 | WHQ | Unpaid | 詳情導頁-approved detail | pending_approval | detail_nav | available | 2026-10-13 13:23 | 2026-10-13 13:27 | 導頁驗證完成 |
| 202610130000599 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-10-13 13:22 | 2026-10-13 13:22 | Stage1 signed → 已簽核列表 |
| 202610130000598 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-10-13 13:21 | 2026-10-13 13:21 |  |
| 202610130000597 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-10-13 13:20 | 2026-10-13 13:20 |  |
| 202610130000596 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | approved | approved_report | available | 2026-10-13 13:20 | 2026-10-13 13:20 | TW VA after PIC approve; amount=70000 |
| 202610130000595 | WHQ | Paid | 同意後已申請不可取消與已簽核唯讀 | approved | approved_report | available | 2026-10-13 13:18 | 2026-10-13 13:19 |  |
| 202610130000594 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-13 13:18 | 2026-10-13 13:18 | returned → resubmit |
| 202610130000593 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-10-13 13:17 | 2026-10-13 13:17 | rejected → resubmit |
| 202610130000592 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-13 13:15 | 2026-10-13 13:15 |  |
| 202610130000591 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-13 13:15 | 2026-10-13 13:15 |  |
| 202610130000590 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-13 13:14 | 2026-10-13 13:14 |  |
| 202610130000589 | WHQ | Paid | QRY-05 allocation cleanup | rejected | any | available | 2026-10-13 13:11 | 2026-10-13 13:12 | rejected after allocation checks |
| 202610130000588 | WHQ | Unpaid | 詳情導頁-submitted detail | temporary | detail_nav | available | 2026-10-13 13:09 | 2026-10-13 13:10 | 導頁驗證完成 |
| 202610130000587 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-13 13:09 | 2026-10-13 13:09 | 已取消；可供取消後再開劇本 |
| 202610130000586 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | available | 2026-10-13 13:08 | 2026-10-13 13:11 | 簽核人 KIKI PF CHANG（9005100）步驟 Person In Charge |
| 202610130000585 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-13 13:07 | 2026-10-13 13:07 |  |
| 202610130000584 | WHQ | Paid | Paid選對帳單送出後取消 | canceled | reopen | available | 2026-10-13 13:02 | 2026-10-13 13:02 | canceled after Paid bind; QR statement AGENT-TEST-QR-20261013-ISS59-001-ICBC released to unposted |
| 202610130000583 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-10-13 13:01 | 2026-10-13 13:02 | UI approve → QR（Unpaid 可能仍 pending 待 Stage2） |
| 202610130000582 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-10-13 13:01 | 2026-10-13 13:01 | Stage1 signed → 已簽核列表 |
| 202610130000581 | WHQ | Paid | APV-21 after invite cleanup | rejected | any | available | 2026-10-13 13:00 | 2026-10-13 13:00 | [PW SEED 202610130500] cleaned after after invite test |
| 202610130000580 | WHQ | Unpaid | [PW QRY-30 1791867564251-0] submitted approved cases | canceled | reopen | available | 2026-10-13 12:59 | 2026-10-13 12:59 | [PW QRY-30 1791867564251-0] owned seed canceled |
| 202610130000579 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-13 12:58 | 2026-10-13 12:58 | seed ST-REJECTED |
| 202610130000576 | WHQ | Paid | CRY-07 cleanup | rejected | any | available | 2026-10-13 12:52 | 2026-10-13 12:52 | CRY-07 stub seed rejected after assertions |
| 202610130000575 | WHQ | Paid | CRY-03 cleanup | rejected | any | available | 2026-10-13 12:51 | 2026-10-13 12:52 | CRY-03 stub seed rejected after assertions |
| 202610130000572 | WHQ | Paid | CRY group10 fixture after Finance 1 approve | approved | approved_report | available | 2026-10-13 12:50 | 2026-10-13 12:57 | Finance 1 approved by 9904208; acctant should be 9904208 |
| 202610130000571 | WHQ | Paid | CRY-01 cleanup | canceled | reopen | available | 2026-10-13 12:48 | 2026-10-13 12:48 | CRY-01 seed canceled by applicant; statement released |
| 202610130000570 | WHQ | Paid | CRY-07 cleanup | rejected | any | available | 2026-10-13 12:28 | 2026-10-13 12:29 | CRY-07 stub seed rejected after assertions |
| 202610130000569 | WHQ | Paid | CRY-03 cleanup | rejected | any | available | 2026-10-13 12:28 | 2026-10-13 12:28 | CRY-03 stub seed rejected after assertions |
| 202610130000568 | WHQ | Paid | save seed draft before submit | temporary | submit | available | 2026-10-13 12:25 | 2026-10-13 12:25 | seed [PW SEED 202610130425] draft created before submit |
| 202610130000563 | WHQ | Paid | CRY-42 invite after fixture | pending_approval | pending_list | available | 2026-10-13 12:13 | 2026-10-13 12:14 | Finance 1 pending after invite-after; statement CRY-006 |
| 202610130000562 | WHQ | Paid | CRY-07 cleanup | rejected | any | available | 2026-10-13 12:13 | 2026-10-13 12:14 | CRY-07 stub seed rejected after assertions |
| 202610130000561 | WHQ | Paid | CRY-03 cleanup | rejected | any | available | 2026-10-13 12:13 | 2026-10-13 12:13 | CRY-03 stub seed rejected after assertions |
| 202610130000558 | WHQ | Paid | save seed draft before submit | temporary | submit | available | 2026-10-13 12:11 | 2026-10-13 12:11 | seed [PW SEED 202610130411] draft created before submit |
| 202610130000553 | WHQ | Paid | QRY-05 allocation cleanup | rejected | any | available | 2026-10-13 12:06 | 2026-10-13 12:06 | rejected after allocation checks |
| 202610130000552 | WHQ | Paid | Paid選對帳單送出後取消 | canceled | reopen | available | 2026-10-13 12:04 | 2026-10-13 12:04 | canceled after Paid bind; QR statement AGENT-TEST-QR-20261013-ISS59-001-ICBC released to unposted |
| 202610130000551 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-13 12:04 | 2026-10-13 12:04 |  |
| 202610130000550 | WHQ | Paid | APV-10 Paid stage2 future cleanup | canceled | reopen | available | 2026-10-13 12:03 | 2026-10-13 12:03 | canceled by applicant; QR statement AGENT-TEST-QR-20261013-APV10-001-ICBC released |
| 202610130000549 | WHQ | Unpaid | 詳情導頁-approved detail | pending_approval | detail_nav | claimed | 2026-10-13 11:52 | 2026-10-13 11:53 | 導頁驗證完成<br>Error: Test is skipped: DATA_NOT_AVAILABLE：單 202610130000549 簽核清單無 pending 指派人（請確認 Stage1／繳款事項承辦） |
| 202610130000548 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-10-13 11:51 | 2026-10-13 11:51 | Stage1 signed → 已簽核列表 |
| 202610130000547 | WHQ | Unpaid | [PW QRY-29 1791863401579-0] submitted approved cases | canceled | reopen | available | 2026-10-13 11:50 | 2026-10-13 11:51 | [PW QRY-29 1791863401579-0] owned seed canceled |
| 202610130000546 | WHQ | Unpaid | [PW QRY-29 1791863401579-0] submitted approved cases | canceled | reopen | available | 2026-10-13 11:50 | 2026-10-13 11:51 | [PW QRY-29 1791863401579-0] owned seed canceled |
| 202610130000545 | WHQ | Unpaid | [PW QRY-29 1791863401579-0] submitted approved cases | canceled | reopen | available | 2026-10-13 11:50 | 2026-10-13 11:51 | [PW QRY-29 1791863401579-0] owned seed canceled |
| 202610130000544 | WHQ | Unpaid | [PW QRY-19 1791863354067-0] submitted approved cases | canceled | reopen | available | 2026-10-13 11:49 | 2026-10-13 11:49 | [PW QRY-19 1791863354067-0] owned seed canceled |
| 202610130000543 | WHQ | Unpaid | [PW QRY-19 1791863354067-0] submitted approved cases | canceled | reopen | available | 2026-10-13 11:49 | 2026-10-13 11:49 | [PW QRY-19 1791863354067-0] owned seed canceled |
| 202610130000542 | WHQ | Unpaid | [PW QRY-18 1791863337153-0] submitted approved cases | canceled | reopen | available | 2026-10-13 11:49 | 2026-10-13 11:49 | [PW QRY-18 1791863337153-0] owned seed canceled |
| 202610130000541 | WHQ | Unpaid | [PW QRY-16 1791863313251-0] submitted approved cases | canceled | reopen | available | 2026-10-13 11:48 | 2026-10-13 11:48 | [PW QRY-16 1791863313251-0] owned seed canceled |
| 202610130000540 | WHQ | Unpaid | [PW QRY-15 1791863289500-0] submitted approved cases | canceled | reopen | available | 2026-10-13 11:48 | 2026-10-13 11:48 | [PW QRY-15 1791863289500-0] owned seed canceled |
| 202610130000539 | WHQ | Unpaid | [PW QRY-10 1791863251688-0] submitted approved cases | canceled | reopen | available | 2026-10-13 11:47 | 2026-10-13 11:47 | [PW QRY-10 1791863251688-0] terminal owned seed retained |
| 202610130000538 | WHQ | Unpaid | [PW QRY-10 1791863251688-0] submitted approved cases | rejected | any | available | 2026-10-13 11:47 | 2026-10-13 11:47 | [PW QRY-10 1791863251688-0] terminal owned seed retained |
| 202610130000537 | WHQ | Unpaid | [PW QRY-10 1791863251688-0] submitted approved cases | canceled | reopen | available | 2026-10-13 11:47 | 2026-10-13 11:47 | [PW QRY-10 1791863251688-0] owned seed canceled |
| 202610130000536 | WHQ | Unpaid | 待簽核依條件查詢 | pending_approval | pending_list | available | 2026-10-13 11:47 | 2026-10-13 11:47 |  |
| 202610130000535 | WHQ | Unpaid | QRY-04 owned multiPIC seed | canceled | reopen | available | 2026-10-13 11:46 | 2026-10-13 11:47 | [PW QRY-04 1791863189493-0] cleanup verified by AppAPI: canceled |
| 202610130000534 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-13 11:45 | 2026-10-13 11:45 | seed ST-REJECTED |
| 202610130000533 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-13 11:45 | 2026-10-13 11:45 | seed ST-REJECTED |
| 202610130000532 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-13 11:44 | 2026-10-13 11:44 | seed ST-REJECTED |
| 202610130000531 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-13 11:44 | 2026-10-13 11:44 | seed ST-REJECTED |
| 202610130000530 | WHQ | Unpaid | API seed returned | returned | pending_list | available | 2026-10-13 11:43 | 2026-10-13 11:43 | seed ST-RETURNED |
| 202610130000529 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-13 11:43 | 2026-10-13 11:43 | seed ST-REJECTED |
| 202610130000528 | WHQ | Unpaid | [PW QRY-22 1791862984333] approved by first assignee | pending_approval | pending_list | available | 2026-10-13 11:43 | 2026-10-13 11:43 | [PW QRY-22 1791862984333] first step approved |
| 202610130000527 | WHQ | Unpaid | QRY-21 before invite cleanup | rejected | any | available | 2026-10-13 11:42 | 2026-10-13 11:42 | [PW QRY-21 1791862955446] cleanup rejected |
| 202610130000526 | WHQ | Unpaid | API seed returned | returned | pending_list | available | 2026-10-13 11:41 | 2026-10-13 11:42 | seed ST-RETURNED |
| 202610130000525 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-13 11:41 | 2026-10-13 11:41 | seed ST-REJECTED |
| 202610130000524 | WHQ | Unpaid | [PW QRY-20 1791862876596] approved by first assignee | pending_approval | pending_list | available | 2026-10-13 11:41 | 2026-10-13 11:41 | [PW QRY-20 1791862876596] first step approved |
| 202610130000523 | WHQ | Paid | 承辦舊格式送出後產第二階段 | pending_approval | pending_list | available | 2026-10-13 11:36 | 2026-10-13 11:36 |  |
| 202610130000522 | WHQ | Paid | APV14 own stage2 chain | approved | approved_report | available | 2026-10-13 11:35 | 2026-10-13 11:35 | [PW APV14 1791862535561-1] ST-APPROVED; ST-APPROVED retained; no destructive cleanup; checksComplete=true; stub path; no statements |
| 202610130000521 | WHQ | Paid | APV12 own stage2 chain | rejected | any | available | 2026-10-13 11:34 | 2026-10-13 11:35 | [PW APV12 1791862492433-1] rejected; incomplete own seed rejected by current pending assignee; checksComplete=true; stub path; no statements |
| 202610130000517 | WHQ | Paid | APV11 own stage2 chain | approved | approved_report | available | 2026-10-13 11:34 | 2026-10-13 11:34 | [PW APV11 1791862427096-1] ST-APPROVED; ST-APPROVED retained; no destructive cleanup; checksComplete=true; stub path; no statements |
| 202610130000516 | WHQ | Paid | 詳情導頁-submitted detail | temporary | detail_nav | available | 2026-10-13 11:33 | 2026-10-13 11:52 | 導頁驗證完成 |
| 202610130000515 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-13 11:32 | 2026-10-13 13:24 |  |
| 202610120000511 | WHQ | Paid | CRY group10 fixture after Finance 1 approve | approved | approved_report | available | 2026-10-12 21:52 | 2026-10-13 12:20 | Finance 1 approved by 9904208; acctant should be 9904208 |
| 202610120000508 | WHQ | Paid | CRY-07 cleanup | rejected | any | available | 2026-10-12 21:47 | 2026-10-12 21:47 | CRY-07 stub seed rejected after assertions |
| 202610120000507 | WHQ | Paid | CRY-03 cleanup | rejected | any | available | 2026-10-12 21:46 | 2026-10-12 21:47 | CRY-03 stub seed rejected after assertions |
| 202610120000506 | WHQ | Paid | CRY-01 cleanup | rejected | any | available | 2026-10-12 21:45 | 2026-10-12 21:45 | CRY-01 stub seed rejected after assertions |
| 202610120000505 | WHQ | Paid | CRY-07 cleanup | rejected | any | available | 2026-10-12 21:29 | 2026-10-12 21:30 | CRY-07 stub seed rejected after assertions |
| 202610120000504 | WHQ | Paid | CRY-03 cleanup | rejected | any | available | 2026-10-12 21:28 | 2026-10-12 21:29 | CRY-03 stub seed rejected after assertions |
| 202610120000503 | WHQ | Paid | CRY-01 cleanup | rejected | any | available | 2026-10-12 21:27 | 2026-10-12 21:27 | CRY-01 stub seed rejected after assertions |
| 202610120000494 | WHQ | Paid | 入帳明細負向案例 | pending_approval | pending_list | available | 2026-10-12 21:23 | 2026-10-12 21:24 | CRY-33 DR 0000499 + SA 0000501 |
| 202610120000493 | WHQ | Unpaid | [PW QRY-29 1791811042962-0] submitted approved cases | canceled | reopen | available | 2026-10-12 21:17 | 2026-10-12 21:18 | [PW QRY-29 1791811042962-0] owned seed canceled |
| 202610120000492 | WHQ | Unpaid | [PW QRY-29 1791811042962-0] submitted approved cases | canceled | reopen | available | 2026-10-12 21:17 | 2026-10-12 21:18 | [PW QRY-29 1791811042962-0] owned seed canceled |
| 202610120000491 | WHQ | Unpaid | [PW QRY-29 1791811042962-0] submitted approved cases | canceled | reopen | available | 2026-10-12 21:17 | 2026-10-12 21:18 | [PW QRY-29 1791811042962-0] owned seed canceled |
| 202610120000490 | WHQ | Unpaid | [PW QRY-19 1791810995082-0] submitted approved cases | canceled | reopen | available | 2026-10-12 21:16 | 2026-10-12 21:17 | [PW QRY-19 1791810995082-0] owned seed canceled |
| 202610120000489 | WHQ | Unpaid | [PW QRY-19 1791810995082-0] submitted approved cases | canceled | reopen | available | 2026-10-12 21:16 | 2026-10-12 21:17 | [PW QRY-19 1791810995082-0] owned seed canceled |
| 202610120000488 | WHQ | Unpaid | [PW QRY-18 1791810974460-0] submitted approved cases | canceled | reopen | available | 2026-10-12 21:16 | 2026-10-12 21:16 | [PW QRY-18 1791810974460-0] owned seed canceled |
| 202610120000487 | WHQ | Unpaid | [PW QRY-16 1791810949940-0] submitted approved cases | canceled | reopen | available | 2026-10-12 21:15 | 2026-10-12 21:16 | [PW QRY-16 1791810949940-0] owned seed canceled |
| 202610120000486 | WHQ | Unpaid | [PW QRY-15 1791810924013-0] submitted approved cases | canceled | reopen | available | 2026-10-12 21:15 | 2026-10-12 21:15 | [PW QRY-15 1791810924013-0] owned seed canceled |
| 202610120000485 | WHQ | Unpaid | [PW QRY-10 1791810883276-0] submitted approved cases | canceled | reopen | available | 2026-10-12 21:14 | 2026-10-12 21:15 | [PW QRY-10 1791810883276-0] terminal owned seed retained |
| 202610120000484 | WHQ | Unpaid | [PW QRY-10 1791810883276-0] submitted approved cases | rejected | any | available | 2026-10-12 21:14 | 2026-10-12 21:15 | [PW QRY-10 1791810883276-0] terminal owned seed retained |
| 202610120000483 | WHQ | Unpaid | [PW QRY-10 1791810883276-0] submitted approved cases | canceled | reopen | available | 2026-10-12 21:14 | 2026-10-12 21:15 | [PW QRY-10 1791810883276-0] owned seed canceled |
| 202610120000482 | WHQ | Unpaid | 待簽核依條件查詢 | pending_approval | pending_list | available | 2026-10-12 21:14 | 2026-10-12 21:14 |  |
| 202610120000481 | WHQ | Unpaid | QRY-04 owned multiPIC seed | canceled | reopen | available | 2026-10-12 21:13 | 2026-10-12 21:14 | [PW QRY-04 1791810816307-0] cleanup verified by AppAPI: canceled |
| 202610120000480 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 21:12 | 2026-10-12 21:12 | seed ST-REJECTED |
| 202610120000479 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 21:11 | 2026-10-12 21:12 | seed ST-REJECTED |
| 202610120000478 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 21:11 | 2026-10-12 21:11 | seed ST-REJECTED |
| 202610120000477 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 21:11 | 2026-10-12 21:11 | seed ST-REJECTED |
| 202610120000476 | WHQ | Unpaid | API seed returned | returned | pending_list | available | 2026-10-12 21:10 | 2026-10-12 21:10 | seed ST-RETURNED |
| 202610120000475 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 21:10 | 2026-10-12 21:10 | seed ST-REJECTED |
| 202610120000474 | WHQ | Unpaid | [PW QRY-22 1791810586765] approved by first assignee | pending_approval | pending_list | available | 2026-10-12 21:09 | 2026-10-12 21:10 | [PW QRY-22 1791810586765] first step approved |
| 202610120000473 | WHQ | Unpaid | QRY-21 before invite cleanup | rejected | any | available | 2026-10-12 21:09 | 2026-10-12 21:09 | [PW QRY-21 1791810557102] cleanup rejected |
| 202610120000472 | WHQ | Unpaid | API seed returned | returned | pending_list | available | 2026-10-12 21:08 | 2026-10-12 21:08 | seed ST-RETURNED |
| 202610120000471 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 21:08 | 2026-10-12 21:08 | seed ST-REJECTED |
| 202610120000470 | WHQ | Unpaid | [PW QRY-20 1791810482635] approved by first assignee | pending_approval | pending_list | available | 2026-10-12 21:08 | 2026-10-12 21:08 | [PW QRY-20 1791810482635] first step approved |
| 202610120000469 | WHQ | Unpaid | 簽核意見長度校驗 | pending_approval | pending_list | available | 2026-10-12 21:05 | 2026-10-12 21:05 |  |
| 202610120000468 | WHQ | Paid | QRY-27 核准後開立頁 VA/QR | approved | approved_report | available | 2026-10-12 21:04 | 2026-10-12 21:04 |  |
| 202610120000467 | WHQ | Unpaid | 已申請取消後再開立編輯 | temporary | submit | available | 2026-10-12 21:03 | 2026-10-12 21:03 | canceled → 再開暫存 |
| 202610120000466 | WHQ | Unpaid | 詳情導頁-approved detail | pending_approval | detail_nav | available | 2026-10-12 21:02 | 2026-10-12 21:04 | 導頁驗證完成 |
| 202610120000465 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-10-12 21:01 | 2026-10-12 21:01 | Stage1 signed → 已簽核列表 |
| 202610120000464 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-10-12 21:01 | 2026-10-12 21:01 |  |
| 202610120000463 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-10-12 21:00 | 2026-10-12 21:00 |  |
| 202610120000462 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | approved | approved_report | available | 2026-10-12 21:00 | 2026-10-12 21:00 | TW VA after PIC approve; amount=70000 |
| 202610120000461 | WHQ | Paid | 同意後已申請不可取消與已簽核唯讀 | approved | approved_report | available | 2026-10-12 20:59 | 2026-10-12 20:59 |  |
| 202610120000460 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-12 20:59 | 2026-10-12 20:59 | returned → resubmit |
| 202610120000459 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-10-12 20:58 | 2026-10-12 20:58 | rejected → resubmit |
| 202610120000458 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-12 20:57 | 2026-10-12 20:57 |  |
| 202610120000457 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-12 20:57 | 2026-10-12 20:57 |  |
| 202610120000456 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-12 20:57 | 2026-10-12 20:57 |  |
| 202610120000455 | WHQ | Unpaid | 詳情導頁-submitted detail | temporary | detail_nav | available | 2026-10-12 20:55 | 2026-10-12 20:55 | 導頁驗證完成 |
| 202610120000454 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-12 20:55 | 2026-10-12 20:55 | 已取消；可供取消後再開劇本 |
| 202610120000453 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | abandoned | 2026-10-12 20:54 | 2026-10-12 20:56 | 簽核人 KIKI PF CHANG（9005100）步驟 Person In Charge<br>stale：claimed TTL exceeded (14400000ms) by 待簽核分攤 |
| 202610120000452 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-12 20:53 | 2026-10-12 20:53 |  |
| 202610120000447 | WHQ | Paid | 入帳明細負向案例 | pending_approval | pending_list | available | 2026-10-12 20:49 | 2026-10-12 20:50 | N2 cross-month SA; carryNo=0000450 |
| 202610120000446 | WHQ | Paid | QRY-27 核准後開立頁 VA/QR | approved | approved_report | available | 2026-10-12 20:44 | 2026-10-12 20:44 |  |
| 202610120000443 | WHQ | Paid | 進入會計一關產生入帳明細 | approved | approved_report | available | 2026-10-12 20:43 | 2026-10-12 20:44 | carryNo=0000444; lines=2 |
| 202610120000442 | WHQ | Paid | 入帳明細負向案例 | approved | approved_report | available | 2026-10-12 20:43 | 2026-10-12 20:43 | N3 AR01 closed by system without carry |
| 202610120000441 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-12 20:42 | 2026-10-12 20:42 | 已取消；可供取消後再開劇本 |
| 202610120000440 | WHQ | Paid | APV-15 stage2 generation cleanup | rejected | any | available | 2026-10-12 20:40 | 2026-10-12 20:40 | [PW APV-15 20261012123958657] DEBUG stub path; own save/submit seed rejected; no statements consumed |
| 202610120000439 | WHQ | IncorrectAmount | APV-13 stage2 generation cleanup | rejected | any | available | 2026-10-12 20:39 | 2026-10-12 20:39 | [PW APV-13 20261012123942188] DEBUG stub path; own save/submit seed rejected; no statements consumed |
| 202610120000438 | WHQ | Paid | save/submit seed stage1 pending | pending_approval | pending_list | stale | 2026-10-12 20:39 | 2026-10-12 20:39 | seed [PW SEED 202610121239] ST-S1-PENDING<br>Error: [2mexpect([22m[31mlocator[39m[2m).[22mtoBeVisible[2m()[22m failed<br><br>Locator:  locator('nz-table tbody tr').filter({ hasText: '202610120000438' }).first().locator('a.action-link').filter({ hasText: '取消' })<br>Expected: visible<br>Received: <element(s) not found><br>Timeout:  15000ms<br><br>Call log:<br>[2m  - Expect "toBeVisible" with timeout 15000ms[22m<br>[2m  - waiting for locator('nz-table tbody tr').filter({ hasText: '202610120000438' }).first().locator('a.action-link').filter({ hasText: '取消' })[22m<br><br>stale：已申請取消審核中單: DB status rejected != pending_approval |
| 202610120000437 | WHQ | Paid | QRY-27 核准後開立頁 VA/QR | approved | approved_report | available | 2026-10-12 20:39 | 2026-10-12 20:39 | 半套已簽核完成 |
| 202610120000436 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-12 20:29 | 2026-10-12 20:29 |  |
| 202610120000435 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-12 20:29 | 2026-10-12 20:29 |  |
| 202610120000434 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-12 20:28 | 2026-10-12 20:28 |  |
| 202610120000433 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | available | 2026-10-12 20:28 | 2026-10-12 20:28 | 簽核人 KIKI PF CHANG（9005100）步驟 Person In Charge |
| 202610120000432 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-12 20:28 | 2026-10-12 20:28 |  |
| 202610120000431 | WHQ | Unpaid | 已申請暫存單編輯再暫存 | temporary | cancel | available | 2026-10-12 20:27 | 2026-10-12 20:27 | 編輯再暫存完成 |
| 202610120000430 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-12 20:26 | 2026-10-12 20:26 | 已取消；可供取消後再開劇本 |
| 202610120000429 | WHQ | Paid | APV14 own stage2 chain | approved | approved_report | available | 2026-10-12 19:48 | 2026-10-12 19:48 | [PW APV14 1791805683776-0] ST-APPROVED; ST-APPROVED retained; no destructive cleanup; checksComplete=true; stub path; no statements<br>Error: [2mexpect([22m[31mlocator[39m[2m).[22mtoBeVisible[2m()[22m failed<br><br>Locator:  locator('nz-table tbody tr').filter({ hasText: '202610120000429' }).first()<br>Expected: visible<br>Received: <element(s) not found><br>Timeout:  30000ms<br><br>Call log:<br>[2m  - Expect "toBeVisible" with timeout 30000ms[22m<br>[2m  - waiting for locator('nz-table tbody tr').filter({ hasText: '202610120000429' }).first()[22m<br> |
| 202610120000428 | WHQ | Paid | APV14 own stage2 chain | approved | approved_report | available | 2026-10-12 19:47 | 2026-10-12 19:47 | [PW APV14 1791805637470-0] ST-APPROVED; ST-APPROVED retained; no destructive cleanup; checksComplete=false; stub path; no statements |
| 202610120000427 | WHQ | Paid | APV14 own stage2 chain | approved | approved_report | available | 2026-10-12 19:46 | 2026-10-12 19:46 | [PW APV14 1791805576482-0] ST-APPROVED; ST-APPROVED retained; no destructive cleanup; checksComplete=false; stub path; no statements |
| 202610120000424 | WHQ | Paid | APV11 own stage2 chain | approved | approved_report | available | 2026-10-12 19:45 | 2026-10-12 19:46 | [PW APV11 1791805514971-0] ST-APPROVED; ST-APPROVED retained; no destructive cleanup; checksComplete=true; stub path; no statements |
| 202610120000423 | WHQ | Paid | APV14 own stage2 chain | approved | approved_report | available | 2026-10-12 19:44 | 2026-10-12 19:44 | [PW APV14 1791805467467-1] ST-APPROVED; ST-APPROVED retained; no destructive cleanup; checksComplete=false; stub path; no statements |
| 202610120000422 | WHQ | Paid | APV12 own stage2 chain | rejected | any | available | 2026-10-12 19:43 | 2026-10-12 19:44 | [PW APV12 1791805424836-1] rejected; incomplete own seed rejected by current pending assignee; checksComplete=true; stub path; no statements |
| 202610120000421 | WHQ | Paid | APV14 own stage2 chain | approved | approved_report | available | 2026-10-12 19:40 | 2026-10-12 19:41 | [PW APV14 1791805250232-2] ST-APPROVED; ST-APPROVED retained; no destructive cleanup; checksComplete=false; stub path; no statements |
| 202610120000420 | WHQ | Paid | APV11 own stage2 chain | rejected | any | available | 2026-10-12 19:39 | 2026-10-12 19:40 | [PW APV11 1791805166542-0] rejected; incomplete own seed rejected by current pending assignee; checksComplete=false; stub path; no statements |
| 202610120000419 | WCD | Unpaid | APV-03 non TW manager stage1 complete | pending_approval | pending_list | available | 2026-10-12 19:34 | 2026-10-12 19:34 | [PW APV-03 20261012113439] ST-S1-DONE-UNPAID no pending stage1 assignee<br>Error: [2mexpect([22m[31mlocator[39m[2m).[22mtoBeVisible[2m()[22m failed<br><br>Locator:  locator('nz-table tbody tr').filter({ hasText: '202610120000419' }).first()<br>Expected: visible<br>Received: <element(s) not found><br>Timeout:  30000ms<br><br>Call log:<br>[2m  - Expect "toBeVisible" with timeout 30000ms[22m<br>[2m  - waiting for locator('nz-table tbody tr').filter({ hasText: '202610120000419' }).first()[22m<br> |
| 202610120000418 | WHQ | Unpaid | APV-02 loss compensation manager approval | pending_approval | pending_list | available | 2026-10-12 19:34 | 2026-10-12 19:34 | [PW APV-02 202610121134] handler and manager signed |
| 202610120000417 | WCD | Unpaid | ISS-71 non-TW submit without department manager | temporary | submit | stale | 2026-10-12 19:32 | 2026-10-12 19:32 | [PW ISS-71 MV568EL6] negative submit precondition<br>stale：ISS-71 non-TW submit without department manager: submit is expected to fail, do not reuse as a fixture |
| 202610120000416 | WHQ | Paid | ISS-72 Paid submit with unresolved finance 1 | temporary | submit | stale | 2026-10-12 19:31 | 2026-10-12 19:31 | [PW ISS-72 MV568EL6] negative submit precondition<br>stale：ISS-72 Paid submit with unresolved finance 1: submit is expected to fail, do not reuse as a fixture |
| 202610120000415 | WHQ | Unpaid | ISS-70 submit without person in charge | temporary | submit | stale | 2026-10-12 19:31 | 2026-10-12 19:31 | [PW ISS-70 MV568EL6] negative submit precondition<br>stale：ISS-70 submit without person in charge: submit is expected to fail, do not reuse as a fixture |
| 202610120000414 | WHQ | Unpaid | ISS-70 submit without person in charge | temporary | submit | stale | 2026-10-12 19:29 | 2026-10-12 19:29 | [PW ISS-70 MV565F5N] negative submit precondition<br>stale：ISS-70 submit without person in charge: submit is expected to fail, do not reuse as a fixture |
| 202610120000414 | WHQ | Unpaid | ISS-70 first attempt (AR02 item without PIC) | pending_approval | pending_list | stale | 2026-10-12 19:29 | 2026-10-12 19:30 | [PW ISS-70 MV565F5N] AR02 is a project loss type so TW adds the department step; submit succeeded with step1 Department K24020132 (DB verified)<br>stale：payment item AGENT-TEST ISS70 MV565F5N has no person in charge and is soft-deleted after the run; do not reuse |
| 202610120000411 | WHQ | Paid | CRY-42 invite after fixture | pending_approval | pending_list | available | 2026-10-12 18:32 | 2026-10-12 18:32 | Finance 1 pending after invite-after; statement CRY-005 |
| 202610120000408 | WHQ | Paid | CRY group10 fixture after Finance 1 approve | approved | approved_report | available | 2026-10-12 18:30 | 2026-10-12 21:51 | Finance 1 approved by 9904208; acctant should be 9904208 |
| 202610120000397 | WHQ | Paid | 進入會計一關產生入帳明細 | approved | approved_report | available | 2026-10-12 18:15 | 2026-10-12 18:33 | carryNo=0000406; lines=2<br>Error: [2mexpect([22m[31mreceived[39m[2m).[22mtoBeTruthy[2m()[22m<br><br>Received: [31mfalse[39m<br><br>Call Log:<br>- Timeout 45000ms exceeded while waiting on the predicate<br>入賬半套完成 |
| 202610120000394 | WHQ | Paid | CRY-07 cleanup | rejected | any | available | 2026-10-12 18:10 | 2026-10-12 18:11 | CRY-07 stub seed rejected after assertions |
| 202610120000393 | WHQ | Paid | CRY-03 cleanup | rejected | any | available | 2026-10-12 18:10 | 2026-10-12 18:10 | CRY-03 stub seed rejected after assertions |
| 202610120000390 | WHQ | Paid | CRY group10 fixture after Finance 1 approve | approved | approved_report | consumed | 2026-10-12 18:06 | 2026-10-12 20:22 | CRY-66/67/83 reverse chain mv580iy1: carry 0000395 Reversed, reverse_doc_no AGTRV0000395 |
| 202610120000385 | WHQ | Paid | CRY-01 cleanup | rejected | any | available | 2026-10-12 17:51 | 2026-10-12 17:51 | CRY-01 stub seed rejected after assertions |
| 202610120000384 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 17:44 | 2026-10-12 17:45 | seed ST-REJECTED |
| 202610120000383 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 17:43 | 2026-10-12 17:43 | seed ST-REJECTED |
| 202610120000382 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 17:42 | 2026-10-12 17:42 | seed ST-REJECTED |
| 202610120000381 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 17:42 | 2026-10-12 17:42 | seed ST-REJECTED |
| 202610120000380 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 17:41 | 2026-10-12 17:41 | seed ST-REJECTED |
| 202610120000379 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 17:41 | 2026-10-12 17:41 | seed ST-REJECTED |
| 202610120000378 | WHQ | Unpaid | API seed returned | returned | pending_list | available | 2026-10-12 17:40 | 2026-10-12 17:40 | seed ST-RETURNED |
| 202610120000377 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 17:40 | 2026-10-12 17:40 | seed ST-REJECTED |
| 202610120000376 | WHQ | Unpaid | [PW QRY-22 1791797989313] approved by first assignee | pending_approval | pending_list | available | 2026-10-12 17:39 | 2026-10-12 17:40 | [PW QRY-22 1791797989313] first step approved |
| 202610120000375 | WHQ | Unpaid | QRY-21 before invite cleanup | rejected | any | available | 2026-10-12 17:39 | 2026-10-12 17:39 | [PW QRY-21 1791797955236] cleanup rejected |
| 202610120000374 | WHQ | Unpaid | API seed returned | returned | pending_list | available | 2026-10-12 17:38 | 2026-10-12 17:38 | seed ST-RETURNED |
| 202610120000373 | WHQ | Unpaid | API seed rejected | rejected | any | available | 2026-10-12 17:38 | 2026-10-12 17:38 | seed ST-REJECTED |
| 202610120000372 | WHQ | Unpaid | [PW QRY-20 1791797867411] approved by first assignee | pending_approval | pending_list | available | 2026-10-12 17:37 | 2026-10-12 17:38 | [PW QRY-20 1791797867411] first step approved |
| 202610120000371 | WHQ | Unpaid | [PW QRY-20 1791797815411] approved by first assignee | pending_approval | pending_list | available | 2026-10-12 17:37 | 2026-10-12 17:37 | [PW QRY-20 1791797815411] first step approved |
| 202610120000370 | WHQ | Unpaid | [PW QRY-29 1791797601043-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:33 | 2026-10-12 17:34 | [PW QRY-29 1791797601043-0] owned seed canceled |
| 202610120000369 | WHQ | Unpaid | [PW QRY-29 1791797601043-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:33 | 2026-10-12 17:34 | [PW QRY-29 1791797601043-0] owned seed canceled |
| 202610120000368 | WHQ | Unpaid | [PW QRY-29 1791797601043-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:33 | 2026-10-12 17:34 | [PW QRY-29 1791797601043-0] owned seed canceled |
| 202610120000367 | WHQ | Unpaid | [PW QRY-29 1791796939791-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:22 | 2026-10-12 17:23 | [PW QRY-29 1791796939791-0] owned seed canceled |
| 202610120000366 | WHQ | Unpaid | [PW QRY-29 1791796939791-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:22 | 2026-10-12 17:22 | [PW QRY-29 1791796939791-0] owned seed canceled |
| 202610120000365 | WHQ | Unpaid | [PW QRY-29 1791796939791-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:22 | 2026-10-12 17:22 | [PW QRY-29 1791796939791-0] owned seed canceled |
| 202610120000364 | WHQ | Unpaid | [PW QRY-29 1791796847579-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:20 | 2026-10-12 17:21 | [PW QRY-29 1791796847579-0] owned seed canceled |
| 202610120000363 | WHQ | Unpaid | [PW QRY-29 1791796847579-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:20 | 2026-10-12 17:21 | [PW QRY-29 1791796847579-0] owned seed canceled |
| 202610120000362 | WHQ | Unpaid | [PW QRY-29 1791796847579-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:20 | 2026-10-12 17:21 | [PW QRY-29 1791796847579-0] owned seed canceled |
| 202610120000361 | WHQ | Unpaid | [PW QRY-19 1791796791048-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:20 | 2026-10-12 17:20 | [PW QRY-19 1791796791048-0] owned seed canceled |
| 202610120000360 | WHQ | Unpaid | [PW QRY-19 1791796791048-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:19 | 2026-10-12 17:20 | [PW QRY-19 1791796791048-0] owned seed canceled |
| 202610120000359 | WHQ | Unpaid | [PW QRY-19 1791796714244-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:18 | 2026-10-12 17:19 | [PW QRY-19 1791796714244-0] owned seed canceled |
| 202610120000358 | WHQ | Unpaid | [PW QRY-19 1791796714244-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:18 | 2026-10-12 17:19 | [PW QRY-19 1791796714244-0] owned seed canceled |
| 202610120000357 | WHQ | Unpaid | [PW QRY-19 1791796614041-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:17 | 2026-10-12 17:17 | [PW QRY-19 1791796614041-0] owned seed canceled |
| 202610120000356 | WHQ | Unpaid | [PW QRY-19 1791796614041-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:16 | 2026-10-12 17:17 | [PW QRY-19 1791796614041-0] owned seed canceled |
| 202610120000355 | WHQ | Unpaid | [PW QRY-19 1791796517728-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:15 | 2026-10-12 17:15 | [PW QRY-19 1791796517728-0] owned seed canceled |
| 202610120000354 | WHQ | Unpaid | [PW QRY-19 1791796517728-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:15 | 2026-10-12 17:15 | [PW QRY-19 1791796517728-0] owned seed canceled |
| 202610120000353 | WHQ | Unpaid | [PW QRY-18 1791796479855-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:14 | 2026-10-12 17:14 | [PW QRY-18 1791796479855-0] owned seed canceled |
| 202610120000352 | WHQ | Unpaid | [PW QRY-16 1791796437295-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:14 | 2026-10-12 17:14 | [PW QRY-16 1791796437295-0] owned seed canceled |
| 202610120000351 | WHQ | Unpaid | [PW QRY-15 1791796392772-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:13 | 2026-10-12 17:13 | [PW QRY-15 1791796392772-0] owned seed canceled |
| 202610120000350 | WHQ | Unpaid | [PW QRY-15 1791796317991-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:12 | 2026-10-12 17:12 | [PW QRY-15 1791796317991-0] owned seed canceled |
| 202610120000349 | WHQ | Unpaid | [PW QRY-10 1791796251953-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:11 | 2026-10-12 17:11 | [PW QRY-10 1791796251953-0] terminal owned seed retained |
| 202610120000348 | WHQ | Unpaid | [PW QRY-10 1791796251953-0] submitted approved cases | rejected | any | available | 2026-10-12 17:11 | 2026-10-12 17:11 | [PW QRY-10 1791796251953-0] terminal owned seed retained |
| 202610120000347 | WHQ | Unpaid | [PW QRY-10 1791796251953-0] submitted approved cases | canceled | reopen | available | 2026-10-12 17:11 | 2026-10-12 17:11 | [PW QRY-10 1791796251953-0] owned seed canceled |
| 202610120000346 | WHQ | Unpaid | QRY-04 owned multiPIC seed | canceled | reopen | available | 2026-10-12 14:14 | 2026-10-12 14:14 | [PW QRY-04 1791785651088-1] cleanup verified by AppAPI: canceled |
| 202610120000345 | WHQ | Paid | APV14 own stage2 chain | approved | approved_report | available | 2026-10-12 14:12 | 2026-10-12 17:45 | [PW APV14 1791785513622-0] ST-APPROVED; ST-APPROVED retained; no destructive cleanup; checksComplete=false; stub path; no statements |
| 202610120000344 | WHQ | Paid | APV14 own stage2 chain | approved | approved_report | available | 2026-10-12 14:10 | 2026-10-12 14:11 | [PW APV14 1791785445674-0] ST-APPROVED; ST-APPROVED retained; no destructive cleanup; checksComplete=false; stub path; no statements |
| 202610120000343 | WHQ | Paid | APV14 own stage2 chain | approved | approved_report | available | 2026-10-12 14:09 | 2026-10-12 14:09 | [PW APV14 1791785337088-0] ST-APPROVED; ST-APPROVED retained; no destructive cleanup; checksComplete=false; stub path; no statements |
| 202610120000342 | WHQ | Paid | APV12 own stage2 chain | rejected | any | available | 2026-10-12 14:08 | 2026-10-12 14:08 | [PW APV12 1791785318461-0] rejected; no pending flow; saved draft or terminal own seed only; checksComplete=false; stub path; no statements |
| 202610120000341 | WHQ | Unpaid | APV-33 own UI virtual account properties | pending_approval | pending_list | available | 2026-10-12 14:07 | 2026-10-12 14:07 | [PW APV-33 20261012060702113] Stage1DoneUnpaid; ST-S1-DONE-UNPAID; retained; checksComplete=true; no statements consumed |
| 202610120000340 | WHQ | Unpaid | APV-33 own UI virtual account properties | rejected | any | available | 2026-10-12 14:05 | 2026-10-12 14:06 | [PW APV-33 20261012060512765] own pending seed rejected by actual assignee; no statements consumed |
| 202610120000339 | WHQ | Unpaid | APV-38 own UI virtual account properties | pending_approval | pending_list | available | 2026-10-12 14:03 | 2026-10-12 14:04 | [PW APV-38 20261012060327287] Stage1DoneUnpaid; ST-S1-DONE-UNPAID; retained; checksComplete=true; no statements consumed |
| 202610120000338 | WHQ | Unpaid | APV-37 own UI virtual account properties | pending_approval | pending_list | available | 2026-10-12 14:03 | 2026-10-12 14:03 | [PW APV-37 20261012060247082] Stage1DoneUnpaid; ST-S1-DONE-UNPAID; retained; checksComplete=true; no statements consumed |
| 202610120000337 | WHQ | IncorrectAmount | APV-33 own UI virtual account properties | pending_approval | pending_list | stale | 2026-10-12 14:01 | 2026-10-12 17:45 | [PW APV-33 20261012060128179] CLEANUP_FAILED; last observed status only; own RNO needs parent/manual review; no statements consumed \| 2026-10-12 verified via local API: pending_approval step2 Department K24020132, check_status=IncorrectAmount; kept as pending fixture, not consumable<br>stale：check_status changed Unpaid->IncorrectAmount by ARPaymentCheckStatusSyncJob on shared DEV DB |
| 202610120000336 | WHQ | Unpaid | APV-32 own UI virtual account properties | pending_approval | pending_list | available | 2026-10-12 14:00 | 2026-10-12 14:00 | [PW APV-32 20261012055952289] Stage1DoneUnpaid; ST-S1-DONE-UNPAID; retained; checksComplete=true; no statements consumed |
| 202610120000335 | WHQ | Paid | APV-15 stage2 generation cleanup | rejected | any | available | 2026-10-12 13:36 | 2026-10-12 13:36 | [PW APV-15 20261012053610294] DEBUG stub path; own save/submit seed rejected; no statements consumed |
| 202610120000334 | WHQ | IncorrectAmount | APV-13 stage2 generation cleanup | rejected | any | available | 2026-10-12 13:36 | 2026-10-12 13:36 | [PW APV-13 20261012053554697] DEBUG stub path; own save/submit seed rejected; no statements consumed |
| 202610120000333 | WHQ | Unpaid | APV-22 invitation history cleanup | rejected | any | available | 2026-10-12 13:23 | 2026-10-12 13:23 | [PW SEED 20261012052303] cleaned after invitation |
| 202610120000332 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-12 13:20 | 2026-10-12 20:35 |  |
| 202610120000331 | WHQ | Unpaid | APV-22 invitation history cleanup | rejected | any | available | 2026-10-12 13:20 | 2026-10-12 13:20 | [PW SEED 20261012052009] cleaned before invitation |
| 202610120000330 | WHQ | Paid | APV-21 after invite cleanup | rejected | any | available | 2026-10-12 13:18 | 2026-10-12 13:18 | [PW SEED 202610120518] cleaned after after invite test |
| 202610120000329 | WHQ | Unpaid | save/submit seed stage1 pending | pending_approval | pending_list | stale | 2026-10-12 13:16 | 2026-10-12 13:16 | seed [PW SEED 202610120516] ST-S1-PENDING<br>stale：已申請取消審核中單: DB status approved != pending_approval |
| 202610120000328 | WHQ | Unpaid | APV-20 before invite cleanup | rejected | any | available | 2026-10-12 12:02 | 2026-10-12 12:03 | [PW SEED 202610120402] cleaned after before invite test |
| 202610120000327 | WHQ | Unpaid | APV-20 before invite cleanup | rejected | any | available | 2026-10-12 12:01 | 2026-10-12 12:02 | [PW SEED 202610120401] cleaned after before invite test |
| 202610120000326 | WHQ | Unpaid | APV-20 before invite cleanup | rejected | any | available | 2026-10-12 12:00 | 2026-10-12 12:00 | [PW SEED 202610120400] cleaned after before invite test |
| 202610120000325 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-12 11:58 | 2026-10-12 21:23 |  |
| 202610120000324 | WHQ | Unpaid | APV-20 orphan invite cleanup | rejected | any | available | 2026-10-12 11:53 | 2026-10-12 12:02 | [PW SEED 202610120402] cleaned orphan InviteBefore flow |
| 202610120000323 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-12 11:50 | 2026-10-12 11:50 |  |
| 202610120000322 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-12 11:50 | 2026-10-12 11:50 |  |
| 202610120000321 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-12 11:49 | 2026-10-12 11:49 |  |
| 202610120000320 | WHQ | Paid | 承辦舊格式送出後產第二階段 | pending_approval | pending_list | available | 2026-10-12 11:49 | 2026-10-12 11:49 |  |
| 202610120000319 | WHQ | Unpaid | APV-01 TW Unpaid stage1 idle | pending_approval | pending_list | available | 2026-10-12 11:48 | 2026-10-12 11:49 | ST-S1-DONE-UNPAID [PW APV-01 202610120348] |
| 202610120000318 | WHQ | Unpaid | save/submit seed stage1 pending | pending_approval | pending_list | available | 2026-10-12 11:48 | 2026-10-12 11:48 | seed [PW SEED 202610120347] ST-S1-PENDING |
| 202610120000317 | WHQ | Unpaid | APV-02 manager fixture unavailable cleanup | rejected | any | available | 2026-10-12 11:47 | 2026-10-12 11:47 | DATA_NOT_AVAILABLE: orgchart head exists but approval EmpOrg.manager_id did not produce manager flow |
| 202610120000316 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-12 11:47 | 2026-10-12 11:47 | returned → resubmit |
| 202610120000315 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-10-12 11:46 | 2026-10-12 11:46 | rejected → resubmit |
| 202610120000314 | WHQ | Unpaid | APV-23 invalid invite cleanup | rejected | any | available | 2026-10-12 11:45 | 2026-10-12 11:45 | [PW SEED 202610120345] cleaned after invalid invite test |
| 202610120000313 | WHQ | Unpaid | APV-23 invalid invite cleanup | rejected | any | available | 2026-10-12 11:43 | 2026-10-12 11:43 | [PW SEED 202610120343] cleaned after invalid invite test |
| 202610120000312 | WHQ | Unpaid | APV-02 manager fixture unavailable cleanup | rejected | any | available | 2026-10-12 11:37 | 2026-10-12 11:37 | DATA_NOT_AVAILABLE: orgchart head exists but approval EmpOrg.manager_id did not produce manager flow |
| 202610120000311 | WHQ | IncorrectAmount | save/submit seed stage1 pending | pending_approval | pending_list | stale | 2026-10-12 11:34 | 2026-10-12 17:45 | seed [PW SEED 202610120334] ST-S1-PENDING \| 2026-10-12 verified via local API: pending_approval step1 PIC 8904068, check_status=IncorrectAmount; kept as pending fixture, not consumable<br>stale：check_status changed Unpaid->IncorrectAmount by ARPaymentCheckStatusSyncJob on shared DEV DB |
| 202610120000310 | WHQ | IncorrectAmount | save/submit seed stage1 pending | pending_approval | pending_list | stale | 2026-10-12 11:31 | 2026-10-12 17:45 | seed [PW SEED 202610120331] ST-S1-PENDING \| 2026-10-12 verified via local API: pending_approval step1 PIC 8904068, check_status=IncorrectAmount; kept as pending fixture, not consumable<br>stale：check_status changed Unpaid->IncorrectAmount by ARPaymentCheckStatusSyncJob on shared DEV DB |
| 202610120000309 | WHQ | Unpaid | save/submit seed stage1 pending | pending_approval | pending_list | available | 2026-10-12 11:30 | 2026-10-12 11:30 | seed [PW SEED 202610120330] ST-S1-PENDING |
| 202610120000308 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-12 11:28 | 2026-10-12 11:28 |  |
| 202610120000307 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-12 11:28 | 2026-10-12 11:28 |  |
| 202610120000306 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-12 11:28 | 2026-10-12 11:28 |  |
| 202610120000305 | WHQ | Paid | 承辦舊格式送出後產第二階段 | pending_approval | pending_list | available | 2026-10-12 11:27 | 2026-10-12 11:27 |  |
| 202610120000304 | WHQ | Unpaid | APV-01 TW Unpaid stage1 idle | pending_approval | pending_list | available | 2026-10-12 11:27 | 2026-10-12 11:27 | ST-S1-DONE-UNPAID [PW APV-01 202610120327] |
| 202610120000303 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-12 11:26 | 2026-10-12 11:27 | returned → resubmit |
| 202610120000302 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-10-12 11:25 | 2026-10-12 11:26 | rejected → resubmit |
| 202610120000301 | WHQ | Unpaid | APV-01 TW Unpaid stage1 idle | pending_approval | pending_list | available | 2026-10-12 11:25 | 2026-10-12 11:25 | ST-S1-DONE-UNPAID [PW APV-01 202610120325] |
| 202610120000300 | WHQ | Unpaid | APV-01 TW Unpaid stage1 idle | pending_approval | pending_list | available | 2026-10-12 11:24 | 2026-10-12 11:24 | ST-S1-DONE-UNPAID [PW APV-01 202610120324] |
| 202610120000299 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-12 11:22 | 2026-10-12 11:22 |  |
| 202610120000298 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-12 11:22 | 2026-10-12 11:22 |  |
| 202610120000297 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-12 11:21 | 2026-10-12 11:21 |  |
| 202610120000296 | WHQ | Paid | 承辦舊格式送出後產第二階段 | pending_approval | pending_list | available | 2026-10-12 11:21 | 2026-10-12 11:21 |  |
| 202610120000295 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-12 11:20 | 2026-10-12 11:20 | returned → resubmit |
| 202610120000294 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-10-12 11:19 | 2026-10-12 11:20 | rejected → resubmit |
| 202610120000292 | WHQ | Paid | Paid選對帳單送出後取消 | canceled | reopen | available | 2026-10-12 11:16 | 2026-10-12 11:16 | canceled after Paid bind; consumed 1 QR statement AGENT-TEST-QR-20261012-ISS59-001-ICBC |
| 202610120000291 | WHQ | Unpaid | 開立繳款單並送出簽核 | pending_approval | pending_list | available | 2026-10-12 11:10 | 2026-10-12 11:10 | 待簽核人 KIKI PF CHANG（9005100）步驟 Person In Charge |
| 202610120000290 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-12 11:09 | 2026-10-12 11:09 |  |
| 202610120000289 | WHQ | Unpaid | ISS-83 draft attachment upload | temporary | submit | available | 2026-10-12 11:08 | 2026-10-12 11:08 | [PW ISS-83 202610120308] attachment association |
| 202610120000288 | WHQ | Unpaid | save/submit seed stage1 pending | pending_approval | pending_list | available | 2026-10-12 11:08 | 2026-10-12 11:08 | seed [PW SEED 202610120307] ST-S1-PENDING |
| 202610120000287 | WHQ | Unpaid | save/submit seed stage1 pending | pending_approval | pending_list | available | 2026-10-12 11:07 | 2026-10-12 11:07 | seed [PW SEED 202610120307] ST-S1-PENDING |
| 202610120000286 | WHQ | Unpaid | ISS-83 draft attachment upload | temporary | submit | available | 2026-10-12 11:05 | 2026-10-12 11:05 | [PW ISS-83 202610120305] attachment association |
| 202610120000285 | WHQ | Unpaid | save/submit seed stage1 pending | pending_approval | pending_list | available | 2026-10-12 11:05 | 2026-10-12 11:05 | seed [PW SEED 202610120304] ST-S1-PENDING |
| 202610120000284 | WHQ | Unpaid | save/submit seed stage1 pending | pending_approval | pending_list | available | 2026-10-12 11:04 | 2026-10-12 11:04 | seed [PW SEED 202610120304] ST-S1-PENDING |
| 202610120000283 | WHQ | Unpaid | save/submit seed stage1 pending | pending_approval | pending_list | available | 2026-10-12 11:03 | 2026-10-12 11:03 | seed [PW SEED 202610120303] ST-S1-PENDING |
| 202610120000282 | WHQ | Unpaid | 簽核意見長度校驗 | pending_approval | pending_list | available | 2026-10-12 10:28 | 2026-10-12 10:28 |  |
| 202610120000281 | WHQ | Unpaid | 簽核意見長度校驗 | pending_approval | pending_list | available | 2026-10-12 10:15 | 2026-10-12 10:15 |  |
| 202610120000279 | WHQ | Unpaid | 簽核意見長度校驗 | pending_approval | pending_list | available | 2026-10-12 09:42 | 2026-10-12 09:42 |  |
| 202610120000277 | WHQ | Unpaid | 簽核意見長度校驗 | pending_approval | pending_list | available | 2026-10-12 09:13 | 2026-10-12 09:13 |  |
| 202610080000275 | WHQ | Paid | 同意後已申請不可取消與已簽核唯讀 | approved | approved_report | available | 2026-10-08 17:42 | 2026-10-08 17:42 |  |
| 202610080000274 | WHQ | Paid | save/submit seed stage1 pending | pending_approval | pending_list | available | 2026-10-08 17:42 | 2026-10-08 17:42 | seed [PW SEED 202610080941] ST-S1-PENDING |
| 202610080000273 | WHQ | Paid | save/submit seed stage1 pending | pending_approval | pending_list | available | 2026-10-08 17:41 | 2026-10-08 17:41 | seed [PW SEED 202610080941] ST-S1-PENDING |
| 202610080000272 | WHQ | Unpaid | QRY-13 Unpaid 第一階段簽完仍可取消 | canceled | reopen | available | 2026-10-08 17:40 | 2026-10-08 17:40 | Unpaid 第一階段簽完中間態可取消 |
| 202610080000271 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-08 15:09 | 2026-10-08 15:09 | returned → resubmit |
| PW202610080706 | WHQ | Unpaid | API seed returned | returned | pending_list | available | 2026-10-08 15:06 | 2026-10-08 15:06 | seed ST-RETURNED |
| PW202610080703 | WHQ | Unpaid | API seed returned | returned | pending_list | available | 2026-10-08 15:03 | 2026-10-08 15:04 | seed ST-RETURNED |
| PW202610080702 | WHQ | Paid | 同意後已申請不可取消與已簽核唯讀 | approved | approved_report | available | 2026-10-08 15:02 | 2026-10-08 15:02 |  |
| PW202610080701 | WHQ | Unpaid | API seed stage1 pending | pending_approval | pending_list | available | 2026-10-08 15:01 | 2026-10-08 15:01 | seed [PW SEED 202610080701] ST-S1-PENDING |
| PW202610080700 | WHQ | Unpaid | API seed stage1 pending | pending_approval | pending_list | available | 2026-10-08 15:00 | 2026-10-08 15:00 | seed [PW SEED 202610080700] ST-S1-PENDING |
| PW202610080659 | WHQ | Unpaid | API seed stage1 pending | pending_approval | pending_list | available | 2026-10-08 14:59 | 2026-10-08 14:59 | seed [PW SEED 202610080659] ST-S1-PENDING |
| PW202610080658 | WHQ | Unpaid | API seed stage1 pending | pending_approval | pending_list | available | 2026-10-08 14:58 | 2026-10-08 14:58 | seed [PW SEED 202610080658] ST-S1-PENDING |
| PW202610080657 | WHQ | Unpaid | QRY-13 Unpaid 第一階段簽完仍可取消 | canceled | reopen | available | 2026-10-08 14:57 | 2026-10-08 14:57 | Unpaid 第一階段簽完中間態可取消 |
| PW202610080655 | WHQ | Unpaid | API seed stage1 pending | pending_approval | pending_list | available | 2026-10-08 14:55 | 2026-10-08 14:55 | seed [PW SEED 202610080655] ST-S1-PENDING |
| 202610080000270 | WHQ | Unpaid | 待簽核依條件查詢 | pending_approval | pending_list | available | 2026-10-08 14:51 | 2026-10-08 14:51 |  |
| 202610080000269 | WHQ | Unpaid | 簽核意見長度校驗 | pending_approval | pending_list | available | 2026-10-08 14:47 | 2026-10-08 14:47 |  |
| 202610080000268 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-08 14:45 | 2026-10-08 14:45 |  |
| 202610080000267 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-08 14:45 | 2026-10-08 14:45 |  |
| 202610080000266 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-08 14:44 | 2026-10-08 14:44 |  |
| 202610080000265 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | available | 2026-10-08 14:44 | 2026-10-08 14:44 | 簽核人 KIKI PF CHANG（9005100）步驟 Person In Charge |
| 202610080000264 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-08 14:43 | 2026-10-08 14:43 |  |
| 202610080000263 | WHQ | Unpaid | 已申請暫存單編輯再暫存 | temporary | cancel | available | 2026-10-08 14:43 | 2026-10-08 14:43 | 編輯再暫存完成 |
| 202610080000262 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-08 14:42 | 2026-10-08 14:42 | 已取消；可供取消後再開劇本 |
| 202610080000261 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-08 14:10 | 2026-10-08 14:43 |  |
| 202610080000260 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-08 14:09 | 2026-10-08 14:10 |  |
| 202610080000259 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-08 14:09 | 2026-10-08 14:09 |  |
| 202610080000258 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | available | 2026-10-08 14:08 | 2026-10-08 14:09 | 簽核人 KIKI PF CHANG（9005100）步驟 Person In Charge |
| 202610080000257 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-08 14:08 | 2026-10-08 14:08 |  |
| 202610080000256 | WHQ | Unpaid | 已申請暫存單編輯再暫存 | temporary | cancel | available | 2026-10-08 14:08 | 2026-10-08 14:08 | 編輯再暫存完成 |
| 202610080000255 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-08 14:07 | 2026-10-08 14:07 | 已取消；可供取消後再開劇本 |
| 202610080000254 | WHQ | Paid | QRY-27 核准後開立頁 VA/QR | approved | approved_report | available | 2026-10-08 13:50 | 2026-10-08 13:51 |  |
| 202610080000253 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-08 13:45 | 2026-10-08 14:07 |  |
| 202610080000252 | WHQ | Unpaid | 簽核意見長度校驗 | pending_approval | pending_list | available | 2026-10-08 13:42 | 2026-10-08 13:42 |  |
| 202610080000251 | WHQ | Unpaid | 待簽核依條件查詢 | pending_approval | pending_list | available | 2026-10-08 13:41 | 2026-10-08 13:41 |  |
| 202610080000250 | WHQ | Unpaid | 簽核意見長度校驗 | pending_approval | pending_list | available | 2026-10-08 13:40 | 2026-10-08 13:40 |  |
| 202610080000249 | WHQ | Paid | QRY-27 核准後開立頁 VA/QR | approved | approved_report | available | 2026-10-08 13:13 | 2026-10-08 13:14 | Error: Test is skipped: DATA_NOT_AVAILABLE：入賬報表查無該單列<br>半套已簽核完成 |
| 202610080000248 | WHQ | Unpaid | 已申請取消後再開立編輯 | temporary | submit | available | 2026-10-08 12:25 | 2026-10-08 12:25 | canceled → 再開暫存 |
| 202610080000247 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-08 12:24 | 2026-10-08 12:24 |  |
| 202610080000246 | WHQ | Unpaid | 詳情導頁-approved detail | pending_approval | detail_nav | available | 2026-10-08 12:23 | 2026-10-08 12:26 | 導頁驗證完成 |
| 202610080000245 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-08 12:23 | 2026-10-08 12:23 | returned → resubmit |
| 202610080000244 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-08 12:21 | 2026-10-08 12:21 |  |
| 202610080000243 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-10-08 12:19 | 2026-10-08 12:19 |  |
| 202610080000242 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-10-08 12:19 | 2026-10-08 12:19 |  |
| 202610080000241 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | approved | approved_report | available | 2026-10-08 12:18 | 2026-10-08 12:19 | Error: [2mexpect([22m[31mlocator[39m[2m).[22mtoBeVisible[2m()[22m failed<br><br>Locator:  locator('nz-table tbody tr').filter({ hasText: '202610080000241' }).first()<br>Expected: visible<br>Received: <element(s) not found><br>Timeout:  30000ms<br><br>Call log:<br>[2m  - Expect "toBeVisible" with timeout 30000ms[22m<br>[2m  - waiting for locator('nz-table tbody tr').filter({ hasText: '202610080000241' }).first()[22m<br> |
| 202610080000240 | WHQ | Paid | 同意後已申請不可取消與已簽核唯讀 | approved | approved_report | available | 2026-10-08 12:18 | 2026-10-08 12:18 |  |
| 202610080000239 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-08 12:17 | 2026-10-08 12:17 |  |
| 202610080000238 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-10-08 12:17 | 2026-10-08 12:17 | rejected → resubmit |
| 202610080000237 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-08 12:16 | 2026-10-08 12:16 |  |
| 202610080000236 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-08 12:16 | 2026-10-08 12:16 |  |
| 202610080000235 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-08 12:15 | 2026-10-08 12:15 |  |
| 202610080000234 | WHQ | Unpaid | 詳情導頁-submitted detail | temporary | detail_nav | available | 2026-10-08 12:14 | 2026-10-08 12:14 | 導頁驗證完成 |
| 202610080000233 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-08 12:14 | 2026-10-08 12:14 | 已取消；可供取消後再開劇本 |
| 202610080000232 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | abandoned | 2026-10-08 12:13 | 2026-10-08 12:15 | 簽核人 KIKI PF CHANG（9005100）步驟 Person In Charge<br>stale：claimed TTL exceeded (14400000ms) by 待簽核分攤 |
| 202610080000231 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-08 12:13 | 2026-10-08 12:13 |  |
| 202610080000230 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-08 12:08 | 2026-10-08 12:08 |  |
| 202610080000229 | WHQ | Unpaid | QRY-13 Unpaid 第一階段簽完仍可取消 | canceled | reopen | available | 2026-10-08 12:05 | 2026-10-08 12:05 | Unpaid 第一階段簽完中間態可取消 |
| 202610080000228 | WHQ | Paid | 同意後已申請不可取消與已簽核唯讀 | approved | approved_report | available | 2026-10-08 12:01 | 2026-10-08 12:01 |  |
| 202610080000227 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-08 11:58 | 2026-10-08 11:58 |  |
| 202610080000226 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-08 11:58 | 2026-10-08 11:58 |  |
| 202610080000225 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-08 11:58 | 2026-10-08 11:58 |  |
| 202610080000224 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | available | 2026-10-08 11:57 | 2026-10-08 11:57 | 簽核人 KIKI PF CHANG（9005100）步驟 Person In Charge |
| 202610080000223 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-08 11:56 | 2026-10-08 11:56 |  |
| 202610080000222 | WHQ | Unpaid | 已申請暫存單編輯再暫存 | temporary | cancel | available | 2026-10-08 11:55 | 2026-10-08 11:56 | 編輯再暫存完成 |
| 202610080000221 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-08 11:55 | 2026-10-08 11:55 | 已取消；可供取消後再開劇本 |
| 202610080000220 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-08 11:53 | 2026-10-08 11:55 |  |
| 202610080000219 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-08 11:52 | 2026-10-08 11:52 |  |
| 202610080000218 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-08 11:24 | 2026-10-08 11:24 |  |
| 202610080000217 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-08 11:24 | 2026-10-08 11:24 |  |
| 202610080000216 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-08 11:23 | 2026-10-08 11:23 |  |
| 202610080000215 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | available | 2026-10-08 11:23 | 2026-10-08 11:23 | 簽核人 KIKI PF CHANG（9005100）步驟 Person In Charge |
| 202610080000214 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-08 11:22 | 2026-10-08 11:22 |  |
| 202610080000213 | WHQ | Unpaid | 已申請暫存單編輯再暫存 | temporary | cancel | available | 2026-10-08 11:22 | 2026-10-08 11:22 | 編輯再暫存完成 |
| 202610080000212 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-08 11:21 | 2026-10-08 11:22 | 已取消；可供取消後再開劇本 |
| 202610080000211 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-08 11:20 | 2026-10-08 11:20 | 已取消；可供取消後再開劇本 |
| 202610080000210 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-08 11:18 | 2026-10-08 11:19 | 已取消；可供取消後再開劇本 |
| 202610080000209 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-08 11:17 | 2026-10-08 11:19 |  |
| 202610080000208 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-08 11:16 | 2026-10-08 11:16 |  |
| 202610080000207 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-08 11:16 | 2026-10-08 11:20 |  |
| 202610080000206 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-08 11:15 | 2026-10-08 11:22 |  |
| 202610080000205 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-10-08 11:15 | 2026-10-08 11:15 |  |
| 202610080000204 | WHQ | Unpaid | 已申請暫存單編輯再暫存 | temporary | cancel | available | 2026-10-08 11:14 | 2026-10-08 11:14 | 編輯再暫存完成 |
| 202610070000200 | WHQ | Paid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-07 13:49 | 2026-10-08 11:14 |  |
| 202610050000189 | WHQ | Paid | 入帳明細負向案例 | pending_approval | pending_list | available | 2026-10-05 17:04 | 2026-10-05 17:37 | N2 cross-month SA; carryNo=0000190 |
| 202610050000188 | WHQ | Paid | 入帳明細負向案例 | approved | approved_report | available | 2026-10-05 16:58 | 2026-10-12 18:19 | N3 AR01 closed by system without carry |
| 202610050000185 | WHQ | Paid | 進入會計一關產生入帳明細 | approved | approved_report | available | 2026-10-05 15:33 | 2026-10-05 15:34 | Error: [2mexpect([22m[31mreceived[39m[2m).[22mtoBeTruthy[2m()[22m<br><br>Received: [31mfalse[39m<br><br>Call Log:<br>- Timeout 45000ms exceeded while waiting on the predicate<br>TimeoutError: page.waitForURL: Timeout 30000ms exceeded.<br>=========================== logs ===========================<br>waiting for navigation until "load"<br>============================================================<br>入賬半套完成 |
| 202610050000182 | WHQ | Paid | 進入會計一關產生入帳明細 | pending_approval | pending_list | available | 2026-10-05 15:25 | 2026-10-05 15:25 |  |
| 202610050000181 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-10-05 15:05 | 2026-10-05 15:05 |  |
| 202610050000180 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-10-05 15:04 | 2026-10-05 15:04 |  |
| 202610050000179 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | approved | approved_report | available | 2026-10-05 15:04 | 2026-10-05 15:04 | TW VA after PIC approve; amount=70000 |
| 202610050000178 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-10-05 15:03 | 2026-10-05 15:04 | UI approve → QR（Unpaid 可能仍 pending 待 Stage2） |
| 202610050000177 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-10-05 15:03 | 2026-10-05 15:03 | Stage1 signed → 已簽核列表 |
| 202610050000176 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-10-05 15:01 | 2026-10-05 15:01 |  |
| 202610050000175 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-10-05 15:01 | 2026-10-05 15:01 |  |
| 202610050000174 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | pending_approval | pending_list | available | 2026-10-05 15:00 | 2026-10-05 15:00 |  |
| 202610050000173 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-10-05 14:58 | 2026-10-05 14:58 |  |
| 202610050000172 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-10-05 14:40 | 2026-10-05 14:40 |  |
| 202610050000171 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-10-05 14:39 | 2026-10-05 14:39 | Stage1 signed → 已簽核列表 |
| 202610050000170 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-10-05 14:37 | 2026-10-05 14:37 |  |
| 202610050000169 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-05 14:32 | 2026-10-05 14:32 |  |
| 202610050000168 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-10-05 14:31 | 2026-10-05 14:32 | rejected → resubmit |
| 202610050000167 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-10-05 14:30 | 2026-10-05 14:30 |  |
| 202610050000166 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-10-05 14:29 | 2026-10-05 14:29 | Stage1 signed → 已簽核列表 |
| 202610050000165 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-10-05 14:27 | 2026-10-05 14:27 |  |
| 202610050000164 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-10-05 14:26 | 2026-10-05 14:26 |  |
| 202610050000163 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | pending_approval | pending_list | available | 2026-10-05 14:25 | 2026-10-05 14:25 |  |
| 202610050000162 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-05 14:25 | 2026-10-05 14:25 |  |
| 202610050000161 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-10-05 14:24 | 2026-10-05 14:24 |  |
| 202610050000160 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-10-05 14:24 | 2026-10-05 14:24 | Stage1 signed → 已簽核列表 |
| 202610050000159 | WHQ | Unpaid | 已申請取消後再開立編輯 | temporary | submit | available | 2026-10-05 13:34 | 2026-10-05 13:34 | Error: [2mexpect([22m[31mlocator[39m[2m).[22mtoBeVisible[2m()[22m failed<br><br>Locator:  locator('nz-table tbody tr').filter({ hasText: '202610050000159' }).first()<br>Expected: visible<br>Received: <element(s) not found><br>Timeout:  30000ms<br><br>Call log:<br>[2m  - Expect "toBeVisible" with timeout 30000ms[22m<br>[2m  - waiting for locator('nz-table tbody tr').filter({ hasText: '202610050000159' }).first()[22m<br> |
| 202610050000158 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-10-05 13:32 | 2026-10-05 13:34 |  |
| 202610050000157 | WHQ | Unpaid | 詳情導頁-approved detail | pending_approval | detail_nav | available | 2026-10-05 13:32 | 2026-10-05 13:35 | 導頁驗證完成 |
| 202610050000156 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-10-05 13:31 | 2026-10-05 13:31 |  |
| 202610050000155 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-10-05 13:31 | 2026-10-05 13:31 |  |
| 202610050000154 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | pending_approval | pending_list | available | 2026-10-05 13:30 | 2026-10-05 13:30 |  |
| 202610050000153 | WHQ | Unpaid | 同意後已申請不可取消與已簽核唯讀 | pending_approval | pending_list | available | 2026-10-05 13:30 | 2026-10-05 13:30 |  |
| 202610050000152 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-05 13:29 | 2026-10-05 13:29 |  |
| 202610050000151 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-10-05 13:28 | 2026-10-05 13:29 | rejected → resubmit |
| 202610050000150 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-05 13:27 | 2026-10-05 13:27 |  |
| 202610050000149 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-05 13:27 | 2026-10-05 13:27 |  |
| 202610050000148 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-05 13:27 | 2026-10-05 13:27 |  |
| 202610050000147 | WHQ | Unpaid | 詳情導頁-submitted detail | temporary | detail_nav | available | 2026-10-05 13:26 | 2026-10-05 13:26 | 導頁驗證完成 |
| 202610050000146 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | abandoned | 2026-10-05 13:25 | 2026-10-05 13:26 | 簽核人 JEASON ZHU（K24020132）步驟 Department<br>stale：claimed TTL exceeded (14400000ms) by 待簽核分攤 |
| 202610050000145 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-05 13:25 | 2026-10-05 13:25 | 已取消；可供取消後再開劇本 |
| 202610050000144 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-10-05 12:08 | 2026-10-05 12:08 |  |
| 202610050000143 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | pending_approval | pending_list | available | 2026-10-05 12:08 | 2026-10-05 12:08 |  |
| 202610050000142 | WHQ | Unpaid | 同意後已申請不可取消與已簽核唯讀 | pending_approval | pending_list | available | 2026-10-05 12:07 | 2026-10-05 12:07 |  |
| 202610050000141 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-10-05 12:07 | 2026-10-05 12:07 |  |
| 202610050000140 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-10-05 12:06 | 2026-10-05 12:06 | rejected → resubmit |
| 202610050000139 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-10-05 12:05 | 2026-10-05 12:05 |  |
| 202610050000138 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-10-05 12:05 | 2026-10-05 12:05 |  |
| 202610050000137 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-10-05 12:04 | 2026-10-05 12:04 |  |
| 202610050000136 | WHQ | Unpaid | 詳情導頁-submitted detail | temporary | detail_nav | available | 2026-10-05 12:03 | 2026-10-05 12:04 | 導頁驗證完成 |
| 202610050000135 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | abandoned | 2026-10-05 12:03 | 2026-10-05 12:04 | 簽核人 JEASON ZHU（K24020132）步驟 Department<br>stale：claimed TTL exceeded (14400000ms) by 待簽核分攤 |
| 202610050000134 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-10-05 12:03 | 2026-10-05 12:03 | 已取消；可供取消後再開劇本 |
| 202609230000107 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-09-23 14:50 | 2026-09-23 14:50 |  |
| 202609230000106 | WHQ | Unpaid | 開立繳款單並送出簽核 | pending_approval | pending_list | available | 2026-09-23 14:50 | 2026-09-23 14:50 | 待簽核人 JASON YH YANG（10004032）步驟 Person In Charge |
| 202609230000105 | WHQ | Unpaid | 開立繳款單並送出簽核 | pending_approval | pending_list | available | 2026-09-23 14:23 | 2026-09-23 14:23 | 待簽核人 JASON YH YANG（10004032）步驟 Person In Charge |
| 202609230000104 | WHQ | Unpaid | 開立繳款單並暫存 | temporary | submit | available | 2026-09-23 14:23 | 2026-09-23 14:23 |  |
| 202609230000103 | WHQ | Unpaid | 已申請取消後再開立編輯 | temporary | submit | available | 2026-09-23 13:52 | 2026-09-23 13:52 | canceled → 再開暫存 |
| 202609230000102 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-09-23 13:51 | 2026-09-23 13:52 |  |
| 202609230000101 | WHQ | Unpaid | 詳情導頁-已簽核詳情導頁 | pending_approval | detail_nav | available | 2026-09-23 13:50 | 2026-09-23 13:52 | 導頁驗證完成 |
| 202609230000100 | WHQ | Unpaid | 同意後已申請不可取消與已簽核唯讀 | pending_approval | pending_list | available | 2026-09-23 13:49 | 2026-09-23 13:49 |  |
| 202609230000099 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:48 | 2026-09-23 13:48 | returned → resubmit |
| 202609230000098 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:47 | 2026-09-23 13:47 | rejected → resubmit |
| 202609230000097 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-09-23 13:47 | 2026-09-23 13:47 |  |
| 202609230000096 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-09-23 13:46 | 2026-09-23 13:47 |  |
| 202609230000095 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | pending_approval | pending_list | available | 2026-09-23 13:46 | 2026-09-23 13:46 |  |
| 202609230000094 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-09-23 13:45 | 2026-09-23 13:46 |  |
| 202609230000093 | WHQ | Unpaid | 開立送出後返回 | returned | pending_list | available | 2026-09-23 13:45 | 2026-09-23 13:45 |  |
| 202609230000092 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-09-23 13:45 | 2026-09-23 13:45 |  |
| 202609230000091 | WHQ | Unpaid | 詳情導頁-已申請詳情導頁 | temporary | detail_nav | available | 2026-09-23 13:43 | 2026-09-23 13:44 | 導頁驗證完成 |
| 202609230000090 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | abandoned | 2026-09-23 13:43 | 2026-09-23 13:44 | 簽核人 JASON YH YANG（10004032）步驟 Person In Charge<br>stale：claimed TTL exceeded (14400000ms) by 待簽核分攤 |
| 202609230000089 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-09-23 13:43 | 2026-09-23 13:43 | 已取消；可供取消後再開劇本 |
| 202609230000088 | WHQ | Unpaid | 詳情導頁-已申請詳情導頁 | temporary | detail_nav | available | 2026-09-23 13:39 | 2026-09-23 13:41 | 導頁驗證完成 |
| 202609230000087 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-09-23 13:38 | 2026-09-23 13:39 |  |
| 202609230000086 | WHQ | Unpaid | 詳情導頁-已簽核詳情導頁 | pending_approval | detail_nav | available | 2026-09-23 13:38 | 2026-09-23 13:41 | 導頁驗證完成 |
| 202609230000085 | WHQ | Unpaid | 同意後已申請不可取消與已簽核唯讀 | pending_approval | pending_list | available | 2026-09-23 13:37 | 2026-09-23 13:37 |  |
| 202609230000084 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:37 | 2026-09-23 13:37 | returned → resubmit |
| 202609230000083 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:36 | 2026-09-23 13:36 | rejected → resubmit |
| 202609230000082 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-09-23 13:36 | 2026-09-23 13:36 |  |
| 202609230000081 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-09-23 13:35 | 2026-09-23 13:36 |  |
| 202609230000080 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | pending_approval | pending_list | available | 2026-09-23 13:35 | 2026-09-23 13:35 |  |
| 202609230000079 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-09-23 13:35 | 2026-09-23 13:35 |  |
| 202609230000078 | WHQ | Unpaid | 開立送出後返回 | returned | pending_list | available | 2026-09-23 13:34 | 2026-09-23 13:34 |  |
| 202609230000077 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-09-23 13:34 | 2026-09-23 13:34 |  |
| 202609230000076 | WHQ | Unpaid | 已申請暫存單編輯再暫存 | temporary | cancel | available | 2026-09-23 13:32 | 2026-09-23 13:32 | TimeoutError: page.waitForURL: Timeout 30000ms exceeded.<br>=========================== logs ===========================<br>waiting for navigation until "load"<br>============================================================ |
| 202609230000075 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | abandoned | 2026-09-23 13:32 | 2026-09-23 13:33 | 簽核人 JASON YH YANG（10004032）步驟 Person In Charge<br>stale：claimed TTL exceeded (14400000ms) by 待簽核分攤 |
| 202609230000074 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-09-23 13:32 | 2026-09-23 13:32 | 已取消；可供取消後再開劇本 |
| 202609230000073 | WHQ | Unpaid | 已申請暫存單編輯再暫存 | temporary | cancel | available | 2026-09-23 13:30 | 2026-09-23 13:30 | 編輯再暫存完成 |
| 202609230000072 | WHQ | Unpaid | 已申請取消後再開立編輯 | temporary | submit | available | 2026-09-23 13:30 | 2026-09-23 13:30 | canceled → 再開暫存 |
| 202609230000071 | WHQ | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-09-23 13:27 | 2026-09-23 13:28 |  |
| 202609230000070 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-09-23 13:26 | 2026-09-23 13:27 | Stage1 signed → 已簽核列表 |
| 202609230000069 | WHQ | Unpaid | 同意後已申請不可取消與已簽核唯讀 | pending_approval | pending_list | available | 2026-09-23 13:26 | 2026-09-23 13:26 |  |
| 202609230000068 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:25 | 2026-09-23 13:25 | returned → resubmit |
| 202609230000067 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:25 | 2026-09-23 13:25 | rejected → resubmit |
| 202609230000066 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-09-23 13:24 | 2026-09-23 13:24 |  |
| 202609230000065 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-09-23 13:24 | 2026-09-23 13:24 |  |
| 202609230000064 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | pending_approval | pending_list | available | 2026-09-23 13:24 | 2026-09-23 13:24 |  |
| 202609230000063 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-09-23 13:23 | 2026-09-23 13:23 |  |
| 202609230000062 | WHQ | Unpaid | 開立送出後返回 | returned | pending_list | available | 2026-09-23 13:23 | 2026-09-23 13:23 |  |
| 202609230000061 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-09-23 13:22 | 2026-09-23 13:23 |  |
| 202609230000060 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | abandoned | 2026-09-23 13:21 | 2026-09-23 13:22 | 簽核人 JASON YH YANG（10004032）步驟 Person In Charge<br>stale：claimed TTL exceeded (14400000ms) by 待簽核分攤 |
| 202609230000059 | WHQ | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-09-23 13:20 | 2026-09-23 13:21 | Error: [2mexpect([22m[31mlocator[39m[2m).[22mtoBeVisible[2m()[22m failed<br><br>Locator:  locator('nz-table tbody tr').filter({ hasText: '202609230000059' }).first()<br>Expected: visible<br>Received: <element(s) not found><br>Timeout:  30000ms<br><br>Call log:<br>[2m  - Expect "toBeVisible" with timeout 30000ms[22m<br>[2m  - waiting for locator('nz-table tbody tr').filter({ hasText: '202609230000059' }).first()[22m<br> |
| 202609230000058 | WHQ | Unpaid | 同意後已申請不可取消與已簽核唯讀 | pending_approval | pending_list | available | 2026-09-23 13:18 | 2026-09-23 13:18 |  |
| 202609230000057 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:18 | 2026-09-23 13:18 | returned → resubmit |
| 202609230000056 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:17 | 2026-09-23 13:17 | rejected → resubmit |
| 202609230000055 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-09-23 13:16 | 2026-09-23 13:17 | UI approve → QR（Unpaid 可能仍 pending 待 Stage2） |
| 202609230000054 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-09-23 13:16 | 2026-09-23 13:16 | Stage1 signed → 已簽核列表 |
| 202609230000053 | WHQ | Unpaid | 同意後已申請不可取消與已簽核唯讀 | pending_approval | pending_list | available | 2026-09-23 13:13 | 2026-09-23 13:13 |  |
| 202609230000052 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:13 | 2026-09-23 13:13 | returned → resubmit |
| 202609230000051 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:12 | 2026-09-23 13:12 | rejected → resubmit |
| 202609230000050 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-09-23 13:11 | 2026-09-23 13:11 |  |
| 202609230000049 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-09-23 13:10 | 2026-09-23 13:10 | Stage1 signed → 已簽核列表 |
| 202609230000048 | WHQ | Unpaid | 同意後已申請不可取消與已簽核唯讀 | pending_approval | pending_list | available | 2026-09-23 13:02 | 2026-09-23 13:02 |  |
| 202609230000047 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:02 | 2026-09-23 13:02 | returned → resubmit |
| 202609230000046 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 13:01 | 2026-09-23 13:01 |  |
| 202609230000045 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-09-23 13:00 | 2026-09-23 13:00 |  |
| 202609230000044 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-09-23 12:59 | 2026-09-23 12:59 |  |
| 202609230000043 | WHQ | Unpaid | 同意後已申請不可取消與已簽核唯讀 | pending_approval | pending_list | available | 2026-09-23 12:53 | 2026-09-23 12:53 |  |
| 202609230000042 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 12:52 | 2026-09-23 12:52 |  |
| 202609230000041 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 12:51 | 2026-09-23 12:51 |  |
| 202609230000040 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-09-23 12:51 | 2026-09-23 12:51 |  |
| 202609230000039 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-09-23 12:50 | 2026-09-23 12:50 |  |
| 202609230000038 | WHQ | Unpaid | 同意後已申請不可取消與已簽核唯讀 | pending_approval | pending_list | available | 2026-09-23 12:49 | 2026-09-23 12:49 |  |
| 202609230000037 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 12:48 | 2026-09-23 12:48 |  |
| 202609230000036 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 12:47 | 2026-09-23 12:47 |  |
| 202609230000035 | WHQ | Unpaid | 簽核同意後非TW無虛擬帳號 | pending_approval | pending_list | available | 2026-09-23 12:46 | 2026-09-23 12:46 |  |
| 202609230000034 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-09-23 12:46 | 2026-09-23 12:46 |  |
| 202609230000033 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-09-23 12:45 | 2026-09-23 12:45 |  |
| 202609230000032 | WHQ | Unpaid | 同意後已申請不可取消與已簽核唯讀 | pending_approval | pending_list | available | 2026-09-23 12:43 | 2026-09-23 12:43 |  |
| 202609230000031 | WHQ | Unpaid | 返回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 12:42 | 2026-09-23 12:42 |  |
| 202609230000030 | WHQ | Unpaid | 駁回後再開立再送出 | pending_approval | pending_list | available | 2026-09-23 12:41 | 2026-09-23 12:41 |  |
| 202609230000029 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_有主管 | pending_approval | pending_list | available | 2026-09-23 12:40 | 2026-09-23 12:40 |  |
| 202609230000028 | WHQ | Unpaid | 簽核同意後TW虛擬帳號_無主管 | pending_approval | pending_list | available | 2026-09-23 12:40 | 2026-09-23 12:40 |  |
| 202609230000027 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-09-23 12:39 | 2026-09-23 12:40 |  |
| 202609230000026 | WHQ | Unpaid | 開立送出後返回 | returned | pending_list | available | 2026-09-23 12:39 | 2026-09-23 12:39 |  |
| 202609230000025 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-09-23 12:39 | 2026-09-23 12:39 |  |
| 202609230000024 | WHQ | Unpaid | 同意後開立頁QR預覽 | pending_approval | pending_list | available | 2026-09-23 12:38 | 2026-09-23 12:38 |  |
| 202609230000023 | WHQ | Unpaid | 同意後已簽核查詢與唯讀 | pending_approval | pending_list | available | 2026-09-23 12:37 | 2026-09-23 12:37 |  |
| 202609230000022 | WHQ | Unpaid | 開立送出後駁回 | rejected | any | available | 2026-09-23 11:27 | 2026-09-23 11:28 |  |
| 202609230000021 | WHQ | Unpaid | 開立送出後返回 | returned | pending_list | available | 2026-09-23 11:27 | 2026-09-23 11:27 |  |
| 202609230000020 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-09-23 11:27 | 2026-09-23 11:27 | 同意後 pending=1 |
| 202609230000019 | WHQ | Unpaid | 開立送出後駁回 | pending_approval | pending_list | available | 2026-09-23 11:25 | 2026-09-23 11:25 |  |
| 202609230000018 | WHQ | Unpaid | 開立送出後返回 | pending_approval | pending_list | available | 2026-09-23 11:24 | 2026-09-23 11:24 |  |
| 202609230000017 | WHQ | Unpaid | 開立送出後同意 | pending_approval | pending_list | available | 2026-09-23 11:24 | 2026-09-23 11:24 |  |
| 202609220000013 | WHQ | Unpaid | 待簽核列表出現送出單 | pending_approval | allocation | available | 2026-09-22 15:25 | 2026-09-22 15:26 | 簽核人 JASON YH YANG（10004032）步驟 Person In Charge |
| 202609220000012 |  | Unpaid | 開立繳款單並送出簽核 | pending_approval | pending_list | available | 2026-09-22 15:12 | 2026-09-22 15:12 |  |
| 202609220000011 |  | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-09-22 14:53 | 2026-09-22 14:54 |  |
| 202609220000010 |  | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-09-22 14:53 | 2026-09-22 14:53 | Error: Test is skipped: DATA_NOT_AVAILABLE：取消單再開暫存未成功：Error: 暫存失敗：操作失敗！ |
| 202609220000009 |  | Unpaid | 開立繳款單並送出簽核 | pending_approval | pending_list | available | 2026-09-22 14:49 | 2026-09-22 14:49 | Error: Test is skipped: DATA_NOT_AVAILABLE：單 202609220000009 簽核清單無 pending 指派人（請確認 Stage1／繳款事項承辦） |
| 202609220000008 |  | Unpaid | 已申請取消審核中單 | canceled | reopen | available | 2026-09-22 14:44 | 2026-09-22 14:46 | Error: [2mexpect([22m[31mlocator[39m[2m).[22mtoBeVisible[2m()[22m failed<br><br>Locator:  locator('.ant-message-success, .ant-notification-notice-success').first()<br>Expected: visible<br>Received: <element(s) not found><br>Timeout:  10000ms<br><br>Call log:<br>[2m  - Expect "toBeVisible" with timeout 10000ms[22m<br>[2m  - waiting for locator('.ant-message-success, .ant-notification-notice-success').first()[22m<br> |
| 202609220000007 |  | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-09-22 14:43 | 2026-09-22 14:44 | Error: [2mexpect([22m[31mlocator[39m[2m).[22mtoBeVisible[2m()[22m failed<br><br>Locator:  locator('.ant-message-success, .ant-notification-notice-success').first()<br>Expected: visible<br>Received: <element(s) not found><br>Timeout:  15000ms<br><br>Call log:<br>[2m  - Expect "toBeVisible" with timeout 15000ms[22m<br>[2m  - waiting for locator('.ant-message-success, .ant-notification-notice-success').first()[22m<br> |
| 202609220000006 |  | Unpaid | 開立繳款單並送出簽核 | pending_approval | pending_list | available | 2026-09-22 14:42 | 2026-09-22 14:42 |  |
| 202609220000005 |  | Unpaid | 詳情導頁-已申請詳情導頁 | temporary | detail_nav | available | 2026-09-22 14:38 | 2026-09-22 14:54 | Error: Test is skipped: DATA_NOT_AVAILABLE：Error: DATA_NOT_AVAILABLE：列表 submitted 查無 202609220000005（待簽核頁需簽核人帳號；可設 ERS_APPROVER_EMPLID） |
| 202609220000004 |  | Unpaid | 開立繳款單並送出簽核 | pending_approval | pending_list | available | 2026-09-22 14:38 | 2026-09-22 14:38 |  |
| 202609220000003 |  | Unpaid | 已申請取消暫存單 | canceled | reopen | available | 2026-09-22 14:34 | 2026-09-22 14:37 | 已取消；可供取消後再開劇本 |
| 202609220000002 | WHQ | Unpaid | 詳情導頁-已申請詳情導頁 | temporary | detail_nav | available | 2026-09-22 09:53 | 2026-09-22 14:37 | 導頁驗證完成 |
